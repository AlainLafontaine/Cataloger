using BaseWinform.Controls;
using BaseWinform.EventsArgs;
using BaseWinform.Interfaces;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using System.ComponentModel;
using System.Reflection;
using System.Text;


namespace BaseWinform.Composantes
{
    public partial class BaseComposante : NavigationCtrl, IBaseComposante
    {
        static public Dictionary<string, Type> childPresenters = [];

        public static bool HasEventHandler(Control control, string eventName)
        {
            // Accède à la propriété interne "Events"
            PropertyInfo? eventsProperty = typeof(Control)
                .GetProperty("Events", BindingFlags.NonPublic | BindingFlags.Instance);

            EventHandlerList? eventHandlerList =
                (EventHandlerList?)eventsProperty?.GetValue(control) ?? null;

            // Récupère la clé interne de l'événement
            var eventKeyField = typeof(Control)
                .GetField("Event" + eventName,
                    BindingFlags.Static | BindingFlags.NonPublic);

            if (eventKeyField == null)
                return false;

            object? eventKey = eventKeyField.GetValue(null);

            return eventKey != null ? eventHandlerList?[eventKey] != null : false;
        }

        // Pour l'initialisation et libération de la composante par le presenter
        public event EventHandler? InitComposante2;
        public event EventHandler? InitChildComposante;
        public event EventHandler? FinaliseInitChildComposante;

        // Permet d'obtenir le BasePresenter
        // Est utilisé lorsque l'on ajoute un ChildComposante dans le BaseComposante
        // Va permetre de configurer correctement le ChildPresente du ChildComposante
        public event EventHandler? ObtenirBasePresenter;

        private Dictionary<string, (Control ctrl, object handler, object? value, bool isDirty, object? childComposante)> saveValueOfBaseEdit = [];

        public BaseComposante()
        {
            InitializeComponent();
        }

        public virtual void MajEtatControl() { }

        public void RemiseAZeroIsDirty()
        {
            BasePresenterEventArgs args = new BasePresenterEventArgs();

            ObtenirBasePresenter?.Invoke(this, args);
            if (args.BasePresenter != null)
            {
                IDirtyPresenter dirtyPresenter = (IDirtyPresenter)args.BasePresenter;

                dirtyPresenter.IsDirty = false;
            }

            // Sauvegarde la valeur courant pour fin de comparaison
            foreach (string key in saveValueOfBaseEdit.Keys)
            {
                if (BaseEditIgnoreIsDirtyHelper.GetIgnoreIsDirty(key)) continue;

                Control ctrl = saveValueOfBaseEdit[key].ctrl;

                if (ctrl is BaseEdit be)
                {
                    saveValueOfBaseEdit[key] = new (
                        saveValueOfBaseEdit[key].ctrl,
                        saveValueOfBaseEdit[key].handler, 
                        be.EditValue, 
                        false, 
                        saveValueOfBaseEdit[key].childComposante
                    );

                    // Quelques éditeurs exposent IsModified en lecture seule.
                    // Astuce : forcer une validation/commit du value cycle.
                    be.DoValidate();
                }
                else if (ctrl is CheckedListBoxControl clbc)
                {
                    saveValueOfBaseEdit[key] = new
                    (
                        saveValueOfBaseEdit[key].ctrl,
                        saveValueOfBaseEdit[key].handler,
                        ((BaseControlCollection)Controls).ObtenirCheckedListBoxControlValeur(clbc),
                        false,
                        saveValueOfBaseEdit[key].childComposante
                    );
                }
                else if (ctrl is ListBoxControl lbox)
                {
                    saveValueOfBaseEdit[key] = new
                    (
                        saveValueOfBaseEdit[key].ctrl,
                        saveValueOfBaseEdit[key].handler,
                        lbox.SelectedIndex.ToString(),
                        false,
                        saveValueOfBaseEdit[key].childComposante
                    );
                }
            }
        }

        public void CleanupDirtyTracking()
        {
            foreach (string key in saveValueOfBaseEdit.Keys)
            {
                Control ctrl = saveValueOfBaseEdit[key].ctrl;

                if (ctrl is BaseEdit be)
                {
                    be.EditValueChanged -= (EventHandler)saveValueOfBaseEdit[key].handler;
                }

                if (ctrl is CheckedListBoxControl clbc)
                {
                    clbc.ItemCheck -= (DevExpress.XtraEditors.Controls.ItemCheckEventHandler)saveValueOfBaseEdit[key].handler;
                }

                if (ctrl is ListBoxControl lbox)
                {
                    lbox.SelectedIndexChanged -= (EventHandler)saveValueOfBaseEdit[key].handler;
                }
            }

            saveValueOfBaseEdit.Clear();
        }

