using System;

/**
 * @summary Domain entity representing a mining Operation.
 * @author Jose Manuel Pariona Lucas (U202119257)
 */
namespace MingCompany.Domain
{
    public class Operation
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public OperationType Type { get; set; }
        public DateTime Date { get; set; }
        public bool Status { get; set; } // true = active, false = inactive
        public bool Completed { get; set; } // indicates if operation was completed
    }
}
