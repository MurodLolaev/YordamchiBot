using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace YordamchiBot.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Organizations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WhoHelps = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Website = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HowToApply = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsFree = table.Column<bool>(type: "bit", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: true),
                    Longitude = table.Column<double>(type: "float", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organizations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TelegramUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastCategory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastStep = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSessions", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Organizations",
                columns: new[] { "Id", "Address", "Category", "HowToApply", "IsActive", "IsFree", "Latitude", "Longitude", "Name", "Phone", "Type", "Website", "WhoHelps" },
                values: new object[,]
                {
                    { 1, "Душанбе (уточнить на сайте)", "бизнес", "Подать заявку на сайте или прийти лично. Паспорт + бизнес-идея", true, true, null, null, "Государственный Бизнес-инкубатор Таджикистана", "+992 37 221-26-04", "Государственный", "bizincubator.tj", "Молодые предприниматели, стартапы" },
                    { 2, "Душанбе, несколько офисов", "бизнес", "Обратиться в ближайший офис. Паспорт + бизнес-план", true, false, null, null, "Микрокредитный Фонд «ИМОН»", "+992 37 221-00-00", "Финансовый", "mcf-imon.tj", "Малый бизнес, предприниматели" },
                    { 3, "ул. Бофанда, 5/1", "бизнес,образование", "Прийти лично или написать в соцсети", true, true, null, null, "ОБО «Пешрафт» — бизнес-конструктор", "+992 37 227-41-87", "НКО", null, "Молодёжь, малоимущие" },
                    { 4, "46-й микрорайон (Борбад), 48/26", "курсы,ремесло", "Позвонить и записаться. Паспорт. Все инструменты предоставляются", true, true, null, null, "Курсы шитья — Министерство труда РТ", "+992 37 221-45-60", "Государственный", "mehnat.tj", "Все желающие, особенно безработные" },
                    { 5, "ТЦ Баракат, пр. И. Сомони 2/3", "курсы,it", "Следить за набором в соцсетях. Подать заявку онлайн", true, true, null, null, "IT-Run — бесплатные курсы для девушек", "+992 37 000-00-00", "Частный", null, "Девушки 18–30 лет" },
                    { 6, "ул. Мирзо Турсунзода, 49", "юридическая", "Записаться по телефону. Бесплатные консультации", true, true, null, null, "Бюро по правам человека и законности", "+992 37 221-00-23", "НКО", "bhr.tj", "Малоимущие, уязвимые группы" },
                    { 7, "ул. Н. Махсума, 717/4", "юридическая", "Прийти 8:00–17:00. Паспорт", true, true, null, null, "Государственный юрист — район Сино", "+992 93-355-03-61", "Государственный", "hukukiman.tj", "Все граждане" },
                    { 8, "ул. Завкибекова, 34/3", "медицина,питание,дети", "Прийти лично. Справка о малоимущем статусе", true, true, null, null, "Good Neighbors Tajikistan", "+992 37 224-44-30", "Международная НКО", "goodneighbors.tj", "Дети и семьи из малоимущих" },
                    { 9, "ул. Рудаки, 69", "льготы,медицина,соцзащита", "Прийти лично. Паспорт + справка о доходах семьи", true, true, null, null, "Министерство здравоохранения и соцзащиты РТ", "+992 37 221-15-32", "Государственный", "moh.tj", "Малоимущие семьи, инвалиды, пенсионеры" },
                    { 10, "ул. Н. Хисрава, 11 (ориентир — школа №14)", "женщины,юридическая,психология", "Круглосуточный приём. Временное убежище. Звонить в любое время", true, true, null, null, "ОО «Гулрухсор» — Кризисный центр", "+992 900 001 222", "НКО", null, "Женщины — жертвы насилия" },
                    { 11, "ул. Айни, 14", "работа,обучение", "Встать на учёт как безработный. Паспорт + трудовая книжка", true, true, null, null, "Агентство труда и занятости — Душанбе", "+992 37 227-60-40", "Государственный", "shugl.tj", "Безработные, ищущие работу" },
                    { 12, "ул. Т. Пулоди, 37/1", "дети,питание,медицина", "Обратиться по email или телефону", true, true, null, null, "Фонд «Дилсузи» (Милосердие)", "+992 918 68-23-93", "НКО", "dilsuzi.tj", "Дети с тяжёлыми заболеваниями, малоимущие" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Organizations");

            migrationBuilder.DropTable(
                name: "UserSessions");
        }
    }
}
