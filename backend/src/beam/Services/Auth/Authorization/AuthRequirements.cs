using Beam.Entities.Users;

namespace Beam.Services.Auth.Authorization;

public static class AuthRequirements
{
    public static AuthAttribute RequireRole(string role) => new(RequirementType.Role, role);

    public static AuthAttribute RequirePatient() => new(RequirementType.Role, Roles.Patient);


    public static AuthAttribute[] RequireRoles(params string[] roles) =>
        roles.Select(r => new AuthAttribute(RequirementType.Role, r)).ToArray();

    public static AuthAttribute RequireProfileNotComplete() =>
        new(RequirementType.ProfileNotComplete, "true");

    // Common combinations
}

