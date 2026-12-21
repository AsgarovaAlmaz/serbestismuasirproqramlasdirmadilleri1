using System.Text.Json;
using System.Text.RegularExpressions;

namespace AnbarIdareetme;

public partial class Form1 : Form
{
    private const string CategoryPlaceholder = "Kateqoriya seçin";
    private const string UnitPlaceholder = "Vahidi seçin";
    private const string AllCategories = "Bütün kateqoriyalar";
    private const string AllStatuses = "Bütün vəziyyətlər";

    private readonly List<Product> products = new();
    private readonly string dataFile = Path.Combine(AppContext.BaseDirectory, "anbar.json");
    private readonly string[] categories = { "Elektronika", "Ərzaq", "Geyim", "Məişət", "Kanselyariya", "Tikinti", "Digər" };
    private readonly string[] units = { "ədəd", "qutu", "kq", "litr", "metr" };
    private Guid? editingId;
    private bool loading;

    public Form1()
    {
        InitializeComponent();

        lblDate.Text = "Bu gün: " + DateTime.Now.ToString("dd.MM.yyyy");

        cmbCategory.Items.Add(CategoryPlaceholder);
        cmbCategory.Items.AddRange(categories);
        cmbCategory.SelectedIndex = 0;

        cmbUnit.Items.Add(UnitPlaceholder);
        cmbUnit.Items.AddRange(units);
        cmbUnit.SelectedIndex = 0;

        cmbFilterCategory.Items.Add(AllCategories);
        cmbFilterCategory.Items.AddRange(categories);
        cmbFilterCategory.SelectedIndex = 0;

        cmbFilterStatus.Items.AddRange(new object[] { AllStatuses, "Normal", "Az qalıb", "Bitib" });
        cmbFilterStatus.SelectedIndex = 0;

        SetupGrid();
        LoadData();
        UpdateValue();
        RefreshGrid();

        cmbUnit.SelectedIndexChanged += (s, e) => { if (!loading) ApplyUnit(); };
        nudQty.ValueChanged += (s, e) => UpdateValue();
        nudBuy.ValueChanged += (s, e) => UpdateValue();
        nudSell.ValueChanged += (s, e) => UpdateValue();
        txtSearch.TextChanged += (s, e) => RefreshGrid();
        cmbFilterCategory.SelectedIndexChanged += (s, e) => RefreshGrid();
        cmbFilterStatus.SelectedIndexChanged += (s, e) => RefreshGrid();
        btnSave.Click += SaveClick;
        btnClear.Click += (s, e) => ClearForm();
        btnEdit.Click += (s, e) => EditSelected();
        btnDelete.Click += DeleteClick;
        btnIn.Click += (s, e) => Move(true);
        btnOut.Click += (s, e) => Move(false);
        dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };
        dgv.SelectionChanged += (s, e) => ApplyDecimals(nudMove, Selected()?.Unit ?? "");
        dgv.CellFormatting += GridCellFormatting;
    }

    private void SetupGrid()
    {
        AddColumn("Code", "Kod", 75);
        AddColumn("Name", "Məhsul", 170);
        AddColumn("Category", "Kateqoriya", 100);
        AddColumn("Quantity", "Miqdar", 70, "0.##");
        AddColumn("Unit", "Vahid", 55);
        AddColumn("PurchasePrice", "Alış", 70, "N2");
        AddColumn("SalePrice", "Satış", 70, "N2");
        AddColumn("TotalValue", "Dəyər", 90, "N2");
        AddColumn("Status", "Vəziyyət", 80);
        AddColumn("Location", "Rəf", 55);
    }

    private void AddColumn(string property, string header, float weight, string? format = null)
    {
        var column = new DataGridViewTextBoxColumn
        {
            DataPropertyName = property,
            HeaderText = header,
            FillWeight = weight,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        };
        if (format != null) column.DefaultCellStyle.Format = format;
        dgv.Columns.Add(column);
    }

    private void GridCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgv.Columns[e.ColumnIndex].DataPropertyName != "Status") return;
        string status = e.Value?.ToString() ?? "";
        e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
        e.CellStyle.ForeColor = status switch
        {
            "Bitib" => Color.FromArgb(220, 38, 38),
            "Az qalıb" => Color.FromArgb(217, 119, 6),
            _ => Color.FromArgb(22, 163, 74)
        };
    }

    private void LoadData()
    {
        try
        {
            if (!File.Exists(dataFile)) return;
            var list = JsonSerializer.Deserialize<List<Product>>(File.ReadAllText(dataFile));
            if (list != null) products.AddRange(list);
        }
        catch
        {
        }
    }

    private void SaveData()
    {
        try
        {
            File.WriteAllText(dataFile, JsonSerializer.Serialize(products, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch
        {
        }
    }

    private void RefreshGrid(Guid? select = null)
    {
        string q = txtSearch.Text.Trim();
        string category = cmbFilterCategory.SelectedIndex > 0 ? cmbFilterCategory.SelectedItem!.ToString()! : "";
        string status = cmbFilterStatus.SelectedIndex > 0 ? cmbFilterStatus.SelectedItem!.ToString()! : "";

        var list = products
            .Where(p => q.Length == 0
                || p.Code.Contains(q, StringComparison.OrdinalIgnoreCase)
                || p.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                || p.Supplier.Contains(q, StringComparison.OrdinalIgnoreCase)
                || p.Location.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Where(p => category.Length == 0 || p.Category == category)
            .Where(p => status.Length == 0 || p.Status == status)
            .OrderBy(p => p.Name)
            .ToList();

        dgv.DataSource = list;
        dgv.ClearSelection();

        if (select != null)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.DataBoundItem is Product p && p.Id == select)
                {
                    dgv.CurrentCell = row.Cells[0];
                    row.Selected = true;
                    break;
                }
            }
        }

        lblCard1Value.Text = products.Count.ToString();
        lblCard2Value.Text = products.Sum(p => p.TotalValue).ToString("N2") + " AZN";
        lblCard3Value.Text = products.Count(p => p.Status == "Az qalıb").ToString();
        lblCard4Value.Text = products.Count(p => p.Status == "Bitib").ToString();
    }

    private static int DecimalsFor(string unit)
    {
        return unit is "kq" or "litr" or "metr" ? 2 : 0;
    }

    private static void ApplyDecimals(NumericUpDown box, string unit)
    {
        box.DecimalPlaces = unit.Length == 0 ? 2 : DecimalsFor(unit);
    }

    private void ApplyUnit()
    {
        string unit = cmbUnit.SelectedIndex > 0 ? cmbUnit.SelectedItem!.ToString()! : "";
        int decimals = DecimalsFor(unit);
        nudQty.DecimalPlaces = decimals;
        nudMin.DecimalPlaces = decimals;
    }

    private void UpdateValue()
    {
        lblPrice.Text = (nudQty.Value * nudBuy.Value).ToString("N2") + " AZN";
        lblMargin.Text = "Mənfəət: " + (nudSell.Value - nudBuy.Value).ToString("N2") + " AZN";
        lblMargin.ForeColor = nudSell.Value < nudBuy.Value ? Color.FromArgb(220, 38, 38) : Color.FromArgb(30, 41, 59);
    }

    private string NextCode()
    {
        int max = products
            .Select(p => Regex.Match(p.Code, @"^PRD-(\d+)$"))
            .Where(m => m.Success)
            .Select(m => int.Parse(m.Groups[1].Value))
            .DefaultIfEmpty(0)
            .Max();
        return $"PRD-{max + 1:0000}";
    }

    private bool Warn(string message, Control focus)
    {
        MessageBox.Show(message, "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        focus.Focus();
        return false;
    }

    private bool ValidateForm()
    {
        if (txtName.Text.Trim().Length < 2)
            return Warn("Məhsulun adını daxil edin.", txtName);

        string code = txtCode.Text.Trim();
        if (code.Length > 0 && products.Any(p => p.Id != editingId && p.Code.Equals(code, StringComparison.OrdinalIgnoreCase)))
            return Warn("Bu kodla məhsul artıq mövcuddur.", txtCode);

        if (cmbCategory.SelectedIndex <= 0)
            return Warn("Kateqoriyanı seçin.", cmbCategory);

        if (cmbUnit.SelectedIndex <= 0)
            return Warn("Ölçü vahidini seçin.", cmbUnit);

        if (nudBuy.Value <= 0)
            return Warn("Alış qiymətini daxil edin.", nudBuy);

        if (nudSell.Value < nudBuy.Value)
            return Warn("Satış qiyməti alış qiymətindən aşağı ola bilməz.", nudSell);

        return true;
    }

    private void SaveClick(object? sender, EventArgs e)
    {
        if (!ValidateForm()) return;

        bool isNew = editingId == null;
        Product p;
        if (isNew)
        {
            p = new Product();
            products.Add(p);
        }
        else
        {
            p = products.First(x => x.Id == editingId);
        }

        string code = txtCode.Text.Trim();
        p.Code = code.Length > 0 ? code : NextCode();
        p.Name = txtName.Text.Trim();
        p.Category = cmbCategory.SelectedItem!.ToString()!;
        p.Unit = cmbUnit.SelectedItem!.ToString()!;
        p.Location = txtLocation.Text.Trim();
        p.Quantity = nudQty.Value;
        p.MinQuantity = nudMin.Value;
        p.PurchasePrice = nudBuy.Value;
        p.SalePrice = nudSell.Value;
        p.Supplier = txtSupplier.Text.Trim();
        p.Note = txtNote.Text.Trim();

        SaveData();
        ClearForm();
        RefreshGrid(p.Id);

        MessageBox.Show(isNew ? "Məhsul anbara əlavə olundu." : "Məlumatlar yeniləndi.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ClearForm()
    {
        loading = true;
        editingId = null;
        txtName.Clear();
        txtCode.Clear();
        txtLocation.Clear();
        txtSupplier.Clear();
        txtNote.Clear();
        cmbCategory.SelectedIndex = 0;
        cmbUnit.SelectedIndex = 0;
        nudQty.DecimalPlaces = 0;
        nudMin.DecimalPlaces = 0;
        nudQty.Value = 0;
        nudMin.Value = 0;
        nudBuy.Value = 0;
        nudSell.Value = 0;
        loading = false;

        UpdateValue();
        btnSave.Text = "Məhsulu əlavə et";
        lblCardTitle.Text = "Yeni məhsul";
        txtName.Focus();
    }

    private Product? Selected()
    {
        return dgv.SelectedRows.Count > 0 ? dgv.SelectedRows[0].DataBoundItem as Product : null;
    }

    private void FillForm(Product p)
    {
        loading = true;
        editingId = p.Id;
        txtName.Text = p.Name;
        txtCode.Text = p.Code;
        txtLocation.Text = p.Location;
        txtSupplier.Text = p.Supplier;
        txtNote.Text = p.Note;
        cmbCategory.SelectedItem = p.Category;
        cmbUnit.SelectedItem = p.Unit;
        ApplyUnit();
        nudQty.Value = Math.Min(p.Quantity, nudQty.Maximum);
        nudMin.Value = Math.Min(p.MinQuantity, nudMin.Maximum);
        nudBuy.Value = Math.Min(p.PurchasePrice, nudBuy.Maximum);
        nudSell.Value = Math.Min(p.SalePrice, nudSell.Maximum);
        loading = false;

        UpdateValue();
        btnSave.Text = "Yadda saxla";
        lblCardTitle.Text = "Məhsulu redaktə et";
    }

    private void EditSelected()
    {
        var p = Selected();
        if (p == null)
        {
            MessageBox.Show("Cədvəldən bir məhsul seçin.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        FillForm(p);
        txtName.Focus();
    }

    private void DeleteClick(object? sender, EventArgs e)
    {
        var p = Selected();
        if (p == null)
        {
            MessageBox.Show("Cədvəldən bir məhsul seçin.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var answer = MessageBox.Show($"\"{p.Name}\" məhsulu anbardan silinsin?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        products.Remove(p);
        if (editingId == p.Id) ClearForm();
        SaveData();
        RefreshGrid();
    }

    private void Move(bool incoming)
    {
        var p = Selected();
        if (p == null)
        {
            MessageBox.Show("Cədvəldən bir məhsul seçin.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        decimal amount = nudMove.Value;
        if (amount <= 0)
        {
            Warn("Əməliyyat miqdarını daxil edin.", nudMove);
            return;
        }

        if (!incoming && amount > p.Quantity)
        {
            Warn($"Anbarda cəmi {p.Quantity:0.##} {p.Unit} var.", nudMove);
            return;
        }

        p.Quantity += incoming ? amount : -amount;
        SaveData();
        nudMove.Value = 0;
        RefreshGrid(p.Id);
        if (editingId == p.Id) FillForm(p);

        if (!incoming && p.Status != "Normal")
        {
            string text = p.Status == "Bitib"
                ? $"\"{p.Name}\" anbarda bitdi."
                : $"\"{p.Name}\" azalıb. Qalıq: {p.Quantity:0.##} {p.Unit} (minimum {p.MinQuantity:0.##}).";
            MessageBox.Show(text, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
