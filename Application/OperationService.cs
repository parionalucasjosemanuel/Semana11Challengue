using System;
using System.Collections.Generic;
using System.Linq;
using MingCompany.Domain;

/**
 * @summary Application service containing business rules and use-cases (Create, GetAll, Delete).
 * Business rules:
 *  - Cannot create operation with a future date.
 *  - Can only delete operations that were completed more than 30 days ago.
 * @author Jose Manuel Pariona Lucas (U202119257)
 */
namespace MingCompany.Application
{
    public class OperationService
    {
        private readonly IOperationRepository _repo;

        public OperationService(IOperationRepository repo)
        {
            _repo = repo;
        }

        public Operation CreateOperation(OperationDto dto)
        {
            // Rule: no future dates
            if (dto.Date > DateTime.UtcNow)
                throw new ArgumentException("Operation date cannot be in the future.");

            // Map DTO -> Domain
            var op = new Operation
            {
                Title = dto.Title,
                Type = Enum.TryParse(typeof(OperationType), dto.Type, true, out var t) ? (OperationType)t! : OperationType.Other,
                Date = dto.Date,
                Status = dto.Status,
                Completed = dto.Completed
            };

            var created = _repo.Add(op);
            return created;
        }

        public IEnumerable<OperationDto> GetAll()
        {
            return _repo.GetAll().Select(o => new OperationDto
            {
                Id = o.Id,
                Title = o.Title,
                Type = o.Type.ToString(),
                Date = o.Date,
                Status = o.Status,
                Completed = o.Completed
            });
        }

        public void DeleteOperation(int id)
        {
            var op = _repo.GetById(id);
            if (op == null)
                throw new InvalidOperationException("Operation not found.");

            // Rule: only delete if completed more than 30 days ago
            if (!op.Completed)
                throw new InvalidOperationException("Only completed operations can be deleted.");

            var age = DateTime.UtcNow - op.Date;
            if (age.TotalDays <= 30)
                throw new InvalidOperationException("Operation must have been completed more than 30 days ago to be deleted.");

            _repo.Remove(id);
        }
    }
}
