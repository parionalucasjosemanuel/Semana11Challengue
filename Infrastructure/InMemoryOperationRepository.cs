using System.Collections.Generic;
using System.Linq;
using MingCompany.Domain;
using System.Threading;

/**
 * @summary In-memory repository implementation. Simple thread-safe list storage.
 * @author Jose Manuel Pariona Lucas (U202119257)
 */
namespace MingCompany.Infrastructure
{
    using MingCompany.Application;
    public class InMemoryOperationRepository : IOperationRepository
    {
        private readonly List<Operation> _store = new();
        private int _idCounter = 1;
        private readonly object _lock = new();

        public Operation Add(Operation op)
        {
            lock (_lock)
            {
                op.Id = _idCounter++;
                _store.Add(op);
            }
            return op;
        }

        public IEnumerable<Operation> GetAll()
        {
            lock (_lock) { return _store.Select(o => o).ToList(); }
        }

        public Operation? GetById(int id)
        {
            lock (_lock) { return _store.FirstOrDefault(o => o.Id == id); }
        }

        public void Remove(int id)
        {
            lock (_lock)
            {
                var ex = _store.FirstOrDefault(o => o.Id == id);
                if (ex != null) _store.Remove(ex);
            }
        }

        public void Update(Operation op)
        {
            lock (_lock)
            {
                var idx = _store.FindIndex(o => o.Id == op.Id);
                if (idx >= 0) _store[idx] = op;
            }
        }
    }
}
