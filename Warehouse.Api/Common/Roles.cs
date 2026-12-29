using Warehouse.Api.Entities;

namespace Warehouse.Api.Common;

/// <summary>Tên vai trò dùng trong [Authorize(Roles = ...)] và token.</summary>
public static class Roles
{
    public const string Admin = nameof(UserRole.Admin);
    public const string Staff = nameof(UserRole.Staff);
}
