using System;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.XtraEditors;

namespace BaseWinform.Composantes
{
    [ProvideProperty("IgnoreIsDirty", typeof(BaseEdit))]
    public class IgnoreIsDirtyExtender : Component, IExtenderProvider
    {
        private readonly Dictionary<object, bool> _values = new();

        // Indique à WinForms que l’extension s’applique à BaseEdit
        public bool CanExtend(object extendee)
        {
            return extendee is BaseEdit;
        }

        // Lecture de la propriété
        public bool GetIgnoreIsDirty(object control)
        {
            return _values.TryGetValue(control, out var value) && value;
        }

        // Écriture de la propriété
        public void SetIgnoreIsDirty(object control, bool value)
        {
            _values[control] = value;
        }
    }

    public static class BaseEditIgnoreIsDirtyHelper
    {
        private static readonly Dictionary<string, bool> _values = new();

        public static void SetIgnoreIsDirty(string name, bool value = true)
        {
            _values[name] = value;
        }

        public static bool GetIgnoreIsDirty(string name)
        {
            return _values.TryGetValue(name, out var value) && value;
        }
    }
}
