using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataLayer.Controllers;
using Microsoft.VisualBasic;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Client.Interfaces;

namespace IntroSE.Kanban.Backend.DataLayer.Objects
{
    internal class DataObj<T>
    {
        internal bool IsPersist;
        internal Controller<T> controller;
        internal DataObj(Controller<T>controller)
        {
            IsPersist = false;
            this.controller = controller;
        }
        /// <summary>
        /// Persists the object if it's not already persisted.
        /// </summary>
        /// <param name="obj">The object to persist.</param>
        internal void Persist(T obj)
        {
            if (IsPersist)
            {
                throw new Exception("Object is already persisted");
            }
            IsPersist = controller.Insert(obj);
        }
        /// <summary>
        /// Deletes the object if it's persisted.
        /// </summary>
        /// <param name="obj">The object to delete.</param>
        internal void Delete(T obj)
        {
            if (!IsPersist)
            {
                throw new Exception("Object is not persisted");
            }
            IsPersist = !controller.Delete(obj);
        }
    }
}
