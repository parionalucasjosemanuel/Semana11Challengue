using System;

/**
 * @summary Data Transfer Object used by the API to create/list operations.
 * @author Jose Manuel Pariona Lucas (U202119257)
 */
namespace MingCompany.Application
{
    public class OperationDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Type { get; set; } = "Other";
        public DateTime Date { get; set; }
        public bool Status { get; set; }
        public bool Completed { get; set; }
    }
}
