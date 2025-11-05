using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace TRPO7
{
    public class Kolvo : INotifyPropertyChanged
    {
        private int _kolvoUser = 0;
        private int _kolvoPacient = 0;

        public int KolvoUser
        {
            get => _kolvoUser;
            set
            {
                _kolvoUser = value;
                OnPropertyChanged();
            }
        }

        public int KolvoPacient
        {
            get => _kolvoPacient;
            set
            {
                _kolvoPacient = value;
                OnPropertyChanged();
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
