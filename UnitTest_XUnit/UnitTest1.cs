
using UnitTest_XUnit.Model;
using Xunit;

namespace UnitTest_XUnit
{
    public class LoginServiceTests
    {
        [Fact]
        public void Login_ShouldReturnTrue_WhenCredentialsAreCorrect()
        {
            var service = new LoginService();

            var result = service.Login("admin", "1234");

            Assert.True(result);
        }

        [Fact]
        public void Login_ShouldReturnFalse_WhenPasswordIsWrong()
        {
            var service = new LoginService();

            var result = service.Login("admin", "wrong");

            Assert.False(result);
        }

        [Fact]
        public void Login_ShouldReturnFalse_WhenUsernameIsEmpty()
        {
            var service = new LoginService();

            var result = service.Login("", "1234");

            Assert.False(result);
        }

        [Fact]
        public void Login_ShouldReturnFalse_WhenPasswordIsEmpty()
        {
            var service = new LoginService();

            var result = service.Login("admin", "");

            Assert.False(result);
        }

        [Fact]
        public void Login_ShouldReturnFalse_WhenBothAreEmpty()
        {
            var service = new LoginService();

            var result = service.Login("", "");

            Assert.False(result);
        }
    }
}