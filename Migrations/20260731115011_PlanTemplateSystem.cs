using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApexFitness.Migrations
{
    /// <inheritdoc />
    public partial class PlanTemplateSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SubscriptionPlanId",
                table: "Gyms",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SubscriptionPlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DurationInDays = table.Column<int>(type: "int", nullable: false),
                    MaxMembers = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscriptionPlans", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Gyms_SubscriptionPlanId",
                table: "Gyms",
                column: "SubscriptionPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Gyms_SubscriptionPlans_SubscriptionPlanId",
                table: "Gyms",
                column: "SubscriptionPlanId",
                principalTable: "SubscriptionPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gyms_SubscriptionPlans_SubscriptionPlanId",
                table: "Gyms");

            migrationBuilder.DropTable(
                name: "SubscriptionPlans");

            migrationBuilder.DropIndex(
                name: "IX_Gyms_SubscriptionPlanId",
                table: "Gyms");

            migrationBuilder.DropColumn(
                name: "SubscriptionPlanId",
                table: "Gyms");
        }
    }
}
