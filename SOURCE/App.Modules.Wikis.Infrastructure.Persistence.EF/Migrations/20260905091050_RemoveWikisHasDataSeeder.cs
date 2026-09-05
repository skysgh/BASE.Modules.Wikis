using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Modules.Wikis.Infrastructure.Migrations
{
	/// <inheritdoc />
	public partial class RemoveWikisHasDataSeeder : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			// Existing rows remain in place and are now maintained by runtime reconciliation.
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			// This migration changes seed ownership only; it does not insert or delete data.
		}
	}
}