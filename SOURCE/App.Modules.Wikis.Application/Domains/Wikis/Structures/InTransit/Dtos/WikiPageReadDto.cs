namespace App.Modules.Wikis.Application.Domains.Wikis.Structures.InTransit.Dtos
{
    /// <summary>
    /// Read DTO for <see cref="Domain.Domains.Wikis.Entities.Implementations.WikiPage"/>.
    /// Returned by all GET endpoints and IQueryable projections. The
    /// current-principal authoring capability is appended by the application
    /// service; it is not persisted and never grants authority by itself.
    /// Derives from <see cref="WikiPageWriteDto"/>, which carries the identity,
    /// addressing, and all writable scalar fields.
    /// </summary>
    /// <remarks>
    /// The distinct type is retained to honour the read/write DTO split
    /// convention. Version and media content are addressed through their own
    /// endpoints rather than projected inline here.
    /// </remarks>
    public class WikiPageReadDto : WikiPageWriteDto
    {
        /// <summary>
        /// Gets or sets whether the current principal may author this page.
        /// This is a per-request UI projection; every write rechecks the Wiki
        /// ACL at the application-service boundary.
        /// </summary>
        public bool CanAuthor { get; set; }
    }
}
