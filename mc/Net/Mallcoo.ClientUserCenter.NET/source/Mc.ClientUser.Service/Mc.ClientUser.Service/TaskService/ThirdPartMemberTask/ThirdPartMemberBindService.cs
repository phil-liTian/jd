using System;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.MemberOpenCenter;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.HF;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.ClientUser.Service.TaskService.ThirdPartMemberTask
{
    public class ThirdPartMemberBindService
    {

        #region 仓储
        private static AddMemberRepo addMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }

        private static AddMemberLogRepo addMemberLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberLogRepo>();
            }
        }

        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static MallCardUpdateTaskRepo mallCardUpdateTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpdateTaskRepo>();
            }
        }
        private static MallCardSNSTaskRepo mallCardSNSTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSTaskRepo>();
            }
        }
        private static ThirdPartMemberBindTaskRepo thirdPartMemberBindTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartMemberBindTaskRepo>();
            }
        }
        #endregion
        /// <summary>
        /// 第三方会员解绑绑定
        /// </summary>
        /// <returns></returns>
        public static async Task ThirdPartMemberBindJob()
        {
            try
            {
                if (MemberOpenManage.IsTaskMax())
                {

                    System.Threading.Thread.SpinWait(1000);
                    Loger.GetInstance.LogInfo(string.Format("Task最大任务书{0}，Task队列数量{1}", MemberOpenManage.Max, MemberOpenManage.TaskPoll.Count()));
                    return;
                }

                var item = await thirdPartMemberBindTaskRepo.FindOneAndUpdateAsync(t => t.SyncState == SyncState.Processing && t.Status == Mall.Enum.Status.Normal && (t.LockSate == 0 || (t.LockSate == 1 && t.StartTime < DateTime.Now.AddMinutes(-2))), ThirdPartMemberBindTaskRepo.Update.Set("StartTime", DateTime.Now).Set("LockSate", 1));
                if (item != null)
                {
                    //await MemberOpenManage.ThirdPartMemberBindBusiness(item);
                    MemberOpenManage.StartOne<ThirdPartMemberBindTask>(item, MemberOpenManage.ThirdPartMemberBindBusiness);
                }
                else
                {
                    var starttime = DateTime.Now;
                }
            }
            catch (Exception ex)
            {

            }
        }
    }
}
