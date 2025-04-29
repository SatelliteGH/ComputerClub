using NpgsqlTypes;

namespace backend.Models.CustomTypes;

public enum ServiceClass
{
    [PgName("Basic")]
    Basic,

    [PgName("Premium")]
    Premium,

    [PgName("Enterprise")]
    Enterprise
}