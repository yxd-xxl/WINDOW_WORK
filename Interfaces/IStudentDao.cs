using System.Data;

namespace SchoolSystem.Interfaces
{
    public interface IStudentDao
    {
        DataTable GetAll();
        DataRow GetById(int id);
        bool Login(string studentNo, string password);
        DataRow GetByStudentNo(string studentNo);
        int Insert(string studentNo, string name, string password, int classId);
        void Update(int id, string studentNo, string name, string password, int classId);
        void Delete(int id);
    }
}
