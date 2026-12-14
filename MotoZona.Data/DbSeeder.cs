using Microsoft.AspNetCore.Identity;
using MotoZona.Data.Entities;

namespace MotoZona.Data
{
    // Попълва базата с примерни (тестови) данни при първо стартиране
    public static class DbSeeder
    {
        public const string AdminRole = "Admin";
        public const string ClientRole = "Client";

        public static async Task SeedAsync(ApplicationDbContext db,
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // 1. Роли
            if (!await roleManager.RoleExistsAsync(AdminRole))
                await roleManager.CreateAsync(new IdentityRole(AdminRole));
            if (!await roleManager.RoleExistsAsync(ClientRole))
                await roleManager.CreateAsync(new IdentityRole(ClientRole));

            // 2. Потребители - един администратор и един клиент
            await CreateUser(userManager, "admin@motozona.bg", "Admin123!", AdminRole);
            await CreateUser(userManager, "client@motozona.bg", "Client123!", ClientRole);

            // 3. Категории
            if (!db.Categories.Any())
            {
                db.Categories.AddRange(
                    new Category { Name = "Спортни", Description = "Бързи мотори с аеродинамична обшивка, създадени за писта и динамично каране." },
                    new Category { Name = "Нейкид", Description = "Мотори без обшивка - леки, пъргави и удобни за всеки ден в града." },
                    new Category { Name = "Туристически", Description = "Мотори за дълги пътувания, удобни за двама и с място за багаж." },
                    new Category { Name = "Ендуро и крос", Description = "Мотори за черни пътища, планини и офроуд приключения." },
                    new Category { Name = "Чопъри и круизъри", Description = "Класически американски стил, нисък център на тежестта и мощен V-образен двигател." },
                    new Category { Name = "Скутери", Description = "Практични и икономични возила за града, с автоматична скоростна кутия." }
                );
                db.SaveChanges();
            }

            // 4. Марки
            if (!db.Brands.Any())
            {
                db.Brands.AddRange(
                    new Brand { Name = "Honda", Country = "Япония", Description = "Най-големият производител на мотори в света. Основана през 1948 г. от Соичиро Хонда. Известна с надеждността и качеството си." },
                    new Brand { Name = "Yamaha", Country = "Япония", Description = "Японска марка с над 65 години история в моторите. Печели множество титли в MotoGP и е известна с модели като R1 и MT-07." },
                    new Brand { Name = "Kawasaki", Country = "Япония", Description = "Марка, известна със своите мощни и бързи мотори от сериите Ninja и Z. Характерният зелен цвят е запазена марка." },
                    new Brand { Name = "Suzuki", Country = "Япония", Description = "Японски производител с богата история в спорта. Моделът V-Strom е сред най-продаваните туристически мотори." },
                    new Brand { Name = "BMW Motorrad", Country = "Германия", Description = "Германската марка е световен лидер при туристическите мотори. Серията GS е легенда в света на приключенията." },
                    new Brand { Name = "KTM", Country = "Австрия", Description = "Австрийска марка, специализирана в ендуро и кросови мотори. Многократен победител в рали Дакар." },
                    new Brand { Name = "Ducati", Country = "Италия", Description = "Италиански производител от Болоня, известен с красивия дизайн и мощните двигатели. Panigale е символ на скоростта." },
                    new Brand { Name = "Harley-Davidson", Country = "САЩ", Description = "Американска легенда, основана през 1903 г. в Милуоки. Символ на свободата и класическия стил на чопърите." }
                );
                db.SaveChanges();
            }

            // 5. Мотори - нови и употребявани
            if (!db.Motorcycles.Any())
            {
                int Cat(string name) => db.Categories.First(c => c.Name == name).Id;
                int Br(string name) => db.Brands.First(b => b.Name == name).Id;

                db.Motorcycles.AddRange(
                    // ---------- НОВИ ----------
                    new Motorcycle
                    {
                        Model = "CBR650R", BrandId = Br("Honda"), CategoryId = Cat("Спортни"), IsNew = true,
                        Year = 2025, Mileage = 0, EngineCc = 649, Power = 95, Color = "Червен", Price = 10490, Quantity = 3,
                        ImageUrl = "/images/motors/cbr650r.jpg",
                        Description = "Honda CBR650R съчетава спортния дизайн на серията CBR с удобство за всеки ден. Четирицилиндровият двигател с обем 649 куб.см развива 95 к.с. и има характерния звук на редовия мотор. Оборудван с ABS, контрол на сцеплението HSTC, LED светлини и цифрово табло. Подходящ за опитни и за по-нови мотористи, които искат спортен мотор без компромис с комфорта."
                    },
                    new Motorcycle
                    {
                        Model = "MT-07", BrandId = Br("Yamaha"), CategoryId = Cat("Нейкид"), IsNew = true,
                        Year = 2025, Mileage = 0, EngineCc = 689, Power = 73, Color = "Син", Price = 8690, Quantity = 5,
                        ImageUrl = "/images/motors/mt07.jpg",
                        Description = "Yamaha MT-07 е един от най-продаваните мотори в Европа. Двуцилиндровият двигател CP2 с обем 689 куб.см е пъргав и икономичен. Моторът е лек (184 кг), лесен за управление и идеален за града и планинските пътища. Може да се регистрира и за категория A2 с ограничаване на мощността."
                    },
                    new Motorcycle
                    {
                        Model = "Z900", BrandId = Br("Kawasaki"), CategoryId = Cat("Нейкид"), IsNew = true,
                        Year = 2025, Mileage = 0, EngineCc = 948, Power = 125, Color = "Зелен", Price = 10990, Quantity = 2,
                        ImageUrl = "/images/motors/z900.jpg",
                        Description = "Kawasaki Z900 е агресивен нейкид с четирицилиндров двигател от 948 куб.см и 125 к.с. Има режими на каране, контрол на сцеплението, TFT дисплей със свързаност към смартфон и LED осветление. Отличен избор за хора, които търсят мощност и стил на разумна цена."
                    },
                    new Motorcycle
                    {
                        Model = "R 1300 GS", BrandId = Br("BMW Motorrad"), CategoryId = Cat("Туристически"), IsNew = true,
                        Year = 2025, Mileage = 0, EngineCc = 1300, Power = 145, Color = "Червено-бял", Price = 23900, Quantity = 2,
                        ImageUrl = "/images/motors/r1300gs.jpg",
                        Description = "Новото поколение на легендарния BMW GS. Боксерният двигател с обем 1300 куб.см развива 145 к.с. Моторът е по-лек и по-мощен от предшественика си. Оборудван с адаптивен круиз контрол, радар, режими на каране, електронно окачване и 6,5-инчов TFT дисплей. Идеален за дълги пътувания по асфалт и черни пътища."
                    },
                    new Motorcycle
                    {
                        Model = "690 Enduro R", BrandId = Br("KTM"), CategoryId = Cat("Ендуро и крос"), IsNew = true,
                        Year = 2025, Mileage = 0, EngineCc = 693, Power = 74, Color = "Оранжев", Price = 12990, Quantity = 1,
                        ImageUrl = "/images/motors/ktm690.jpg",
                        Description = "KTM 690 Enduro R е най-мощният едноцилиндров ендуро мотор на пазара. Лек е, с дълъг ход на окачването WP и висок просвет. Има офроуд ABS, контрол на сцеплението и голям резервоар. Подходящ за трудни терени, но също и за пътуване по асфалт."
                    },
                    new Motorcycle
                    {
                        Model = "Panigale V4 S", BrandId = Br("Ducati"), CategoryId = Cat("Спортни"), IsNew = true,
                        Year = 2025, Mileage = 0, EngineCc = 1103, Power = 216, Color = "Червен", Price = 32990, Quantity = 1,
                        ImageUrl = "/images/motors/panigale.jpg",
                        Description = "Ducati Panigale V4 S е супербайк, създаден с технологиите от MotoGP. Двигателят Desmosedici Stradale V4 с обем 1103 куб.см развива 216 к.с. Има електронно окачване Öhlins, крила за притискане, режими за писта и пълен пакет електроника. Мечтата на всеки любител на скоростта."
                    },
                    new Motorcycle
                    {
                        Model = "Fat Boy 114", BrandId = Br("Harley-Davidson"), CategoryId = Cat("Чопъри и круизъри"), IsNew = true,
                        Year = 2025, Mileage = 0, EngineCc = 1868, Power = 94, Color = "Сребрист", Price = 26500, Quantity = 1,
                        ImageUrl = "/images/motors/fatboy.jpg",
                        Description = "Harley-Davidson Fat Boy 114 е икона на американския стил. Двигателят Milwaukee-Eight 114 с обем 1868 куб.см има огромен въртящ момент. Широките гуми, масивните джанти и много хромирани детайли правят този мотор да изпъква навсякъде."
                    },
                    new Motorcycle
                    {
                        Model = "TMAX 560", BrandId = Br("Yamaha"), CategoryId = Cat("Скутери"), IsNew = true,
                        Year = 2025, Mileage = 0, EngineCc = 562, Power = 47, Color = "Сив", Price = 13490, Quantity = 3,
                        ImageUrl = "/images/motors/tmax.jpg",
                        Description = "Yamaha TMAX 560 е най-спортният макси скутер. Двуцилиндровият двигател с 47 к.с. дава отлично ускорение, а автоматичната трансмисия прави карането лесно. Има безключово запалване, режими на каране, контрол на сцеплението и голямо място за багаж под седалката."
                    },
                    new Motorcycle
                    {
                        Model = "CRF1100L Africa Twin", BrandId = Br("Honda"), CategoryId = Cat("Туристически"), IsNew = true,
                        Year = 2025, Mileage = 0, EngineCc = 1084, Power = 102, Color = "Бял / трикольор", Price = 16990, Quantity = 2,
                        ImageUrl = "/images/motors/africa.jpg",
                        Description = "Honda Africa Twin е приключенски мотор, наследник на легендата от рали Дакар. Двуцилиндровият двигател с обем 1084 куб.см е надежден и икономичен. Предлага се с ръчна или автоматична DCT скоростна кутия, круиз контрол, режими на каране и голям сензорен дисплей с Apple CarPlay."
                    },

                    // ---------- УПОТРЕБЯВАНИ ----------
                    new Motorcycle
                    {
                        Model = "V-Strom 650 XT", BrandId = Br("Suzuki"), CategoryId = Cat("Туристически"), IsNew = false,
                        Year = 2018, Mileage = 38000, EngineCc = 645, Power = 71, Color = "Бял", Price = 5900, Quantity = 1,
                        ImageUrl = "/images/motors/vstrom.jpg",
                        Description = "Употребяван Suzuki V-Strom 650 XT в много добро състояние. Редовно обслужван в сервиз, с нова верига и зъбни колела. Има странични куфари, предпазни дъги и подгрев на ръкохватките. Изключително надежден мотор за пътуване."
                    },
                    new Motorcycle
                    {
                        Model = "CB500F", BrandId = Br("Honda"), CategoryId = Cat("Нейкид"), IsNew = false,
                        Year = 2021, Mileage = 12500, EngineCc = 471, Power = 48, Color = "Червен", Price = 4900, Quantity = 1,
                        ImageUrl = "/images/motors/cb500f.jpg",
                        Description = "Honda CB500F, подходящ за категория A2. Първи собственик, без забележки по външния вид. Моторът е много икономичен (около 3,5 л/100 км) и лесен за управление - идеален първи мотор."
                    },
                    new Motorcycle
                    {
                        Model = "Ninja 650", BrandId = Br("Kawasaki"), CategoryId = Cat("Спортни"), IsNew = false,
                        Year = 2020, Mileage = 15500, EngineCc = 649, Power = 68, Color = "Зелен", Price = 5800, Quantity = 1,
                        ImageUrl = "/images/motors/ninja650.jpg",
                        Description = "Kawasaki Ninja 650 в оригиналния зелен цвят KRT. Сервизна история, нови гуми. Спортен вид и удобна позиция за всекидневно каране. Може да се ограничи за категория A2."
                    },
                    new Motorcycle
                    {
                        Model = "YZF-R1", BrandId = Br("Yamaha"), CategoryId = Cat("Спортни"), IsNew = false,
                        Year = 2015, Mileage = 27000, EngineCc = 998, Power = 200, Color = "Син", Price = 11500, Quantity = 1,
                        ImageUrl = "/images/motors/r1.jpg",
                        Description = "Легендарната Yamaha R1 с двигател Crossplane и 200 к.с. Моторът е обслужен, с ауспух Akrapovič (оригиналният се предоставя). Има пълен пакет електроника, взет директно от MotoGP машината M1."
                    },
                    new Motorcycle
                    {
                        Model = "F 800 GS", BrandId = Br("BMW Motorrad"), CategoryId = Cat("Ендуро и крос"), IsNew = false,
                        Year = 2014, Mileage = 61000, EngineCc = 798, Power = 85, Color = "Бял / син", Price = 6200, Quantity = 1,
                        ImageUrl = "/images/motors/f800gs.jpg",
                        Description = "BMW F 800 GS - лек приключенски мотор за асфалт и черни пътища. Има ABS, подгрев на ръкохватките, бордови компютър и централна стойка. Сменени масла и филтри преди продажбата."
                    },
                    new Motorcycle
                    {
                        Model = "PCX 125", BrandId = Br("Honda"), CategoryId = Cat("Скутери"), IsNew = false,
                        Year = 2021, Mileage = 9800, EngineCc = 125, Power = 12, Color = "Бял", Price = 2400, Quantity = 2,
                        ImageUrl = "/images/motors/pcx.jpg",
                        Description = "Honda PCX 125 - най-продаваният скутер в града. Разходът е под 2,5 л/100 км, а системата Start-Stop пести гориво в задръстванията. Може да се кара с категория B (след 2 години стаж) или A1."
                    },
                    new Motorcycle
                    {
                        Model = "Sportster 883 Iron", BrandId = Br("Harley-Davidson"), CategoryId = Cat("Чопъри и круизъри"), IsNew = false,
                        Year = 2012, Mileage = 34000, EngineCc = 883, Power = 53, Color = "Черен мат", Price = 6500, Quantity = 1,
                        ImageUrl = "/images/motors/sportster.jpg",
                        Description = "Harley-Davidson Sportster 883 Iron в класически черен мат. Нисък и лек чопър, подходящ и за по-нисък ръст. Има ауспух Vance & Hines и кожени дисаги."
                    }
                );
                db.SaveChanges();
            }

            // 6. Съдържание на страниците, което администраторът може да променя
            if (!db.PageContents.Any())
            {
                db.PageContents.AddRange(
                    new PageContent
                    {
                        Key = "home",
                        Title = "Добре дошли в МотоЗона!",
                        Content = "МотоЗона е магазин за нови и употребявани мотори в Пловдив. Предлагаме мотори от водещите световни марки - Honda, Yamaha, Kawasaki, Suzuki, BMW, KTM, Ducati и Harley-Davidson.\nВсеки мотор в нашия магазин е проверен от сервиза ни, а новите мотори идват с пълна фабрична гаранция. Можете да разгледате моторите онлайн, да ги добавите в количката и да направите поръчка само с няколко клика."
                    },
                    new PageContent
                    {
                        Key = "contacts",
                        Title = "Контакти",
                        Content = "Адрес: гр. Пловдив, бул. „Христо Ботев“ № 120\nТелефон: 0888 777 555\nИмейл: info@motozona.bg\nРаботно време: Понеделник - Петък 09:00 - 18:30, Събота 10:00 - 15:00"
                    },
                    new PageContent
                    {
                        Key = "service",
                        Title = "Нашият сервиз",
                        Content = "Сервизът на МотоЗона извършва годишно обслужване, смяна на масла и филтри, ремонт на двигатели и окачване, смяна и баланс на гуми, компютърна диагностика и подготовка за технически преглед.\nРаботим с оригинални части и консумативи. Запазете час чрез формата по-долу и ние ще се свържем с вас."
                    }
                );
                db.SaveChanges();
            }
        }

        private static async Task CreateUser(UserManager<IdentityUser> userManager,
            string email, string password, string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                await userManager.CreateAsync(user, password);
                await userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
