using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseWinform.EventsArgs
{
    public class BackToTheFuturEventArgs : EventArgs
    {
        public Type? TypeDelaComposante { get; set; } = null;
    }
}
