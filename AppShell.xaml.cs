namespace Moviehub
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("Watchplan", typeof(Watchplan));
            Routing.RegisterRoute("FertigGesehen", typeof(FertigGesehen));
            Routing.RegisterRoute("Homepage", typeof(Homepage));
            Routing.RegisterRoute("MomentanAmSchauen", typeof(MomentanAmSchauen));
        }
    }
}
