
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

    public class RegisterServiceTests
    {
        [Fact]
        public void Register_ShouldReturnTrue_WhenValidCredentials()
        {
            var service = new RegisterService();

            var result = service.Register("john_doe", "pass1234");

            Assert.True(result);
        }

        [Fact]
        public void Register_ShouldReturnFalse_WhenUsernameIsEmpty()
        {
            var service = new RegisterService();

            var result = service.Register("", "pass1234");

            Assert.False(result);
        }

        [Fact]
        public void Register_ShouldReturnFalse_WhenPasswordIsEmpty()
        {
            var service = new RegisterService();

            var result = service.Register("john_doe", "");

            Assert.False(result);
        }

        [Fact]
        public void Register_ShouldReturnFalse_WhenUsernameIsTooShort()
        {
            var service = new RegisterService();

            var result = service.Register("jo", "pass1234"); // Only 2 chars

            Assert.False(result);
        }

        [Fact]
        public void Register_ShouldReturnFalse_WhenUsernameIsTooLong()
        {
            var service = new RegisterService();

            var result = service.Register("this_username_is_way_too_long_12345", "pass1234");

            Assert.False(result);
        }

        [Fact]
        public void Register_ShouldReturnFalse_WhenPasswordIsTooShort()
        {
            var service = new RegisterService();

            var result = service.Register("john_doe", "123"); // Only 3 chars

            Assert.False(result);
        }

        [Fact]
        public void Register_ShouldReturnFalse_WhenUsernameAlreadyExists()
        {
            var service = new RegisterService();

            // First registration succeeds
            service.Register("john_doe", "pass1234");

            // Second registration with same username should fail
            var result = service.Register("john_doe", "different_pass");

            Assert.False(result);
        }

        [Fact]
        public void UserExists_ShouldReturnTrue_ForRegisteredUser()
        {
            var service = new RegisterService();
            service.Register("jane_doe", "secure123");

            var exists = service.UserExists("jane_doe");

            Assert.True(exists);
        }

        [Fact]
        public void UserExists_ShouldReturnFalse_ForUnregisteredUser()
        {
            var service = new RegisterService();

            var exists = service.UserExists("ghost_user");

            Assert.False(exists);
        }
    }
}