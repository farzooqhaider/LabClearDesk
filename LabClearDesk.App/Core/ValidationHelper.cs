using System;
using System.Globalization;
using System.Windows.Forms;

namespace LabClearDesk.App.Core
{
    /// <summary>
    /// Standard WinForms ErrorProvider validation utilities (Member 1, absorbed Member 4 QA scope).
    /// </summary>
    public static class ValidationHelper
    {
        public static void ClearAll(ErrorProvider errorProvider, Control container)
        {
            if (errorProvider == null || container == null)
            {
                return;
            }

            errorProvider.SetError(container, string.Empty);
            foreach (Control child in container.Controls)
            {
                ClearAll(errorProvider, child);
            }
        }

        public static bool RequireText(Control control, ErrorProvider errorProvider, string fieldName)
        {
            if (control == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(control.Text))
            {
                errorProvider?.SetError(control, $"{fieldName} is required.");
                return false;
            }

            errorProvider?.SetError(control, string.Empty);
            return true;
        }

        public static bool RequireComboSelection(ComboBox comboBox, ErrorProvider errorProvider, string fieldName)
        {
            if (comboBox == null)
            {
                return false;
            }

            if (comboBox.SelectedIndex < 0 || comboBox.SelectedItem == null)
            {
                errorProvider?.SetError(comboBox, $"Please select a valid {fieldName}.");
                return false;
            }

            errorProvider?.SetError(comboBox, string.Empty);
            return true;
        }

        public static bool RequirePositiveDecimal(
            TextBox textBox,
            ErrorProvider errorProvider,
            string fieldName,
            out decimal value)
        {
            value = 0m;
            if (textBox == null || !decimal.TryParse(
                    textBox.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out value) || value <= 0m)
            {
                errorProvider?.SetError(textBox, $"{fieldName} must be a positive number greater than 0.");
                return false;
            }

            errorProvider?.SetError(textBox, string.Empty);
            return true;
        }

        public static bool RequireNonNegativeDecimal(
            TextBox textBox,
            ErrorProvider errorProvider,
            string fieldName,
            out decimal value)
        {
            value = 0m;
            if (textBox == null || !decimal.TryParse(
                    textBox.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out value) || value < 0m)
            {
                errorProvider?.SetError(textBox, $"{fieldName} must be a valid number (0 or greater).");
                return false;
            }

            errorProvider?.SetError(textBox, string.Empty);
            return true;
        }

        public static bool RequirePositiveInt(
            TextBox textBox,
            ErrorProvider errorProvider,
            string fieldName,
            out int value)
        {
            value = 0;
            if (textBox == null || !int.TryParse(
                    textBox.Text.Trim(),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out value) || value <= 0)
            {
                errorProvider?.SetError(textBox, $"{fieldName} must be a positive whole integer.");
                return false;
            }

            errorProvider?.SetError(textBox, string.Empty);
            return true;
        }

        public static bool RequireDateOrder(
            DateTimePicker startPicker,
            DateTimePicker endPicker,
            ErrorProvider errorProvider,
            string errorMessage = "End date must be on or after the start date.")
        {
            if (startPicker == null || endPicker == null)
            {
                return false;
            }

            if (endPicker.Value.Date < startPicker.Value.Date)
            {
                errorProvider?.SetError(endPicker, errorMessage);
                return false;
            }

            errorProvider?.SetError(endPicker, string.Empty);
            return true;
        }
    }
}
