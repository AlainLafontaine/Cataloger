using BaseWinform.Composantes;
using BaseWinform.Entites;
using BaseWinform.EventsArgs;
using BaseWinform.Interfaces;
using BaseWinform.Utilitaires;
using DevExpress.Utils;
using Zzz.App.Core;

namespace BaseWinform.Presenters
{
    public class BasePresenter
    {
        public Action<WinformActionMessage>? transmettreWinformActionMessage = null;
    }

    /// <summary>
    /// Fonctionnalité de commune aux Presenter
    /// </summary>
    /// <typeparam name="I"></typeparam> Le type de la composante
    public class BasePresenter<I> : BasePresenter, IAddAndRemoveChildPresenter, IChildPresenterDataShared, IUrlPresenter, IDirtyPresenter, IBasePresenter<I> where I : IBaseComposante
    {
        /// <summary>
        /// Responsable de transmettre des messages suite à une action de 
        /// navigation
        /// </summary>

        public event EnvoyerCorrespondanceHandler? envoyerCorrespondance = null;

        /// <summary>
        /// Référence sur la composante (usercontrol Winform) associé à ce Presenter
        /// </summary>
        public I? Composante { get; private set; }

        public bool Initialise { get; private set; } = false;

        public string Url { get; set; } = string.Empty;

        public bool IsDirty { get; set; } = false;

        /// <summary>
        /// Référence sur les données transférées à ce Presenter
        /// </summary>
        public ITransfertData? TransfertData { get; set; } = null;
        public ITransfertData? RetourneData { get; set; } = null;

        /// <summary>
        /// Liste des paramètres extrait de l'url du Presenter
        /// </summary>
        public List<ParametrePresenterURL> Parametres { get; set; } = [];

        public IChildPresenterDataShared ChildPresenterDataShared { get => this; }

        /// <summary>
        /// Contient les Presenter enfants associées à ce Presenter
        /// Key: Le nom de la composante enfant
        /// value: Référence sur la composante enfant à l'aide de l'interface IChildPresenter
        /// </summary>
        protected Dictionary<string, IChildPresenter> childPresenters = [];

        private readonly Dictionary<string, object> childPresenterDataShared = [];

        /// <summary>
        /// Représente le Presenter de base.
        /// </summary>
        /// <param name="composante"></param> Reçoit une référence sur le usercontrol de Winform
        public BasePresenter(I composante) 
        { 
            this.Composante = composante;
            ((IBaseComposante)this.Composante).InitComposante2 += this.InitPresenter;
            ((IBaseComposante)this.Composante).InitChildComposante += this.InitChildPresenter;
            ((IBaseComposante)this.Composante).FinaliseInitChildComposante += this.FinaliseInitChildComposante;
            

            if (typeof(IInitObtenirPresenter).IsAssignableFrom(this.Composante.GetType()))
            {
                ((IInitObtenirPresenter)this.Composante).ObtenirBasePresenter += this.ObtenirBasePresenter;
            }
        }

        public void InjectionDonneesNavigation(
            List<ParametrePresenterURL> parametres,
            ITransfertData? transfertData
        )
        {
            Parametres = parametres;
            TransfertData = transfertData;
        }

        public void InjectionRetourDonneesNavigationPrecedente(ITransfertData? retourneData)
        {
            RetourneData = retourneData;
        }

        /// <summary>
        /// Demande l'initialisation de la composante associé à ce Presenter
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public virtual void InitPresenter(object? sender, EventArgs? e)
        {
            Initialise = true;
        }

        public void InitChildPresenter(object? sender, EventArgs? e)
        {
            // Transfert la demande aux Presenter enfant
            foreach (IChildPresenter item in childPresenters.Values)
            {
                // Initialisation du Presenter enfant 
                item.InitPresenter(sender, e);
            }
        }

        public void FinaliseInitChildComposante(object? sender, EventArgs? e)
        {
            // Transfert la demande aux Presenter enfant
            foreach (IChildPresenter item in childPresenters.Values)
            {
                // Initialisation du Presenter enfant 
                item.FinaliseInitChildComposante(sender, e);
            }
        }

        public virtual void ReleasePresenter()
        {
            (Composante as BaseComposante)!.CleanupDirtyTracking();

            foreach (IChildPresenter child in childPresenters.Values)
            {
                child.ReleasePresenter();
            }
            childPresenters.Clear();

            Composante = default;
        }

