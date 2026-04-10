using System.Data;
using Dapper;

namespace TodoNet.Api.Data;

public class UtcDateTimeHandler : SqlMapper.TypeHandler<DateTime>
{
    public override void SetValue(IDbDataParameter parameter, DateTime value)
        => parameter.Value = value;

    public override DateTime Parse(object value)
        => value is DateTime dt
            ? DateTime.SpecifyKind(dt, DateTimeKind.Utc)
            : DateTime.SpecifyKind(Convert.ToDateTime(value), DateTimeKind.Utc);
}
