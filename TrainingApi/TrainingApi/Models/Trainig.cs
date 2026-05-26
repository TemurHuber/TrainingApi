using System;

namespace TrainingApi.Models;

public class Training
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Now;
    public TrainingStatus Status { get; set; } = TrainingStatus.Planned;
    public string Priority { get; set; } = "Normal";  // Low, Normal, High

    public void ChangeStatus(TrainingStatus newStatus)
    {
        Status = newStatus;
    }
}