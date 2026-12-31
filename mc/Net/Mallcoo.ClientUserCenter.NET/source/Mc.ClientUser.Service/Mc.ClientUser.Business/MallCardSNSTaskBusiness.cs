using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    public static class MallCardSNSTaskBusiness
    {
        private static MallCardSNSTaskRepo mallCardSNSTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSTaskRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        
        private static MeiTuanMemberCardConfigRepo meiTuanMemberCardConfigRepo => RepositoryContainer.Resolve<MeiTuanMemberCardConfigRepo>();
        private static DouyinUserSNSInfoRepo douyinUserSNSInfoRepo => RepositoryContainer.Resolve<DouyinUserSNSInfoRepo>();


        public static async Task AddTask(MallCardSNSTask task)
        {
            try
            {
                var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == task.MallID);
                if (mallconfig != null 
                    && (mallconfig.CRMSNSTypeList?.Count > 0
                        || await WxMemberCardBusiness.CheckWxMemberCardConfigIsOpen(task.MallID)
                        || await meiTuanMemberCardConfigRepo.IsEnabledAsync(task.MallID))
                        || await douyinUserSNSInfoRepo.IsEnabledAsync(task.UserID))
                {
                    await mallCardSNSTaskRepo.InsertAsync(task);
                }
            }
            catch (Exception ex)
            {

                throw ex;

            }
        }
    }
}
