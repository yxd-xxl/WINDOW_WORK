using System.Data;
using SchoolSystem.Interfaces;

namespace SchoolSystem.DAL
{
    public class MajorDao : IMajorDao
    {
        private readonly IDbHelper _db;

        public MajorDao(IDbHelper db)
        {
            _db = db;
        }

        public DataTable GetAll()
        {
            return _db.ExecuteQuery("SELECT Id, Name FROM Majors ORDER BY Id");
        }
    }
}
