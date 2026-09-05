using App.Modules.Sys.Shared.ObjectMaps.Models.Implementations.Base;
using App.Modules.Wikis.Application.Domains.Wikis.Structures.InTransit.Dtos;
using App.Modules.Wikis.Domain.Domains.Wikis.Configuration.Implementations;

namespace App.Modules.Wikis.Application.Domains.Wikis.Maps
{
    /// <summary>
    /// Forward map: <see cref="WikiConfigurationsGroup"/> -> <see cref="WikiClientConfigReadDto"/>.
    /// Discovered at startup via the object-map reflection scan.
    /// </summary>
    public class WikiConfigurationsGroupToWikiClientConfigReadDtoMap
        : ObjectMapBase<WikiConfigurationsGroup, WikiClientConfigReadDto>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping()
        {
            this.CreateMap()
                .MapFrom(dest => dest.DefaultHostNamespace, src => src.DefaultHostNamespace)
                .MapFrom(dest => dest.DefaultHostSlug, src => src.DefaultHostSlug)
                .MapFrom(dest => dest.DefaultRootDocumentName, src => src.DefaultRootDocumentName)
                .MapFrom(dest => dest.NoContentMessage, src => src.NoContentMessage);
        }
    }
}