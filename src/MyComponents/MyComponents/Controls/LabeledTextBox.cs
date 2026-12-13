using System;
using System.Drawing;
using System.Windows.Forms;
using MyComponents.Validation;

namespace MyComponents.Controls
{
    public class LabeledTextBox : UserControl
    {
        private readonly System.Windows.Forms.Label _label; // <-- полное имя
        private readonly TextBox _textBox;

        public string Caption
        {
            get { return _label.Text; }
            set { _label.Text = value; }
        }

        public override string Text
        {
            get { return _textBox.Text; }
            set { _textBox.Text = value; }
        }

        public Func<string, Tuple<bool, string>> ValidationRule { get; set; }
        public bool IsValid { get; private set; } = true;
        public event EventHandler ValidationChanged;

        public LabeledTextBox()
        {
            Height = 30;
            _label = new System.Windows.Forms.Label  // <-- полное имя
            {
                AutoSize = false,
                Width = 140,
                TextAlign = ContentAlignment.MiddleRight,
                Top = 6
            };
            _textBox = new TextBox
            {
                Left = 145,
                Top = 6,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            Controls.Add(_label);
            Controls.Add(_textBox);
            _textBox.TextChanged += (s, e) => ValidateInput();
        }

        public bool ValidateInput()
        {
            if (ValidationRule == null) { IsValid = true; BackColor = SystemColors.Window; return true; }
            var result = ValidationRule(_textBox.Text);
            IsValid = result.Item1;
            _textBox.BackColor = IsValid ? SystemColors.Window : Color.MistyRose;
            _label.ForeColor = IsValid ? SystemColors.ControlText : Color.Firebrick;
            ValidationChanged?.Invoke(this, EventArgs.Empty);
            return IsValid;
        }

        public static Func<string, Tuple<bool, string>> IntRule(int min, int max)
        {
            return v => Validator.IsIntInRange(v, min, max)
                ? Tuple.Create(true, "")
                : Tuple.Create(false, string.Format("Введите целое число от {0} до {1}", min, max));
        }

        public static Func<string, Tuple<bool, string>> RequiredRule()
        {
            return v => Validator.IsNonEmpty(v)
                ? Tuple.Create(true, "")
                : Tuple.Create(false, "Поле не может быть пустым");
        }
    }
}