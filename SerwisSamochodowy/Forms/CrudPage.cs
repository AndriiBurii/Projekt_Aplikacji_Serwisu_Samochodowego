using System.ComponentModel;

namespace SerwisSamochodowy.Forms;

[DesignerCategory("Code")]
public abstract class CrudPage<T> : UserControl, IPage where T : Entity
{
    private readonly DataGridView _grid = Ui.Grid();
    private readonly TextBox _search = new() { PlaceholderText = "Szukaj...", Width = 220 };
    private readonly FlowLayoutPanel _toolbar = new() { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6) };

    protected CrudPage(IRepository<T> repository)
    {
        Repo = repository;
        Dock = DockStyle.Fill;

        _toolbar.Controls.Add(_search);
        AddButton("Dodaj", () => Edit(null));
        AddButton("Edytuj", () => WithSelected(Edit));
        AddButton("Usuń", () => WithSelected(Delete));
        Controls.Add(_grid);
        Controls.Add(_toolbar);

        _search.TextChanged += (_, _) => Reload();
        _grid.SortCompare += CompareRows;
        _grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Ui.Try(() => WithSelected(Edit)); };
    }

    protected IRepository<T> Repo { get; }
    protected abstract string[] Headers { get; }
    protected abstract object[] ToRow(T item);
    protected abstract T? ShowEditor(T? current);
    protected virtual int? DefaultSortColumn => null;
    protected virtual IComparable? SortKey(T item, int column) => null;
    protected virtual bool Matches(T item) => true;
    protected virtual Color? RowColor(T item) => null;

    public virtual void Reload()
    {
        if (_grid.Columns.Count == 0)
            foreach (var header in Headers) _grid.Columns.Add(header, header);

        _grid.Rows.Clear();
        foreach (var item in Repo.GetAll().Where(Matches))
        {
            var cells = ToRow(item);
            if (!cells.Any(c => c.ToString()!.Contains(_search.Text, StringComparison.CurrentCultureIgnoreCase)))
                continue;
            var row = _grid.Rows[_grid.Rows.Add(cells)];
            row.Tag = item;
            if (RowColor(item) is { } color) row.DefaultCellStyle.BackColor = color;
        }

        ApplySort();
    }

    private void ApplySort()
    {
        var column = _grid.SortedColumn ?? (DefaultSortColumn is { } index ? _grid.Columns[index] : null);
        if (column is null) return;

        _grid.Sort(column, _grid.SortOrder == SortOrder.Descending
            ? ListSortDirection.Descending
            : ListSortDirection.Ascending);
        if (_grid.Rows.Count > 0) _grid.CurrentCell = _grid.Rows[0].Cells[0];
    }

    private void CompareRows(object? sender, DataGridViewSortCompareEventArgs e)
    {
        var first = (T)_grid.Rows[e.RowIndex1].Tag!;
        var second = (T)_grid.Rows[e.RowIndex2].Tag!;
        var a = e.CellValue1?.ToString();
        var b = e.CellValue2?.ToString();

        if (SortKey(first, e.Column.Index) is { } key)
            e.SortResult = key.CompareTo(SortKey(second, e.Column.Index));
        else if (decimal.TryParse(a, out var x) && decimal.TryParse(b, out var y))
            e.SortResult = x.CompareTo(y);
        else
            e.SortResult = string.Compare(a, b, StringComparison.CurrentCultureIgnoreCase);

        if (e.SortResult == 0) e.SortResult = first.Id.CompareTo(second.Id);
        e.Handled = true;
    }

    protected void AddControl(Control control) => _toolbar.Controls.Add(control);

    protected void AddButton(string text, Action action) => _toolbar.Controls.Add(Ui.Button(text, action));

    protected void WithSelected(Action<T> action)
    {
        if (_grid.CurrentRow?.Tag is T item) action(item);
        else Ui.Info("Zaznacz wiersz w tabeli.");
    }

    protected virtual void Edit(T? current)
    {
        if (ShowEditor(current) is not { } item) return;
        Repo.Save(item);
        Reload();
    }

    private void Delete(T item)
    {
        if (MessageBox.Show("Usunąć zaznaczony rekord?", "Potwierdzenie", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;
        Repo.Delete(item.Id);
        Reload();
    }
}
