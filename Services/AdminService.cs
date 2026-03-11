using System;
using System.Collections.Generic;
using System.Linq;
using lab_1.Models;
using lab_1.Repositories;

namespace lab_1.Services;

public class AdminService : IAdminService
{
    private readonly IRepository<Log> _logRepo;

    public AdminService(IRepository<Log> logRepo)
    {
        _logRepo = logRepo;
    }

    public IEnumerable<Log> GetAllLogs()
    {
        return _logRepo.GetAll();
    }

    public void CancelAction(int logId)
    {
        var log = _logRepo.GetById(logId);
        if (log == null)
            throw new Exception("Лог с указанным ID не найден.");

        log.IsCanceled = true;
        _logRepo.Update(log);
        // Здесь можно добавить логику отката действия, если требуется
    }
}