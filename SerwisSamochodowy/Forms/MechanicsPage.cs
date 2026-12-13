using System.ComponentModel;

namespace SerwisSamochodowy.Forms;

[DesignerCategory("Code")]
public class MechanicsPage(MechanicRepository repository) : CrudPage<Mechanic>(repository)
{
    protected override string[] Headers => ["Imię", "Nazwisko", "Telefon", "Specjalizacja", "Stawka [zł/h]"];

    protected override object[] ToRow(Mechanic m) =>
        [m.FirstName, m.LastName, m.Phone, m.Specialization, m.HourlyRate.ToString("N2")];

    protected override Mechanic? ShowEditor(Mechanic? current)
    {
        using var dialog = new EditDialog("Mechanik");
        var firstName = dialog.AddText("Imię", current?.FirstName ?? "");
        var lastName = dialog.AddText("Nazwisko", current?.LastName ?? "");
        var phone = dialog.AddText("Telefon", current?.Phone ?? "",
            check: Validator.IsPhone, hint: "Podaj od 9 do 15 cyfr.");
        var specialization = dialog.AddText("Specjalizacja", current?.Specialization ?? "", required: false);
        var rate = dialog.AddNumber("Stawka [zł/h]", current?.HourlyRate ?? 150, min: 1);

        return dialog.Confirm()
            ? new Mechanic
            {
                Id = current?.Id ?? 0,
                FirstName = firstName.Text.Trim(),
                LastName = lastName.Text.Trim(),
                Phone = phone.Text.Trim(),
                Specialization = specialization.Text.Trim(),
                HourlyRate = rate.Value
            }
            : null;
    }
}
