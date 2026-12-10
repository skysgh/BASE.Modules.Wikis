using App.Modules.Wikis.Domain.Domains.Wikis.Entities.Implementations;
using App.Modules.Wikis.Domain.Domains.Wikis.Permissions;
using App.Modules.Wikis.Domain.Domains.Wikis.Repositories;
using App.Modules.Sys.Application.Domains.Users.Context.Services;
using App.Modules.Sys.Shared.Domains.Configuration.Constants;
using App.Modules.Sys.Shared.Domains.Configuration.Serialisation;
using App.Modules.Sys.Shared.Domains.AccessControl.Models.Enums;
using App.Modules.Sys.Shared.Domains.Diagnostics;
using Microsoft.EntityFrameworkCore;
using App.Modules.Sys.Infrastructure.Domains.Configuration.Configuration.Services;
using App.Modules.Sys.Infrastructure.Domains.Configuration.Configuration;

namespace App.Modules.Wikis.Application.Domains.Wikis.Services.Implementations
{
    /// <summary>
    /// Implementation of <see cref="IWikiAccessAuthorizationService"/>.
    /// <para>
    /// Resolves the current principal chain (user -> groups -> workspace) and
    /// evaluates <see cref="WikiAcl"/> grants for a required permission. A
    /// matching root- or page-scoped grant authorizes the operation; the
    /// compatibility fallback applies only when no relevant grants exist.
    /// <see cref="PrincipalType.Everyone"/> and
    /// <see cref="PrincipalType.Anonymous"/> grants match without an id, so a
    /// resource shared with "everyone" is readable by any caller of the right
    /// audience without an explicit per-principal row.
    /// </para>
    /// </summary>
    internal class WikiAccessAuthorizationService : IWikiAccessAuthorizationService
    {
        private readonly IWikiAclRepository _aclRepository;
        private readonly IWikiPageRepository _pageRepository;
        private readonly IUserContextService _userContextService;
        private readonly IPrincipalContextFactory _principalContextFactory;
        private readonly IAppLogger _logger;

        /// <summary>
        /// Initializes a new instance of the
        /// <see cref="WikiAccessAuthorizationService"/> class.
        /// </summary>
        /// <param name="aclRepository">The wiki ACL repository.</param>
        /// <param name="pageRepository">The wiki page repository (to resolve a page's owning wiki).</param>
        /// <param name="userContextService">The current-user identity context.</param>
        /// <param name="principalContextFactory">
        /// Resolves the current principal chain (user, groups, workspace).
        /// </param>
        /// <param name="logger">Logger instance for diagnostics.</param>
        public WikiAccessAuthorizationService(
            IWikiAclRepository aclRepository,
            IWikiPageRepository pageRepository,
            IUserContextService userContextService,
            IPrincipalContextFactory principalContextFactory,
            IAppLogger logger)
        {
            this._aclRepository = aclRepository;
            this._pageRepository = pageRepository;
            this._userContextService = userContextService;
            this._principalContextFactory = principalContextFactory;
            this._logger = logger;
        }

