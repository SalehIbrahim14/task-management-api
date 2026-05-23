namespace TaskManagement.Application.Common.Settings;

public class CacheSettings
{
    public int ProjectListExpiryMinutes { get; init; } = 5;
    public int ProjectExpiryMinutes { get; init; } = 5;
    public int TaskListExpiryMinutes { get; init; } = 5;
}
