using GroceryStore.Models;
using Microsoft.EntityFrameworkCore;

namespace GroceryStore.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(w =>
                w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics
                    .RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            mb.Entity<User>().HasIndex(u => u.Login).IsUnique();

            // Пользователи
            mb.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Login = "admin",
                    Password = "admin123",
                    FullName = "Администратор",
                    Phone = "+7(999)000-00-00",
                    Email = "admin@pyaterochka.ru",
                    Role = "Admin"
                },
                new User
                {
                    Id = 2,
                    Login = "user",
                    Password = "user123",
                    FullName = "Иванов Иван Иванович",
                    Phone = "+7(999)111-11-11",
                    Email = "ivanov@mail.ru",
                    Role = "Client"
                }
            );

            // Категории
            mb.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Молочные продукты", Icon = "🥛" },
                new Category { Id = 2, Name = "Хлеб и выпечка", Icon = "🍞" },
                new Category { Id = 3, Name = "Мясо и птица", Icon = "🥩" },
                new Category { Id = 4, Name = "Фрукты и овощи", Icon = "🍎" },
                new Category { Id = 5, Name = "Напитки", Icon = "🥤" },
                new Category { Id = 6, Name = "Бакалея", Icon = "🌾" },
                new Category { Id = 7, Name = "Замороженные продукты", Icon = "🧊" },
                new Category { Id = 8, Name = "Кондитерские изделия", Icon = "🍫" }
            );

            // Товары
            mb.Entity<Product>().HasData(
     new Product
     {
         Id = 1,
         Name = "Молоко «Домик в деревне» 2.5%",
         Description = "Молоко пастеризованное 930мл",
         Price = 89.99m,
         OldPrice = 109.99m,
         Stock = 50,
         CategoryId = 1,
         ImageUrl = "https://main-cdn.sbermegamarket.ru/big2/hlr-system/229/184/482/130/113/100063968630b0.jpg"
     },
     new Product
     {
         Id = 2,
         Name = "Кефир «Простоквашино» 1%",
         Description = "Кефир 930мл",
         Price = 79.99m,
         Stock = 40,
         CategoryId = 1,
         ImageUrl = "https://ir.ozone.ru/s3/multimedia-4/c500/6001574644.jpg"
     },
     new Product
     {
         Id = 3,
         Name = "Сметана «Домик в деревне» 15%",
         Description = "Сметана 300г",
         Price = 69.99m,
         Stock = 35,
         CategoryId = 1,
         ImageUrl = "https://main-cdn.sbermegamarket.ru/big2/hlr-system/-10/952/844/113/172/051/100066835563b0.jpg"
     },
     new Product
     {
         Id = 4,
         Name = "Творог «Простоквашино» 5%",
         Description = "Творог 200г",
         Price = 59.99m,
         OldPrice = 75.00m,
         Stock = 30,
         CategoryId = 1,
         ImageUrl = "https://images-foodtech.magnit.ru/qQjZ7sZeNhu0UXWJRN314wJp4EXfO3cknpXjq1VjDcs/rs:fit:1600:1600/plain/s3:/img-dostavka/catalog/uf/96b/96b30da7715659606c08f93d8c808443/ac2ca7c0e58ca44d3ad364d305dfb931.jpeg@webp"
     },
     new Product
     {
         Id = 5,
         Name = "Йогурт «Данон» клубничный",
         Description = "Йогурт питьевой 270г",
         Price = 49.99m,
         Stock = 45,
         CategoryId = 1,
         ImageUrl = "https://avatars.mds.yandex.net/i?id=6f17115e195dbd8de830085170ea6937_sr-9211188-images-thumbs&n=13"
     },

     new Product
     {
         Id = 6,
         Name = "Хлеб «Бородинский»",
         Description = "Хлеб ржаной 400г",
         Price = 49.99m,
         Stock = 60,
         CategoryId = 2,
         ImageUrl = "https://images.unsplash.com/photo-1509440159596-0249088772ff?auto=format&fit=crop&w=600&q=80"
     },
     new Product
     {
         Id = 7,
         Name = "Батон «Нарезной»",
         Description = "Батон пшеничный 400г",
         Price = 39.99m,
         Stock = 55,
         CategoryId = 2,
         ImageUrl = "https://images.unsplash.com/photo-1608198093002-ad4e005484ec?auto=format&fit=crop&w=600&q=80"
     },
     new Product
     {
         Id = 8,
         Name = "Булочки с маком (5 шт)",
         Description = "Булочки сдобные с маком",
         Price = 79.99m,
         OldPrice = 99.99m,
         Stock = 30,
         CategoryId = 2,
         ImageUrl = "https://i.ytimg.com/vi/ITDzpISwqrc/maxresdefault.jpg"
     },

     new Product
     {
         Id = 9,
         Name = "Куриная грудка",
         Description = "Филе куриной грудки охлаждённое 1кг",
         Price = 289.99m,
         OldPrice = 349.99m,
         Stock = 25,
         CategoryId = 3,
         ImageUrl = "https://images.unsplash.com/photo-1604503468506-a8da13d82791?auto=format&fit=crop&w=600&q=80"
     },
     new Product
     {
         Id = 10,
         Name = "Фарш говяжий",
         Description = "Фарш из говядины охлаждённый 500г",
         Price = 259.99m,
         Stock = 20,
         CategoryId = 3,
         ImageUrl = "https://images.unsplash.com/photo-1603048297172-c92544798d5a?auto=format&fit=crop&w=600&q=80"
     },
     new Product
     {
         Id = 11,
         Name = "Свинина (шейка)",
         Description = "Свинина охлаждённая 1кг",
         Price = 399.99m,
         OldPrice = 459.99m,
         Stock = 15,
         CategoryId = 3,
         ImageUrl = "https://images.unsplash.com/photo-1607623814075-e51df1bdc82f?auto=format&fit=crop&w=600&q=80"
     },

     new Product
     {
         Id = 12,
         Name = "Бананы",
         Description = "Бананы свежие 1кг",
         Price = 79.99m,
         OldPrice = 99.99m,
         Stock = 100,
         CategoryId = 4,
         ImageUrl = "https://img.freepik.com/premium-photo/bunch-bananas-isolated-white_88281-1852.jpg?semt=ais_hybrid&w=740&q=80"
     },
     new Product
     {
         Id = 13,
         Name = "Помидоры",
         Description = "Помидоры свежие 1кг",
         Price = 149.99m,
         Stock = 45,
         CategoryId = 4,
         ImageUrl = "https://images.unsplash.com/photo-1546094096-0df4bcaaa337?auto=format&fit=crop&w=600&q=80"
     },
     new Product
     {
         Id = 14,
         Name = "Яблоки «Гала»",
         Description = "Яблоки свежие 1кг",
         Price = 119.99m,
         Stock = 70,
         CategoryId = 4,
         ImageUrl = "https://images.unsplash.com/photo-1567306226416-28f0efdc88ce?auto=format&fit=crop&w=600&q=80"
     },
     new Product
     {
         Id = 15,
         Name = "Огурцы",
         Description = "Огурцы свежие 1кг",
         Price = 109.99m,
         OldPrice = 139.99m,
         Stock = 50,
         CategoryId = 4,
         ImageUrl = "https://images.unsplash.com/photo-1604977042946-1eecc30f269e?auto=format&fit=crop&w=600&q=80"
     },

     new Product
     {
         Id = 16,
         Name = "Coca-Cola 1.5л",
         Description = "Напиток газированный",
         Price = 99.99m,
         OldPrice = 119.99m,
         Stock = 80,
         CategoryId = 5,
         ImageUrl = "https://images.unsplash.com/photo-1629203851122-3726ecdf080e?auto=format&fit=crop&w=600&q=80"
     },
     new Product
     {
         Id = 17,
         Name = "Вода «BonAqua» 1.5л",
         Description = "Вода питьевая негазированная",
         Price = 49.99m,
         Stock = 90,
         CategoryId = 5,
         ImageUrl = "https://images.unsplash.com/photo-1564419320408-38e24e038739?auto=format&fit=crop&w=600&q=80"
     },
     new Product
     {
         Id = 18,
         Name = "Сок «Добрый» яблочный 1л",
         Description = "Сок яблочный восстановленный",
         Price = 89.99m,
         Stock = 60,
         CategoryId = 5,
         ImageUrl = "https://images.unsplash.com/photo-1600271886742-f049cd451bba?auto=format&fit=crop&w=600&q=80"
     },

     new Product
     {
         Id = 19,
         Name = "Макароны «Barilla» спагетти",
         Description = "Макаронные изделия 500г",
         Price = 129.99m,
         Stock = 40,
         CategoryId = 6,
         ImageUrl = "https://images.unsplash.com/photo-1551462147-ff29053bfc14?auto=format&fit=crop&w=600&q=80"
     },
     new Product
     {
         Id = 20,
         Name = "Рис «Мистраль»",
         Description = "Рис длиннозёрный 900г",
         Price = 109.99m,
         OldPrice = 139.99m,
         Stock = 35,
         CategoryId = 6,
         ImageUrl = "https://images.unsplash.com/photo-1586201375761-83865001e31c?auto=format&fit=crop&w=600&q=80"
     },
     new Product
     {
         Id = 21,
         Name = "Гречка «Увелка»",
         Description = "Крупа гречневая 800г",
         Price = 89.99m,
         Stock = 50,
         CategoryId = 6,
         ImageUrl = "https://avatars.mds.yandex.net/i?id=3f70dca4e6fc65ad085edf88c5fda245_l-5624761-images-thumbs&n=13"
     },

     new Product
     {
         Id = 22,
         Name = "Пельмени «Сибирская коллекция»",
         Description = "Пельмени из говядины 700г",
         Price = 299.99m,
         Stock = 25,
         CategoryId = 7,
         ImageUrl = "https://images.unsplash.com/photo-1512058564366-18510be2db19?auto=format&fit=crop&w=600&q=80"
     },
     new Product
     {
         Id = 23,
         Name = "Мороженое «48 копеек»",
         Description = "Мороженое пломбир 420мл",
         Price = 149.99m,
         OldPrice = 179.99m,
         Stock = 30,
         CategoryId = 7,
         ImageUrl = "https://images.unsplash.com/photo-1563805042-7684c019e1cb?auto=format&fit=crop&w=600&q=80"
     },

     new Product
     {
         Id = 24,
         Name = "Шоколад «Алёнка»",
         Description = "Шоколад молочный 100г",
         Price = 89.99m,
         OldPrice = 99.99m,
         Stock = 60,
         CategoryId = 8,
         ImageUrl = "https://images.unsplash.com/photo-1549007994-cb92caebd54b?auto=format&fit=crop&w=600&q=80"
     },
     new Product
     {
         Id = 25,
         Name = "Печенье «Юбилейное»",
         Description = "Печенье классическое 200г",
         Price = 69.99m,
         Stock = 55,
         CategoryId = 8,
         ImageUrl = "https://avatars.mds.yandex.net/get-mpic/11918242/2a000001924da7a9e0320bb1705b57ea15c8/orig"
     }
 );
        }
    }
}