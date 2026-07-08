namespace FCG.Contracts;

/// <summary>
/// Publicado pelo UsersAPI quando um novo usuário é cadastrado.
/// Consumido pelo NotificationsAPI (e-mail de boas-vindas).
/// </summary>
public record UserCreatedEvent(
    Guid UserId,
    string Name,
    string Email,
    DateTime CreatedAtUtc);
