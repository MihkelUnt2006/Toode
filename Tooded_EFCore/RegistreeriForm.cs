using System.Net.Mail;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

public partial class RegistreeriForm : Form
{
    private const int MinParoolPikkus = 6;

    private readonly TextBox txtNimi = new(), txtEmail = new(), txtParool = new(), txtParool2 = new();
    private readonly Button btnRegistreeri = new();
    private readonly Label lblVeateade = new();

    public string UusEmail { get; private set; } = "";   // LoginForm eeltäidab selle

    public RegistreeriForm()
    {
        InitializeComponent();
        Text = "Registreerimine";
        ClientSize = new Size(300, 290);

        txtNimi.SetBounds(30, 30, 240, 27);
        txtNimi.PlaceholderText = "Nimi";
        txtEmail.SetBounds(30, 70, 240, 27);
        txtEmail.PlaceholderText = "E-post";
        txtParool.SetBounds(30, 110, 240, 27);
        txtParool.PlaceholderText = "Parool (vähemalt 6 märki)";
        txtParool.UseSystemPasswordChar = true;
        txtParool2.SetBounds(30, 150, 240, 27);
        txtParool2.PlaceholderText = "Korda parooli";
        txtParool2.UseSystemPasswordChar = true;

        lblVeateade.SetBounds(30, 188, 240, 40);
        lblVeateade.ForeColor = Color.Red;

        btnRegistreeri.SetBounds(30, 238, 240, 35);
        btnRegistreeri.Text = "Registreeri";
        btnRegistreeri.Click += btnRegistreeri_Click;

        AcceptButton = btnRegistreeri;
        Controls.AddRange(new Control[] { txtNimi, txtEmail, txtParool, txtParool2, lblVeateade, btnRegistreeri });
    }

    private void btnRegistreeri_Click(object? sender, EventArgs e)
    {
        string nimi = txtNimi.Text.Trim();
        string email = txtEmail.Text.Trim().ToLower();   // e-post hoitakse väiketähtedega

        if (nimi.Length == 0)
        { lblVeateade.Text = "Sisesta nimi."; return; }

        if (!MailAddress.TryCreate(email, out var aadress) || aadress.Address != email)
        { lblVeateade.Text = "Sisesta korrektne e-posti aadress."; return; }

        if (txtParool.Text.Length < MinParoolPikkus)
        { lblVeateade.Text = $"Parool peab olema vähemalt {MinParoolPikkus} märki."; return; }

        if (txtParool.Text != txtParool2.Text)
        { lblVeateade.Text = "Paroolid ei kattu."; return; }

        try
        {
            using var db = new ToodedContext();

            if (db.Kasutajad.Any(k => k.Email == email))
            { lblVeateade.Text = "See e-post on juba kasutusel."; return; }

            // Roll on alati "kasutaja": administraatoriks ei saa ennast registreerida
            db.Kasutajad.Add(new Kasutaja
            {
                Nimi = nimi,
                Email = email,
                ParoolHash = PasswordHelper.Hash(txtParool.Text),
                Roll = "kasutaja"
            });
            db.SaveChanges();
        }
        catch (DbUpdateException)
        {
            lblVeateade.Text = "See e-post on juba kasutusel.";   // unikaalne indeks andis vea
            return;
        }
        catch (Exception ex)
        {
            lblVeateade.Text = "Viga: " + ex.Message;
            return;
        }

        UusEmail = email;
        MessageBox.Show("Kasutaja on loodud. Nüüd saad sisse logida.");
        DialogResult = DialogResult.OK;
        Close();
    }
}