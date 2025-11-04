using System.Collections.Generic;
using MingCompany.Domain;

/**
 * @summary Repository interface for operations persistence.
 * @author Jose Manuel Pariona Lucas (U202119257)
 */
namespace MingCompany.Application
{
    public interface IOperationRepository
    {
        Operation Add(Operation op);
        IEnumerable<Operation> GetAll();
        Operation? GetById(int id);
        void Remove(int id);
        void Update(Operation op);
    }
}
