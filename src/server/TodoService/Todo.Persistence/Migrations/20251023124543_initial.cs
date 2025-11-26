using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Todo.Persistence.Migrations
{
	/// <inheritdoc />
	public partial class initial : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.CreateTable(
				name: "items",
				columns: table => new
				{
					id = table.Column<Guid>(type: "TEXT", nullable: false),
					title = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
					description = table.Column<string>(type: "TEXT", nullable: false),
					status = table.Column<string>(type: "TEXT", nullable: false),
					created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
					updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("pk_items", x => x.id);
				});
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropTable(
				name: "items");
		}
	}
}
