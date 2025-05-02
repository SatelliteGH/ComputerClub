using NpgsqlTypes;

namespace backend.Models.CustomTypes;

public enum UserPermission
{
    [PgName("User")]
    User,
    [PgName("Manager")]
    Manager,
    [PgName("Admin")]
    Admin
}