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
    public void GetOneDriver_ShouldReturn_ADriver()
    {
        //Arrange


        //Act
        var driver = _sut.GetOneDriver();

        //Assert
        Assert.NotNull(driver);

    }

}
