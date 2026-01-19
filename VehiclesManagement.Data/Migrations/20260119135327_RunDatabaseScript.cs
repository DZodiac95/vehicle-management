using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VehiclesManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class RunDatabaseScript : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var sqlScriptPath = Path.Combine(Directory.GetCurrentDirectory(), "SQLScripts", "DATABASE_GENERATION.sql");
            var sqlScript = File.ReadAllText(sqlScriptPath);
            migrationBuilder.Sql(sqlScript);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            
        }
    }
}