        public bool ChildPresenterIsDisty(object composante)
        {
            bool isDirty = false;  

            foreach (string key in saveValueOfBaseEdit.Keys)
            {
                (Control ctrl, object handler, object? value, bool isDirty, object? childComposante) value = saveValueOfBaseEdit[key];

                if (composante == value.childComposante && value.isDirty)
                {
                    isDirty = true;
                    break;
                }
            }

            return isDirty;
        }

        public IEnumerable<string> ObtenirListControlIsDirty()
        {
            List<string> controlsIsDirty = new();

            foreach (string key in saveValueOfBaseEdit.Keys)
            {
                (Control ctrl, object handler, object? value, bool isDirty, object? childComposante) value = saveValueOfBaseEdit[key];

                if (value.isDirty)
                {
                    controlsIsDirty.Add(value.ctrl.Name);
                }
            }

            return controlsIsDirty;
        }

        // Méthode publique pour "revalider" l'état après un Save
        public void AcceptChanges() =>  RemiseAZeroIsDirty();

/* Alain
        public dynamic? ObtenirParametre<T>(string nomParametre)
        {
            ParametrePresenterURL? param = ParametresAlain.Find(x => x.Nom.ToUpper() == nomParametre.ToUpper());
            dynamic? retour = null;

            if (param != null)
            {
                switch (typeof(T).Name)
                {
                    case "Int64":
                        retour = long.Parse(param?.Valeur ?? "");
                        break;

                    case "Double":
                        retour = Double.Parse(param?.Valeur ?? "");
                        break;

                    case "String":
                        retour = param?.Valeur ?? null;
                        break;

                    case "Boolean":
                        retour = Boolean.Parse(param?.Valeur ?? "false");
                        break;

                    default:
                        throw new NotImplementedException();
                }
            }

            return retour;
        }
*/
        // Injecte notre collection
        protected override ControlCollection CreateControlsInstance() => 
            new BaseControlCollection(this, saveValueOfBaseEdit, this.SetDirty);

        protected void RestoreChildComposante(ChildComposante childComposante)
        {
            ((BaseControlCollection)Controls).Restore(childComposante);
        }

        protected bool GetDirty()
        {
            BasePresenterEventArgs args = new BasePresenterEventArgs();
            IDirtyPresenter? dirtyPresenter = null;

            ObtenirBasePresenter?.Invoke(this, args);
            if (args.BasePresenter != null)
            {
                dirtyPresenter = (IDirtyPresenter)args.BasePresenter;
            }

            return dirtyPresenter?.IsDirty ?? false;
        }


        protected void SetDirty(bool isDirty)
        {
            BasePresenterEventArgs args = new BasePresenterEventArgs();

            ObtenirBasePresenter?.Invoke(this, args);
            if (args.BasePresenter != null)
            {
                IDirtyPresenter dirtyPresenter = (IDirtyPresenter)args.BasePresenter;

                dirtyPresenter.IsDirty = isDirty;
            }
        }

        private void BaseComposante_Load(object sender, EventArgs e)
        {
            // Initialisation de la composante
            InitChildComposante?.Invoke(sender, e);
            InitComposante2?.Invoke(sender, e);
            FinaliseInitChildComposante?.Invoke(sender, e);
        }

        private IEnumerable<BaseEdit> GetAllEditors(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is BaseEdit be) yield return be;
                
