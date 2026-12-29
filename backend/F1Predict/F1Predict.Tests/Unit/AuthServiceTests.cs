using F1Predict.Application.Exceptions;
using F1Predict.Application.Services;
using F1Predict.Contracts.Dto;
using F1Predict.Domain.Models;
using FluentAssertions;
using Xunit;

namespace F1Predict.Tests.Unit;

public class AuthServiceTests
{
    private static ExternalIdentityDto Identity(AuthProvider provider, string externalId, string displayName = "Tester") =>
        new() { Provider = provider, ExternalId = externalId, DisplayName = displayName };

    // ===== Вход =====

    [Fact]
    public async Task SignIn_ExistingVkUser_ReturnsSameUser_WithoutCreatingDuplicate()
    {
        var repo = new FakeUserRepository(TestModels.User(id: 1, nickname: "Алексей", vkId: "100001"));
        var sut = new AuthService(repo);

        var result = await sut.SignInAsync(Identity(AuthProvider.Vk, "100001"));

        result.IsNewUser.Should().BeFalse();
        result.User.Id.Should().Be(1);
        result.User.Nickname.Should().Be("Алексей");
        repo.Users.Should().HaveCount(1);
    }

    [Fact]
    public async Task SignIn_NewTelegramUser_CreatesUser_WithTelegramIdOnly()
    {
        var repo = new FakeUserRepository();
        var sut = new AuthService(repo);

        var result = await sut.SignInAsync(Identity(AuthProvider.Telegram, "777001", "tg_tester"));

        result.IsNewUser.Should().BeTrue();
        var created = repo.Users.Single();
        created.TelegramId.Should().Be("777001");
        created.VkId.Should().BeNull();
        created.Nickname.Should().Be("tg_tester");
    }

    [Theory]
    [InlineData("", "Игрок")]        // пустое имя → запасной ник
    [InlineData("   ", "Игрок")]     // одни пробелы
    [InlineData("А", "Игрок")]       // короче 2 символов
    [InlineData("  Макс  ", "Макс")] // пробелы обрезаются
    public async Task SignIn_NicknameRules(string displayName, string expectedNickname)
    {
        var repo = new FakeUserRepository();
        var sut = new AuthService(repo);

        var result = await sut.SignInAsync(Identity(AuthProvider.Telegram, "777001", displayName));

        result.User.Nickname.Should().Be(expectedNickname);
    }

    [Fact]
    public async Task SignIn_TooLongDisplayName_TruncatedTo32Chars()
    {
        var repo = new FakeUserRepository();
        var sut = new AuthService(repo);

        var result = await sut.SignInAsync(Identity(AuthProvider.Vk, "100001", new string('я', 40)));

        result.User.Nickname.Should().Be(new string('я', 32));
    }

    // ===== Привязка =====

    [Fact]
    public async Task Link_AccountOwnedByAnotherUser_ThrowsConflict_AndChangesNothing()
    {
        var owner = TestModels.User(id: 1, telegramId: "777002");
        var other = TestModels.User(id: 2);
        var repo = new FakeUserRepository(owner, other);
        var sut = new AuthService(repo);

        var act = () => sut.LinkAsync(2, Identity(AuthProvider.Telegram, "777002"));

        await act.Should().ThrowAsync<ConflictException>().WithMessage("*уже привязан к другому*");
        other.TelegramId.Should().BeNull(); // данные не тронуты
    }

    [Fact]
    public async Task Link_ProfileAlreadyHasDifferentTelegram_ThrowsConflict()
    {
        var user = TestModels.User(id: 1, telegramId: "111");
        var repo = new FakeUserRepository(user);
        var sut = new AuthService(repo);

        var act = () => sut.LinkAsync(1, Identity(AuthProvider.Telegram, "222"));

        await act.Should().ThrowAsync<ConflictException>().WithMessage("*другой аккаунт Telegram*");
        user.TelegramId.Should().Be("111");
    }

    [Fact]
    public async Task Link_SameAccountAgain_IsIdempotent()
    {
        var user = TestModels.User(id: 1, telegramId: "111");
        var repo = new FakeUserRepository(user);
        var sut = new AuthService(repo);

        var dto = await sut.LinkAsync(1, Identity(AuthProvider.Telegram, "111"));

        dto.Id.Should().Be(1);
        user.TelegramId.Should().Be("111");
    }

    [Fact]
    public async Task Link_SecondProvider_KeepsExistingVkId()
    {
        var user = TestModels.User(id: 1, vkId: "100001");
        var repo = new FakeUserRepository(user);
        var sut = new AuthService(repo);

        await sut.LinkAsync(1, Identity(AuthProvider.Telegram, "777001"));

        user.TelegramId.Should().Be("777001");
        user.VkId.Should().Be("100001"); // первый способ входа не потерян
    }

    [Fact]
    public async Task Link_UnknownUser_ThrowsNotFound()
    {
        var repo = new FakeUserRepository();
        var sut = new AuthService(repo);

        var act = () => sut.LinkAsync(42, Identity(AuthProvider.Telegram, "777001"));

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*не найден*");
    }
}