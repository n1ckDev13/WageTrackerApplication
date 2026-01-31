using WageTrackerApplication.DTOs.RequestDTOs;
using WageTrackerApplication.DTOs.ResponseDTOs;

namespace TestLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class Tests
{
    [TestMethod]
    public async Task LoginUserAsync_ShouldReturnToken_WhenCredentialsAreCorrect()
    {
        // Arrange
        var client = new ApiClientTest();
        var loginDto = new UserCredentialsLoginDto
        {
            Email = "j.kowalski@wp.pl",
            Password = "Password1!"
        };

        // Act
        AuthTokenDto token = await client.LoginUserAsync(loginDto);

        // Assert
        Assert.IsNotNull(token);
        Assert.IsFalse(string.IsNullOrEmpty(token.AccessToken));
    }
}