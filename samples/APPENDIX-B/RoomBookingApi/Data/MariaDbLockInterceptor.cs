using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace RoomBookingApi.Data;

// A MariaDB (XAMPP) két ponton tér el attól, amit a szolgáltató
// a migráció zárolásánál vár: a -1 (bármeddig várok) nála hibás
// érték, és a válasz int, nem long.
public class MariaDbLockInterceptor : DbCommandInterceptor
{
    public override InterceptionResult<object> ScalarExecuting(
        DbCommand command, CommandEventData eventData,
        InterceptionResult<object> result)
    {
        if (IsLock(command))
        {
            command.CommandText =
                command.CommandText.Replace(",-1)", ",60)");
        }
        return result;
    }

    public override object? ScalarExecuted(
        DbCommand command, CommandExecutedEventData eventData,
        object? result)
    {
        return IsLock(command) && result is int value
            ? (long)value
            : result;
    }

    private static bool IsLock(DbCommand command)
    {
        return command.CommandText.StartsWith(
            "SELECT GET_LOCK(", StringComparison.Ordinal);
    }
}
