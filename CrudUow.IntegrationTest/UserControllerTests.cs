using CrudUowTest.Api.Dtos;
using FluentAssertions;

namespace CrudUowTest.IntegrationTests;

public sealed class UserControllerTests : CrudApiBaseTest<UserDto, UserDto, int>
{
    protected override string ApiUrl => "/api/user";

    public UserControllerTests(ApiFactory apiFactory)
        : base(apiFactory)
    {
    }

    [Fact]
    public async Task GetAll_Should_Return_Ok()
    {
        await AssertGetAllWorks();
    }

    [Fact]
    public async Task Add_Should_Create_User()
    {
        var user = CreateUserDto();

        var result = await AssertCreateWorks<UserDto>(user);

        result.Id.Should().BeGreaterThan(0);
        result.UserName.Should().Be(user.UserName);
        result.Email.Should().Be(user.Email);
    }

    [Fact]
    public async Task GetById_Should_Return_User_When_User_Exists()
    {
        var createdUser = await AssertCreateWorks<UserDto>(CreateUserDto());

        var result = await AssertGetByIdWorks<UserDto>(createdUser.Id);

        result.Id.Should().Be(createdUser.Id);
        result.UserName.Should().Be(createdUser.UserName);
        result.Email.Should().Be(createdUser.Email);
    }

    [Fact]
    public async Task Update_Should_Update_User()
    {
        var createdUser = await AssertCreateWorks<UserDto>(CreateUserDto());

        var updatedUser = new UserDto
        {
            Id = createdUser.Id,
            UserName = "updated-user",
            Email = "updated-user@test.com",
            Password = "123456"
        };

        await AssertUpdateWorks(createdUser.Id, updatedUser);

        var result = await AssertGetByIdWorks<UserDto>(createdUser.Id);

        result.UserName.Should().Be(updatedUser.UserName);
        result.Email.Should().Be(updatedUser.Email);
    }

    [Fact]
    public async Task Update_Should_Return_BadRequest_When_RouteId_And_BodyId_Are_Different()
    {
        var createdUser = await AssertCreateWorks<UserDto>(CreateUserDto());

        var updatedUser = new UserDto
        {
            Id = createdUser.Id + 100,
            UserName = "wrong-user",
            Email = "wrong-user@test.com",
            Password = "123456"
        };

        await AssertUpdateInvalidDataFails(createdUser.Id, updatedUser);
    }

    [Fact]
    public async Task Delete_Should_Delete_User()
    {
        var createdUser = await AssertCreateWorks<UserDto>(CreateUserDto());

        await AssertDeleteWorks(createdUser.Id);

        await AssertGetByIdNotFound(createdUser.Id);
    }

    private static UserDto CreateUserDto()
    {
        var uniqueValue = Guid.NewGuid().ToString("N");

        return new UserDto
        {
            UserName = $"user-{uniqueValue}",
            Email = $"user-{uniqueValue}@test.com",
            Password = "123456"
        };
    }
}