using Practice.StoreAnalytics.Models;

namespace Practice.StoreAnalytics.Services;

/// <summary>
/// Демонстрации поведения LINQ.
/// </summary>
public static class LinqDemonstrations
{
    /// <summary>
    /// Показывает отложенное выполнение и отличие от материализованного снимка.
    /// </summary>
    /// <param name="products">Исходные товары.</param>
    public static void ShowDeferredExecution(IEnumerable<Product> products)
    {
        // Работаем с копией, чтобы не менять исходные данные.
        var localProducts = products.ToList();

        var callsCount = 0;
        var activeQuery = localProducts.Where(product =>
        {
            callsCount++;
            return product.IsActive;
        });

        // Запрос только описан, предикат ещё ни разу не вызывался.
        Console.WriteLine($"Вызовов предиката до перечисления: {callsCount}");

        // Каждое перечисление заново обходит источник и заново вызывает предикат.
        _ = activeQuery.Count();
        _ = activeQuery.Count();
        Console.WriteLine($"Вызовов предиката после двух Count(): {callsCount}");

        var cheapQuery = localProducts.Where(product => product.Price < 3000m);
        var cheapSnapshot = cheapQuery.ToList();
        Console.WriteLine($"Дешёвых товаров сейчас: {cheapSnapshot.Count}");

        localProducts.Add(new Product(100, "Тестовая закладка", 3, null, 500m, 10, true, new DateTime(2026, 3, 10)));

        // Запрос выполняется заново и видит новый товар, снимок ToList() не меняется.
        Console.WriteLine(
            $"После добавления товара: запрос видит {cheapQuery.Count()}, снимок ToList() содержит {cheapSnapshot.Count}");
    }

    /// <summary>
    /// Показывает назначение и ограничения AsQueryable и AsEnumerable.
    /// </summary>
    /// <param name="products">Товары в памяти.</param>
    public static void ShowQueryableAndEnumerable(IEnumerable<Product> products)
    {
        // AsQueryable превращает коллекцию в IQueryable, но данные остаются в памяти:
        // провайдер здесь EnumerableQuery, SQL-запрос не создаётся и в базу ничего не переносится.
        // Метод нужен, когда API принимает IQueryable. Для обычных коллекций проще IEnumerable.
        var queryable = products.AsQueryable().Where(product => product.Price > 10_000m);
        Console.WriteLine($"Провайдер AsQueryable над List: {queryable.Provider.GetType().Name}");
        Console.WriteLine($"Товаров дороже 10000: {queryable.Count()}");

        // AsEnumerable ставит границу: всё, что идёт после, выполняется в памяти приложения
        // как LINQ to Objects. С реальным провайдером (например, EF Core) условия до границы
        // переводятся в SQL, а после границы выполняются локально над уже полученными данными.
        var longNameCount = queryable.AsEnumerable().Count(product => product.Name.Length > 28);
        Console.WriteLine($"Из них с длинным названием (после AsEnumerable): {longNameCount}");
    }
}