                if (c.HasChildren)
                {
                    foreach (var child in GetAllEditors(c))
                        yield return child;
                }
            }
        }

        // La collection personnalisée
        protected class BaseControlCollection : ControlCollection
        {
            private BaseComposante OwnerCompo => (BaseComposante)Owner;
            Dictionary<string, (Control ctrl, object handler, object? value, bool isDirty, object? childComposante)> saveValueOfBaseEdit;
            Action<bool> SetDirty;

            public BaseControlCollection(
                Control owner,
                Dictionary<string, (Control, object, object?, bool, object?)> saveValueOfBaseEdit,
                Action<bool> SetDirty
            ) : base(owner) 
            { 
                this.saveValueOfBaseEdit = saveValueOfBaseEdit; 
                this.SetDirty = SetDirty;
            }

            public override void Add(Control? value)
            {
                if (value == null) return;
                
                if (!OwnerCompo.IsDesignMode())
                {
                    if (value is ChildComposante)
                    {
                        CreerChildPresenter((ChildComposante)value);
                    }
                    else
                    {
                        List<ChildComposante> childComposantes = OwnerCompo.GetAllCtrlOfType<ChildComposante>(value);

                        foreach (ChildComposante ctrl in childComposantes)
                        {
                            CreerChildPresenter(ctrl);
                        }
                    }
                }

                if (value is not ChildComposante)
                {
                    Action<Control>? dirtyTracking = null;

                    dirtyTracking = ctrl =>
                    {
                        List<Control> ctrls = OwnerCompo.GetAllCtrlOfType<Control>(ctrl);

                        foreach (Control c in ctrls)
                        {
                            dirtyTracking!(c);
                        }

                        SetDirtyTracking(ctrl);
                    };

                    dirtyTracking(value);
                }

                base.Add(value);
            }

            public override void Remove(Control? value)
            {
                base.Remove(value);
            }

            public void Restore(Control? value)
            {
                base.Add(value);
            }

            public string ObtenirCheckedListBoxControlValeur(CheckedListBoxControl clbc)
            {
                StringBuilder sb = new StringBuilder("");

                for (int index = 0; index < clbc.ItemCount; index++)
                {
                    CheckedListBoxItem item = clbc.Items[index];

                    if (index != 0) sb.Append(";");
                    sb.Append($"{index},{(item.CheckState == CheckState.Checked ? 1 : 0)}");
                }

                return sb.ToString();
            }


            private Type? ObtenirChildPresenter(ChildComposante childComposante )
            {
                Type type = childComposante.GetType();
                var baseInterfaces = type.BaseType?.GetInterfaces() ?? Array.Empty<Type>();

                Type? childPresenter = type.GetInterfaces()
                                                .Except(baseInterfaces)
                                                .Where(i => !i.IsGenericType && i != typeof(IChildComposante))
                                                .ToList().Find(type => typeof(IChildComposante).IsAssignableFrom(type));

                return childPresenter;
            }

            private void CreerChildPresenter(ChildComposante ctrl)
            {
                Type? interfaceChildComposante = ObtenirChildPresenter(ctrl);

                if (interfaceChildComposante is not null)
                {
                    List<Control> ctrls = OwnerCompo.GetAllCtrlOfType<Control>(ctrl);

                    foreach (Control c in ctrls)
                    {
                        SetDirtyTracking(c);
                    }

                    BasePresenterEventArgs args = new BasePresenterEventArgs();
                    Type typeChildPresenter = childPresenters[interfaceChildComposante.Name];

                    OwnerCompo.ObtenirBasePresenter?.Invoke(this, args);

                    if (args.BasePresenter is not null)
                    {
                        IAddAndRemoveChildPresenter presenter = (IAddAndRemoveChildPresenter)args.BasePresenter;
                        IChildPresenter childPresenter = (IChildPresenter)Factory!.Create(typeChildPresenter);

                        childPresenter.InjectionComposante(ctrl, args.BasePresenter);
                        presenter.Ajout(childPresenter);
                        ((IBasePresenter)presenter).envoyerCorrespondance += childPresenter.RecevoirCorrespondance;

                        childPresenter.InitPresenter(this, null);
                    }
                }
            }

            private void SetDirtyTracking(Control ctrl)
            {
                if (saveValueOfBaseEdit.ContainsKey(ctrl.Name)) return;

                if (ctrl is BaseEdit be)
                {
                    if (BaseEditIgnoreIsDirtyHelper.GetIgnoreIsDirty(be.Name)) return;

                    EventHandler handler = (s, e) =>
                    {
                        if (s is null) return;
                        string name = ((Control)s).Name;

                        if (!BaseEditIgnoreIsDirtyHelper.GetIgnoreIsDirty(name))
                        {
                            if (saveValueOfBaseEdit.TryGetValue(name, out (Control control, object handler, object? ctrlValue, bool isDirty, object? childComposante) value))
                            {
                                bool utiliseMask = be.Properties is RepositoryItem repositoryItem && SupportsMaskSettings(repositoryItem) && UtiliseMaskSettings(be);

                                saveValueOfBaseEdit[name] =
                                (
                                    value.control,
                                    value.handler,
                                    value.ctrlValue,
                                    (utiliseMask ? (be.Text ?? "") : (be.EditValue ?? "")).ToString() != (value.ctrlValue ?? "").ToString(),
                                    value.childComposante
                                );
                            }

                            (Control control, object handler, object? ctrlValue, bool isDirty, object? childComposante) verification = saveValueOfBaseEdit.Values.FirstOrDefault(((Control control, object handler, object ? ctrlValue, bool isDirty, object? childComposante) x) => x.isDirty == true);
                            SetDirty(verification.isDirty);
                        }
                    };

                    // Sauvegarde la valeur courant pour fin de comparaison
                    be.EditValueChanged += handler;
                    saveValueOfBaseEdit.Add(be.Name, (ctrl, handler, be.EditValue, false, ObtenirChildComposante(be)));
                }

                if (ctrl is CheckedListBoxControl clbc)
                {
                    if (BaseEditIgnoreIsDirtyHelper.GetIgnoreIsDirty(ctrl.Name)) return;

                    DevExpress.XtraEditors.Controls.ItemCheckEventHandler handler = (s,  e) =>
                    {
                        string name = ((Control)s).Name;

                        if (!BaseEditIgnoreIsDirtyHelper.GetIgnoreIsDirty(name))
                        {
                            if (saveValueOfBaseEdit.TryGetValue(name, out (Control control, object handler, object? ctrlValue, bool isDirty, object? childComposante) value))
                            {
                                saveValueOfBaseEdit[name] =
                                (
                                    value.control,
                                    value.handler,
                                    value.ctrlValue,
                                    ObtenirCheckedListBoxControlValeur((CheckedListBoxControl)s) != value.ctrlValue!.ToString(),
                                    value.childComposante
                                );
                            }

                            (Control control, object handler, object? ctrlValue, bool isDirty, object? childComposante) verification = saveValueOfBaseEdit.Values.FirstOrDefault(((Control control, object handler, object? ctrlValue, bool isDirty, object? childComposante) x) => x.isDirty == true);
                            SetDirty(verification.isDirty);
                        }
                    };

                    clbc.ItemCheck += handler;
                    saveValueOfBaseEdit.Add(ctrl.Name, (ctrl, handler, ObtenirCheckedListBoxControlValeur(clbc), false, ObtenirChildComposante(ctrl)));
                }

                if (ctrl is ListBoxControl lbox)
                {
                    if (BaseEditIgnoreIsDirtyHelper.GetIgnoreIsDirty(lbox.Name)) return;

                    EventHandler handler = (s, e) =>
                    {
                        ListBoxControl listbox = (ListBoxControl)s!;
                        string name = listbox.Name;
                        
                        if (!BaseEditIgnoreIsDirtyHelper.GetIgnoreIsDirty(name))
                        {
                            if (saveValueOfBaseEdit.TryGetValue(name, out (Control control, object handler, object? ctrlValue, bool isDirty, object? childComposante) value))
                            {
                                saveValueOfBaseEdit[name] =
                                (
                                    value.control,
                                    value.handler,
                                    value.ctrlValue,
                                    listbox.SelectedIndex.ToString() != value.ctrlValue!.ToString(),
                                    value.childComposante
                                );
                            }

                            (Control control, object handler, object? ctrlValue, bool isDirty, object? childComposante) verification = saveValueOfBaseEdit.Values.FirstOrDefault(((Control control, object handler, object? ctrlValue, bool isDirty, object? childComposante) x) => x.isDirty == true);
                            SetDirty(verification.isDirty);
                        }
                    };

                    lbox.SelectedIndexChanged += handler;
                    saveValueOfBaseEdit.Add(ctrl.Name, (ctrl, handler, lbox.SelectedIndex.ToString(), false, ObtenirChildComposante(ctrl)));
                }
            }

            private void BaseControlCollection_SelectedIndexChanged(object? sender, EventArgs e)
            {
                throw new NotImplementedException();
            }

            private bool SupportsMaskSettings(RepositoryItem repositoryItem)
            {
                return repositoryItem.GetType().GetProperty("MaskSettings") != null;
            }

            private bool UtiliseMaskSettings(BaseEdit be)
            {
                return (be.Properties is RepositoryItemTextEdit test01)           ? test01.MaskSettings.MaskManagerType != null :
                       (be.Properties is RepositoryItemButtonEdit test02)         ? test02.MaskSettings.MaskManagerType != null :
                       (be.Properties is RepositoryItemCalcEdit test03)           ? test03.MaskSettings.MaskManagerType != null :
                       (be.Properties is RepositoryItemSpinEdit test04)           ? test04.MaskSettings.MaskManagerType != null :
                       (be.Properties is RepositoryItemDateEdit test05)           ? test05.MaskSettings.MaskManagerType != null :
                       (be.Properties is RepositoryItemTimeEdit test06)           ? test06.MaskSettings.MaskManagerType != null :
                       (be.Properties is RepositoryItemComboBox test07)           ? test07.MaskSettings.MaskManagerType != null :
                       (be.Properties is RepositoryItemImageComboBox test08)      ? test08.MaskSettings.MaskManagerType != null :
                       (be.Properties is RepositoryItemMRUEdit test09)            ? test09.MaskSettings.MaskManagerType != null :
                       (be.Properties is RepositoryItemMemoExEdit test10)         ? test10.MaskSettings.MaskManagerType != null :
                       (be.Properties is RepositoryItemHyperLinkEdit test11)      ? test11.MaskSettings.MaskManagerType != null :
                       (be.Properties is RepositoryItemPopupContainerEdit test12) ? test12.MaskSettings.MaskManagerType != null : false;
            }

            private ChildComposante? ObtenirChildComposante(Control ctrl)
            {
                Control? parent = ctrl;

                while (parent != null)
                {
                    if (parent is ChildComposante)
                    {
                        break;
                    }
                    parent = parent.Parent;
                }

                return (ChildComposante?)(parent ?? default(ChildComposante));
            }
        }
    }
}
