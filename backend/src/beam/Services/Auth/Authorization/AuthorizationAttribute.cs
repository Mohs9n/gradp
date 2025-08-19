namespace Beam.Services.Auth.Authorization;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class AuthAttribute(RequirementType type, string value) : Attribute
{
    public RequirementType Type { get; } = type;
    public string Value { get; } = value;
}

public enum RequirementType
{
    Role = 1,
    Permission,
    EmailConfirmed,
    ProfileNotComplete
}
