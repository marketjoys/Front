using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(InfoJoy.WebUI.Startup))]
namespace InfoJoy.WebUI
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
