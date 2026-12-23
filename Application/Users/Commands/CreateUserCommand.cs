namespace TechnicalTest.Application.Users.Commands;

public record CreateUserCommand(
    string Name,
    string Email
);