        /// <inheritdoc/>
        public async Task<bool> IsPagePermittedAsync(
            Guid wikiPageId,
            string permissionKey,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyDictionary<Guid, bool> permissions = await this.IsPagesPermittedAsync(
                    new[] { wikiPageId },
                    permissionKey,
                    cancellationToken)
                .ConfigureAwait(false);

            return permissions.TryGetValue(wikiPageId, out bool isPermitted)
                && isPermitted;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyDictionary<Guid, bool>> IsPagesPermittedAsync(
            IReadOnlyCollection<Guid> wikiPageIds,
            string permissionKey,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(wikiPageIds);

            Guid[] requestedPageIds = wikiPageIds.Distinct().ToArray();
            Dictionary<Guid, bool> permissions = requestedPageIds
                .ToDictionary(pageId => pageId, _ => false);
            Guid[] queryPageIds = requestedPageIds
                .Where(pageId => pageId != Guid.Empty)
                .ToArray();

            if (queryPageIds.Length == 0 || string.IsNullOrWhiteSpace(permissionKey))
            {
                return permissions;
            }

            List<WikiPage> pages = await this._pageRepository
                .Query()
                .Where(page => queryPageIds.Contains(page.Id))
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            if (pages.Count == 0)
            {
                return permissions;
            }

            List<Guid> wikiIds = pages
                .Select(page => page.WikiFK)
                .Distinct()
                .ToList();
            List<WikiAcl> grants = await this._aclRepository
                .Query()
                .Where(grant => grant.PermissionKey == permissionKey
                    && ((grant.WikiFK.HasValue && wikiIds.Contains(grant.WikiFK.Value))
                        || (grant.WikiPageFK.HasValue && queryPageIds.Contains(grant.WikiPageFK.Value))))
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            HashSet<(int PrincipalType, Guid PrincipalId)> heldPrincipals = grants.Count > 0
                ? await this.BuildHeldPrincipalsAsync(cancellationToken).ConfigureAwait(false)
                : new HashSet<(int PrincipalType, Guid PrincipalId)>();

            foreach (WikiPage page in pages)
            {
                List<WikiAcl> applicableGrants = grants
                    .Where(grant => grant.WikiFK == page.WikiFK
                        || grant.WikiPageFK == page.Id)
                    .ToList();
                bool isPermitted = applicableGrants.Count == 0
                    ? permissionKey == WikiPermissionsGroup.Permissions.Read || this._userContextService.IsAuthenticated
                    : applicableGrants.Any(grant => this.GrantMatches(grant, heldPrincipals));
                permissions[page.Id] = isPermitted;
            }

            return permissions;
        }

        /// <inheritdoc/>
        public async Task<bool> IsWikiPermittedAsync(
            Guid wikiId,
            string permissionKey,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyDictionary<Guid, bool> permissions = await this.IsWikisPermittedAsync(
                    new[] { wikiId },
                    permissionKey,
                    cancellationToken)
                .ConfigureAwait(false);

            return permissions.TryGetValue(wikiId, out bool isPermitted)
                && isPermitted;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyDictionary<Guid, bool>> IsWikisPermittedAsync(
            IReadOnlyCollection<Guid> wikiIds,
            string permissionKey,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(wikiIds);

            Guid[] requestedWikiIds = wikiIds.Distinct().ToArray();
            Dictionary<Guid, bool> permissions = requestedWikiIds
                .ToDictionary(id => id, _ => false);
            Guid[] queryWikiIds = requestedWikiIds
                .Where(id => id != Guid.Empty)
                .ToArray();

            if (queryWikiIds.Length == 0 || string.IsNullOrWhiteSpace(permissionKey))
            {
                return permissions;
            }

            List<WikiAcl> grants = await this._aclRepository
                .Query()
                .Where(grant => grant.PermissionKey == permissionKey
                    && grant.WikiFK.HasValue
                    && queryWikiIds.Contains(grant.WikiFK.Value)
                    && !grant.WikiPageFK.HasValue)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            HashSet<(int PrincipalType, Guid PrincipalId)> heldPrincipals = grants.Count > 0
                ? await this.BuildHeldPrincipalsAsync(cancellationToken).ConfigureAwait(false)
                : new HashSet<(int PrincipalType, Guid PrincipalId)>();

            foreach (Guid wikiId in queryWikiIds)
            {
                List<WikiAcl> wikiGrants = grants
                    .Where(grant => grant.WikiFK == wikiId)
                    .ToList();
                bool isPermitted = wikiGrants.Count == 0
                    ? permissionKey == WikiPermissionsGroup.Permissions.Read || this._userContextService.IsAuthenticated
                    : wikiGrants.Any(grant => this.GrantMatches(grant, heldPrincipals));
                permissions[wikiId] = isPermitted;
            }

            return permissions;
        }

        /// <summary>
        /// Builds the set of principals the current caller operates as, used to
        /// match against issued <see cref="WikiAcl"/> rows.
        /// </summary>
        private async Task<HashSet<(int PrincipalType, Guid PrincipalId)>> BuildHeldPrincipalsAsync(
            CancellationToken cancellationToken)
        {
            HashSet<(int, Guid)> held = new HashSet<(int, Guid)>();

            SettingsPrincipalContext context = await this._principalContextFactory
                .BuildAsync(cancellationToken)
                .ConfigureAwait(false);

            if (context.UserId.HasValue)
            {
                held.Add(((int)PrincipalType.User, context.UserId.Value));
            }

            foreach (Guid groupId in context.GroupIds)
            {
                held.Add(((int)PrincipalType.Group, groupId));
            }

            if (context.WorkspaceId.HasValue)
            {
                held.Add(((int)PrincipalType.Workspace, context.WorkspaceId.Value));
            }

            return held;
        }

        /// <summary>
        /// Determines whether a single grant applies to the current caller.
        /// <see cref="PrincipalType.Everyone"/> matches any authenticated
        /// caller and <see cref="PrincipalType.Anonymous"/> matches any caller
        /// at all, neither requiring a principal-id match.
        /// </summary>
        private bool GrantMatches(
            WikiAcl grant,
            HashSet<(int PrincipalType, Guid PrincipalId)> heldPrincipals)
        {
            if (grant.PrincipalType == (int)PrincipalType.Anonymous)
            {
                return true;
            }

            if (grant.PrincipalType == (int)PrincipalType.Everyone)
            {
                return this._userContextService.IsAuthenticated;
            }

            return heldPrincipals.Contains((grant.PrincipalType, grant.PrincipalId));
        }
    }
}
