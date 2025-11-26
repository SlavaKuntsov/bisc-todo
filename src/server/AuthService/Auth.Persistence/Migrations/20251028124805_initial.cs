using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Auth.Persistence.Migrations
{
	/// <inheritdoc />
	public partial class initial : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.CreateTable(
				name: "users",
				columns: table => new
				{
					id = table.Column<Guid>(type: "TEXT", nullable: false),
					email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
					password_hash = table.Column<string>(type: "TEXT", nullable: false),
					role = table.Column<string>(type: "TEXT", nullable: false),
					first_name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
					last_name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
					created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
					updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("pk_users", x => x.id);
				});

			migrationBuilder.CreateTable(
				name: "refresh_tokens",
				columns: table => new
				{
					id = table.Column<Guid>(type: "TEXT", nullable: false),
					user_id = table.Column<Guid>(type: "TEXT", nullable: false),
					token = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
					expires_at = table.Column<DateTime>(type: "TEXT", nullable: false),
					created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
					is_revoked = table.Column<bool>(type: "INTEGER", nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("pk_refresh_tokens", x => x.id);
					table.ForeignKey(
						name: "fk_refresh_tokens_users_user_id",
						column: x => x.user_id,
						principalTable: "users",
						principalColumn: "id",
						onDelete: ReferentialAction.Cascade);
				});

			migrationBuilder.InsertData(
				table: "users",
				columns: new[] { "id", "created_at", "email", "first_name", "last_name", "password_hash", "role", "updated_at" },
				values: new object[] { new Guid("54a27305-daa2-426a-ae2a-1e4af5fced4b"), new DateTime(2025, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@gmail.com", "admin", "admin", "...", "Admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

			migrationBuilder.CreateIndex(
				name: "ix_refresh_tokens_user_id",
				table: "refresh_tokens",
				column: "user_id",
				unique: true);
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropTable(
				name: "refresh_tokens");

			migrationBuilder.DropTable(
				name: "users");
		}
	}
}
