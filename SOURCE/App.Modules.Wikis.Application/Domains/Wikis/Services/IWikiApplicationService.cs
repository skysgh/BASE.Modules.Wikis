using App.Modules.Sys.Shared.Domains.Application;
using App.Modules.Wikis.Application.Domains.Wikis.Structures.InTransit.Dtos;

namespace App.Modules.Wikis.Application.Domains.Wikis.Services
{
    /// <summary>
    /// Application service contract for <see cref="WikiReadDto"/> operations.
    /// Extends <see cref="ICrudStateAppService{TReadDto,TCreateDto,TUpdateDto}"/>
    /// for standard CRUST operations, returning IQueryable for OData filtering,
    /// paging, and sorting at the API boundary.
    /// </summary>
    public interface IWikiApplicationService
        : ICrudStateAppService<WikiReadDto, WikiWriteDto, WikiWriteDto>
    {
        /// <summary>
        /// Returns readable Wiki roots with the current principal's root-level
        /// authoring capability for client navigation and empty-tree actions.
        /// </summary>
        /// <remarks>
        /// Objective: let the VDL Wiki tree offer a top-level create action even
        /// when no page rows exist. Constellation:
        /// `WikiController -> WikiApplicationService -> IWikiAccessAuthorizationService`
        /// and the governed Wiki repository query. The service owns permission
        /// projection; the controller owns only HTTP adaptation. The capability
        /// is advisory and does not replace save-time ACL enforcement or expose
        /// ACL rows.
        /// </remarks>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Readable Wiki roots with server-computed authoring capability.</returns>
        Task<IReadOnlyList<WikiClientRootReadDto>> GetClientRootsAsync(
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the operator-configured client-side defaults for the wiki
        /// host component (namespace, slug, root document name, no-content
        /// message). This projection is read from
        /// <see cref="Domain.Domains.Wikis.Configuration.Implementations.WikiConfigurationsGroup"/>
        /// and requires no database access.
        /// </summary>
        /// <returns>A populated <see cref="WikiClientConfigReadDto"/>.</returns>
        WikiClientConfigReadDto GetClientConfig();
    }
}
