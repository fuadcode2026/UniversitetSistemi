using DomainLayer.CourseGroup;
using RepositoryLayer.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Implementations
{
    public  class CourseGroupRepository : IRepository<CourseGroup>
    {
        private readonly List<CourseGroup> groups = new();
        private static int _nextId = 1;

        public void Add(CourseGroup entity)
        {
            entity.Id = _nextId; 
            _nextId++;
            groups.Add(entity);
        }

        public void Create(CourseGroup data)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            var group = GetById(id);
            if (group != null)
            {
                groups.Remove(group);
            }
        }



        public void Delete(T data)
        {
            {
                var group = GetById();
                if (group != null)
                {
                    groups.Remove(group);
                }
            }
        }



        public List<CourseGroup> GetAll()
        {
            throw new NotImplementedException();
        }

        public CourseGroup GetById(int id)
        {
            foreach (var group in groups)
            {
                if (group.Id == id)
                {
                    return group; // Tapdısa dərhal obyekti qaytarır və metod dayanır
                }
            }

            return null;
        }

        public void Update(CourseGroup data)
        {
            throw new NotImplementedException();
        }
    }
}
