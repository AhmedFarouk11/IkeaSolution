using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ikea.DAl.Reposatries.DepartmentRepo
{
    public interface IDepartmentReposatory
    {
        public IEnumerable<Department> GetAll(bool withtracking = false);
        public Department GetById(int id);

        public int add(Department department);
        public int update(Department department);
        public int delete(int id);
    }
}