        public virtual void RestorePresenter(bool backToTheFuturActif) {
            foreach (IChildPresenter child in childPresenters.Values)
            {
                child.RestorePresenter(backToTheFuturActif);
            }
        }

        /// <summary>
        /// Affiche un message suite à une action
        /// </summary>
        /// <param name="msg"></param>
        public void AfficherMsg(WinformActionMessage msg)
        {
            transmettreWinformActionMessage?.Invoke(msg);
        }

        public void AfficherMsg(string msg, ConstantesNoyau.ActionMsgType msgType = ConstantesNoyau.ActionMsgType.success)
        {
            WinformActionMessage message = new(msg)
            {
                type = msgType
            };
            AfficherMsg(message);
        }

        public void AcceptChanges() => RemiseAZeroIsDirty();

        public void RemiseAZeroIsDirty()
        {
            IsDirty = false;
            Composante?.RemiseAZeroIsDirty();
        }

        public void ObtenirBasePresenter(object? sender, EventArgs e)
        {
            ((BasePresenterEventArgs)e).BasePresenter = this;
        }

        /// <summary>
        /// Ajoute un Presenter enfant de ce Presenter actif (la composante affiché par l'application)
        /// </summary>
        /// <param name="childPresenter"></param>
        public void Ajout(IChildPresenter childPresenter) => childPresenters.Add(childPresenter.GetType().Name, childPresenter);

        /// <summary>
        /// Retire un Presenter enfant de ce Presenter
        /// </summary>
        /// <param name="childPresenter"></param>
        public void Retire(IChildPresenter childPresenter)
        {
            childPresenters.Remove(childPresenter.GetType().Name);
        }

        public T? Obtenir<T>(string id)
        {
            childPresenterDataShared.TryGetValue(id, out object? data);
            return data != null ? (T)data : default;
        }

        public void Deposer<T>(string id, T t)
        {
            Guard.ArgumentNotNull(t, nameof(t));
            childPresenterDataShared[id] = (object)t!;
        }

        /// <summary>
        /// Demande de mettre à jour l'état des contôles de la composante
        /// Cette méthode est appellé en background lorsque l'application 
        /// n'est pas occupé
        /// </summary>
        public virtual void MajEtatControl()
        {
            // Transfert la demande aux Presenter enfant
            foreach (IChildPresenter item in childPresenters.Values)
            {
                if (item.Initialise)
                {
                    // Demande de mettre à jour l'état des contôles de la composante enfant
                    item.MajEtatControl();
                }
            }
        }

        public dynamic? ObtenirParametre<T>(string nomParametre)
        {
            ParametrePresenterURL? param = Parametres.Find(x => x.Nom.Equals(nomParametre, StringComparison.CurrentCultureIgnoreCase));
            dynamic? retour = null;

            if (param != null)
            {
                retour = typeof(T).Name switch
                {
                    "Int64" => long.Parse(param?.Valeur ?? ""),
                    "Double" => Double.Parse(param?.Valeur ?? ""),
                    "String" => param?.Valeur ?? null,
                    "Boolean" => Boolean.Parse(param?.Valeur ?? "false"),
                    _ => throw new NotImplementedException(),
                };
            }

            return retour;
        }

        public IEnumerable<IChildPresenter> ObtenirChildPresenterIterateur()
        {
            return [.. childPresenters.Values];
        }

        public void TransmettreCorrespondance(object sender, CorrespondanceEventArgs e)
        {
            envoyerCorrespondance -= ((IChildPresenter)sender).RecevoirCorrespondance;
            envoyerCorrespondance?.Invoke(sender, e);
            envoyerCorrespondance += ((IChildPresenter)sender).RecevoirCorrespondance;
        }

        public bool ChildPresenterIsDisty(object composante)
        {
            if (Composante == null) return false;

            dynamic ctrl = Composante as dynamic;
            return ctrl.ChildPresenterIsDisty(composante);
        }

        public IEnumerable<string> ObtenirListControlIsDirty() => ((dynamic)Composante!).ObtenirListControlIsDirty();

        /// <summary>
        /// Retour une composante enfant
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        protected T ChildPresenter<T>() => (T)childPresenters[typeof(T).Name];
    }
}
