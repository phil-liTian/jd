using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Mall.PromotionService.HostWinS
{
    [RunInstaller(true)]
    public partial class ProjectInstaller : System.Configuration.Install.Installer
    {
        public ProjectInstaller()
        {
            InitializeComponent();

            this.serviceInstaller1.ServiceName = IniFileHelper.ReadFile("setting", "ServiceName");
            this.serviceInstaller1.DisplayName = IniFileHelper.ReadFile("setting", "DisplayName");
            this.serviceInstaller1.Description = IniFileHelper.ReadFile("setting", "Description");

            this.serviceInstaller1.StartType = System.ServiceProcess.ServiceStartMode.Automatic;
        }
    }
}
