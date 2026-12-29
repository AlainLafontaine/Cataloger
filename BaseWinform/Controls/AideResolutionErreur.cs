using BaseWinform.Controls;
using BaseWinform.EventsArgs;
using DevExpress.XtraEditors;
using DevExpress.XtraRichEdit.API.Native;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace BaseWinform.Controls
{
    public partial class AideResolutionErreur : BaseCtrl
    {
        // ----- Événements -----

        [Category("BaseWinform")]
        [Description("Notifie le parent d'afficher le ChildComposante dans la Composante.")]
        public event EventHandler<AfficheChildComposanteEventArgs>? OnAfficherChildComposante;

        [Category("BaseWinform")]
        [Description("Notifie le parent que la liste des erreurs a été traité.")]
        public event EventHandler? OnFermerAideResolutionErreur;

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Category("BaseWinform")]
        [Description("IterateurActif")]
        public bool IterateurActif { 
            get => iterateurActif; 
            set
            {
                iterateurActif = value;
                iterateurDataCtrl.Visible = value;
            }
        }

        public bool ErreursResolue { get => IndexProchaineErreur() == -1; }

        public bool PeutEtreFermer { 
            get
            {
/* Alain à supprimer après les tests
                bool aFermer = false;

                if (ErreursResolue && erreurActif != null && erreurActif.Ctrl is BaseEdit be)
                {
                    aFermer = !be.ContainsFocus;
                }

                return aFermer;
*/
                return ErreursResolue;
            } 
        }

        private IEnumerable<ResolutionErreurInfo>? erreurs;
        private ResolutionErreurInfo? erreurActif;

        private bool iterateurActif = true;

        private Control? actifCtrl;

        public AideResolutionErreur()
        {
            InitializeComponent();
        }

        public void AddErreurs(IEnumerable<ResolutionErreurInfo> erreurs)
        {
            iterateurDataCtrl.Clear();

            foreach (var erreur in this.erreurs ?? [])
            {
                if (erreur.Ctrl is Control ctrl)
                {
                    if (ctrl.GetType() == typeof(TextEdit))
                    {
                        ((TextEdit)ctrl).KeyUp -= Ctrl_KeyUp!;
                        ((TextEdit)ctrl).TextChanged -= Ctrl_TextChanged;
                    }
                    else if (ctrl.GetType() == typeof(MemoEdit))
                    {
                        ((MemoEdit)ctrl).KeyUp -= Ctrl_KeyUp!;
                        ((MemoEdit)ctrl).TextChanged -= Ctrl_TextChanged;

                    }
                    else if (ctrl.GetType() == typeof(LabelControl))
                    {
                        ((LabelControl)ctrl).TextChanged -= Ctrl_TextChanged;
                    }
                    else if (erreur.Ctrl is BaseEdit be)
                    {
                        be.EditValueChanged -= Ctrl_EditValueChanged!;
                    }

                    ctrl.Enter -= Ctrl_Enter!;
                    ctrl.Leave -= Ctrl_Leave!;
                    ctrl.Paint -= Ctrl_AfficheContourErreur!;
                }
            }

            foreach (var erreur in erreurs)
            {
                Control? ctrl = ObtenirControl(this.Parent!, erreur.NomControl);

                if (ctrl is null) throw new ArgumentNullException(nameof(erreur.NomControl));

                if (ctrl.GetType() == typeof(TextEdit))
                {
                    ((TextEdit)ctrl!).KeyUp += Ctrl_KeyUp!;
                    ((TextEdit)ctrl).TextChanged += Ctrl_TextChanged;
                }
                else if (ctrl.GetType() == typeof(MemoEdit))
                {
                    ((MemoEdit)ctrl).KeyUp += Ctrl_KeyUp!;
                    ((MemoEdit)ctrl).TextChanged += Ctrl_TextChanged;
                }
                else if (ctrl.GetType() == typeof(LabelControl))
                {
                    ((LabelControl)ctrl).TextChanged += Ctrl_TextChanged!;
                }
                else if (ctrl is BaseEdit be)
                {
                    be.EditValueChanged += Ctrl_EditValueChanged!;
                }
                else
                {
                    throw new NotImplementedException();
                }

                ctrl.Enter += Ctrl_Enter!;
                ctrl.Leave += Ctrl_Leave!;

                erreur.Ctrl = ctrl;
                iterateurDataCtrl.Add<ResolutionErreurInfo>(erreur, erreur.ErreurId);
            }

            this.erreurs = erreurs;
            lblValeurNbErreur.Text = this.erreurs.Count().ToString();
            iterateurDataCtrl.SelectedIndex = 0;
        }

        public void Clear()
        {
            erreurActif = null;
            actifCtrl = null;

            iterateurDataCtrl.Clear();

            if (erreurs != null)
            {
                foreach (var erreur in this.erreurs!)
                {
                    if (erreur.Ctrl is Control ctrl)
                    {
                        if (ctrl.GetType() == typeof(TextEdit))
                        {
                            ((TextEdit)ctrl).KeyUp -= Ctrl_KeyUp!;
                            ((TextEdit)ctrl).TextChanged -= Ctrl_TextChanged;
                        }
                        else if (ctrl.GetType() == typeof(MemoEdit))
                        {
                            ((MemoEdit)ctrl).KeyUp -= Ctrl_KeyUp!;
                            ((MemoEdit)ctrl).TextChanged -= Ctrl_TextChanged;
                        }
                        else if (ctrl.GetType() == typeof(LabelControl))
                        {
                            ((LabelControl)ctrl).TextChanged -= Ctrl_TextChanged!;
                        }
                        else if (ctrl is BaseEdit be)
                        {
                            be.EditValueChanged -= Ctrl_EditValueChanged!;
                        }

                        ctrl.Enter -= Ctrl_Enter!;
                        ctrl.Leave -= Ctrl_Leave!;
                        ctrl.Paint -= Ctrl_AfficheContourErreur!;
                    }
                }
            }

            erreurs = null;
        }

        public void FermerAideResolutionErreur()
        {
            OnFermerAideResolutionErreur?.Invoke(this, new EventArgs());
        }

        public Control? ObtenirControl(Control parent, string nom)
        {
            Control? control = null;

            foreach (Control c in parent.Controls)
            {
                if (this == c) continue;

                if (c.Name == nom) { control = c; break; }

                // Recherche dans ses controls
                Control? c2 = ObtenirControl(c, nom);
                if (c2 != null) { control = c2; break; }
            }

            return control;
        }

        private void iterateurDataCtrl_SelectedItemChanged(object sender, BaseWinform.EventsArgs.ItemChangedEventArgs e)
        {
            // Obtenir l'erreur et afficher la description de l'erreur
            var erreur = iterateurDataCtrl.ObtenirItem<ResolutionErreurInfo>(e.Index);

            if (actifCtrl is not null)
            {
                actifCtrl.Paint -= Ctrl_AfficheContourErreur!;
                actifCtrl.Refresh();
            }

            // Recherche le contrôle en erreur et guide l'utilisateur
            actifCtrl = erreur.Ctrl ?? (erreur.Ctrl = ObtenirControl(this.Parent!, erreur.NomControl)!);
            actifCtrl.Paint += Ctrl_AfficheContourErreur!;
            actifCtrl.Refresh();

            lblValeurMessage.Text = erreur.MessageErreur;
            OnAfficherChildComposante?.Invoke(this, new AfficheChildComposanteEventArgs(erreur.ChildComposanteType));

            if (erreur.CorrectionApplique)
            {
                BackColor = Color.FromArgb(128, 255, 128);
                lblValeurMessage.Text += " - (Ok)";
            }
            else
            {
                BackColor = Color.Salmon;
            }

            actifCtrl?.Select();
            erreurActif = erreur;
        }

        private void Ctrl_AfficheContourErreur(object sender, PaintEventArgs e)
        {
            Control ctrl = (Control)sender;
            ResolutionErreurInfo erreur = erreurs!.First(e => e.Ctrl == ctrl);

            using (Pen pen = erreur.CorrectionApplique ? new Pen(Color.Green, 2) : new Pen(Color.Red, 2))
            {
                e.Graphics.DrawRectangle(
                    pen,
                    new Rectangle(1, 1, ctrl.Width - 2, ctrl.Height - 2)
                );
            }
        }

        private void Ctrl_EditValueChanged(object sender, EventArgs e) {
            Control ctrl = (Control)sender;

            ctrl.Paint -= Ctrl_AfficheContourErreur!;
            if (ctrl is BaseEdit be)
            {
                be.EditValueChanged -= Ctrl_EditValueChanged!;
            }

            // Marquer que correction a été appliquée
            foreach (var erreur in erreurs!)
            {
                if (erreur.NomControl == ctrl.Name)
                {
                    erreur.CorrectionApplique = UnCorrectifEstApplique(ctrl, erreur);
                    break;
                }
            }

            AfficheProchaineErreur(sender, e);
        }

        private void Ctrl_KeyUp(object? sender, KeyEventArgs e)
        {
            if (sender is null) return;
            if (sender is not BaseEdit be) return;
            if (erreurActif is null) return;

            if (e.KeyCode == Keys.Enter)
            {
                erreurActif.CorrectionApplique = UnCorrectifEstApplique(be, erreurActif);
                
                if (erreurActif.CorrectionApplique)
                {
                    if (sender is not MemoEdit)
                    {
                        AfficheProchaineErreur(sender, e);
                    }
                    else
                    { 
                    
                    }
                        
                }
                e.SuppressKeyPress = false; 
            }
        }

        private void Ctrl_TextChanged(object? sender, EventArgs e)
        {
            if (sender is null) return;
            if (erreurActif is null) return;

            Control ctrl = (Control)sender;

            foreach (var erreur in erreurs!)
            {
                if (erreur.NomControl == ctrl.Name)
                {
                    erreur.CorrectionApplique = UnCorrectifEstApplique(ctrl, erreur);

                    if (erreur == erreurActif)
                    {
                        if (erreurActif.CorrectionApplique)
                        {
                            BackColor = Color.FromArgb(128, 255, 128);
                            lblValeurMessage.Text = erreurActif.MessageErreur + " - (Ok)";

                            if (erreurActif.Regex != null && erreurActif.RegexPasseAProchaineErreur)
                            {
                                int index = IndexProchaineErreur();

                                if (index == -1)
                                    OnFermerAideResolutionErreur?.Invoke(sender, e);
                                else
                                    iterateurDataCtrl.SelectedIndex = index;
                            }
                        }
                        else
                        {
                            lblValeurMessage.Text = erreurActif.MessageErreur;
                            BackColor = Color.Salmon;
                        }

                        ctrl.Refresh();
                    }

                    break;
                }
            }
        }

        private void Ctrl_Enter(object sender, EventArgs e)
        {
            if (erreurActif is null) return;
            
            string name = ((Control)sender).Name;
            int index = erreurs!.Select((value, i) => new { value, i })
                                .FirstOrDefault(x => x.value.NomControl == name)?.i ?? -1;

            if (-1 != index /*&& index != iterateurDataCtrl.SelectedIndex*/)
            {
                ResolutionErreurInfo erreur = erreurs!.FirstOrDefault(x => x.NomControl == name)!;

                if (erreur.Ctrl is BaseEdit be)
                {
                    erreur.CorrectionApplique = UnCorrectifEstApplique((Control)sender, erreur);

                    if (erreur.CorrectionApplique)
                    {
                        BackColor = Color.FromArgb(128, 255, 128);
                        lblValeurMessage.Text = erreurActif.MessageErreur + " - (Ok)";
                        be.Refresh();
                    }
                }

                if (index != iterateurDataCtrl.SelectedIndex)
                {
                    iterateurDataCtrl.SelectedIndex = index;
                }
            }
        }

        private void Ctrl_Leave(object sender, EventArgs e)
        {
            if (erreurActif is null) return;

            if (sender is BaseEdit be)
            {
                if (false == erreurActif?.CorrectionApplique)
                {
                    erreurActif.CorrectionApplique = UnCorrectifEstApplique((Control)sender, erreurActif);

                    int index = IndexProchaineErreur();

                    if (index == -1)
                        OnFermerAideResolutionErreur?.Invoke(sender, e);
                    else if (erreurActif.CorrectionApplique)
                    {
                        BackColor = Color.FromArgb(128, 255, 128);
                        lblValeurMessage.Text = erreurActif.MessageErreur + " - (Ok)";
                    }
                }
                else
                {
                    int index = IndexProchaineErreur();

                    if (index == -1)
                        OnFermerAideResolutionErreur?.Invoke(sender, e);
                    else
                        iterateurDataCtrl.SelectedIndex = index;
                }
            }
        }

        private void AfficheProchaineErreur(object sender, EventArgs e)
        {
            // Recherche l'index de la prochaine erreur
            int index = IndexProchaineErreur();

            if (index == -1)
                OnFermerAideResolutionErreur?.Invoke(sender, e);
            else
                iterateurDataCtrl.SelectedIndex = index;
        }

        private int IndexProchaineErreur()
        {
            int index = 0;

            foreach (var erreur in erreurs!)
            {
                if (erreur.CorrectionApplique == false) break;
                index++;
            }

            return index == erreurs.Count() ? -1 : index;
        }

        private bool UnCorrectifEstApplique(Control ctrl, ResolutionErreurInfo erreur)
        {
            if (ctrl is BaseEdit be)
            {
                if (be.EditValue == null || be.EditValue.ToString() == "") return erreur.Optionnel;
                
                if (be.EditValue is string str)
                {
                    if (str.Length != 0 && be.EditValue != null && be!.EditValue!.ToString()!.Length != 0)
                    {
                        // Si erreur.Regex n'est pas null alors on test l'expression avec be.Text
                        return (erreur.Regex?.IsMatch(be.Text) ?? true) && (erreur.Validation?.Invoke(str) ?? true);
                    }
                }
                else
                {
                    return be.EditValue != null && be.IsModified;
                }
            }
            else
            {
                return ctrl.Text.Length > 0 || erreur.Optionnel;
            }

            return false;
        }
    }

    public class ResolutionErreurInfo 
    {
        public string ErreurId { get; set; }
        
        public string MessageErreur {  get; set; }

        public Type ChildComposanteType { get; set; }

        public string NomControl { get; set; }

        public Control? Ctrl { get; set; } = null;

        public bool CorrectionApplique { get; set; } = false;

        public Regex? Regex { get; set; } = null;
        
        public bool RegexPasseAProchaineErreur = true;

        public bool Optionnel { get; set; } = false;

        public Func<string, bool>? Validation = null;

        public ResolutionErreurInfo(
            string erreurId,
            string messageErreur,
            Type childComposanteType, 
            string nomControl,
            Regex? regex = null,
            bool regexPasseAProchaineErreur = true,
            bool optionnel = false,
            Func<string, bool>? validation = null
        )
        {
            ErreurId = erreurId;
            MessageErreur = messageErreur;
            ChildComposanteType = childComposanteType;
            NomControl = nomControl;
            Regex = regex;
            RegexPasseAProchaineErreur = regexPasseAProchaineErreur;
            Optionnel = optionnel;
            Validation = validation;
        }
    }
}
