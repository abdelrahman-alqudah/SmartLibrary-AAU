using SmartLibrary.Models;

namespace SmartLibrary.Data;

public interface IActivityLogRepository
{
    List<ActivityLog> GetRecent(int maxCount = 60);
    void Insert(ActivityLog log);
}
