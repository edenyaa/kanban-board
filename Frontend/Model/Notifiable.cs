using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Frontend.Model
{
   internal class Notifiable:NotifiableBase
    {
        public ServiceController controller;
        public Notifiable(ServiceController controller) { 
            this.controller = controller;
        }
    }
}
