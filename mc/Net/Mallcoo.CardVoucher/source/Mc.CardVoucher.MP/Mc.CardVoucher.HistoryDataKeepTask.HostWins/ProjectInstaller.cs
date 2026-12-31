using Mc.CardVoucher.TaskService.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.CardVoucher.HistoryDataKeepTask.HostWins
{
    [RunInstaller(true)]
    public partial class ProjectInstaller : System.Configuration.Install.Installer
    {
        private System.ServiceProcess.ServiceInstaller serviceInstaller1;
        public ProjectInstaller()
        {
            InitializeComponent();

            this.serviceInstaller1 = new System.ServiceProcess.ServiceInstaller
            {
                Parent = this.serviceProcessInstaller1,

                StartType = System.ServiceProcess.ServiceStartMode.Automatic,
                ServiceName = IniFileHelper.ReadFile("ServiceName"),
                DisplayName = IniFileHelper.ReadFile("DisplayName"),
                Description = IniFileHelper.ReadFile("Description")
            };
        }
    }
}
