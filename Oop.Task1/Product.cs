namespace Practice.Oop;

/// <summary>
/// Товар.
/// </summary>
public class Product
{
    private string _name = string.Empty;
    private string _manufacturer = string.Empty;
    private decimal _price;
    private int _shelfLifeDays;

    /// <summary>
    /// Создаёт товар.
    /// </summary>
    /// <param name="name">Наименование.</param>
    /// <param name="manufacturer">Производитель.</param>
    /// <param name="price">Цена в рублях.</param>
    /// <param name="shelfLifeDays">Срок годности в днях.</param>
    /// <param name="productionDate">Дата производства.</param>
    /// <exception cref="ArgumentException">Если одно из значений недопустимо.</exception>
    public Product(
        string name,
        string manufacturer,
        decimal price,
        int shelfLifeDays,
        DateTime productionDate)
    {
        Name = name;
        Manufacturer = manufacturer;
        Price = price;
        ShelfLifeDays = shelfLifeDays;
        ProductionDate = productionDate;
    }

    /// <summary>
    /// Наименование товара.
    /// </summary>
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Наименование не может быть пустым.");
            }

            _name = value.Trim();
        }
    }

    /// <summary>
    /// Производитель товара.
    /// </summary>
    public string Manufacturer
    {
        get => _manufacturer;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Производитель не может быть пустым.");
            }

            _manufacturer = value.Trim();
        }
    }

    /// <summary>
    /// Цена товара в рублях.
    /// </summary>
    public decimal Price
    {
        get => _price;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Цена не может быть отрицательной.");
            }

            _price = value;
        }
    }

    /// <summary>
    /// Срок годности в днях.
    /// </summary>
    public int ShelfLifeDays
    {
        get => _shelfLifeDays;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Срок годности должен быть положительным числом дней.");
            }

            _shelfLifeDays = value;
        }
    }

    /// <summary>
    /// Дата производства.
    /// </summary>
    public DateTime ProductionDate { get; set; }

    /// <summary>
    /// Дата окончания срока годности.
    /// </summary>
    public DateTime ExpirationDate => ProductionDate.AddDays(ShelfLifeDays);

    /// <summary>
    /// Проверяет, истёк ли срок годности на указанную дату.
    /// </summary>
    /// <param name="currentDate">Дата проверки.</param>
    /// <returns>True, если срок годности истёк.</returns>
    public bool IsExpired(DateTime currentDate)
    {
        return currentDate.Date > ExpirationDate.Date;
    }

    /// <summary>
    /// Возвращает строковое описание товара.
    /// </summary>
    /// <returns>Описание товара.</returns>
    public override string ToString()
    {
        return $"{Name} (производитель: {Manufacturer}), цена: {Price:F2} руб., "
            + $"произведён: {ProductionDate:dd.MM.yyyy}, "
            + $"срок годности: {ShelfLifeDays} дн. (до {ExpirationDate:dd.MM.yyyy})";
    }
}