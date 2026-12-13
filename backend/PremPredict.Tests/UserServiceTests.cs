using Microsoft.EntityFrameworkCore;
using PremPredict.Api.Data;
using PremPredict.Api.Dtos;
using PremPredict.Api.Models;
using PremPredict.Api.Services;

namespace PremPredict.Tests;

public class UserServiceTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateUser_ShouldCreateUser()
    {
        var context = CreateContext();
        var service = new UserService(context);

        var dto = new CreateUserDto
        {
            Username = "mark",
            FirstName = "John",
            LastName = "Nilsen",
            Password = "password"
        };

        var result = await service.CreateUser(dto);

        Assert.True(result.Success);
        Assert.NotNull(result.Data);

        Assert.Equal("mark", result.Data!.Username);
        Assert.Equal("Nilsen", result.Data.LastName);
        Assert.Equal("John", result.Data.FirstName);
    }

    [Fact]
    public async Task CreateUser_ShouldReturnError_WhenUsernameExists()
    {
        var context = CreateContext();

        context.Users.Add(new User
        {
            Username = "glenn",
            FirstName = "Glenn",
            LastName = "Nilsen",
            PasswordHash = "hash"
        });

        await context.SaveChangesAsync();

        var service = new UserService(context);

        var dto = new CreateUserDto
        {
            Username = "glenn",
            FirstName = "Another",
            LastName = "User",
            Password = "password"
        };

        var result = await service.CreateUser(dto);

        Assert.False(result.Success);
        Assert.Equal("UsernameAlreadyExists", result.ErrorCode);
    }

    [Fact]
    public async Task GetUserById_ShouldReturnUser_WhenUserExists()
    {
        var context = CreateContext();

        var user = new User
        {
            Username = "glenn",
            FirstName = "Glenn",
            LastName = "Nilsen",
            PasswordHash = "hash"
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var service = new UserService(context);

        var result = await service.GetUserById(user.Id);

        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
    }

    [Fact]
    public async Task GetUserById_ShouldReturnNull_WhenUserDoesNotExist()
    {
        var context = CreateContext();
        var service = new UserService(context);

        var result = await service.GetUserById(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateUser_ShouldUpdateUser()
    {
        var context = CreateContext();

        var user = new User
        {
            FirstName = "Old",
            LastName = "Name",
            PasswordHash = "hash"
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var service = new UserService(context);

        var dto = new UpdateUserDto
        {
            FirstName = "New",
            LastName = "Lastname",
            Password = "newpassword"
        };

        var result = await service.UpdateUser(user.Id, dto);

        Assert.NotNull(result.Data);
        Assert.Equal("New", result.Data.FirstName);
        Assert.Equal("Lastname", result.Data.LastName);
    }
    [Fact]
    public async Task DeleteUser_ShouldDeleteUser()
    {
        var context = CreateContext();

        var user = new User
        {
            Username = "glenn",
            FirstName = "Glenn",
            LastName = "Nilsen",
            PasswordHash = "hash"
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var service = new UserService(context);

        var result = await service.DeleteUser(user.Id);

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Empty(context.Users);
    }

}