using App.Modules.Wikis.Domain.Domains.Wikis.Entities.Implementations;
using App.Modules.Sys.Application.Base;
using App.Modules.Sys.Infrastructure.Services;
using App.Modules.Sys.Shared.Domains.Diagnostics;
using App.Modules.Sys.Shared.Domains.Persistence.Repositories;
using App.Modules.Wikis.Application.Domains.Wikis.Structures.InTransit.Dtos;
using App.Modules.Wikis.Domain.Domains.Wikis.Configuration.Implementations;
using App.Modules.Wikis.Domain.Domains.Wikis.Permissions;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Wikis.Application.Domains.Wikis.Services.Implementations
{
    /// <summary>
    /// Implementation of <see cref="IWikiApplicationService"/>.
    /// </summary>
    /// <remarks>
    /// The client-roots use case composes a governed Wiki query with batched
    /// root-level ACL projections before returning navigation metadata. The
    /// repository owns row visibility, this service owns the capability
    /// projection, and controllers remain transport-only; no caller infers
    /// authoring rights from client configuration.
    /// </remarks>
    internal class WikiApplicationService
        : CrustStateAppServiceBase<Wiki, WikiReadDto, WikiWriteDto, WikiWriteDto>,
          IWikiApplicationService
    {
        private readonly WikiConfigurationsGroup _configuration;
        private readonly IWikiAccessAuthorizationService _accessAuthorizationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="WikiApplicationService"/> class.
        /// </summary>
        /// <param name="repository">The Wiki repository for CRUST persistence.</param>
        /// <param name="mapper">The object mapping service for ProjectTo and Map.</param>
        /// <param name="configuration">The wiki configuration object.</param>
        /// <param name="accessAuthorizationService">The Wiki ACL evaluator.</param>
        /// <param name="logger">Logger instance for diagnostics.</param>
        public WikiApplicationService(
            ICrustStateRepository<Wiki> repository,
            IObjectMappingService mapper,
            WikiConfigurationsGroup configuration,
            IWikiAccessAuthorizationService accessAuthorizationService,
            IAppLogger logger)
            : base(repository, mapper, logger)
        {
            this._configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            this._accessAuthorizationService = accessAuthorizationService
                ?? throw new ArgumentNullException(nameof(accessAuthorizationService));
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyList<WikiClientRootReadDto>> GetClientRootsAsync(
            CancellationToken cancellationToken = default)
        {
            List<WikiClientRootReadDto> roots = await this.ObjectMappingService
                .ProjectTo<Wiki, WikiClientRootReadDto>(
                    this.Repository.Query().OrderBy(wiki => wiki.Key))
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            Guid[] wikiIds = roots.Select(root => root.Id).ToArray();
            IReadOnlyDictionary<Guid, bool> readPermissions = await this._accessAuthorizationService
                .IsWikisPermittedAsync(
                    wikiIds,
                    WikiPermissionsGroup.Permissions.Read,
                    cancellationToken)
                .ConfigureAwait(false);
            IReadOnlyDictionary<Guid, bool> authorPermissions = await this._accessAuthorizationService
                .IsWikisPermittedAsync(
                    wikiIds,
                    WikiPermissionsGroup.Permissions.Author,
                    cancellationToken)
                .ConfigureAwait(false);

            foreach (WikiClientRootReadDto root in roots)
            {
                root.CanAuthor = authorPermissions.TryGetValue(root.Id, out bool canAuthor)
                    && canAuthor;
            }

            return roots
                .Where(root => readPermissions.TryGetValue(root.Id, out bool canRead)
                    && canRead)
                .ToArray();
        }

        /// <inheritdoc />
        public WikiClientConfigReadDto GetClientConfig()
        {
            return this.ObjectMappingService.Map<WikiConfigurationsGroup, WikiClientConfigReadDto>(
                this._configuration);
        }
    }
}
