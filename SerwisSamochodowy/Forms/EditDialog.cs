using System.ComponentModel;

namespace SerwisSamochodowy.Forms;

[DesignerCategory("Code")]
public class EditDialog : Form
{
    private readonly TableLayoutPanel _fields = new() { ColumnCount = 2, AutoSize = true, Padding = new Padding(10) };
    private readonly List<(Func<bool> IsValid, string Message)> _rules = [];

    public EditDialog(string title)
    {
        Text = title;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        Controls.Add(_fields);
    }

    public TextBox AddText(string label, string value = "", bool required = true,
        Func<string, bool>? check = null, string hint = "")
    {
        var box = new TextBox { Text = value };
        if (required) _rules.Add((() => !string.IsNullOrWhiteSpace(box.Text), $"Uzupełnij pole: {label}"));
        if (check is not null)
            _rules.Add((() => string.IsNullOrWhiteSpace(box.Text) || check(box.Text), $"Nieprawidłowe pole {label}. {hint}"));
        return AddField(label, box);
    }

    public NumericUpDown AddNumber(string label, decimal value, decimal min = 0, decimal max = 1_000_000, int decimals = 2)
    {
        var input = new NumericUpDown { Minimum = min, Maximum = max, DecimalPlaces = decimals };
        input.Value = Math.Clamp(value, min, max);
        return AddField(label, input);
    }

    public ComboBox AddCombo(string label, IEnumerable<object> items, object? selected = null)
    {
        var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        combo.Items.AddRange(items.ToArray());
        if (selected is not null) combo.SelectedItem = selected;
        else if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        _rules.Add((() => combo.SelectedItem is not null, $"Uzupełnij pole: {label}"));
        return AddField(label, combo);
    }

    public bool Confirm()
    {
        var ok = new Button { Text = "Zapisz", AutoSize = true };
        var cancel = new Button { Text = "Anuluj", AutoSize = true, DialogResult = DialogResult.Cancel };
        ok.Click += (_, _) => TryAccept();

        var buttons = new FlowLayoutPanel { AutoSize = true };
        buttons.Controls.AddRange([ok, cancel]);
        _fields.Controls.Add(buttons);
        _fields.SetColumnSpan(buttons, 2);

        AcceptButton = ok;
        CancelButton = cancel;
        return ShowDialog() == DialogResult.OK;
    }

    private void TryAccept()
    {
        var invalid = _rules.FirstOrDefault(rule => !rule.IsValid());
        if (invalid.Message is null) DialogResult = DialogResult.OK;
        else Ui.Info(invalid.Message);
    }

    private T AddField<T>(string label, T control) where T : Control
    {
        control.Width = 320;
        _fields.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left });
        _fields.Controls.Add(control);
        return control;
    }
}
