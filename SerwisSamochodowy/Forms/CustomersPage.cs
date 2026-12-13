using System.ComponentModel;

namespace SerwisSamochodowy.Forms;

[DesignerCategory("Code")]
public class CustomersPage(CustomerRepository repository) : CrudPage<Customer>(repository)
{
    protected override string[] Headers => ["Imię", "Nazwisko", "Telefon", "E-mail"];

    protected override object[] ToRow(Customer c) => [c.FirstName, c.LastName, c.Phone, c.Email];

    protected override Customer? ShowEditor(Customer? current)
    {
        using var dialog = new EditDialog("Klient");
        var firstName = dialog.AddText("Imię", current?.FirstName ?? "");
        var lastName = dialog.AddText("Nazwisko", current?.LastName ?? "");
        var phone = dialog.AddText("Telefon", current?.Phone ?? "",
            check: Validator.IsPhone, hint: "Podaj od 9 do 15 cyfr.");
        var email = dialog.AddText("E-mail", current?.Email ?? "", required: false,
            check: Validator.IsEmail, hint: "Przykład: jan@example.com");

        return dialog.Confirm()
            ? new Customer
            {
                Id = current?.Id ?? 0,
                FirstName = firstName.Text.Trim(),
                LastName = lastName.Text.Trim(),
                Phone = phone.Text.Trim(),
                Email = email.Text.Trim()
            }
            : null;
    }
}
