using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(SimpleEcommerceProject.Startup))]
namespace SimpleEcommerceProject
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
