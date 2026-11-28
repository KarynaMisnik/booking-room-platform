using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class CascadeDeleteRoomBlocks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoomBlocks_Rooms_RoomId",
                table: "RoomBlocks");

            migrationBuilder.AddForeignKey(
                name: "FK_RoomBlocks_Rooms_RoomId",
                table: "RoomBlocks",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoomBlocks_Rooms_RoomId",
                table: "RoomBlocks");

            migrationBuilder.AddForeignKey(
                name: "FK_RoomBlocks_Rooms_RoomId",
                table: "RoomBlocks",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
