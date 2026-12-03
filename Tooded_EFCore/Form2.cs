using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

public partial class Form2 : Form
{
    private readonly ToodedContext _db = new();
    private string? valitudPilt;  
    private const int VaikeLaoseis = 3;
    private readonly Label lblLaoseis = new();
    private readonly DataGridView dataGridViewTooted = new();
    private readonly TextBox txtNimetus = new(), txtKogus = new(), txtHind = new();
    private readonly TextBox txtKirjeldus = new();
    private readonly ComboBox comboKategooria = new();
    private readonly PictureBox picturePilt = new();
    private readonly Button btnValiPilt = new(), btnLisa = new(), btnUuenda = new(),
                            btnKustuta = new(), btnTyhjenda = new();

    public Form2()
    {
        InitializeComponent();
        LooLiides();
        LaeKategooriad();
        LaeTooted();

        if (!AktiivneKasutaja.OnAdmin)
            btnLisa.Enabled = btnUuenda.Enabled = btnKustuta.Enabled = btnValiPilt.Enabled = false;
        else
            NaitaLaoHoiatus(true);
    }

    
    private void NaitaLaoHoiatus(bool teade)
    {
        var vahe = _db.Toodetabel
            .AsNoTracking()
            .Where(t => t.Kogus < VaikeLaoseis)
            .OrderBy(t => t.Toodenimetus)
            .ToList();

        lblLaoseis.Text = vahe.Count == 0
            ? "Laoseis on korras."
            : $"Väike laoseis: {vahe.Count} toodet";

        if (!teade || vahe.Count == 0) return;

        string nimekiri = string.Join("\n", vahe.Take(10).Select(t => $"{t.Toodenimetus} – {t.Kogus} tk"));
        if (vahe.Count > 10) nimekiri += $"\n… ja veel {vahe.Count - 10}";
        MessageBox.Show($"Hoiatus: laos on alla {VaikeLaoseis} tk:\n\n{nimekiri}", "Väike laoseis");
    }
    
    private void LooLiides()
    {
        Text = "Toodete haldus";
        ClientSize = new Size(860, 560);

        dataGridViewTooted.SetBounds(12, 12, 600, 475);
        txtKirjeldus.SetBounds(12, 495, 600, 47);
        txtKirjeldus.Multiline = true;
        txtKirjeldus.PlaceholderText = "Toote kirjeldus (pole kohustuslik)";
        dataGridViewTooted.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridViewTooted.MultiSelect = false;
        dataGridViewTooted.ReadOnly = true;
        dataGridViewTooted.AllowUserToAddRows = false;
        dataGridViewTooted.CellClick += dataGridViewTooted_CellClick;

        txtNimetus.SetBounds(630, 12, 200, 27);  txtNimetus.PlaceholderText = "Toote nimetus";
        txtKogus.SetBounds(630, 50, 200, 27);    txtKogus.PlaceholderText = "Kogus";
        txtHind.SetBounds(630, 88, 200, 27);     txtHind.PlaceholderText = "Hind €, nt 2,50";
        comboKategooria.SetBounds(630, 126, 200, 27);
        comboKategooria.DropDownStyle = ComboBoxStyle.DropDownList;

        picturePilt.SetBounds(630, 166, 150, 150);
        picturePilt.SizeMode = PictureBoxSizeMode.Zoom;
        picturePilt.BorderStyle = BorderStyle.FixedSingle;

        SeaNupp(btnValiPilt, "Vali pilt", 326, btnValiPilt_Click);
        SeaNupp(btnLisa, "Lisa", 376, btnLisa_Click);
        SeaNupp(btnUuenda, "Uuenda", 416, btnUuenda_Click);
        SeaNupp(btnKustuta, "Kustuta", 456, btnKustuta_Click);
        SeaNupp(btnTyhjenda, "Tühjenda väljad", 506, (s, e) => TyhjendaVorm());

        lblLaoseis.SetBounds(630, 541, 220, 16);

        Controls.AddRange(new Control[] { dataGridViewTooted, txtNimetus, txtKogus, txtHind,
            comboKategooria, picturePilt, btnValiPilt, btnLisa, btnUuenda, btnKustuta, btnTyhjenda, txtKirjeldus,
            lblLaoseis });
    }

    private void SeaNupp(Button nupp, string tekst, int y, EventHandler kasitleja)
    {
        nupp.Text = tekst;
        nupp.SetBounds(630, y, 200, 32);
        nupp.Click += kasitleja;
    }


    private void LaeKategooriad()
    {
        comboKategooria.DataSource = _db.Kategooriatabel.OrderBy(k => k.Kategooria_nimetus).ToList();
        comboKategooria.DisplayMember = "Kategooria_nimetus";
        comboKategooria.ValueMember = "Id";
    }

