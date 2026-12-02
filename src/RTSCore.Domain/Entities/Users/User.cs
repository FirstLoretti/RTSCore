namespace RTSCore.Domain.Entities.Users;

public sealed class User
{
    public UserId Id { get; }
    public string Name { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;

    public User(string name, string passwordHash)
    {
        Id = UserId.New();
        Name = name;
        PasswordHash = passwordHash;
    }

    private User() { }
}