using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Order_Menu.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveIdentityFromTableId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
           name: "FK_Orders_Tables_TableId",
           table: "Orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tables",
                table: "Tables");

            // Xóa cột Id cũ
            migrationBuilder.DropColumn(
                name: "Id",
                table: "Tables");

            // Thêm cột Id mà không có IDENTITY
            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Tables",
                nullable: false);

            // Đặt cột Id làm khóa chính
            migrationBuilder.AddPrimaryKey(
                name: "PK_Tables",
                table: "Tables",
                column: "Id");

            // Khôi phục lại khóa ngoại
            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Tables_TableId",
                table: "Orders",
                column: "TableId",
                principalTable: "Tables",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
            name: "FK_Orders_Tables_TableId",
            table: "Orders");

            // 2. Xóa khóa chính
            migrationBuilder.DropPrimaryKey(
                name: "PK_Tables",
                table: "Tables");

            // 3. Xóa cột Id không có Identity
            migrationBuilder.DropColumn(
                name: "Id",
                table: "Tables");

            // 4. Thêm lại cột Id với Identity (ID tự động tăng)
            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Tables",
                nullable: false)
                .Annotation("SqlServer:Identity", "1, 1");

            // 5. Đặt lại khóa chính cho cột Id với Identity
            migrationBuilder.AddPrimaryKey(
                name: "PK_Tables",
                table: "Tables",
                column: "Id");

            // 6. Khôi phục lại khóa ngoại
            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Tables_TableId",
                table: "Orders",
                column: "TableId",
                principalTable: "Tables",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
