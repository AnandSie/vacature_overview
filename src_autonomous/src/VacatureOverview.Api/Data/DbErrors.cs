using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace VacatureOverview.Api.Data;

internal static class DbErrors
{
    private const int SqliteConstraintForeignKey = 787;

    /// <summary>
    /// True when a save failed because a referenced row is gone, e.g. the company was deleted
    /// between checking that it exists and saving a vacancy for it.
    /// </summary>
    public static bool IsForeignKeyViolation(DbUpdateException exception) =>
        exception.InnerException is SqliteException { SqliteExtendedErrorCode: SqliteConstraintForeignKey };
}
