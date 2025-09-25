using Ikea.DAl.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ikea.DAl.Reposatries.DepartmentRepo
{
    public class DepartmentReposatery:IDepartmentReposatory
    {
        private readonly ApplicationDbContext _context;
        public DepartmentReposatery(ApplicationDbContext context)
        {
            _context = context;
        }

        public int add(Department department)
        {
            _context.Departments.Add(department);
            return _context.SaveChanges();
        }

        public int delete(int id)
        {
            var department = _context.Departments.Find(id);
            _context.Departments.Remove(department);
            return _context.SaveChanges();

        }

        public IEnumerable<Department> GetAll(bool withtracking = false)
        {
            if (withtracking)
                return _context.Departments.ToList();
            else
                return _context.Departments.AsNoTracking();

        }

        public Department GetById(int id)
        {
            var department = _context.Departments.Find(id);
            return department;
        }

        public int update(Department department)
        {
            _context.Departments.Update(department);
            return _context.SaveChanges();
        }
    }
}
