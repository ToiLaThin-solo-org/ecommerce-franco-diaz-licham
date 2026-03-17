namespace BackendTests.IntegrationTests.Application;

public class TestBase : IAsyncLifetime
{
    protected IFixture Fixture { get; init; }
    private DbContextOptions<DataContext> _dbContextOptions = null!;
    private SqliteConnection _connection = null!;
    
    //1. Constructor => 2.InitializeAsync
    public TestBase()
    {
        Fixture = new Fixture().Customize(new AutoNSubstituteCustomization() { ConfigureMembers = true });
        //know how to resolve DataContext, IMapper to its service
        Fixture.Register(() =>
        {
            var config = new MapperConfiguration(c =>
            {
                c.AddProfile<AutoMapperProfiles>();
            }, new LoggerFactory());

            config.AssertConfigurationIsValid();
            var mapper = config.CreateMapper();
            return mapper;
        });
    }

    public async Task InitializeAsync()
    {
        SQLitePCL.Batteries.Init();
        var connectionString = "Filename=:memory:";
        _connection = new SqliteConnection(connectionString);
        await _connection.OpenAsync();
        
        _dbContextOptions = new DbContextOptionsBuilder<DataContext>().UseSqlite(_connection)
            .EnableSensitiveDataLogging()
            .Options;
        await using var context = new DataContext(_dbContextOptions);
        await context.Database.EnsureCreatedAsync();
    }

    public virtual async Task DisposeAsync()
    {
        //can override and add more dispose
        if (_connection is not null)
        {
            await _connection.DisposeAsync();
        }
    }
    
    protected DataContext ArrangeDbContext()
    {
        return new DataContext(_dbContextOptions);
    }

    //use default implementation with NSubtitute
    //protected DataContext ArrangeDbContextMock => Substitute.ForPartsOf<DataContext>(_dbContextOptions); 
    
    protected async Task SeedAsync(params object[] entities)
    {
        await using var context = new DataContext(_dbContextOptions);
        foreach (var entity in entities)
        {
            context.Add(entity);
        }

        await context.SaveChangesAsync();
    }

    protected async Task<ProductEntity> ArrangeProductAsync()
    {
        var brand = new BrandEntity("Puma");
        var type = new ProductTypeEntity("Shoes");
        var photo = new PhotoEntity("photo1", "123456789", "https://test/com/photo1.jpg");

        await SeedAsync(brand, type, photo);
        var product = new ProductEntity("sku-1", "Prod 1", 10.00m, 5, brand.Id, type.Id, photoId: photo.Id, brand: brand, type: type);
        
        await SeedAsync(product);
        return product;
    }
    
    protected async Task<BasketEntity> ArrangeBasketWithItems((ProductEntity p, int qty)[] items, string? piId = "pi_123", string? clientSecret = "cs_123", decimal discount = 0m)
    {
        var basket = new BasketEntity();
        if (piId is not null)
        {
            basket.SetPaymentIntentId(piId);
        }

        if (clientSecret is not null)
        {
            basket.SetClientSecret(clientSecret);
        }

        foreach (var (p, qty) in items)
        {
            basket.AddItem(p.Id, p.UnitPrice, qty);
        }

        if (discount > 0)
        {
            basket.SetDiscount(discount);
        }
        
        await SeedAsync(basket);
        return basket;
    }
}