using App.Modules.Sys.Shared.ObjectMaps.Models.Implementations.Base;
using App.Modules.Wikis.Application.Domains.Wikis.Structures.InTransit.Dtos;
using App.Modules.Wikis.Domain.Domains.Wikis.Entities.Implementations;

namespace App.Modules.Wikis.Application.Domains.Wikis.Maps
{
    /// <summary>
    /// Forward map for persisted Wiki root fields in the client-root projection.
    /// </summary>
    /// <remarks>
    /// The map explicitly handles only entity-owned fields. `CanAuthor` remains
    /// ignored until `WikiApplicationService` fills it from the current
    /// principal's batch ACL result; mapping it from an entity would invent
    /// persisted or globally cached permission state.
    /// </remarks>
    public class WikiToWikiClientRootReadDtoMap : ObjectMapBase<Wiki, WikiClientRootReadDto>
    {
        /// <inheritdoc/>
        protected override void ConfigureMapping()
        {
            this.CreateMap()
                .MapGuidId()
                .MapKey()
                .MapTitleAndDescription()
                .MapEnabled()
                .MapFrom(dest => dest.OwnerWorkspaceId, src => src.OwnerWorkspaceId)
                .Ignore(dest => dest.CanAuthor);
        }
    }
}
