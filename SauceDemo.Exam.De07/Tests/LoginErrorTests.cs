using NUnit.Framework;
using SauceDemo.Exam.De07.Pages;

namespace SauceDemo.Exam.De07.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class LoginErrorTests : BaseTest
{
    [Test]
    public void LockedOutUser_ShouldDisplayLockedOutError()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        LogStep($"Mở trang đăng nhập {Settings.BaseUrl}");
        loginPage.Open(Settings.BaseUrl);

        LogStep("Đăng nhập với tài khoản bị khóa: locked_out_user");
        loginPage.Login("locked_out_user", "secret_sauce");

        Assert.That(loginPage.IsErrorDisplayed(), Is.True, "Thông báo lỗi phải hiển thị.");
        var error = loginPage.GetErrorMessage();
        LogStep($"Error thực tế: '{error}'");
        Assert.That(error, Does.Contain("Sorry, this user has been locked out."));
    }

    [Test]
    public void InvalidPassword_ShouldDisplayMismatchError()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        LogStep($"Mở trang đăng nhập {Settings.BaseUrl}");
        loginPage.Open(Settings.BaseUrl);

        LogStep("Đăng nhập với mật khẩu sai");
        loginPage.Login("standard_user", "wrong_password");

        Assert.That(loginPage.IsErrorDisplayed(), Is.True, "Thông báo lỗi phải hiển thị.");
        var error = loginPage.GetErrorMessage();
        LogStep($"Error thực tế: '{error}'");
        Assert.That(error, Does.Contain("Username and password do not match"));
    }
}
