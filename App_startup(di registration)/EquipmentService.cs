using EquipmentTracker.Models;

namespace EquipmentTracker.Services
{
    // Registered as a Singleton in Program.cs so the same in-memory list
    // persists across requests for the lifetime of the app.
    public class EquipmentService : IEquipmentService
    {
        private readonly List<Equipment> _equipmentList;
        private int _nextId;

        public EquipmentService()
        {
            _equipmentList = new List<Equipment>
            {
                new Equipment { Id = 1, Name = "Chamber A", Status = "Running", LastMaintenance = DateTime.UtcNow.AddDays(-10) },
                new Equipment { Id = 2, Name = "Chamber B", Status = "Idle", LastMaintenance = DateTime.UtcNow.AddDays(-30) },
                new Equipment { Id = 3, Name = "Chamber C", Status = "Maintenance", LastMaintenance = DateTime.UtcNow.AddDays(-2) },
            };
            _nextId = 4;
        }

        public List<Equipment> GetAll() => _equipmentList;

        public Equipment? GetById(int id) =>
            _equipmentList.FirstOrDefault(e => e.Id == id);

        public Equipment Add(Equipment equipment)
        {
            equipment.Id = _nextId++;
            _equipmentList.Add(equipment);
            return equipment;
        }

        public Equipment? Update(int id, Equipment updated)
        {
            var existing = GetById(id);
            if (existing is null) return null;

            existing.Name = updated.Name;
            existing.Status = updated.Status;
            return existing;
        }

        public bool Delete(int id)
        {
            var existing = GetById(id);
            if (existing is null) return false;

            _equipmentList.Remove(existing);
            return true;
        }
    }
}
