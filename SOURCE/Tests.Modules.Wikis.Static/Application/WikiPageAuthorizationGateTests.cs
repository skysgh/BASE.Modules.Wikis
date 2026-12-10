using App.Modules.Sys.Shared.Domains.Diagnostics;
using App.Modules.Sys.Infrastructure.Services;
using App.Modules.Sys.Shared.Domains.Persistence.Repositories;
using App.Modules.Wikis.Application.Domains.Wikis.Services;
using App.Modules.Wikis.Application.Domains.Wikis.Services.Implementations;
using App.Modules.Wikis.Application.Domains.Wikis.Structures.InTransit.Dtos;
using App.Modules.Wikis.Domain.Domains.Wikis.Configuration.Implementations;
using App.Modules.Wikis.Domain.Domains.Wikis.Entities.Implementations;
using App.Modules.Wikis.Domain.Domains.Wikis.Permissions;
using App.Modules.Wikis.Domain.Domains.Wikis.Repositories;
using App.Modules.Wikis.Domain.Domains.Wikis.Services.BodyStorage;
using NSubstitute;
using Tests.Modules.Wikis.Static.Helpers;

namespace Tests.Modules.Wikis.Static.Application
{
    /// <summary>
    /// Gate tests proving page-content saves use the same share-based authoring
    /// permission model as wiki-media writes.
    /// </summary>
    [Trait(TestTraits.Mode, TestTraits.Modes.Static)]
    [Trait(TestTraits.Capability, TestTraits.Capabilities.Authorization)]
    [Trait(TestTraits.Quality, TestTraits.Iso25010.FunctionalSuitability.Correctness)]
    public class WikiPageAuthorizationGateTests
    {
        [Fact]
        public async Task WhenCreatingPage_AndCallerLacksWikiAuthorGrant_ThenSaveIsDeniedBeforePageIsCreated()
        {
            ICrustStateRepository<WikiPage> pageRepository = Substitute.For<ICrustStateRepository<WikiPage>>();
            IWikiRepository wikiRepository = Substitute.For<IWikiRepository>();
            IWikiPageVersionRepository versionRepository = Substitute.For<IWikiPageVersionRepository>();
            IWikiBodyStoreCoordinator bodyStoreCoordinator = Substitute.For<IWikiBodyStoreCoordinator>();
            WikiConfigurationsGroup configuration = new WikiConfigurationsGroup();
            IWikiAccessAuthorizationService accessAuthorizationService = Substitute.For<IWikiAccessAuthorizationService>();
            IObjectMappingService mapper = Substitute.For<IObjectMappingService>();
            IAppLogger logger = Substitute.For<IAppLogger>();

            Guid wikiId = Guid.NewGuid();
            pageRepository.Query().Returns(Array.Empty<WikiPage>().AsAsyncQueryable());
            accessAuthorizationService
                .IsWikiPermittedAsync(
                    wikiId,
                    WikiPermissionsGroup.Permissions.Author,
                    Arg.Any<CancellationToken>())
                .Returns(Task.FromResult(false));

            WikiPageApplicationService service = new WikiPageApplicationService(
                pageRepository,
                wikiRepository,
                versionRepository,
                bodyStoreCoordinator,
                configuration,
                accessAuthorizationService,
                mapper,
                logger);

            WikiPageContentWriteDto request = new WikiPageContentWriteDto
            {
                WikiFK = wikiId,
                Path = "home",
                Title = "Home",
                Body = "Body",
            };

            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => service.SaveContentAsync(request, CancellationToken.None));

