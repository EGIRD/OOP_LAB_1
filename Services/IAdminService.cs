using System.Collections.Generic;
using lab_1.Models;

namespace lab_1.Services;

public interface IAdminService
{
    IEnumerable<Log> GetAllLogs();
    void CancelAction(int logId);
}