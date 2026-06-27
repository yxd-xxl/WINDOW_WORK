using System.Data;

namespace SchoolSystem.Interfaces
{
    public interface IClassDao
    {
        DataTable GetAll();
        DataTable GetByMajorId(int majorId);
        int Insert(string name, int majorId);
        void Update(int id, string name, int majorId);
        void Delete(int id);
    }
}
