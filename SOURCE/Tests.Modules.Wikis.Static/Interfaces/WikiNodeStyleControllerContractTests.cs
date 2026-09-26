using App.Modules.Wikis.Application.Domains.Wikis.Services;
using App.Modules.Wikis.Application.Domains.Wikis.Structures.InTransit.Dtos;
using App.Modules.Wikis.Interfaces.API.REST.Constants;
using App.Modules.Wikis.Interfaces.API.REST.Domains.V1.Wikis;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Tests.Modules.Wikis.Static.Helpers;

namespace Tests.Modules.Wikis.Static.Interfaces
{
    /// <summary>
    /// Proves that the WikiNodeStyle REST boundary preserves the client wire
    /// contract: the controller owns the route and delegates page-scoped reads
    /// to the application service, while persistence and mapping remain below
    /// that boundary.
    /// </summary>
    [Trait(TestTraits.Mode, TestTraits.Modes.Static)]
    [Trait(TestTraits.Capability, TestTraits.Capabilities.Pages)]
    [Trait(TestTraits.Quality, TestTraits.Iso25010.FunctionalSuitability.Correctness)]
    public sealed class WikiNodeStyleControllerContractTests
    {
        [Fact]
        public async Task WhenStylesAreRequestedForAPage_ThenTheRouteAndWireShapeRemainStable()
        {
            Guid pageId = Guid.NewGuid();
            WikiNodeStyleReadDto style = new WikiNodeStyleReadDto
            {
                Id = Guid.NewGuid(),
                WikiPageFK = pageId,
                SectionKey = "intro",
                BackgroundMediaName = "media:background.png",
                OverlayOpacityMode = 6,
                ContrastMode = 5,
            };
            IWikiNodeStyleApplicationService service = Substitute.For<IWikiNodeStyleApplicationService>();
            service.GetForPageAsync(pageId, Arg.Any<CancellationToken>())
                .Returns(Task.FromResult<IReadOnlyList<WikiNodeStyleReadDto>>(new[] { style }));
            WikiNodeStyleController controller = new WikiNodeStyleController(service);

            ActionResult<IReadOnlyList<WikiNodeStyleReadDto>> result = await controller.GetForPageAsync(
                pageId,
                CancellationToken.None);

            OkObjectResult response = Assert.IsType<OkObjectResult>(result.Result);
            IReadOnlyList<WikiNodeStyleReadDto> returned = Assert.IsAssignableFrom<IReadOnlyList<WikiNodeStyleReadDto>>(response.Value);
            WikiNodeStyleReadDto returnedStyle = Assert.Single(returned);
            Assert.Equal(style.Id, returnedStyle.Id);
            Assert.Equal(style.WikiPageFK, returnedStyle.WikiPageFK);
            Assert.Equal(style.SectionKey, returnedStyle.SectionKey);
            Assert.Equal(style.BackgroundMediaName, returnedStyle.BackgroundMediaName);
            Assert.Equal(style.OverlayOpacityMode, returnedStyle.OverlayOpacityMode);
            Assert.Equal(style.ContrastMode, returnedStyle.ContrastMode);
            await service.Received(1).GetForPageAsync(pageId, Arg.Any<CancellationToken>());

            RouteAttribute route = Assert.Single(typeof(WikiNodeStyleController).GetCustomAttributes(typeof(RouteAttribute), inherit: true).Cast<RouteAttribute>());
            Assert.Equal(ApiRoutes.Rest.V1.WikiNodeStyles.Base, route.Template);
            HttpGetAttribute get = Assert.Single(typeof(WikiNodeStyleController)
                .GetMethod(nameof(WikiNodeStyleController.GetForPageAsync))!
                .GetCustomAttributes(typeof(HttpGetAttribute), inherit: true)
                .Cast<HttpGetAttribute>());
            Assert.Equal(ApiRoutes.Rest.V1.WikiNodeStyles.ByPageAction, get.Template);
        }
    }
}