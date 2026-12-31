using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.MQ.Service.Job
{
    public interface IMQSubscribeJob
    {
        void Init();
        Task CheckUpdate();

        Task Start();
        void Stop();
    }
}
