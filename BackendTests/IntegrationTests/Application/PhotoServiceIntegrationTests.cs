namespace BackendTests.IntegrationTests.Application;

public class PhotoServiceIntegrationTests: TestBase
{
    private readonly IMapper _mapper;
    private readonly IMediaStorageService _cloudinaryService;

    public PhotoServiceIntegrationTests(): base()
    {
        _mapper = Fixture.Freeze<IMapper>();
        _cloudinaryService = Fixture.Freeze<IMediaStorageService>();
    }

    #region GetAsync
    [Fact]
    public async Task GetAsync_WhenImageIsNull_ShouldThrowException()
    {
        //Arrange
        var dbContext = ArrangeDbContext();
        var id =  Fixture.Create<int>();
        var sut = new  PhotoService(dbContext, _mapper, _cloudinaryService);
        
        //Act
        var exception = await Record.ExceptionAsync(async () => await sut.GetAsync(id));
        
        //Assert
        exception.Should().NotBeNull().And.BeOfType<Exception>();
        exception!.Message.Should().Contain($"Unable to find element with id: {id}");
    }
    
    [Fact]
    public async Task GetAsync_WhenImageExists_ShouldReturnExpected()
    {
        //Arrange
        var dbContext = ArrangeDbContext();
        var photo = new PhotoEntity("photo1", "123456789", "https://test/com/photo1.jpg");
        await SeedAsync(photo);
        var sut = new  PhotoService(dbContext, _mapper, _cloudinaryService);
        
        //Act
        var result = await sut.GetAsync(photo.Id);
        
        //Assert
        result.Should().NotBeNull().And.BeOfType<PhotoDto>();
        result.Id.Should().Be(photo.Id);
        result.FileName.Should().Be(photo.FileName);
    }
    #endregion
    
    #region CreateImageAsync
    
    [Fact]
    public async Task CreateImageAsync_WhenImageIsNull_ShouldThrowException()
    {
        // Arrange
        var dbContext = ArrangeDbContext();
        var photoCreateDto = Fixture.Build<PhotoCreateDto>()
            .With(p => p.Image, () => null)
            .Create();
        //new PhotoService more explicit than Fixture.Create<PhotoService>(), no need to depends on Freeze 
        //When Fixture.Create<SUT>() is useful .Mostly when constructors become large
        var sut = new  PhotoService(dbContext, _mapper, _cloudinaryService); 

        // Act
        var exception = await Record.ExceptionAsync(async () => await sut.CreateImageAsync(photoCreateDto));

        // Assert
        exception.Should().NotBeNull().And.BeOfType<Exception>();
        exception.Message.Should().Contain("Photo is empty...");
    }
    
    [Fact]
    public async Task CreateImageAsync_WhenUploadFails_ShouldThrowException()
    {
        // Arrange
        var dbContext = ArrangeDbContext();
        var imageUploadResult = Fixture.Build<ImageUploadResult>()
            .With(r => r.Error, new Error { Message = "upload failed" })
            .Create();
        _cloudinaryService
            .UploadPhotoAsync(Arg.Any<IFormFile>(), Arg.Any<Transformation>())
            .Returns(imageUploadResult);
        var photoCreateDto = Fixture.Create<PhotoCreateDto>();
        var sut = new  PhotoService(dbContext, _mapper, _cloudinaryService);
        
        // Act
        var exception = await Record.ExceptionAsync(async () => await sut.CreateImageAsync(photoCreateDto));

        // Assert
        exception.Should().NotBeNull().And.BeOfType<Exception>();
        exception.Message.Should().Contain("Unable to save photo to cloud...");
    }
    
    [Fact]
    public async Task CreateImageAsync_WhenUploadSuccess_ShouldBeSaved()
    {
        // Arrange
        var dbContext = ArrangeDbContext();
        var imageUploadResult = Fixture.Build<ImageUploadResult>()
            .Without(r => r.Error)
            .With(p => p.SecureUrl, new Uri("https://secure.gravatar.com/"))
            .Create();
        var photoCreateDto = Fixture.Create<PhotoCreateDto>();
        var sut = new  PhotoService(dbContext, _mapper, _cloudinaryService);
        _cloudinaryService
            .UploadPhotoAsync(Arg.Any<IFormFile>(), Arg.Any<Transformation>())
            .Returns(imageUploadResult);
        
        // Act
        var photoDto = await sut.CreateImageAsync(photoCreateDto);

        // Assert
        photoDto.Id.Should().BePositive();
        photoDto.FileName.Should().Be(photoCreateDto.Image!.FileName);
        var entity = await dbContext.Photos.FindAsync(photoDto.Id);
        entity?.FileName.Should().Be(photoCreateDto.Image.FileName);
    }
    #endregion
    
    
    
    #region DeleteAsync
    //not found entity, db context not call delete and save change, return false
    
    //found entity, c, db context delete, but  delete on clouddinary exception, return false 
    
    //found entity, c, db context delete, delete on clouddinary success, return true
    
    #endregion
    
    #region TryDeleteCloudAsync
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task TryDeleteCloudAsync_WhenNullOrWhitespaceArgument_ShouldReturnFalse(string? publicId)
    {
        //Arrange
        var dbContext = ArrangeDbContext();
        var sut = new  PhotoService(dbContext, _mapper, _cloudinaryService);
        
        //Act
        var result = await sut.TryDeleteCloudAsync(publicId);

        //Assert
        result.Should().BeFalse();
        await _cloudinaryService.DidNotReceive().DeletePhotoAsync(Arg.Any<string>());
    }
    
    [Fact]
    public async Task TryDeleteCloudAsync_WhenDeleteCloudThrowException_ShouldReturnFalse()
    {
        //Arrange
        var dbContext = ArrangeDbContext();
        var sut = new  PhotoService(dbContext, _mapper, _cloudinaryService);
        _cloudinaryService.DeletePhotoAsync(Arg.Any<string>()).ThrowsForAnyArgs(new Exception());
        
        //Act
        var result = await sut.TryDeleteCloudAsync(Arg.Any<string>());

        //Assert
        result.Should().BeFalse();
    }
    
    [Fact]
    public async Task TryDeleteCloudAsync_WhenCloudDeleteSuccess_ShouldReturnTrue()
    {
        //Arrange
        var dbContext = ArrangeDbContext();
        var sut = new  PhotoService(dbContext, _mapper, _cloudinaryService);
        var deletionResult = Fixture.Build<DeletionResult>()
            .Without(r => r.Error)
            .With(r => r.StatusCode, HttpStatusCode.NoContent)
            .Create();
        _cloudinaryService.DeletePhotoAsync(Arg.Any<string>()).Returns(deletionResult);
        
        //Act
        var result = await sut.TryDeleteCloudAsync("publicId");

        //Assert
        result.Should().BeTrue();
    }
    #endregion
    
}
