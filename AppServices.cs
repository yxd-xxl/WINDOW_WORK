using System.Configuration;
using SchoolSystem.DAL;
using SchoolSystem.Interfaces;

namespace SchoolSystem
{
    public class AppServices
    {
        public IDbHelper DbHelper { get; }
        public IStudentDao StudentDao { get; }
        public ITeacherDao TeacherDao { get; }
        public IAdminDao AdminDao { get; }
        public IMajorDao MajorDao { get; }
        public IClassDao ClassDao { get; }
        public ICourseDao CourseDao { get; }
        public ICourseInstanceDao CourseInstanceDao { get; }
        public IEnrollmentDao EnrollmentDao { get; }

        public AppServices()
        {
            var connStr = ConfigurationManager.ConnectionStrings["SchoolDB"].ConnectionString;
            DbHelper = new DbHelper(connStr);
            StudentDao = new StudentDao(DbHelper);
            TeacherDao = new TeacherDao(DbHelper);
            AdminDao = new AdminDao(DbHelper);
            MajorDao = new MajorDao(DbHelper);
            ClassDao = new ClassDao(DbHelper);
            CourseDao = new CourseDao(DbHelper);
            CourseInstanceDao = new CourseInstanceDao(DbHelper);
            EnrollmentDao = new EnrollmentDao(DbHelper);
        }
    }
}
