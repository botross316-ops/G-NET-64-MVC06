using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace gymmanagement.DAL.Date.Migrations
{
    /// <inheritdoc />
    public partial class FixPhoneCheckAndAdress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "EmailCheck1",
                table: "Ttrainers");

            migrationBuilder.DropCheckConstraint(
                name: "phoneCheck1",
                table: "Ttrainers");

            migrationBuilder.DropCheckConstraint(
                name: "EmailCheck",
                table: "Member");

            migrationBuilder.DropCheckConstraint(
                name: "phoneCheck",
                table: "Member");

            migrationBuilder.RenameColumn(
                name: "DateofBirth",
                table: "Ttrainers",
                newName: "DateOfBirth");

            migrationBuilder.RenameColumn(
                name: "Adress_BuildingNumber",
                table: "Ttrainers",
                newName: "BuildingNumber");

            migrationBuilder.RenameColumn(
                name: " Street",
                table: "Ttrainers",
                newName: "Street");

            migrationBuilder.RenameColumn(
                name: " City",
                table: "Ttrainers",
                newName: "City");

            migrationBuilder.RenameColumn(
                name: "DateofBirth",
                table: "Member",
                newName: "DateOfBirth");

            migrationBuilder.RenameColumn(
                name: "Adress_BuildingNumber",
                table: "Member",
                newName: "BuildingNumber");

            migrationBuilder.RenameColumn(
                name: " Street",
                table: "Member",
                newName: "Street");

            migrationBuilder.RenameColumn(
                name: " City",
                table: "Member",
                newName: "City");

            migrationBuilder.AlterColumn<int>(
                name: "BuildingNumber",
                table: "Ttrainers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "Ttrainers",
                type: "varchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Egypt");

            migrationBuilder.AddColumn<string>(
                name: "Photo",
                table: "Ttrainers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PostalCode",
                table: "Ttrainers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "BuildingNumber",
                table: "Member",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "Member",
                type: "varchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Egypt");

            migrationBuilder.AddColumn<int>(
                name: "PostalCode",
                table: "Member",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddCheckConstraint(
                name: "EmailCheck1",
                table: "Ttrainers",
                sql: "Email LIKE '%_@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "phoneCheck1",
                table: "Ttrainers",
                sql: "Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%'");

            migrationBuilder.AddCheckConstraint(
                name: "EmailCheck",
                table: "Member",
                sql: "Email LIKE '%_@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "phoneCheck",
                table: "Member",
                sql: "Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "EmailCheck1",
                table: "Ttrainers");

            migrationBuilder.DropCheckConstraint(
                name: "phoneCheck1",
                table: "Ttrainers");

            migrationBuilder.DropCheckConstraint(
                name: "EmailCheck",
                table: "Member");

            migrationBuilder.DropCheckConstraint(
                name: "phoneCheck",
                table: "Member");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "Ttrainers");

            migrationBuilder.DropColumn(
                name: "Photo",
                table: "Ttrainers");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                table: "Ttrainers");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "Member");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                table: "Member");

            migrationBuilder.RenameColumn(
                name: "DateOfBirth",
                table: "Ttrainers",
                newName: "DateofBirth");

            migrationBuilder.RenameColumn(
                name: "Street",
                table: "Ttrainers",
                newName: " Street");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "Ttrainers",
                newName: " City");

            migrationBuilder.RenameColumn(
                name: "BuildingNumber",
                table: "Ttrainers",
                newName: "Adress_BuildingNumber");

            migrationBuilder.RenameColumn(
                name: "DateOfBirth",
                table: "Member",
                newName: "DateofBirth");

            migrationBuilder.RenameColumn(
                name: "Street",
                table: "Member",
                newName: " Street");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "Member",
                newName: " City");

            migrationBuilder.RenameColumn(
                name: "BuildingNumber",
                table: "Member",
                newName: "Adress_BuildingNumber");

            migrationBuilder.AlterColumn<int>(
                name: "Adress_BuildingNumber",
                table: "Ttrainers",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "Adress_BuildingNumber",
                table: "Member",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0);

            migrationBuilder.AddCheckConstraint(
                name: "EmailCheck1",
                table: "Ttrainers",
                sql: " Email like'_%@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "phoneCheck1",
                table: "Ttrainers",
                sql: "phone like '010% ' or  phone like '011%'or  phone like '012%'");

            migrationBuilder.AddCheckConstraint(
                name: "EmailCheck",
                table: "Member",
                sql: " Email like'_%@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "phoneCheck",
                table: "Member",
                sql: "phone like '010% ' or  phone like '011%'or  phone like '012%'");
        }
    }
}
