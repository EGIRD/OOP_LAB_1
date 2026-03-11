using System.Collections.Generic;
using System.Linq;
using lab_1.Models;

namespace lab_1.Repositories;

public class LogRepository : IRepository<Log>
{
    private static readonly List<Log> _logs = new();
    private static int _nextId = 1; // Счетчик для следующего ID

    public IEnumerable<Log> GetAll() => _logs;

    public Log? GetById(int id) => _logs.FirstOrDefault(l => l.Id == id);

    public void Add(Log log)
    {
        log.Id = _nextId++; // Автоматически присваиваем следующий ID
        _logs.Add(log);
    }

    public void Update(Log log)
    {
        var existing = GetById(log.Id);
        if (existing != null)
        {
            _logs.Remove(existing);
            _logs.Add(log);
        }
    }

    public void Delete(int id) => _logs.RemoveAll(l => l.Id == id);
}