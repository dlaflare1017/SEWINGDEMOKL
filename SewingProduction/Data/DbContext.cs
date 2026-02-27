using Microsoft.Data.SqlClient;
using SewingProduction.Model;

namespace SewingProduction.Data;

public class AppDbContext
{
    private readonly string _connectionString;

    public AppDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public static string DefaultConnectionString =>
        "Server=TeacherPC;User Id=user5;Password=user5;Database=SewingProduction;TrustServerCertificate=True;";

    public User? GetUserByLogin(string login)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand(
            "SELECT Логин, Пароль, Роль, Наименование FROM Пользователь WHERE Логин = @login", conn);
        cmd.Parameters.AddWithValue("@login", login);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new User
        {
            Login = r.GetString(0),
            Password = r.GetString(1),
            Role = r.GetString(2),
            Name = r.IsDBNull(3) ? null : r.GetString(3)
        };
    }

    public bool RegisterCustomer(string login, string password, string? name)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand(
            "INSERT INTO Пользователь (Логин, Пароль, Роль, Наименование) VALUES (@login, @pass, N'Заказчик', @name)", conn);
        cmd.Parameters.AddWithValue("@login", login);
        cmd.Parameters.AddWithValue("@pass", password);
        cmd.Parameters.AddWithValue("@name", (object?)name ?? DBNull.Value);
        try
        {
            cmd.ExecuteNonQuery();
            return true;
        }
        catch { return false; }
    }

    public List<Fabric> GetFabrics()
    {
        var list = new List<Fabric>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand("SELECT Артикул, Наименование, Цвет, Рисунок, Состав, Ширина, Длина, Цена, Изображение FROM Ткань", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Fabric
            {
                Articul = r.GetString(0),
                Name = r.GetString(1),
                Color = r.IsDBNull(2) ? null : r.GetString(2),
                Pattern = r.IsDBNull(3) ? null : r.GetString(3),
                Composition = r.IsDBNull(4) ? null : r.GetString(4),
                Width = r.GetDecimal(5),
                Length = r.GetDecimal(6),
                Price = r.GetDecimal(7),
                ImagePath = r.IsDBNull(8) ? null : r.GetString(8)
            });
        return list;
    }

    public void SaveFabric(Fabric f)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand(
            @"MERGE Ткань AS t USING (SELECT @a AS Артикул) AS s ON t.Артикул = s.Артикул
              WHEN MATCHED THEN UPDATE SET Наименование=@n, Цвет=@c, Рисунок=@p, Состав=@comp, Ширина=@w, Длина=@len, Цена=@price, Изображение=@img
              WHEN NOT MATCHED THEN INSERT (Артикул, Наименование, Цвет, Рисунок, Состав, Ширина, Длина, Цена, Изображение) VALUES (@a,@n,@c,@p,@comp,@w,@len,@price,@img);", conn);
        cmd.Parameters.AddWithValue("@a", f.Articul);
        cmd.Parameters.AddWithValue("@n", f.Name);
        cmd.Parameters.AddWithValue("@c", (object?)f.Color ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@p", (object?)f.Pattern ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@comp", (object?)f.Composition ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@w", f.Width);
        cmd.Parameters.AddWithValue("@len", f.Length);
        cmd.Parameters.AddWithValue("@price", f.Price);
        cmd.Parameters.AddWithValue("@img", (object?)f.ImagePath ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void DeleteFabric(string articul)


    {


        using var conn = new SqlConnection(_connectionString);


        conn.Open();



        using (var check = new SqlCommand("SELECT COUNT(*) FROM Ткани_изделия WHERE Артикул_ткани = @a", conn))


        {


            check.Parameters.AddWithValue("@a", articul);


            var cnt = (int)check.ExecuteScalar()!;


            if (cnt > 0)


                throw new InvalidOperationException("Нельзя удалить ткань: она используется в изделиях.");


        }



        using var cmd = new SqlCommand("DELETE FROM Ткань WHERE Артикул = @a", conn);


        cmd.Parameters.AddWithValue("@a", articul);


        cmd.ExecuteNonQuery();


    }

    public List<Trim> GetTrims()
    {
        var list = new List<Trim>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand("SELECT Артикул, Наименование, Цвет, Цена, Изображение FROM Окантовка", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Trim
            {
                Articul = r.GetString(0),
                Name = r.GetString(1),
                Color = r.IsDBNull(2) ? null : r.GetString(2),
                Price = r.GetDecimal(3),
                ImagePath = r.IsDBNull(4) ? null : r.GetString(4)
            });
        return list;
    }

    public List<Accessory> GetAccessories()
    {
        var list = new List<Accessory>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand("SELECT Артикул, Наименование, Тип, Ширина, Длина, Вес, Цена, Изображение FROM Фурнитура", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Accessory
            {
                Articul = r.GetString(0),
                Name = r.GetString(1),
                Type = r.GetString(2),
                Width = r.GetDecimal(3),
                Length = r.IsDBNull(4) ? null : r.GetDecimal(4),
                Weight = r.IsDBNull(5) ? null : r.GetDecimal(5),
                Price = r.GetDecimal(6),
                ImagePath = r.IsDBNull(7) ? null : r.GetString(7)
            });
        return list;
    }

    public void SaveAccessory(Accessory a)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand(
            @"MERGE Фурнитура AS t USING (SELECT @a AS Артикул) AS s ON t.Артикул = s.Артикул
              WHEN MATCHED THEN UPDATE SET Наименование=@n, Тип=@t, Ширина=@w, Длина=@len, Вес=@wt, Цена=@price, Изображение=@img
              WHEN NOT MATCHED THEN INSERT (Артикул, Наименование, Тип, Ширина, Длина, Вес, Цена, Изображение) VALUES (@a,@n,@t,@w,@len,@wt,@price,@img);", conn);
        cmd.Parameters.AddWithValue("@a", a.Articul);
        cmd.Parameters.AddWithValue("@n", a.Name);
        cmd.Parameters.AddWithValue("@t", a.Type);
        cmd.Parameters.AddWithValue("@w", a.Width);
        cmd.Parameters.AddWithValue("@len", (object?)a.Length ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@wt", (object?)a.Weight ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@price", a.Price);
        cmd.Parameters.AddWithValue("@img", (object?)a.ImagePath ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void DeleteAccessory(string articul)


    {


        using var conn = new SqlConnection(_connectionString);


        conn.Open();



        using (var check = new SqlCommand("SELECT COUNT(*) FROM Фурнитура_изделия WHERE Артикул_фурнитуры = @a", conn))


        {


            check.Parameters.AddWithValue("@a", articul);


            var cnt = (int)check.ExecuteScalar()!;


            if (cnt > 0)


                throw new InvalidOperationException("Нельзя удалить фурнитуру: она используется в изделиях.");


        }



        using var cmd = new SqlCommand("DELETE FROM Фурнитура WHERE Артикул = @a", conn);


        cmd.Parameters.AddWithValue("@a", articul);


        cmd.ExecuteNonQuery();


    }

    public List<Product> GetProducts()
    {
        var list = new List<Product>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand("SELECT Артикул, Наименование, Ширина, Длина, Изображение, Комментарий FROM Изделие", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Product
            {
                Articul = r.GetString(0),
                Name = r.GetString(1),
                Width = r.GetDecimal(2),
                Length = r.GetDecimal(3),
                ImagePath = r.IsDBNull(4) ? null : r.GetString(4),
                Comment = r.IsDBNull(5) ? null : r.GetString(5)
            });
        return list;
    }

    public void SaveProduct(Product p)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand(
            @"MERGE Изделие AS t USING (SELECT @a AS Артикул) AS s ON t.Артикул = s.Артикул
              WHEN MATCHED THEN UPDATE SET Наименование=@n, Ширина=@w, Длина=@len, Изображение=@img, Комментарий=@comm
              WHEN NOT MATCHED THEN INSERT (Артикул, Наименование, Ширина, Длина, Изображение, Комментарий) VALUES (@a,@n,@w,@len,@img,@comm);", conn);
        cmd.Parameters.AddWithValue("@a", p.Articul);
        cmd.Parameters.AddWithValue("@n", p.Name);
        cmd.Parameters.AddWithValue("@w", p.Width);
        cmd.Parameters.AddWithValue("@len", p.Length);
        cmd.Parameters.AddWithValue("@img", (object?)p.ImagePath ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@comm", (object?)p.Comment ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void DeleteProduct(string articul)


    {


        using var conn = new SqlConnection(_connectionString);


        conn.Open();



        using (var check = new SqlCommand("SELECT COUNT(*) FROM Заказанные_изделия WHERE Артикул_изделия = @a", conn))


        {


            check.Parameters.AddWithValue("@a", articul);


            var cnt = (int)check.ExecuteScalar()!;


            if (cnt > 0)


                throw new InvalidOperationException("Нельзя удалить изделие: оно присутствует в заказах.");


        }



        using var cmd = new SqlCommand("DELETE FROM Изделие WHERE Артикул = @a", conn);


        cmd.Parameters.AddWithValue("@a", articul);


        cmd.ExecuteNonQuery();


    }

    public List<Order> GetOrders(string? customerLogin = null)
    {
        var list = new List<Order>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        var sql = "SELECT Номер, Дата, Этап_выполнения, Заказчик, Менеджер, Стоимость FROM Заказ";
        if (!string.IsNullOrEmpty(customerLogin))
        {
            sql += " WHERE Заказчик = @login";
        }
        sql += " ORDER BY Номер DESC";
        using var cmd = new SqlCommand(sql, conn);
        if (!string.IsNullOrEmpty(customerLogin))
            cmd.Parameters.AddWithValue("@login", customerLogin);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Order
            {
                Number = r.GetInt32(0),
                Date = r.GetDateTime(1),
                Stage = r.GetString(2),
                CustomerLogin = r.GetString(3),
                ManagerLogin = r.IsDBNull(4) ? null : r.GetString(4),
                Cost = r.IsDBNull(5) ? null : r.GetDecimal(5)
            });
        return list;
    }

    public int CreateOrder(string customerLogin, decimal? cost)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand(
            "INSERT INTO Заказ (Дата, Этап_выполнения, Заказчик, Стоимость) OUTPUT INSERTED.Номер VALUES (GETDATE(), N'Новый', @cust, @cost)", conn);
        cmd.Parameters.AddWithValue("@cust", customerLogin);
        cmd.Parameters.AddWithValue("@cost", (object?)cost ?? DBNull.Value);
        return (int)cmd.ExecuteScalar()!;
    }

    public void AddOrderItem(int orderNumber, string productArticul, int quantity)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand("INSERT INTO Заказанные_изделия (Номер_заказа, Артикул_изделия, Количество) VALUES (@ord, @art, @qty)", conn);
        cmd.Parameters.AddWithValue("@ord", orderNumber);
        cmd.Parameters.AddWithValue("@art", productArticul);
        cmd.Parameters.AddWithValue("@qty", quantity);
        cmd.ExecuteNonQuery();
    }
}
