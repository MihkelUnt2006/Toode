namespace Tooded_EFCore;

public partial class FormMain : Form
{
    private readonly Button btnTooted = new(), btnPood = new(), btnArve = new(), btnOstud = new();
    private readonly Label lblLaoseis = new();

    public FormMain()
    {
        InitializeComponent();
        Text = "Peamenüü";
        ClientSize = new Size(260, 250);

        SeaNupp(btnTooted, "Tootehaldus", 30, (s, e) => Ava(new Form2()));
        SeaNupp(btnPood, "Pood", 80, (s, e) => Ava(new Form3()));
        SeaNupp(btnArve, "Ostukorv ja arve", 130, (s, e) => Ava(new ArveForm()));
        SeaNupp(btnOstud, "Ostude ajalugu", 180, (s, e) => Ava(new OstudForm()));

        lblLaoseis.SetBounds(30, 226, 200, 18);
        Controls.AddRange(new Control[] { btnTooted, btnPood, btnArve, btnOstud, lblLaoseis });

        btnTooted.Enabled = AktiivneKasutaja.OnAdmin;
        Text = $"Peamenüü – {AktiivneKasutaja.Nimi}";

        UuendaLaoMarget();
    }

 
    private void UuendaLaoMarget()
    {
        if (!AktiivneKasutaja.OnAdmin) return;

        using var db = new ToodedContext();
        int vahe = db.Toodetabel.Count(t => t.Kogus < 3);
        lblLaoseis.Text = vahe == 0 ? "Laoseis on korras." : $"Väike laoseis: {vahe} toodet";
    }

    private void SeaNupp(Button nupp, string tekst, int y, EventHandler kasitleja)
    {
        nupp.Text = tekst;
        nupp.SetBounds(30, y, 200, 40);
        nupp.Click += kasitleja;
    }

    private void Ava(Form vorm)
    {
        using (vorm)         
            vorm.ShowDialog();

        UuendaLaoMarget(); 
    }
}