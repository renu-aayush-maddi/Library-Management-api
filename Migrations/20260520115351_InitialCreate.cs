using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace LibraryManagement.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "authors",
                columns: table => new
                {
                    authorid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    authorname = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_authors", x => x.authorid);
                });

            migrationBuilder.CreateTable(
                name: "bookcategories",
                columns: table => new
                {
                    categoryid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    categoryname = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bookcategories", x => x.categoryid);
                });

            migrationBuilder.CreateTable(
                name: "membershiptypes",
                columns: table => new
                {
                    membershiptypeid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    maxbooks = table.Column<int>(type: "integer", nullable: false),
                    maxborrowdays = table.Column<int>(type: "integer", nullable: false),
                    typename = table.Column<string>(type: "text", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_membershiptypes", x => x.membershiptypeid);
                });

            migrationBuilder.CreateTable(
                name: "books",
                columns: table => new
                {
                    bookid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    isbn = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    publishedyear = table.Column<int>(type: "integer", nullable: true),
                    categoryid = table.Column<int>(type: "integer", nullable: false),
                    publisher = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_books", x => x.bookid);
                    table.ForeignKey(
                        name: "FK_books_bookcategories_categoryid",
                        column: x => x.categoryid,
                        principalTable: "bookcategories",
                        principalColumn: "categoryid");
                });

            migrationBuilder.CreateTable(
                name: "members",
                columns: table => new
                {
                    memberid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fullname = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    phone = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    address = table.Column<string>(type: "text", nullable: true),
                    membershiptypeid = table.Column<int>(type: "integer", nullable: false),
                    isactive = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true),
                    joineddate = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "CURRENT_DATE"),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_members", x => x.memberid);
                    table.ForeignKey(
                        name: "FK_members_membershiptypes_membershiptypeid",
                        column: x => x.membershiptypeid,
                        principalTable: "membershiptypes",
                        principalColumn: "membershiptypeid");
                });

            migrationBuilder.CreateTable(
                name: "bookauthors",
                columns: table => new
                {
                    bookid = table.Column<int>(type: "integer", nullable: false),
                    authorid = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bookauthors", x => new { x.bookid, x.authorid });
                    table.ForeignKey(
                        name: "FK_bookauthors_authors_authorid",
                        column: x => x.authorid,
                        principalTable: "authors",
                        principalColumn: "authorid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_bookauthors_books_bookid",
                        column: x => x.bookid,
                        principalTable: "books",
                        principalColumn: "bookid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "bookcopies",
                columns: table => new
                {
                    copyid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    bookid = table.Column<int>(type: "integer", nullable: false),
                    copycode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    shelflocation = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    isavailable = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true),
                    isdamaged = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    addeddate = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "CURRENT_DATE")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bookcopies", x => x.copyid);
                    table.ForeignKey(
                        name: "FK_bookcopies_books_bookid",
                        column: x => x.bookid,
                        principalTable: "books",
                        principalColumn: "bookid");
                });

            migrationBuilder.CreateIndex(
                name: "IX_bookauthors_authorid",
                table: "bookauthors",
                column: "authorid");

            migrationBuilder.CreateIndex(
                name: "IX_bookcategories_categoryname",
                table: "bookcategories",
                column: "categoryname",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_bookcopies_bookid",
                table: "bookcopies",
                column: "bookid");

            migrationBuilder.CreateIndex(
                name: "IX_bookcopies_copycode",
                table: "bookcopies",
                column: "copycode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_books_categoryid",
                table: "books",
                column: "categoryid");

            migrationBuilder.CreateIndex(
                name: "IX_books_isbn",
                table: "books",
                column: "isbn",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_members_email",
                table: "members",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_members_membershiptypeid",
                table: "members",
                column: "membershiptypeid");

            migrationBuilder.CreateIndex(
                name: "IX_members_phone",
                table: "members",
                column: "phone",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bookauthors");

            migrationBuilder.DropTable(
                name: "bookcopies");

            migrationBuilder.DropTable(
                name: "members");

            migrationBuilder.DropTable(
                name: "authors");

            migrationBuilder.DropTable(
                name: "books");

            migrationBuilder.DropTable(
                name: "membershiptypes");

            migrationBuilder.DropTable(
                name: "bookcategories");
        }
    }
}
