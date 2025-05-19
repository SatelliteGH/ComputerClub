using NpgsqlTypes;

namespace backend.Models.CustomTypes;

public enum ServiceClass
{
    [PgName("Basic")]
    Basic = 0,

    [PgName("Premium")]
    Premium = 1,

    [PgName("Enterprise")]
    Enterprise = 2
}