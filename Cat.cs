using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp64
{
    internal class Cat : Pet
    {
        private bool toilet_trains;

        public Cat(int id, string name, string bread, string min, bool mehusan, bool toile_ttrains) : base(id, name, bread, min, mehusan)
        {
            this.toilet_trains = toilet_trains;
        }
        public bool IsMehusan() { return mehusan; }
        public override string ToString()
        {
            return $"Cat: id={this.id}, name={this.name}, bread={this.bread}, min={this.min}, mehusan? {this.mehusan}, is toilet traind?= {this.toilet_trains}";
        }
    }
}
         

    





