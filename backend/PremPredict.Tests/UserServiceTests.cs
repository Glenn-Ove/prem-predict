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
            Username = "glenn",
            FirstName = "Glenn",
            LastName = "Nilsen",
            Password = "password"
        };

        var result = await service.CreateUser(dto);

        Assert.NotNull(result);
        Assert.Equal("glenn", result.Username);

        Assert.Single(context.Users);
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

        Assert.NotNull(result);
        Assert.Equal("New", result.FirstName);
        Assert.Equal("Lastname", result.LastName);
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

        Assert.True(result);
        Assert.Empty(context.Users);
    }

}