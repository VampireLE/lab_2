using Lab.Part3.Api.Contracts;
using Lab.Part3.Api.Data;
using Lab.Part3.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<UserDbContext>(options =>
{
    var cs = builder.Configuration.GetConnectionString("Users")
             ?? "Data Source=users.db";
    options.UseSqlite(cs);
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UserDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.MapPost("/user", async (UserCreateOrUpdateDto dto, UserDbContext db) =>
{
    var validation = ValidateUserPayload(dto);
    if (validation is not null)
        return Results.BadRequest(new MessageDto { Message = validation });

    var login = dto.Login.Trim();
    if (await db.Users.AnyAsync(u => u.Login == login))
        return Results.Conflict(new MessageDto { Message = "Логин уже занят." });

    var entity = new User { Login = login, PassHash = dto.PassHash.Trim() };
    db.Users.Add(entity);
    await db.SaveChangesAsync();

    return Results.Created($"/user/{entity.Id}", ToDto(entity));
});

app.MapGet("/user/{id:int}", async (int id, UserDbContext db) =>
{
    var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
    return user is null
        ? Results.NotFound(new MessageDto { Message = "Пользователь не найден." })
        : Results.Ok(ToDto(user));
});

app.MapPut("/user/{id:int}", async (int id, UserCreateOrUpdateDto dto, UserDbContext db) =>
{
    var validation = ValidateUserPayload(dto);
    if (validation is not null)
        return Results.BadRequest(new MessageDto { Message = validation });

    var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id);
    if (user is null)
        return Results.NotFound(new MessageDto { Message = "Пользователь не найден." });

    var login = dto.Login.Trim();
    var loginTaken = await db.Users.AnyAsync(u => u.Login == login && u.Id != id);
    if (loginTaken)
        return Results.Conflict(new MessageDto { Message = "Логин уже занят другим пользователем." });

    user.Login = login;
    user.PassHash = dto.PassHash.Trim();
    await db.SaveChangesAsync();

    return Results.Ok(new MessageDto { Message = "Данные обновлены." });
});

app.MapDelete("/user/{id:int}", async (int id, UserDbContext db) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id);
    if (user is null)
        return Results.NotFound(new MessageDto { Message = "Пользователь не найден." });

    db.Users.Remove(user);
    await db.SaveChangesAsync();
    return Results.Ok(new MessageDto { Message = "Пользователь удалён." });
});

app.Run();

static UserResponseDto ToDto(User u) =>
    new() { Id = u.Id, Login = u.Login, PassHash = u.PassHash };

static string? ValidateUserPayload(UserCreateOrUpdateDto dto)
{
    if (string.IsNullOrWhiteSpace(dto.Login))
        return "Логин обязателен.";

    if (dto.Login.Trim().Length < 3)
        return "Логин должен содержать не менее 3 символов.";

    if (string.IsNullOrWhiteSpace(dto.PassHash))
        return "Поле PassHash обязательно: передайте уже вычисленный хеш пароля.";

    var hash = dto.PassHash.Trim();
    if (hash.Length < 32)
        return "PassHash должен быть строкой хеша достаточной длины (минимум 32 символа).";

    if (hash.Any(char.IsWhiteSpace))
        return "PassHash не должен содержать пробельных символов.";

    return null;
}
