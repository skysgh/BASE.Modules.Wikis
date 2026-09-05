using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace App.Modules.Wikis.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "wikis_wikis");

            migrationBuilder.CreateTable(
                name: "Wikis",
                schema: "wikis_wikis",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    Key = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false, comment: "Get/Set the list item's unique key."),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "The (display) title."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    Enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "Get/Set whether the entity is enabled or not."),
                    OwnerWorkspaceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "Opaque identifier for the related Owner Workspace aggregate."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Wiki record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Wiki record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wikis", x => x.Id);
                },
                comment: "A Wiki is a single, independently mountable wiki root (a \"space\"). It is the top of the page tree: every belongs to exactly one Wiki, and the is the stable mount key (the namespace segment used in wiki:{key}:{slug} cross-links and in routing). Multiple wikis can co-exist on the platform (per ADR-018H multi-root), so domain-neutral key + title + description is all that is modelled here; everything richer hangs off the pages.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikisHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "WikiPages",
                schema: "wikis_wikis",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "The (display) title."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    Enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "Get/Set whether the entity is enabled or not."),
                    WikiFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK to the owning root. Navigable, so the suffix is FK, not Id."),
                    Path = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "The canonical, full namespace path of this page within its (e.g. engineering/onboarding/setup), unique within the wiki root. This is the single source of truth for addressing (DokuWiki-style): the prefix up to the last / is the \"namespace\" and the final segment is the leaf. There is no separate namespace entity. is merely the derived last segment of this path. Path is canonical and may itself be non-URL-safe; the render layer is responsible for URL-mangling it for safe links and copy. Full-text/prefix search runs against this field."),
                    Slug = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "The derived last segment (leaf) of , unique within its . Retained for routing and wiki:{key}:{slug} cross-links; it is computed from and is not an independent authority."),
                    CurrentVersionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "Opaque identifier for the related Current Version aggregate."),
                    ParentWikiPageFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "Optional FK to a parent . Non-authoritative for addressing. Ancestry is derived from (split on /); this column is retained only as an optional explicit parent link and is null for a top-level page. A page whose path-parent does not yet exist is valid (DokuWiki-style): navigating there yields a blank page that is an invitation to create it."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Wiki Page record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Wiki Page record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WikiPages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WikiPages_WikiPages_ParentWikiPageFK",
                        column: x => x.ParentWikiPageFK,
                        principalSchema: "wikis_wikis",
                        principalTable: "WikiPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WikiPages_Wikis_WikiFK",
                        column: x => x.WikiFK,
                        principalSchema: "wikis_wikis",
                        principalTable: "Wikis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "A WikiPage is the stable identity of a page within a . It is deliberately thin: it owns the addressing (the canonical ) and points at the current published version, but it carries no body text. All body content is immutable and lives in rows (ADR-018 immutable-blob invariant), so \"editing a page\" never mutates this row's content — it appends a new version and repoints . Addressing is DokuWiki-style: is the source of truth (prefix = namespace, last segment = leaf). is the derived leaf and is an optional, non-authoritative explicit parent link — ancestry and children are derived from the path.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiPagesHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "WikiTemplates",
                schema: "wikis_wikis",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    Key = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false, comment: "Get/Set the list item's unique key."),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "The (display) title."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    Enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "Get/Set whether the entity is enabled or not."),
                    ContentFormatKey = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "The declared content format the template scaffolds in (per the ADR-018E content-format DSL, e.g. markdown). New pages created from this template start in this format so the editor emits a declared format from the outset."),
                    WikiFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK to the owning root the template belongs to. Navigable, so the suffix is FK, not Id."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Wiki Template record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Wiki Template record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WikiTemplates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WikiTemplates_Wikis_WikiFK",
                        column: x => x.WikiFK,
                        principalSchema: "wikis_wikis",
                        principalTable: "Wikis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "A WikiTemplate is a reusable page scaffold (ADR-018C, build-plan Phase D step 15). It defines the shape a new page should start from — an ordered set of blocks (headings + authoring guidance) — and the structural expectations a page is later linted against (advisory by default, never blocking). Templates are themselves authored as pages (\"templates-as-pages\") under the conventional _templates/ namespace, so the same versioning, ACL, and rendering machinery applies to a template as to any page. This row is the structured, queryable projection of that template: the body prose lives in a blob like any page, while the section contract and binding live here so scaffolding and lint can reason about structure without re-parsing prose.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiTemplatesHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "WikiAcls",
                schema: "wikis_wikis",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    PrincipalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "The identifier of the principal the grant is issued to. Interpreted together with ."),
                    PrincipalType = table.Column<int>(type: "int", nullable: false, comment: "The kind of principal (User, Group, Workspace, or Everyone), stored as the integer of the shared PrincipalType contract to avoid a hard enum dependency leaking into this Shared model."),
                    PermissionKey = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "The permission key granted, e.g. Wiki:Read or WikiPage:Write, composed from permission constants rather than a magic string at the call site."),
                    WikiFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "FK to the root this grant applies to, when the grant is wiki-wide. null when the grant is page-scoped."),
                    WikiPageFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "FK to the this grant applies to, when the grant is page-scoped. null when the grant is wiki-wide."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Wiki Acl record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Wiki Acl record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WikiAcls", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WikiAcls_WikiPages_WikiPageFK",
                        column: x => x.WikiPageFK,
                        principalSchema: "wikis_wikis",
                        principalTable: "WikiPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WikiAcls_Wikis_WikiFK",
                        column: x => x.WikiFK,
                        principalSchema: "wikis_wikis",
                        principalTable: "Wikis",
                        principalColumn: "Id");
                },
                comment: "An access-control entry binding a principal to a permission on a wiki scope, following the framework's share-based access pattern (a TenantId-per-row model is an explicit anti-pattern here). Access is granted by issuing WikiAcl rows to principals rather than by owning a tenant. The / pair identifies who the grant is for (User, Group, Workspace, or Everyone). Exactly one scope FK is populated: an ACL applies either to a whole () or to a single (); the page-level grant is the more specific override. Every resolver applies the reader's grants and must never act as an existence/content oracle for content the reader cannot see.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiAclsHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "WikiMedia",
                schema: "wikis_wikis",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "The (display) title."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    BlobId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Identifier of the immutable object-store blob holding the media bytes."),
                    MediaType = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "The IANA media (MIME) type of the blob, e.g. image/png or image/svg+xml."),
                    ContentHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "The content hash of the media blob, used for drift detection and to support re-verification of baked endorsement badges (ADR-018M)."),
                    SourceMediaFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "Optional self-referential FK to the source media artifact this row was rendered from, used for the draw.io two-artifact pair (ADR-018, §10 of the body-storage implementation note). On a render artifact (e.g. a flattened image/svg+xml, see ) this points at the editable source artifact (e.g. the application/vnd.jgraph.mxfile, see ) the editor reopens for edit. On a source artifact (or any plain media) this is null. Navigable, so the suffix is FK, not Id. Keeping both artifacts as rows preserves a single ACL surface, a single immutable-blob lifecycle, and a single storage path derivation for the diagram pair."),
                    WikiPageFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK to the owning this media is attached to. Navigable, so the suffix is FK, not Id."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Wiki Media record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Wiki Media record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WikiMedia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WikiMedia_WikiMedia_SourceMediaFK",
                        column: x => x.SourceMediaFK,
                        principalSchema: "wikis_wikis",
                        principalTable: "WikiMedia",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WikiMedia_WikiPages_WikiPageFK",
                        column: x => x.WikiPageFK,
                        principalSchema: "wikis_wikis",
                        principalTable: "WikiPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "A media asset that lives in the vicinity of a (images, diagrams, baked badge images, draw.io SVG, etc.). Like page bodies, media is an immutable blob (ADR-018): \"replace\" means a new and a repoint, never an in-place mutation. This row is the addressable, ACL-able handle for the blob; the bytes themselves are held by the object store via Sys.Infrastructure.Media.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiMediaHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "WikiNodeStyles",
                schema: "wikis_wikis",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    SectionKey = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "Stable section key (markdown heading slug / rendered heading id) this style applies to. Null or empty means the style decorates the whole page wrapper rather than one specific section."),
                    BackgroundMediaName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "Logical page-vicinity media name (for example, media:hero.png) used as the bounded background asset reference."),
                    OverlayOpacityMode = table.Column<int>(type: "int", nullable: false, comment: "Bounded overlay opacity mode controlling how strongly the background image is muted behind foreground content."),
                    ContrastMode = table.Column<int>(type: "int", nullable: false, comment: "Bounded text contrast mode controlling the foreground treatment over the background image."),
                    WikiPageFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK to the owning whose rendered output this style decorates."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Wiki Node Style record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Wiki Node Style record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WikiNodeStyles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WikiNodeStyles_WikiPages_WikiPageFK",
                        column: x => x.WikiPageFK,
                        principalSchema: "wikis_wikis",
                        principalTable: "WikiPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Additive page-scoped style row describing a bounded section or page-level background presentation (ADR-018D §2.2, build-plan Phase D step 16).")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiNodeStylesHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "WikiPageVersions",
                schema: "wikis_wikis",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    WikiPageFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK to the owning . Navigable, so the suffix is FK, not Id."),
                    VersionNumber = table.Column<int>(type: "int", nullable: false, comment: "Monotonic version number within the page (1-based). Combined with it uniquely identifies a revision."),
                    BodyBlobId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "The sink-agnostic body locator for this version's raw body bytes (ADR-018N §2.6). Its concrete meaning depends on the active body sink: the PK of the WikiPageVersionBody satellite row (Database sink), the object-store blob id (ObjectStore sink), or a deterministic handle from which the content-repo file path is derived (FileSystem sink). Replacing content means a new locator on a new version row, never a mutation of an existing one."),
                    ContentHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "The content hash of the body. Computed identically across every body sink so a mirrored copy can be verified equal; used for staleness/drift detection and as the subject a verifiable endorsement (ADR-018M) is pinned to."),
                    ContentFormatKey = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false, comment: "The declared content format of the body (e.g. markdown), per the ADR-018E content-format DSL. Stored as a key so the parser-selection seam can resolve the right parser without a hard enum dependency at this layer."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Wiki Page Version record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Wiki Page Version record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WikiPageVersions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WikiPageVersions_WikiPages_WikiPageFK",
                        column: x => x.WikiPageFK,
                        principalSchema: "wikis_wikis",
                        principalTable: "WikiPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "An immutable snapshot of a 's content at a point in time. This is the heart of the ADR-018 immutability invariant: a version is never edited in place. \"Editing\" appends a new WikiPageVersion and repoints . The body itself is not stored inline; is the sink-agnostic body locator (ADR-018N §2.6) addressing the version's raw body bytes in whichever body-storage sink is configured — a WikiPageVersionBody satellite row (Database sink), an immutable object-store blob (ObjectStore sink), or an external content-repo file (FileSystem sink). is the sink-independent content hash of those bytes and is what an Open-Badges / VC endorsement (ADR-018M) pins to, so a badge can be proven to be \"for this exact version\" regardless of where the bytes physically live.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiPageVersionsHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "WikiTemplateBindings",
                schema: "wikis_wikis",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    Enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "Get/Set whether the entity is enabled or not."),
                    PrecedenceOrder = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "The deterministic evaluation order for this entity. Lower values are evaluated first. Must be unique within the evaluation context to avoid ambiguous resolution."),
                    WikiTemplateFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK to the being bound. Navigable, so the suffix is FK, not Id."),
                    WikiId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Id of the owning root the binding lives in. Deliberately a non-navigable aggregate id (no Wiki navigation): the binding already cascades from its (which is itself owned by the wiki), so adding a second direct Wiki -> Binding cascade would create multiple cascade paths that SQL Server rejects. This scalar is kept purely as a denormalised scope/query key, mirroring the WikiPage.CurrentVersionId \"plain id to avoid a cycle\" precedent."),
                    ScopeSlugPrefix = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "Optional slug prefix this binding scopes to (e.g. how-to/). Empty when the binding scopes by , or to bind the whole wiki."),
                    ScopeWikiPageFK = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "Optional FK to a whose subtree this binding scopes to. null means the binding scopes by instead."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Wiki Template Binding record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Wiki Template Binding record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WikiTemplateBindings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WikiTemplateBindings_WikiPages_ScopeWikiPageFK",
                        column: x => x.ScopeWikiPageFK,
                        principalSchema: "wikis_wikis",
                        principalTable: "WikiPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WikiTemplateBindings_WikiTemplates_WikiTemplateFK",
                        column: x => x.WikiTemplateFK,
                        principalSchema: "wikis_wikis",
                        principalTable: "WikiTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Attaches a to a part of a wiki so new pages there default to that template, and existing pages there are linted against it (ADR-018C, build-plan Phase D step 15). A binding targets either a whole namespace (by slug prefix) or a specific page subtree (by ). When more than one binding could apply, decides which wins — this is logic ordering (which template governs), not display, so it uses .")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiTemplateBindingsHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "WikiTemplateSections",
                schema: "wikis_wikis",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    Key = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false, comment: "Get/Set the list item's unique key."),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, comment: "The (display) title."),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The textual Description."),
                    PrecedenceOrder = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "The deterministic evaluation order for this entity. Lower values are evaluated first. Must be unique within the evaluation context to avoid ambiguous resolution."),
                    WikiTemplateFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK to the owning . Navigable, so the suffix is FK, not Id."),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false, comment: "Whether the structural lint treats this section as required. When true, a page missing this section's heading raises an advisory lint finding (advisory-by-default — it never blocks saving)."),
                    PlaceholderBody = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, comment: "Optional placeholder/guidance prose emitted under the heading when a page is scaffolded from the template. Plain authoring text in the template's declared content format; never executable."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Wiki Template Section record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Wiki Template Section record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WikiTemplateSections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WikiTemplateSections_WikiTemplates_WikiTemplateFK",
                        column: x => x.WikiTemplateFK,
                        principalSchema: "wikis_wikis",
                        principalTable: "WikiTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "A single ordered block of a scaffold (ADR-018C, build-plan Phase D step 15): a heading plus authoring guidance, and the structural expectation a page is later linted against. The order here is determinate, not cosmetic: it fixes the sequence sections are emitted into a scaffolded page and the sequence the structural lint walks them, so it implements (logic ordering) rather than (display hint). See the DisplayOrderHint/PrecedenceOrder distinction in the house rules.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiTemplateSectionsHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.CreateTable(
                name: "WikiPageVersionBodies",
                schema: "wikis_wikis",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Gets or sets the identifier."),
                    Timestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false, comment: "Gets or sets the datastore concurrency check timestamp."),
                    RecordMutability = table.Column<int>(type: "int", nullable: false, comment: "Who/what can mutate/change the record."),
                    RecordState = table.Column<int>(type: "int", nullable: false, comment: "The state of the Record in terms of persistence."),
                    CreatedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime created on."),
                    CreatedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who created the record."),
                    LastModifiedOnUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, comment: "Gets or sets the UTC DateTime when the record was last modified."),
                    LastModifiedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false, comment: "Gets or sets the principal id who last modified the record."),
                    StateChangedOnDateTimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true, comment: "Gets or sets the date when record state changed (nullable for soft delete)."),
                    StateChangedByPrincipalId = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: true, comment: "Gets or sets the principal id who changed the state (nullable)."),
                    WikiPageVersionFK = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK to the owning (1:1). Under the Database sink this also equals the version's body locator (BodyBlobId), so the body can be fetched directly from the version's stored locator without a second lookup key. Navigable, so the suffix is FK, not Id."),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: false, comment: "The raw text body of the version, in the format declared by the version's ContentFormatKey (ADR-018E). Stored as unbounded Unicode text so it is full-text indexable in place."),
                    SysEndTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys End Time value for the Wiki Page Version Body record.")
                        .Annotation("SqlServer:TemporalIsPeriodEndColumn", true),
                    SysStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Stores the Sys Start Time value for the Wiki Page Version Body record.")
                        .Annotation("SqlServer:TemporalIsPeriodStartColumn", true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WikiPageVersionBodies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WikiPageVersionBodies_WikiPageVersions_WikiPageVersionFK",
                        column: x => x.WikiPageVersionFK,
                        principalSchema: "wikis_wikis",
                        principalTable: "WikiPageVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "The bytes-bearing satellite row for the Database body storage sink (ADR-018N §2.2, Seam 1). It holds the raw text body of exactly one , 1:1, via a foreign key into the version — it never alters the core row, in keeping with the ADR-018 §2.7 additive-tables seam.")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiPageVersionBodiesHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.InsertData(
                schema: "wikis_wikis",
                table: "Wikis",
                columns: new[] { "Id", "CreatedByPrincipalId", "CreatedOnUtc", "Description", "Enabled", "Key", "LastModifiedByPrincipalId", "LastModifiedOnUtc", "OwnerWorkspaceId", "RecordMutability", "RecordState", "StateChangedByPrincipalId", "StateChangedOnDateTimeUtc", "Title" },
                values: new object[,]
                {
                    { new Guid("07db6a3f-bde1-d772-d162-36a69635611e"), "SYSTEM", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Reference material and resource documentation.", true, "resources", "SYSTEM", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 5, 4, null, null, "Resources" },
                    { new Guid("459b165f-0a68-e67f-37cb-0b8720e28494"), "SYSTEM", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Developer documentation, spikes, and engineering notes.", true, "developers", "SYSTEM", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 5, 4, null, null, "Developers" },
                    { new Guid("46d654b0-5a0b-45d4-6e20-3cc93ea72d2d"), "SYSTEM", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Internal, organisation-facing wiki space.", true, "intranet", "SYSTEM", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 5, 4, null, null, "Intranet" },
                    { new Guid("6f61873b-7862-dd7c-ee16-0da2e9700172"), "SYSTEM", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Shared, cross-cutting knowledge common to everyone.", true, "commons", "SYSTEM", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 5, 4, null, null, "Commons" },
                    { new Guid("7eee4e19-a93e-6eeb-71d6-79876fe9b55c"), "SYSTEM", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Configuration and administration guidance.", true, "settings", "SYSTEM", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 5, 4, null, null, "Settings" },
                    { new Guid("c88f756c-e1b6-2d6a-5ed3-61c4964642bd"), "SYSTEM", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The default wiki document store.", true, "repo1", "SYSTEM", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 5, 4, null, null, "Repository 1" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_WikiAcl_WikiFK",
                schema: "wikis_wikis",
                table: "WikiAcls",
                column: "WikiFK");

            migrationBuilder.CreateIndex(
                name: "IX_WikiAcl_WikiPageFK",
                schema: "wikis_wikis",
                table: "WikiAcls",
                column: "WikiPageFK");

            migrationBuilder.CreateIndex(
                name: "IX_WikiAcls_Id",
                schema: "wikis_wikis",
                table: "WikiAcls",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WikiAcls_PrincipalId_PrincipalType",
                schema: "wikis_wikis",
                table: "WikiAcls",
                columns: new[] { "PrincipalId", "PrincipalType" });

            migrationBuilder.CreateIndex(
                name: "IX_WikiAcls_RecordState",
                schema: "wikis_wikis",
                table: "WikiAcls",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_WikiMedia_Id",
                schema: "wikis_wikis",
                table: "WikiMedia",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WikiMedia_RecordState",
                schema: "wikis_wikis",
                table: "WikiMedia",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_WikiMedia_SourceMediaFK",
                schema: "wikis_wikis",
                table: "WikiMedia",
                column: "SourceMediaFK");

            migrationBuilder.CreateIndex(
                name: "IX_WikiMedia_WikiPageFK",
                schema: "wikis_wikis",
                table: "WikiMedia",
                column: "WikiPageFK");

            migrationBuilder.CreateIndex(
                name: "IX_WikiNodeStyle_WikiPageFK",
                schema: "wikis_wikis",
                table: "WikiNodeStyles",
                column: "WikiPageFK");

            migrationBuilder.CreateIndex(
                name: "IX_WikiNodeStyles_Id",
                schema: "wikis_wikis",
                table: "WikiNodeStyles",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WikiNodeStyles_RecordState",
                schema: "wikis_wikis",
                table: "WikiNodeStyles",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_WikiNodeStyles_WikiPageFK_SectionKey",
                schema: "wikis_wikis",
                table: "WikiNodeStyles",
                columns: new[] { "WikiPageFK", "SectionKey" },
                unique: true,
                filter: "[SectionKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WikiPage_CurrentVersionId",
                schema: "wikis_wikis",
                table: "WikiPages",
                column: "CurrentVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_WikiPage_Enabled",
                schema: "wikis_wikis",
                table: "WikiPages",
                column: "Enabled");

            migrationBuilder.CreateIndex(
                name: "IX_WikiPages_Id",
                schema: "wikis_wikis",
                table: "WikiPages",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WikiPages_ParentWikiPageFK",
                schema: "wikis_wikis",
                table: "WikiPages",
                column: "ParentWikiPageFK");

            migrationBuilder.CreateIndex(
                name: "IX_WikiPages_Path",
                schema: "wikis_wikis",
                table: "WikiPages",
                column: "Path");

            migrationBuilder.CreateIndex(
                name: "IX_WikiPages_RecordState",
                schema: "wikis_wikis",
                table: "WikiPages",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_WikiPages_WikiFK_Path",
                schema: "wikis_wikis",
                table: "WikiPages",
                columns: new[] { "WikiFK", "Path" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WikiPages_WikiFK_Slug",
                schema: "wikis_wikis",
                table: "WikiPages",
                columns: new[] { "WikiFK", "Slug" });

            migrationBuilder.CreateIndex(
                name: "IX_WikiPageVersionBodies_Id",
                schema: "wikis_wikis",
                table: "WikiPageVersionBodies",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WikiPageVersionBodies_RecordState",
                schema: "wikis_wikis",
                table: "WikiPageVersionBodies",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_WikiPageVersionBodies_WikiPageVersionFK",
                schema: "wikis_wikis",
                table: "WikiPageVersionBodies",
                column: "WikiPageVersionFK",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WikiPageVersions_Id",
                schema: "wikis_wikis",
                table: "WikiPageVersions",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WikiPageVersions_RecordState",
                schema: "wikis_wikis",
                table: "WikiPageVersions",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_WikiPageVersions_WikiPageFK_VersionNumber",
                schema: "wikis_wikis",
                table: "WikiPageVersions",
                columns: new[] { "WikiPageFK", "VersionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Wiki_Enabled",
                schema: "wikis_wikis",
                table: "Wikis",
                column: "Enabled");

            migrationBuilder.CreateIndex(
                name: "IX_Wiki_OwnerWorkspaceId",
                schema: "wikis_wikis",
                table: "Wikis",
                column: "OwnerWorkspaceId");

            migrationBuilder.CreateIndex(
                name: "IX_Wikis_Id",
                schema: "wikis_wikis",
                table: "Wikis",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Wikis_Key",
                schema: "wikis_wikis",
                table: "Wikis",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Wikis_RecordState",
                schema: "wikis_wikis",
                table: "Wikis",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplateBinding_Enabled",
                schema: "wikis_wikis",
                table: "WikiTemplateBindings",
                column: "Enabled");

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplateBinding_ScopeWikiPageFK",
                schema: "wikis_wikis",
                table: "WikiTemplateBindings",
                column: "ScopeWikiPageFK");

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplateBindings_Id",
                schema: "wikis_wikis",
                table: "WikiTemplateBindings",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplateBindings_RecordState",
                schema: "wikis_wikis",
                table: "WikiTemplateBindings",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplateBindings_WikiId_PrecedenceOrder",
                schema: "wikis_wikis",
                table: "WikiTemplateBindings",
                columns: new[] { "WikiId", "PrecedenceOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplateBindings_WikiTemplateFK",
                schema: "wikis_wikis",
                table: "WikiTemplateBindings",
                column: "WikiTemplateFK");

            migrationBuilder.CreateIndex(
                name: "UX_WikiTemplateBindings_PrecedenceOrder",
                schema: "wikis_wikis",
                table: "WikiTemplateBindings",
                column: "PrecedenceOrder",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplate_Enabled",
                schema: "wikis_wikis",
                table: "WikiTemplates",
                column: "Enabled");

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplate_Key",
                schema: "wikis_wikis",
                table: "WikiTemplates",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplate_WikiFK",
                schema: "wikis_wikis",
                table: "WikiTemplates",
                column: "WikiFK");

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplates_Id",
                schema: "wikis_wikis",
                table: "WikiTemplates",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplates_RecordState",
                schema: "wikis_wikis",
                table: "WikiTemplates",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplates_WikiFK_Key",
                schema: "wikis_wikis",
                table: "WikiTemplates",
                columns: new[] { "WikiFK", "Key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplateSection_Key",
                schema: "wikis_wikis",
                table: "WikiTemplateSections",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplateSections_Id",
                schema: "wikis_wikis",
                table: "WikiTemplateSections",
                column: "Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplateSections_RecordState",
                schema: "wikis_wikis",
                table: "WikiTemplateSections",
                column: "RecordState");

            migrationBuilder.CreateIndex(
                name: "IX_WikiTemplateSections_WikiTemplateFK_Key",
                schema: "wikis_wikis",
                table: "WikiTemplateSections",
                columns: new[] { "WikiTemplateFK", "Key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_WikiTemplateSections_PrecedenceOrder",
                schema: "wikis_wikis",
                table: "WikiTemplateSections",
                column: "PrecedenceOrder",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WikiAcls",
                schema: "wikis_wikis")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiAclsHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "WikiMedia",
                schema: "wikis_wikis")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiMediaHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "WikiNodeStyles",
                schema: "wikis_wikis")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiNodeStylesHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "WikiPageVersionBodies",
                schema: "wikis_wikis")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiPageVersionBodiesHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "WikiTemplateBindings",
                schema: "wikis_wikis")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiTemplateBindingsHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "WikiTemplateSections",
                schema: "wikis_wikis")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiTemplateSectionsHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "WikiPageVersions",
                schema: "wikis_wikis")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiPageVersionsHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "WikiTemplates",
                schema: "wikis_wikis")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiTemplatesHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "WikiPages",
                schema: "wikis_wikis")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikiPagesHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");

            migrationBuilder.DropTable(
                name: "Wikis",
                schema: "wikis_wikis")
                .Annotation("SqlServer:IsTemporal", true)
                .Annotation("SqlServer:TemporalHistoryTableName", "WikisHistory")
                .Annotation("SqlServer:TemporalHistoryTableSchema", "wikis_wikis")
                .Annotation("SqlServer:TemporalPeriodEndColumnName", "SysEndTime")
                .Annotation("SqlServer:TemporalPeriodStartColumnName", "SysStartTime");
        }
    }
}
