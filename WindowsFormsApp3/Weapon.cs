using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp3
{
    abstract internal class Weapon : Items
    {
        protected int _damage;
        protected int _critChance;
        protected int _critDamage;
        protected int _durability;
        protected string _attackType;


    }
}
