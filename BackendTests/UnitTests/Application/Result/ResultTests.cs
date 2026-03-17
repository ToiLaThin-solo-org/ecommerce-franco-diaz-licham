namespace BackendTests.UnitTests.Application.Result;

public class ResultTests
{
    public ResultTests()
    {
        // ResultTests
        //     ├─ SuccessTests
        //     ├─ FailTests
        //     └─ ValueCountTests

        //Use [Fact]: When the test has one clear scenario.
        //Use [Theory]: When you want to run the same test with multiple inputs (in this case, cannot use theory with a type with value).

        //Can contain a private class, can assert equivalent to an anonymous object


        // That should be tested, because it contains logic:
        // ValueCount switch
        // factory methods
        // state rules
        //
        // So your tests there are 100% justified. ✅ Good rule of thumb
        // If the class has logic → test it
        // If it only stores data → don't test it
    }

    #region Success

    [Fact]
    public void Success_WhenOfTypeString_ShouldReturnExpected()
    {
        //Arrange & Act
        var result = Result<string>.Success("some text", ResultTypeEnum.Success);

        //Assert
        result.Value.Should().Be("some text");
        result.Value.Should().BeOfType<string>();
        result.Type.Should().Be(ResultTypeEnum.Success);
        result.Error.Should().BeNull();
        result.IsSuccess.Should().BeTrue();
    }

    private sealed class DummyClass
    {
    }

    [Fact]
    public void Success_WhenOfTypeObject_ShouldReturnExpected()
    {
        //Arrange
        var dummyObject = new DummyClass();

        //Act
        var result = Result<DummyClass>.Success(dummyObject, ResultTypeEnum.Success);

        //Assert
        result.ValueCount.Should().Be(1);
        result.TotalCount.Should().Be(1);
    }

    [Fact]
    public void Success_WhenOfTypeList_ShouldReturnExpected()
    {
        //Arrange & Act
        var result = Result<List<int>>.Success(new List<int>() { 1, 2 }, ResultTypeEnum.Success);

        //Assert
        result.Should().BeEquivalentTo(new
        {
            Value = new List<int>() { 1, 2 },
            Type = ResultTypeEnum.Success,
            IsSuccess = true
        });
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Success_WhenNotGivenTotalCount_ShouldReturnExpectedCount()
    {
        //Arrange & Act
        var result = Result<string>.Success("some text", ResultTypeEnum.Success);

        //Assert
        result.TotalCount.Should().Be(1);
        result.ValueCount.Should().Be(1);
    }

    [Fact]
    public void Success_WhenOfTypeList_ShouldReturnExpectedCount()
    {
        //Arrange & Act
        var result = Result<List<int>>.Success(new List<int>() { 1, 2 }, ResultTypeEnum.Success);

        //Assert
        result.TotalCount.Should().Be(1);
        result.ValueCount.Should().Be(2);
    }

    [Fact]
    public void Success_WhenOfTypeEnumerableNonObject_ShouldReturnExpectedCount()
    {
        //Arrange & Act
        var result = Result<IEnumerable<int>>.Success(Enumerable.Range(1, 2), ResultTypeEnum.Success);

        //Assert
        result.TotalCount.Should().Be(1);
        result.ValueCount.Should().Be(1);
    }

    [Fact]
    public void Success_WhenOfTypeEnumerableObject_ShouldReturnExpectedCount()
    {
        //Arrange & Act
        var result =
            Result<IEnumerable<string>>.Success(new[] { "Apple", "Banana" }.AsEnumerable(), ResultTypeEnum.Success);

        //Assert
        result.TotalCount.Should().Be(1);
        result.ValueCount.Should().Be(2);
    }

    [Fact]
    public void Success_WhenGivenTotalCount_ShouldReturnExpectedCount()
    {
        //Arrange & Act
        var result = Result<string>.Success("some text", ResultTypeEnum.Success, totalCount: 2);

        //Assert
        result.TotalCount.Should().Be(2);
        result.ValueCount.Should().Be(1);
    }

    [Fact]
    public void Success_WhenGivenNull_ShouldReturnExpectedCount()
    {
        //Arrange & Act
        var result = Result<List<int>>.Success(null, ResultTypeEnum.Success);

        //Assert
        result.ValueCount.Should().Be(0);
        result.TotalCount.Should().Be(1);
    }

    [Fact]
    public void Success_WhenGivenNull_ShouldReturnDefaultValue()
    {
        //Arrange & Act
        var result = Result<List<int>>.Success(null, ResultTypeEnum.Success);

        //Assert
        result.Value.Should().BeNull();
    }

    [Fact]
    public void Success_WhenGivenEmptyCollection_ShouldReturnExpectedCount()
    {
        //Arrange & Act
        var result = Result<List<int>>.Success(new List<int>() { }, ResultTypeEnum.Success);

        //Assert
        result.ValueCount.Should().Be(0);
        result.TotalCount.Should().Be(1);
    }

    [Fact]
    public void Success_WhenGivenEmptyEnumerable_ShouldReturnExpectedCount()
    {
        //Arrange & Act
        var result = Result<IEnumerable<int>>.Success(Enumerable.Empty<int>(), ResultTypeEnum.Success);

        //Assert
        result.ValueCount.Should().Be(1); //weird => should change app code
        result.TotalCount.Should().Be(1);
    }

    #endregion


    #region SuccessOverload

    [Theory]
    [InlineData(ResultTypeEnum.Success)]
    [InlineData(ResultTypeEnum.Forbidden)]
    [InlineData(ResultTypeEnum.Accepted)]
    public void SuccessOverload_WhenGivenResultTypes_ShouldReturnExpected(ResultTypeEnum resultType)
    {
        //Arrange & Act
        var result = Result<string>.Success(resultType);

        //Assert
        result.Value.Should().Be(null);
        result.Type.Should().Be(resultType);
        result.Error.Should().BeNull();
        result.IsSuccess.Should().BeTrue();
    }

    [Theory]
    [InlineData(ResultTypeEnum.Success)]
    [InlineData(ResultTypeEnum.Forbidden)]
    [InlineData(ResultTypeEnum.Accepted)]
    public void SuccessOverload_WhenGivenResultTypes_ShouldReturnSingleCount(ResultTypeEnum resultType)
    {
        //Arrange & Act
        var result = Result<List<int>>.Success(resultType);

        //Assert
        result.TotalCount.Should().Be(0);
        result.ValueCount.Should().Be(0);
    }

    #endregion

    #region Fail

    [Fact]
    public void Fail_WhenGivenArguments_ShouldReturnExpectedResult()
    {
        //Arrange & Act
        var result = Result<string>.Fail("some text", ResultTypeEnum.Forbidden);

        //Assert
        result.Value.Should().BeNull();
        result.Type.Should().Be(ResultTypeEnum.Forbidden);
        result.Error.Should().BeEquivalentTo(new AppError("some text"));
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void Fail_WhenGivenArguments_ShouldReturnZeroCount()
    {
        //Arrange & Act
        var result = Result<List<int>>.Fail("some text", ResultTypeEnum.Forbidden);

        //Assert
        result.ValueCount.Should().Be(0);
        result.TotalCount.Should().Be(0);
    }

    #endregion
}