using Xunit;

namespace SchoolSystem.Tests
{
    public class PasswordHelperTests
    {
        [Fact]
        public void Hash_ReturnsConsistentValue()
        {
            var result1 = PasswordHelper.Hash("test123");
            var result2 = PasswordHelper.Hash("test123");
            Assert.Equal(result1, result2);
        }

        [Fact]
        public void Hash_DifferentInputs_ReturnDifferent()
        {
            var result1 = PasswordHelper.Hash("test123");
            var result2 = PasswordHelper.Hash("test456");
            Assert.NotEqual(result1, result2);
        }

        [Fact]
        public void Verify_CorrectPassword_ReturnsTrue()
        {
            var hash = PasswordHelper.Hash("mypassword");
            Assert.True(PasswordHelper.Verify("mypassword", hash));
        }

        [Fact]
        public void Verify_WrongPassword_ReturnsFalse()
        {
            var hash = PasswordHelper.Hash("mypassword");
            Assert.False(PasswordHelper.Verify("wrongpassword", hash));
        }

        [Fact]
        public void Hash_EmptyString_DoesNotThrow()
        {
            var ex = Record.Exception(() => PasswordHelper.Hash(""));
            Assert.Null(ex);
        }
    }
}
