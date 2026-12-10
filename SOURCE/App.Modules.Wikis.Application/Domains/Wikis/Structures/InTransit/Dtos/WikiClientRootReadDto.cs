namespace App.Modules.Wikis.Application.Domains.Wikis.Structures.InTransit.Dtos
{
    /// <summary>
    /// Client navigation projection of a readable Wiki root.
    /// </summary>
    /// <remarks>
    /// Objective: expose whether the current principal may create a top-level
    /// page, including when the Wiki has no page rows. The neighbouring
    /// `WikiApplicationService` composes this DTO with
    /// `IWikiAccessAuthorizationService`; the explicit map owns persisted Wiki
    /// fields and the application service owns `CanAuthor`. This capability is
    /// request-specific, never persisted, and never replaces write-time checks.
    /// A separate projection is used instead of adding principal-specific
    /// state to the generic `WikiReadDto`.
    /// </remarks>
    public class WikiClientRootReadDto : WikiReadDto
    {
        /// <summary>
        /// Gets or sets whether the current principal may author at this Wiki
        /// root, including creating a top-level page.
        /// </summary>
        public bool CanAuthor { get; set; }
    }
}