            await pageRepository.DidNotReceive().CreateAsync(Arg.Any<WikiPage>(), Arg.Any<CancellationToken>());
            await bodyStoreCoordinator.DidNotReceive().StoreBodyAsync(
                Arg.Any<WikiBodyStoreContext>(),
                Arg.Any<ReadOnlyMemory<byte>>(),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task WhenUpdatingPage_AndCallerLacksPageAuthorGrant_ThenSaveIsDeniedBeforeVersioningRuns()
        {
            ICrustStateRepository<WikiPage> pageRepository = Substitute.For<ICrustStateRepository<WikiPage>>();
            IWikiRepository wikiRepository = Substitute.For<IWikiRepository>();
            IWikiPageVersionRepository versionRepository = Substitute.For<IWikiPageVersionRepository>();
            IWikiBodyStoreCoordinator bodyStoreCoordinator = Substitute.For<IWikiBodyStoreCoordinator>();
            WikiConfigurationsGroup configuration = new WikiConfigurationsGroup();
            IWikiAccessAuthorizationService accessAuthorizationService = Substitute.For<IWikiAccessAuthorizationService>();
            IObjectMappingService mapper = Substitute.For<IObjectMappingService>();
            IAppLogger logger = Substitute.For<IAppLogger>();

            Guid wikiId = Guid.NewGuid();
            Guid pageId = Guid.NewGuid();
            WikiPage existingPage = new WikiPage
            {
                Id = pageId,
                WikiFK = wikiId,
                Path = "home",
                Slug = "home",
                Title = "Home",
                Enabled = true,
            };

            pageRepository.Query().Returns(new[] { existingPage }.AsAsyncQueryable());
            accessAuthorizationService
                .IsPagePermittedAsync(
                    pageId,
                    WikiPermissionsGroup.Permissions.Author,
                    Arg.Any<CancellationToken>())
                .Returns(Task.FromResult(false));

            WikiPageApplicationService service = new WikiPageApplicationService(
                pageRepository,
                wikiRepository,
                versionRepository,
                bodyStoreCoordinator,
                configuration,
                accessAuthorizationService,
                mapper,
                logger);

            WikiPageContentWriteDto request = new WikiPageContentWriteDto
            {
                WikiFK = wikiId,
                Path = "home",
                Title = "Home",
                Body = "Body",
            };

            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => service.SaveContentAsync(request, CancellationToken.None));

            await pageRepository.DidNotReceive().GetForUpdateAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
            await versionRepository.DidNotReceive().CreateAsync(Arg.Any<WikiPageVersion>(), Arg.Any<CancellationToken>());
            await bodyStoreCoordinator.DidNotReceive().StoreBodyAsync(
                Arg.Any<WikiBodyStoreContext>(),
                Arg.Any<ReadOnlyMemory<byte>>(),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task WhenCreatingChildPage_ThenExistingParentAuthorPermissionIsRequired()
        {
            ICrustStateRepository<WikiPage> pageRepository = Substitute.For<ICrustStateRepository<WikiPage>>();
            IWikiRepository wikiRepository = Substitute.For<IWikiRepository>();
            IWikiPageVersionRepository versionRepository = Substitute.For<IWikiPageVersionRepository>();
            IWikiBodyStoreCoordinator bodyStoreCoordinator = Substitute.For<IWikiBodyStoreCoordinator>();
            WikiConfigurationsGroup configuration = new WikiConfigurationsGroup();
            IWikiAccessAuthorizationService accessAuthorizationService = Substitute.For<IWikiAccessAuthorizationService>();
            IObjectMappingService mapper = Substitute.For<IObjectMappingService>();
            IAppLogger logger = Substitute.For<IAppLogger>();

            Guid wikiId = Guid.NewGuid();
            Guid parentPageId = Guid.NewGuid();
            pageRepository.Query().Returns(new[]
            {
                new WikiPage
                {
                    Id = parentPageId,
                    WikiFK = wikiId,
                    Path = "guide",
                    Slug = "guide",
                    Title = "Guide",
                    Enabled = true,
                },
            }.AsAsyncQueryable());
            accessAuthorizationService
                .IsPagePermittedAsync(
                    parentPageId,
                    WikiPermissionsGroup.Permissions.Author,
                    Arg.Any<CancellationToken>())
                .Returns(Task.FromResult(false));

            WikiPageApplicationService service = new WikiPageApplicationService(
                pageRepository,
                wikiRepository,
                versionRepository,
                bodyStoreCoordinator,
                configuration,
                accessAuthorizationService,
                mapper,
                logger);

            WikiPageContentWriteDto request = new WikiPageContentWriteDto
            {
                WikiFK = wikiId,
                Path = "guide/setup",
                Title = "Setup",
                Body = "Body",
            };

            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => service.SaveContentAsync(request, CancellationToken.None));

            await accessAuthorizationService.DidNotReceive().IsWikiPermittedAsync(
                wikiId,
                WikiPermissionsGroup.Permissions.Author,
                Arg.Any<CancellationToken>());
            await pageRepository.DidNotReceive().CreateAsync(Arg.Any<WikiPage>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task WhenLoadingMissingTopLevelPath_ThenCreateProjectionCarriesWikiCapability()
        {
            ICrustStateRepository<WikiPage> pageRepository = Substitute.For<ICrustStateRepository<WikiPage>>();
            IWikiRepository wikiRepository = Substitute.For<IWikiRepository>();
            IWikiPageVersionRepository versionRepository = Substitute.For<IWikiPageVersionRepository>();
            IWikiBodyStoreCoordinator bodyStoreCoordinator = Substitute.For<IWikiBodyStoreCoordinator>();
            WikiConfigurationsGroup configuration = new WikiConfigurationsGroup();
            IWikiAccessAuthorizationService accessAuthorizationService = Substitute.For<IWikiAccessAuthorizationService>();
            IObjectMappingService mapper = Substitute.For<IObjectMappingService>();
            IAppLogger logger = Substitute.For<IAppLogger>();

            Guid wikiId = Guid.NewGuid();
            wikiRepository.QueryById(wikiId).Returns(new[]
            {
                new Wiki
                {
                    Id = wikiId,
                    Key = "developers",
                    Title = "Developers",
                    Enabled = true,
                },
            }.AsAsyncQueryable());
            pageRepository.Query().Returns(Array.Empty<WikiPage>().AsAsyncQueryable());
            accessAuthorizationService
                .IsWikiPermittedAsync(
                    wikiId,
                    WikiPermissionsGroup.Permissions.Read,
                    Arg.Any<CancellationToken>())
                .Returns(Task.FromResult(true));
            accessAuthorizationService
                .IsWikiPermittedAsync(
                    wikiId,
                    WikiPermissionsGroup.Permissions.Author,
                    Arg.Any<CancellationToken>())
                .Returns(Task.FromResult(false));

            WikiPageApplicationService service = new WikiPageApplicationService(
                pageRepository,
                wikiRepository,
                versionRepository,
                bodyStoreCoordinator,
                configuration,
                accessAuthorizationService,
                mapper,
                logger);

            WikiPageContentReadDto? projection = await service.GetContentByPathAsync(
                wikiId,
                "new-page",
                CancellationToken.None);

            Assert.NotNull(projection);
            Assert.Equal(Guid.Empty, projection.Id);
            Assert.Equal("new-page", projection.Path);
            Assert.False(projection.HasContent);
            Assert.False(projection.CanAuthor);
        }

        [Fact]
        public async Task WhenListingPages_ThenUnreadableRowsAreRemovedAndAuthorCapabilityIsProjected()
        {
            ICrustStateRepository<WikiPage> pageRepository = Substitute.For<ICrustStateRepository<WikiPage>>();
            IWikiRepository wikiRepository = Substitute.For<IWikiRepository>();
            IWikiPageVersionRepository versionRepository = Substitute.For<IWikiPageVersionRepository>();
            IWikiBodyStoreCoordinator bodyStoreCoordinator = Substitute.For<IWikiBodyStoreCoordinator>();
            WikiConfigurationsGroup configuration = new WikiConfigurationsGroup();
            IWikiAccessAuthorizationService accessAuthorizationService = Substitute.For<IWikiAccessAuthorizationService>();
            IObjectMappingService mapper = Substitute.For<IObjectMappingService>();
            IAppLogger logger = Substitute.For<IAppLogger>();

            Guid readablePageId = Guid.NewGuid();
            Guid hiddenPageId = Guid.NewGuid();
            Guid wikiId = Guid.NewGuid();
            pageRepository.Query().Returns(new[]
            {
                new WikiPage { Id = readablePageId, WikiFK = wikiId, Path = "readable", Enabled = true },
                new WikiPage { Id = hiddenPageId, WikiFK = wikiId, Path = "hidden", Enabled = true },
            }.AsQueryable());
            mapper.ProjectTo<WikiPage, WikiPageReadDto>(Arg.Any<IQueryable<WikiPage>>())
                .Returns(new[]
                {
                    new WikiPageReadDto { Id = readablePageId, WikiFK = wikiId, Path = "readable" },
                    new WikiPageReadDto { Id = hiddenPageId, WikiFK = wikiId, Path = "hidden" },
                }.AsAsyncQueryable());
            accessAuthorizationService
                .IsPagesPermittedAsync(
                    Arg.Any<IReadOnlyCollection<Guid>>(),
                    WikiPermissionsGroup.Permissions.Read,
                    Arg.Any<CancellationToken>())
                .Returns(Task.FromResult<IReadOnlyDictionary<Guid, bool>>(
                    new Dictionary<Guid, bool>
                    {
                        [readablePageId] = true,
                        [hiddenPageId] = false,
                    }));
            accessAuthorizationService
                .IsPagesPermittedAsync(
                    Arg.Any<IReadOnlyCollection<Guid>>(),
                    WikiPermissionsGroup.Permissions.Author,
                    Arg.Any<CancellationToken>())
                .Returns(Task.FromResult<IReadOnlyDictionary<Guid, bool>>(
                    new Dictionary<Guid, bool>
                    {
                        [readablePageId] = true,
                        [hiddenPageId] = true,
                    }));

            WikiPageApplicationService service = new WikiPageApplicationService(
                pageRepository,
                wikiRepository,
                versionRepository,
                bodyStoreCoordinator,
                configuration,
                accessAuthorizationService,
                mapper,
                logger);

            IReadOnlyList<WikiPageReadDto> pages = await service.GetPagesByWikiAsync(
                wikiId,
                CancellationToken.None);

            WikiPageReadDto visiblePage = Assert.Single(pages);
            Assert.Equal(readablePageId, visiblePage.Id);
            Assert.True(visiblePage.CanAuthor);
        }
    }
}
