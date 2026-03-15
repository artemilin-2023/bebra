using Backend.Core.Abstractions;

namespace Backend.Core.Entities;

public class User :
    EntityBase<Guid>
{
    public string DisplayName { get; set; } = "demo-user";
}
