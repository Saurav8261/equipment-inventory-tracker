namespace EquipmentTracker.Models
{
    public class Equipment
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = "Idle"; // Idle, Running, Maintenance, Fault
        public DateTime LastMaintenance { get; set; } = DateTime.UtcNow;
    }
}
