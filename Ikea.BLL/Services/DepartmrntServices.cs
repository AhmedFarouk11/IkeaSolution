using Ikea.DAl.Contexts;
using Ikea.DAl.Reposatries.DepartmentRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ikea.BLL.Services
{
    public class DepartmrntServices
    {
        private readonly IDepartmentReposatory _reposatery;
        public DepartmrntServices(IDepartmentReposatory reposatery)
        {
            _reposatery = reposatery;
        }
    }
}
