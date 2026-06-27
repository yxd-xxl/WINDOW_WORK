using System.Data;

namespace SchoolSystem.Interfaces
{
    public interface IEnrollmentDao
    {
        bool Enroll(int studentId, int courseInstanceId);
        DataTable GetByStudentId(int studentId);
        int CountByStudentId(int studentId);
        int CountByStudentIdAndType(int studentId, string courseType);
        void Delete(int id);
    }
}
