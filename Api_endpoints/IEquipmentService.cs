using EquipmentTracker.Models;

namespace EquipmentTracker.Services
{
    public interface IEquipmentService
    {
        List<Equipment> GetAll();
        Equipment? GetById(int id);
        Equipment Add(Equipment equipment);
        Equipment? Update(int id, Equipment updated);
        bool Delete(int id);
    }
}
