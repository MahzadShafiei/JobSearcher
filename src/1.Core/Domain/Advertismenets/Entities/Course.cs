using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zamin.Core.Domain.Entities;

namespace JobSearcher.Core.Domain.Advertismenets.Entities
{
    public class Course: Entity<int>
    {
        public string Name { get; private set; }
        public int Length { get; private set; }
        public DateTime From { get; private set; }
        public DateTime To { get; private set; }
    }
}
