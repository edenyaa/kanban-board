using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Frontend.Model
{
    internal abstract class NotifiableBase : INotifyPropertyChanged
    {
        // Event to notify subscribers when a property changes
        public event PropertyChangedEventHandler? PropertyChanged;

        // Method to invoke the PropertyChanged event
        protected void NotifyPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
