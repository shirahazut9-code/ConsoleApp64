using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp64
{
    internal class Pet
    {
        protected int id;
        protected string name;
        protected string bread;
        protected string min;
        protected bool mehusan;

        public Pet(int id, string name, string bread, string min, bool mehusan)
        {
            this.id = id;
            this.name = name;
            this.bread = bread;
            this.min = min;
            this.mehusan = mehusan;
        }
        public override string ToString()
        {
            return $"Pet: id={this.id}, name={this.name}, bread={this.bread}, min={this.min}, mehusan? {this.mehusan}";
        }
    }
}

