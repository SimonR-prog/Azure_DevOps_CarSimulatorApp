using APIServiceLibrary.Services;

namespace Car_Simulator_Tests.Api_Service_Tests;

public class APIServiceTests
{
    private APIService _sut;

    public APIServiceTests()
    {
        _sut = new APIService();
    }

    [Fact]
    public async Task GetOneDriver_ShouldReturn_ADriver()
    {
        //Arrange


        //Act
        var driver = await _sut.GetOneDriver();

        //Assert
        Assert.NotNull(driver.Results);
        Assert.NotNull(driver);
    }

    [Fact]
    public async Task GetOneDriver_ShouldReturn_ANewDriverEverytime()
    {
        //Arrange


        //Act
        var driver_one = await _sut.GetOneDriver();
        var driver_two = await _sut.GetOneDriver();

        var driver_one_name = driver_one.Results.First().Name;
        var driver_two_name = driver_two.Results.First().Name;

        //Assert
        Assert.NotEqual(driver_one, driver_two);
        Assert.NotEqual(driver_one.Results, driver_two.Results);
        Assert.NotEqual(driver_one_name, driver_two_name);
    }
}
