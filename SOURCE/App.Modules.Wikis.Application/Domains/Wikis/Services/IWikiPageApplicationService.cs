using App.Modules.Sys.Shared.Domains.Application;
using App.Modules.Wikis.Application.Domains.Wikis.Structures.InTransit.Dtos;

namespace App.Modules.Wikis.Application.Domains.Wikis.Services
{
    /// <summary>
    /// Application service contract for <see cref="WikiPageReadDto"/> operations.
    /// Extends <see cref="ICrudStateAppService{TReadDto,TCreateDto,TUpdateDto}"/>
    /// for standard CRUST operations, returning IQueryable for OData filtering,
    /// paging, and sorting at the API boundary.
    /// </summary>
    public interface IWikiPageApplicationService
        : ICrudStateAppService<WikiPageReadDto, WikiPageWriteDto, WikiPageWriteDto>
    {
        /// <summary>
        /// Composes the server-side single-GET render projection for a page by
        /// its id: page addressing/metadata plus the current published version's
        /// metadata and inline body text (resolved through the body store).
        /// </summary>
        /// <param name="id">The page id.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>
        /// The composed <see cref="WikiPageContentReadDto"/>, or <c>null</c> when
        /// no page exists with that id. A page that exists but has no published
        /// version is returned with
        /// <see cref="WikiPageContentReadDto.HasContent"/> = <c>false</c>.
        /// </returns>
        Task<WikiPageContentReadDto?> GetContentByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Composes the server-side single-GET render projection for a page by
        /// its canonical <see cref="WikiPageContentReadDto.Path"/> within a Wiki
        /// root (DokuWiki-style addressing). A missing path in a readable Wiki
        /// returns a create-invitation projection with its authoring capability;
        /// the Wiki root and parent-page permissions remain server-authoritative.
        /// </summary>
        /// <param name="wikiId">The owning wiki root id.</param>
        /// <param name="path">
        /// The canonical full namespace path (e.g.
        /// <c>engineering/onboarding/setup</c>).
        /// </param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>
        /// The composed <see cref="WikiPageContentReadDto"/>, or <c>null</c> when
        /// the Wiki does not exist or the caller cannot read the Wiki/page. A
        /// missing path is represented by <see cref="WikiPageContentReadDto.Id"/>
        /// equal to <see cref="Guid.Empty"/> and
        /// <see cref="WikiPageContentReadDto.HasContent"/> = <c>false</c>.
        /// </returns>
        Task<WikiPageContentReadDto?> GetContentByPathAsync(
            Guid wikiId,
            string path,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Lists readable thin page rows for a single Wiki root, ordered by
        /// canonical <c>Path</c>. Each row includes the current principal's
        /// server-computed authoring capability for tree actions.
        /// </summary>
        /// <param name="wikiId">The owning wiki root id.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The ordered readable page rows for the Wiki root.</returns>
        Task<IReadOnlyList<WikiPageReadDto>> GetPagesByWikiAsync(
            Guid wikiId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Saves an edit to a page's content: stores the submitted body through
        /// the body store, appends a new immutable
        /// <see cref="WikiPageContentReadDto.CurrentVersionId">version</see>, and
        /// repoints the page's current pointer. When no page exists at the
        /// requested <see cref="WikiPageContentWriteDto.WikiFK"/> +
        /// <see cref="WikiPageContentWriteDto.Path"/> the page is created first
        /// (DokuWiki-style "create this page").
        /// </summary>
        /// <param name="request">The content to save (addressing + body).</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>
        /// The composed <see cref="WikiPageContentReadDto"/> for the saved page,
        /// reflecting the newly published version and its inline body. Never
        /// <c>null</c> on success.
        /// </returns>
        Task<WikiPageContentReadDto> SaveContentAsync(
            WikiPageContentWriteDto request,
            CancellationToken cancellationToken = default);
    }
}
