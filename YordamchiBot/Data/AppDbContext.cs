using Microsoft.EntityFrameworkCore;
using YordamchiBot.Models;

namespace YordamchiBot.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Organization> Organizations => Set<Organization>();
        public DbSet<UserSession> UserSessions => Set<UserSession>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed — начальные данные организаций
            modelBuilder.Entity<Organization>().HasData(
                new Organization { Id = 1, Name = "Государственный Бизнес-инкубатор Таджикистана", Type = "Государственный", Category = "бизнес", WhoHelps = "Молодые предприниматели, стартапы", Address = "Душанбе (уточнить на сайте)", Phone = "+992 37 221-26-04", Website = "bizincubator.tj", HowToApply = "Подать заявку на сайте или прийти лично. Паспорт + бизнес-идея", IsFree = true },
                new Organization { Id = 2, Name = "Микрокредитный Фонд «ИМОН»", Type = "Финансовый", Category = "бизнес", WhoHelps = "Малый бизнес, предприниматели", Address = "Душанбе, несколько офисов", Phone = "+992 37 221-00-00", Website = "mcf-imon.tj", HowToApply = "Обратиться в ближайший офис. Паспорт + бизнес-план", IsFree = false },
                new Organization { Id = 3, Name = "ОБО «Пешрафт» — бизнес-конструктор", Type = "НКО", Category = "бизнес,образование", WhoHelps = "Молодёжь, малоимущие", Address = "ул. Бофанда, 5/1", Phone = "+992 37 227-41-87", HowToApply = "Прийти лично или написать в соцсети", IsFree = true },
                new Organization { Id = 4, Name = "Курсы шитья — Министерство труда РТ", Type = "Государственный", Category = "курсы,ремесло", WhoHelps = "Все желающие, особенно безработные", Address = "46-й микрорайон (Борбад), 48/26", Phone = "+992 37 221-45-60", Website = "mehnat.tj", HowToApply = "Позвонить и записаться. Паспорт. Все инструменты предоставляются", IsFree = true },
                new Organization { Id = 5, Name = "IT-Run — бесплатные курсы для девушек", Type = "Частный", Category = "курсы,it", WhoHelps = "Девушки 18–30 лет", Address = "ТЦ Баракат, пр. И. Сомони 2/3", Phone = "+992 37 000-00-00", HowToApply = "Следить за набором в соцсетях. Подать заявку онлайн", IsFree = true },
                new Organization { Id = 6, Name = "Бюро по правам человека и законности", Type = "НКО", Category = "юридическая", WhoHelps = "Малоимущие, уязвимые группы", Address = "ул. Мирзо Турсунзода, 49", Phone = "+992 37 221-00-23", Website = "bhr.tj", HowToApply = "Записаться по телефону. Бесплатные консультации", IsFree = true },
                new Organization { Id = 7, Name = "Государственный юрист — район Сино", Type = "Государственный", Category = "юридическая", WhoHelps = "Все граждане", Address = "ул. Н. Махсума, 717/4", Phone = "+992 93-355-03-61", Website = "hukukiman.tj", HowToApply = "Прийти 8:00–17:00. Паспорт", IsFree = true },
                new Organization { Id = 8, Name = "Good Neighbors Tajikistan", Type = "Международная НКО", Category = "медицина,питание,дети", WhoHelps = "Дети и семьи из малоимущих", Address = "ул. Завкибекова, 34/3", Phone = "+992 37 224-44-30", Website = "goodneighbors.tj", HowToApply = "Прийти лично. Справка о малоимущем статусе", IsFree = true },
                new Organization { Id = 9, Name = "Министерство здравоохранения и соцзащиты РТ", Type = "Государственный", Category = "льготы,медицина,соцзащита", WhoHelps = "Малоимущие семьи, инвалиды, пенсионеры", Address = "ул. Рудаки, 69", Phone = "+992 37 221-15-32", Website = "moh.tj", HowToApply = "Прийти лично. Паспорт + справка о доходах семьи", IsFree = true },
                new Organization { Id = 10, Name = "ОО «Гулрухсор» — Кризисный центр", Type = "НКО", Category = "женщины,юридическая,психология", WhoHelps = "Женщины — жертвы насилия", Address = "ул. Н. Хисрава, 11 (ориентир — школа №14)", Phone = "+992 900 001 222", HowToApply = "Круглосуточный приём. Временное убежище. Звонить в любое время", IsFree = true },
                new Organization { Id = 11, Name = "Агентство труда и занятости — Душанбе", Type = "Государственный", Category = "работа,обучение", WhoHelps = "Безработные, ищущие работу", Address = "ул. Айни, 14", Phone = "+992 37 227-60-40", Website = "shugl.tj", HowToApply = "Встать на учёт как безработный. Паспорт + трудовая книжка", IsFree = true },
                new Organization { Id = 12, Name = "Фонд «Дилсузи» (Милосердие)", Type = "НКО", Category = "дети,питание,медицина", WhoHelps = "Дети с тяжёлыми заболеваниями, малоимущие", Address = "ул. Т. Пулоди, 37/1", Phone = "+992 918 68-23-93", Website = "dilsuzi.tj", HowToApply = "Обратиться по email или телефону", IsFree = true }
            );
        }
    }
}
