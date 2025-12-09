using System;

namespace N5Challenge.Application.DTOs
{
    public class OperationMessage
    {
        public Guid Id { get; set; }
        public string NameOperation { get; set; } = string.Empty; // "modify", "request", "get"
    }
}
