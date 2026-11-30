namespace Tooded_EFCore;

public partial class LoginForm : Form
{
    private readonly TextBox txtEmail = new(), txtParool = new();
    private readonly Button btnLogin = new(), btnRegistreeri = new();
    private readonly Label lblVeateade = new();

    public LoginForm()
    {
        InitializeComponent();
        Text = "Sisselogimine";
        ClientSize = new Size(300, 260);

        txtEmail.SetBounds(30, 30, 240, 27);
        txtEmail.PlaceholderText = "E-post";
        txtParool.SetBounds(30, 70, 240, 27);
        txtParool.PlaceholderText = "Parool";
        txtParool.UseSystemPasswordChar = true;     // näitab punkte

        btnLogin.SetBounds(30, 110, 240, 35);
        btnLogin.Text = "Logi sisse";
        btnLogin.Click += btnLogin_Click;

        btnRegistreeri.SetBounds(30, 155, 240, 30);
        btnRegistreeri.Text = "Registreeri uus kasutaja";
        btnRegistreeri.Click += btnRegistreeri_Click;

        lblVeateade.SetBounds(30, 195, 240, 40);
        lblVeateade.ForeColor = Color.Red;

        AcceptButton = btnLogin;   // Enter-klahv vajutab nuppu
        Controls.AddRange(new Control[] { txtEmail, txtParool, btnLogin, btnRegistreeri, lblVeateade });
    }

    private void btnRegistreeri_Click(object? sender, EventArgs e)
    {
        using var vorm = new RegistreeriForm();
        if (vorm.ShowDialog() != DialogResult.OK) return;

        txtEmail.Text = vorm.UusEmail;   // eeltäidab sisselogimise
        txtParool.Clear();
        lblVeateade.Text = "";
        txtParool.Focus();
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim().ToLower();

        using var db = new ToodedContext();
        var kasutaja = db.Kasutajad.FirstOrDefault(k => k.Email == email);

        // Sama teade mõlemal juhul: võõras ei saa teada, kas selline e-post on olemas
        if (kasutaja == null || !PasswordHelper.Verify(txtParool.Text, kasutaja.ParoolHash))
        {
            lblVeateade.Text = "Vale e-post või parool.";
            txtParool.Clear();
            return;
        }

        AktiivneKasutaja.Id = kasutaja.Id;
        AktiivneKasutaja.Nimi = kasutaja.Nimi;
        AktiivneKasutaja.Roll = kasutaja.Roll;

        var menyy = new FormMain();
        menyy.FormClosed += (s, a) => Close();   // menüü sulgemine lõpetab programmi
        menyy.Show();
        Hide();
    }
}