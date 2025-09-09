

//IEnumerable yaddaşda olan verilənlər üzərində işləyir və bütün datanı RAM-a gətirib sonra filter tətbiq edir, buna görə kiçik datasetlərdə uyğundur.

//IQueryable isə SQL sorğusu kimi serverdə işləyir, filter və sort əməliyyatlarını databazada icra edir və nəticəni gətirir, böyük datasetlərdə daha sürətlidir.

//Entity Framework-də stored procedure çağırmaq üçün Database.SqlQuery istifadə olunur;

//using (var context = new MyDbContext())
//{
//    // Parametrsiz SP
//    var result = context.Database.SqlQuery<MyModel>(
//        "EXEC GetAllStudents").ToList();

//    // Parametrli SP
//    var result2 = context.Database.SqlQuery<MyModel>(
//        "EXEC GetStudentById @Id",
//        new SqlParameter("@Id", 5)
//    ).FirstOrDefault();
//}


//Entity Framework-un Code First yanaşmasında əvvəlcə C# class-ları yazılır və həmin class-lardan verilənlər bazası avtomatik yaradılır.

//Database First yanaşmasında isə əvvəlcə mövcud SQL bazası olur və ondan istifadə edərək EF model class-ları generasiya edir.