using System;
using System.Windows.Forms;

namespace LabClearDesk.App.Core
{
    /// <summary>
    /// Base WinForm with built-in dirty-state tracking and FormClosing confirmation guard
    /// (Member 1, absorbed Member 4 UI lifecycle scope).
    /// </summary>
    public class BaseTrackedForm : Form
    {
        private bool _isDirty;
        private bool _suppressDirtyEvents;
        private bool _closeConfirmed;
        private string _cleanTitle;

        public bool IsDirty => _isDirty;

        protected string UnsavedChangesMessage { get; set; } =
            "You have unsaved changes on this screen. Close anyway and discard your edits?";

        protected void MarkDirty(bool dirty = true)
        {
            if (_suppressDirtyEvents && dirty)
            {
                return;
            }

            if (_cleanTitle == null)
            {
                _cleanTitle = Text.EndsWith(" *") ? Text.Substring(0, Text.Length - 2) : Text;
            }

            _isDirty = dirty;
            UpdateTitleDirtyMarker();
        }

        protected void ClearDirty()
        {
            _isDirty = false;
            _closeConfirmed = false;
            UpdateTitleDirtyMarker();
        }

        protected void RunWithoutDirtyTracking(Action action)
        {
            if (action == null)
            {
                return;
            }

            bool previous = _suppressDirtyEvents;
            _suppressDirtyEvents = true;
            try
            {
                action();
            }
            finally
            {
                _suppressDirtyEvents = previous;
            }
        }

        protected void RegisterDirtyTracking(Control root)
        {
            if (root == null)
            {
                return;
            }

            foreach (Control ctrl in root.Controls)
            {
                if (ctrl is TextBoxBase textBox && !textBox.ReadOnly)
                {
                    textBox.TextChanged += OnTrackedControlChanged;
                }
                else if (ctrl is ComboBox comboBox)
                {
                    comboBox.SelectedIndexChanged += OnTrackedControlChanged;
                }
                else if (ctrl is DateTimePicker dtp)
                {
                    dtp.ValueChanged += OnTrackedControlChanged;
                }
                else if (ctrl is NumericUpDown nud)
                {
                    nud.ValueChanged += OnTrackedControlChanged;
                }
                else if (ctrl is CheckBox cb)
                {
                    cb.CheckedChanged += OnTrackedControlChanged;
                }
                else if (ctrl is CheckedListBox clb)
                {
                    clb.ItemCheck += OnTrackedItemCheck;
                }
                else if (ctrl.HasChildren)
                {
                    RegisterDirtyTracking(ctrl);
                }
            }
        }

        public bool ConfirmDiscardChanges()
        {
            if (!_isDirty || _closeConfirmed)
            {
                return true;
            }

            DialogResult choice = MessageBox.Show(
                UnsavedChangesMessage,
                "Unsaved Changes",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (choice == DialogResult.Yes)
            {
                _closeConfirmed = true;
                return true;
            }

            return false;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (_cleanTitle == null)
            {
                _cleanTitle = Text.EndsWith(" *") ? Text.Substring(0, Text.Length - 2) : Text;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (e.Cancel || e.CloseReason == CloseReason.TaskManagerClosing)
            {
                return;
            }

            if (_isDirty && !ConfirmDiscardChanges())
            {
                e.Cancel = true;
            }
        }

        private void OnTrackedControlChanged(object sender, EventArgs e)
        {
            if (!_suppressDirtyEvents)
            {
                MarkDirty(true);
            }
        }

        private void OnTrackedItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (!_suppressDirtyEvents)
            {
                MarkDirty(true);
            }
        }

        private void UpdateTitleDirtyMarker()
        {
            if (string.IsNullOrEmpty(_cleanTitle))
            {
                return;
            }

            string targetTitle = _isDirty ? $"{_cleanTitle} *" : _cleanTitle;
            if (!string.Equals(Text, targetTitle, StringComparison.Ordinal))
            {
                Text = targetTitle;
            }
        }
    }
}
