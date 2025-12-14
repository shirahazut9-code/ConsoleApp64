using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp64
{
    internal class Dog:Pet
    {
        private bool isguard;
        private bool istrained;

        public Dog(int id, string name, string bread, string min, bool mehusan, bool isguard, bool istrained) : base(id, name, bread, min, mehusan)
        {
            this.isguard = isguard;
            this.istrained = istrained;
        }

        public bool IsGuard() { return isguard; }

        public override string ToString()
        {
            return $"Dog: id={this.id}, name={this.name}, bread={this.bread}, min={this.min}, mehusan? {this.mehusan}, is traind?= {this.istrained}, is guard?={this.isguard}";
        }
    }


}

