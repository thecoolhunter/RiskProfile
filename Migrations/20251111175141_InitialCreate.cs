using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RiskProfileBackend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RiskProfileResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalScore = table.Column<int>(type: "int", nullable: false),
                    RiskCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskProfileResults", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserResponses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    SelectedOptionId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserResponses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AnswerOptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnswerOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnswerOptions_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "Text" },
                values: new object[,]
                {
                    { 1, "If the performance of an investment you have recently made is below your expectations or in negative, how would you feel?" },
                    { 2, "When you invest your money in any instrument, what thought comes to your mind first?" },
                    { 3, "After you have made an investment, how do you usually feel?" },
                    { 4, "If you had to make an investment decision without consulting or discussing it with anybody, how would you feel?" },
                    { 5, "Experts tell you that investments are subject to risk and you have to be prepared for losses as well as gains. What is the level of loss in your investment that you are willing to accept?" },
                    { 6, "Equity assets can counter the eroding effect of inflation but is risky in short-term." },
                    { 7, "How familiar are you with the share markets and stocks?" },
                    { 8, "What do you normally associate the word 'Risk' with?" },
                    { 9, "Which of the risk/return scenarios would you be most comfortable with?" },
                    { 10, "What's Your Age Bracket?" },
                    { 11, "What's your Investment Experience in Capital Markets / Stocks / Equity Mutual Funds?" },
                    { 12, "What's your typical Investment Time Horizon?" }
                });

            migrationBuilder.InsertData(
                table: "AnswerOptions",
                columns: new[] { "Id", "QuestionId", "Score", "Text" },
                values: new object[,]
                {
                    { 1, 1, 10, "Very upset" },
                    { 2, 1, 20, "Somewhat upset, but hope that it will improve in the future" },
                    { 3, 1, 30, "Uneasy but willing to take it in my stride" },
                    { 4, 1, 40, "Not upset because I know that all investments carry risk" },
                    { 5, 2, 10, "I should not lose my money" },
                    { 6, 2, 20, "This should not turn out to be a bad investment" },
                    { 7, 2, 30, "This should turn out to be a good investment" },
                    { 8, 2, 40, "I know this is a good decision" },
                    { 9, 3, 10, "Very worried" },
                    { 10, 3, 20, "Somewhat worried" },
                    { 11, 3, 30, "Somewhat satisfied" },
                    { 12, 3, 40, "Very satisfied" },
                    { 13, 4, 10, "Very unsure" },
                    { 14, 4, 20, "Not very confident" },
                    { 15, 4, 30, "Some what confident" },
                    { 16, 4, 40, "Very confident" },
                    { 17, 5, 10, "I would hate to see any kind of loss in my investments" },
                    { 18, 5, 20, "I will be willing to take up to a 20% loss" },
                    { 19, 5, 30, "I can perhaps bear a loss of up to 40%" },
                    { 20, 5, 40, "I am willing to take any kind of loss" },
                    { 21, 6, 10, "I don't know what inflation is" },
                    { 22, 6, 20, "Inflation may erode my savings but I have no tolerance for loss." },
                    { 23, 6, 30, "I am conscious of the risks inflation presents, but would prefer a middle ground." },
                    { 24, 6, 40, "I am comfortable with this trade off to beat inflation." },
                    { 25, 7, 10, "Very little understanding or interest." },
                    { 26, 7, 20, "Have enough experience to understand the importance of diversification." },
                    { 27, 7, 30, "Know that markets fluctuate & different assets have different risk-return profile" },
                    { 28, 7, 40, "Understand all investment sectors & know various factors influencing performance." },
                    { 29, 8, 10, "Danger" },
                    { 30, 8, 20, "Uncertainty" },
                    { 31, 8, 30, "Opportunity" },
                    { 32, 8, 40, "Thrill" },
                    { 33, 9, 10, "Low risk/return (maximum return 6% pa, minimum return 0% pa)" },
                    { 34, 9, 20, "Moderate risk/return (maximum return 9% pa, minimum return -5% pa)" },
                    { 35, 9, 30, "Above average risk/return (maximum return 12% pa, minimum return -10% pa)" },
                    { 36, 9, 40, "High risk/return (maximum return 15% pa, minimum return -20% pa)" },
                    { 37, 10, 10, "More than 60" },
                    { 38, 10, 20, "45 to 60" },
                    { 39, 10, 30, "35 to 45" },
                    { 40, 10, 40, "Less than 35" },
                    { 41, 11, 10, "Less than 1 Year" },
                    { 42, 11, 20, "1 to 3 Years" },
                    { 43, 11, 30, "3 to 7 Years" },
                    { 44, 11, 40, "More than 7 years" },
                    { 45, 12, 10, "Less than 1 Year" },
                    { 46, 12, 20, "1 to 3 Years" },
                    { 47, 12, 30, "3 to 7 Years" },
                    { 48, 12, 40, "More than 7 years" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnswerOptions_QuestionId",
                table: "AnswerOptions",
                column: "QuestionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnswerOptions");

            migrationBuilder.DropTable(
                name: "RiskProfileResults");

            migrationBuilder.DropTable(
                name: "UserResponses");

            migrationBuilder.DropTable(
                name: "Questions");
        }
    }
}
