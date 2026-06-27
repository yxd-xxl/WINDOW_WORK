using System.Data;

namespace SchoolSystem.Interfaces
{
    public interface ICourseInstanceDao
    {
        DataTable GetAll();
        DataTable GetBySemester(string semester);
        DataRow GetById(int id);
        int Insert(int courseId, int teacherId, string semester, string timeSlot, string location);
        void Update(int id, int courseId, int teacherId, string semester, string timeSlot, string location);
        void Delete(int id);
    }
}
