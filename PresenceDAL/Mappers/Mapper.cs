using PresencesDAL.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PresencesDAL.Mappers
{
    internal static  class Mapper
    {
        public static Professor ToProfessor(this IDataRecord record)
        {
            if(record is null ) throw new ArgumentNullException(nameof(record));
            return new Professor()
            {
                ProfessorId = (int)record[nameof(Professor.ProfessorId)],
                FirstName = (string)record[nameof(Professor.FirstName)],
                LastName = (string)record[nameof(Professor.LastName)],
            };
        }


        public static Student ToStudent(this IDataRecord record)
        {
            if (record is null) throw new ArgumentNullException(nameof(record));
            return new Student()
            {
                StudentId = (int)record[nameof(Student.StudentId)],
                FirstName = (string)record[nameof(Student.FirstName)],
                LastName = (string)record[nameof(Student.LastName)],
            };
        }

        public static Register ToRegister(this IDataRecord record)
        {
            if (record is null) throw new ArgumentNullException(nameof(record));
            return new Register()
            {
                StudentId = (int)record[nameof(Register.StudentId)],
                PresenceDate = (DateTime)record[nameof(Register.PresenceDate)],
                StartTime = (DateTime)record[nameof(Register.StartTime)],
                EndTime = (DateTime)record[nameof(Register.EndTime)],
                Comment = (string)record[nameof(Register.Comment)],
            };
        }






    }
}
