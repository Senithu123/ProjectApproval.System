using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project_Approval_System.Migrations
{
    /// <inheritdoc />
    public partial class AddSupervisorIdToProjectProposal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SupervisorId",
                table: "ProjectProposals",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectProposals_SupervisorId",
                table: "ProjectProposals",
                column: "SupervisorId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectProposals_Supervisors_SupervisorId",
                table: "ProjectProposals",
                column: "SupervisorId",
                principalTable: "Supervisors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProjectProposals_Supervisors_SupervisorId",
                table: "ProjectProposals");

            migrationBuilder.DropIndex(
                name: "IX_ProjectProposals_SupervisorId",
                table: "ProjectProposals");

            migrationBuilder.DropColumn(
                name: "SupervisorId",
                table: "ProjectProposals");
        }
    }
}
