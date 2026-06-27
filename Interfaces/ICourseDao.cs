using System.Data;

namespace SchoolSystem.Interfaces
{
    public interface ICourseDao
    {
        DataTable GetAll();
        DataRow GetById(int id);
        int Insert(string name, string type);
        void Update(int id, string name, string type);
        void Delete(int id);
        DataTable GetByType(string type);
    }
}
