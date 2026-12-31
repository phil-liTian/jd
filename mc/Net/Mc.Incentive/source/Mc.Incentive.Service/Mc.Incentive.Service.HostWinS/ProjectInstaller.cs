using Mc.Incentive.Service.HostWinS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.HostWins
{
    [RunInstaller(true)]
    public partial class ProjectInstaller : System.Configuration.Install.Installer
    {
        private System.ServiceProcess.ServiceInstaller serviceInstaller1;

        public ProjectInstaller()
        {
            InitializeComponent();

            this.serviceInstaller1 = new System.ServiceProcess.ServiceInstaller();
            this.serviceInstaller1.Parent = this.serviceProcessInstaller1;

            this.serviceInstaller1.StartType = System.ServiceProcess.ServiceStartMode.Automatic;
            this.serviceInstaller1.ServiceName = IniFileHelper.ReadFile("setting", "ServiceName");
            this.serviceInstaller1.DisplayName = IniFileHelper.ReadFile("setting", "DisplayName");
            this.serviceInstaller1.Description = IniFileHelper.ReadFile("setting", "Description");
        }
    }
}
