
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.ThirdPartAgent.Interface;
using Mc.ClientUser.ThirdPartAgent.Agent;
using Mc.ClientUser.Repository;
using MongoDB.Repository;

namespace Mc.ClientUser.ThirdPartAgent
{
    public static class ThirdPartContext
    {

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        static ThirdPartContext()
        {

        }

        private static Dictionary<long, IUser> dicList = new Dictionary<long, IUser>();


        public static async Task<IUser> GetUserHelper(long mallID)
        {
            IUser agent = null;
            if (mallID >= 10000)
            {
                var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID,includeFieldExp:t=>new { t.ID,t.CRMType,t.IsThirdCRM});
                if (mallcardsetting != null)
                {
                    if (mallcardsetting.CRMType == 3)
                    {
                        agent = new CRM2_Agent();
                    }
                    else if (mallcardsetting.CRMType == 4)
                    {
                        agent = new CRM2_Local_Agent();
                    }
                    else if (mallcardsetting.CRMType == 5)
                    {
                        agent = new CRM3_Local_Agent();
                    }
                    else if (mallcardsetting.CRMType == 6)
                    {
                        agent = new CRM3_Agent();
                    }
                    else if (mallcardsetting.CRMType == 2|| mallcardsetting.IsThirdCRM)
                    {
                        agent = new CRM0_Agent();
                    }
                    else
                    {
                        agent = new CRM1_Agent();
                    }
                }
                else
                {
                    agent = new CRM1_Agent();
                }
            }
            else
            {
                agent = new CRMItem_Agent();
            }
            return agent;
        }

        public static async Task<IUser> GetThirdAgent(long mallID)
        {
            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID,includeFieldExp:t=>new {t.CRMType });
            if (mallcardsetting.CRMType == 3) return new CRM2_Agent();
            IUser agent = new CRM0_Agent();
            return agent;
        }
    }
}
