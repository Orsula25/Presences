using Microsoft.Data.SqlClient;
using Presence.Common.Repositories;
using PresencesDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PresencesDAL.ServicesDal
{
    public class ProfessoService : IProfessorRepository<Professor>
    {
        private readonly SqlConnection _connection;
        public int Create(Professor entity)
        {
            using (SqlCommand command = _connection.CreateCommand())
            {
                try
                {
                    command.CommandText
                }
            }
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Professor> Get()
        {
            throw new NotImplementedException();
        }

        public Professor Get(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(int id, Professor entity)
        {
            throw new NotImplementedException();
        }
    }
}
