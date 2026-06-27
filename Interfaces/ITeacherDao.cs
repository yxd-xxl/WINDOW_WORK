using System.Data;

namespace SchoolSystem.Interfaces
{
    public interface ITeacherDao
    {
        DataTable GetAll();
        DataRow GetById(int id);
        bool Login(string teacherNo, string password);
        DataRow GetByTeacherNo(string teacherNo);
        int Insert(string teacherNo, string name, string password);
        void Update(int id, string teacherNo, string name, string password);
        void Delete(int id);
    }
}
