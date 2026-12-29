using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseWinform.EventsArgs
{
    /// <summary>
    /// Contenant pour les transferts de la correspondance entre les différents
    /// objet
    /// </summary>
    public class CorrespondanceEventArgs : EventArgs
    {
        private dynamic TypeCorrespondance { get; set; }
        private dynamic Message { get; set; }
        private dynamic? ValeurComplementaire { get; set; }  


        public CorrespondanceEventArgs(
            dynamic typeCorrespondance,
            dynamic message,
            dynamic? valeurComplementaire = null
        )
        {
            TypeCorrespondance = typeCorrespondance;
            Message = message;
            ValeurComplementaire = valeurComplementaire;
        }

        public bool TypeCorrespondanceEstType<T>() { return typeof(T) == GetTypeCorrespondance(); }

        public T GetTypeCorrespondance<T>() { return this.TypeCorrespondance; }
        
        public T GetMessage<T>() { return this.Message; }

        public T? GetValeurComplementaire<T>() { return this.ValeurComplementaire; }

        private Type? GetTypeCorrespondance() => (TypeCorrespondance is null) ? null : ((object)TypeCorrespondance).GetType();
    }
}