    private void LaeTooted()
    {
        dataGridViewTooted.DataSource = _db.Toodetabel
            .Select(t => new
            {
                t.Id,
                t.Toodenimetus,
                t.Kogus,
                t.Hind,
                t.KategooriaId,                          
                Kategooria = t.Kategooria.Kategooria_nimetus,
                t.Kirjeldus,
                t.Pilt
            })
            .ToList();

        dataGridViewTooted.Columns["KategooriaId"]!.Visible = false;
        dataGridViewTooted.Columns["Kirjeldus"]!.Visible = false;
    }


    private void btnValiPilt_Click(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog { Filter = "Pildid|*.jpg;*.jpeg;*.png" };
        if (ofd.ShowDialog() != DialogResult.OK) return;

        valitudPilt = ofd.FileName;
        using var ajutine = Image.FromFile(valitudPilt);
        picturePilt.Image = new Bitmap(ajutine);
    }

    private bool LoeVorm(Toode toode)
    {
        if (string.IsNullOrWhiteSpace(txtNimetus.Text))
        { MessageBox.Show("Sisesta toote nimetus."); return false; }

        if (!int.TryParse(txtKogus.Text, out int kogus) || kogus < 0)
        { MessageBox.Show("Kogus peab olema täisarv (0 või rohkem)."); return false; }

        // Lubame nii koma kui punkti: 2,50 või 2.50
        if (!decimal.TryParse(txtHind.Text.Replace(',', '.'), NumberStyles.Number,
                              CultureInfo.InvariantCulture, out decimal hind) || hind < 0)
        { MessageBox.Show("Hind peab olema arv, nt 2,50."); return false; }

        if (comboKategooria.SelectedValue is not int kategooriaId)
        { MessageBox.Show("Vali kategooria."); return false; }

        toode.Toodenimetus = txtNimetus.Text.Trim();
        toode.Kogus = kogus;
        toode.Hind = hind;
        toode.KategooriaId = kategooriaId;
        toode.Kirjeldus = string.IsNullOrWhiteSpace(txtKirjeldus.Text) ? null : txtKirjeldus.Text.Trim();

        if (valitudPilt != null)   // valiti uus pilt
        {
            toode.Pilt = Path.GetFileName(valitudPilt);
            string siht = Path.Combine(Kaustad.Pildid, toode.Pilt);
            if (!string.Equals(Path.GetFullPath(valitudPilt), siht, StringComparison.OrdinalIgnoreCase))
                File.Copy(valitudPilt, siht, true);
        }
        return true;
    }

    private int? ValitudId()
    {
        if (dataGridViewTooted.SelectedRows.Count == 0)
        {
            MessageBox.Show("Vali tabelist toode.");
            return null;
        }
        return (int)dataGridViewTooted.SelectedRows[0].Cells["Id"].Value;
    }

    private void TyhjendaVorm()
    {
        txtNimetus.Clear();
        txtKogus.Clear();
        txtHind.Clear();
        txtKirjeldus.Clear();
        valitudPilt = null;
        picturePilt.Image = null;
    }

    private void btnLisa_Click(object? sender, EventArgs e)
    {
        var uus = new Toode();
        if (!LoeVorm(uus)) return;

        _db.Toodetabel.Add(uus);
        _db.SaveChanges();
        TyhjendaVorm();
        LaeTooted();
    }

    private void dataGridViewTooted_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;   // klikk päisel

        var rida = dataGridViewTooted.Rows[e.RowIndex];
        txtNimetus.Text = rida.Cells["Toodenimetus"].Value?.ToString();
        txtKogus.Text = rida.Cells["Kogus"].Value?.ToString();
        txtHind.Text = rida.Cells["Hind"].Value?.ToString();
        txtKirjeldus.Text = rida.Cells["Kirjeldus"].Value?.ToString();
        comboKategooria.SelectedValue = rida.Cells["KategooriaId"].Value;

        valitudPilt = null;   // olemasolevat pilti ei kopeerita uuesti
        picturePilt.Image = Kaustad.LaePilt(rida.Cells["Pilt"].Value?.ToString());
    }

    private void btnUuenda_Click(object? sender, EventArgs e)
    {
        if (ValitudId() is not int id) return;
        var toode = _db.Toodetabel.Find(id);
        if (toode == null || !LoeVorm(toode)) return;

        _db.SaveChanges();
        LaeTooted();
    }

    private void btnKustuta_Click(object? sender, EventArgs e)
    {
        if (ValitudId() is not int id) return;
        if (MessageBox.Show("Kas kustutan valitud toote?", "Kinnitus",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

        var toode = _db.Toodetabel.Find(id);
        if (toode == null) return;

        _db.Toodetabel.Remove(toode);
        _db.SaveChanges();
        TyhjendaVorm();
        LaeTooted();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _db.Dispose();   // suleb andmebaasiühenduse
        base.OnFormClosed(e);
    }
}
