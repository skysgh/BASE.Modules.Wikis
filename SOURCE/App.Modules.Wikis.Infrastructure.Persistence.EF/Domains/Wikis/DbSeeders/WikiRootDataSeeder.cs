using App.Modules.Sys.Shared.Domains.Initialisation.Services.Seeding;
using App.Modules.Sys.Substrate.Domains.Indexes;
using App.Modules.Wikis.Domain.Domains.Wikis.Constants;
using App.Modules.Wikis.Domain.Domains.Wikis.Entities.Implementations;

namespace App.Modules.Wikis.Infrastructure.Domains.Wikis.DbSeeders
{
	/// <summary>
	/// Provides deterministic default wiki-root records for post-migration reconciliation.
	/// </summary>
	public sealed class WikiRootDataSeeder : IEntityDataSeeder<Wiki>
	{
		/// <inheritdoc />
		public Task<IEnumerable<Wiki>> GetSeedDeclarationsAsync(IServiceProvider serviceProvider)
		{
			ArgumentNullException.ThrowIfNull(serviceProvider);

			List<Wiki> roots = new List<Wiki>();
			foreach (string key in WikiRootKeys.All)
			{
				WikiRootSeedMetadata metadata = ResolveMetadata(key);

				roots.Add(new Wiki
				{
					Id = DeterministicGuid.FromString(
						WikiDomainConstants.CrossLinkScheme
							+ WikiDomainConstants.CrossLinkSeparator
							+ key),
					Key = key,
					Title = metadata.Title,
					Description = metadata.Description,
					Enabled = true,
				});
			}

			return Task.FromResult<IEnumerable<Wiki>>(roots);
		}

		private static WikiRootSeedMetadata ResolveMetadata(string key)
		{
			return key switch
			{
				WikiRootKeys.Repo1 => new WikiRootSeedMetadata(
					"Repository 1",
					"The default wiki document store."),
				WikiRootKeys.Developers => new WikiRootSeedMetadata(
					"Developers",
					"Developer documentation, spikes, and engineering notes."),
				WikiRootKeys.Commons => new WikiRootSeedMetadata(
					"Commons",
					"Shared, cross-cutting knowledge common to everyone."),
				WikiRootKeys.Intranet => new WikiRootSeedMetadata(
					"Intranet",
					"Internal, organisation-facing wiki space."),
				WikiRootKeys.Resources => new WikiRootSeedMetadata(
					"Resources",
					"Reference material and resource documentation."),
				WikiRootKeys.Settings => new WikiRootSeedMetadata(
					"Settings",
					"Configuration and administration guidance."),
				_ => new WikiRootSeedMetadata(key, key),
			};
		}

		private readonly record struct WikiRootSeedMetadata(string Title, string Description);
	}
}