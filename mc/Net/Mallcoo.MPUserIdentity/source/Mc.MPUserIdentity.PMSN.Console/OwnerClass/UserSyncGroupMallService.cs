using Mc.Mall.SharedRepository;
using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.MPUserIdentity.PMSN.SysConsole.OwnerClass
{
    public class UserSyncGroupMallService
    {
        #region 仓储
        UserBiz mpuserBiz
        {
            get { return ServiceContainer.Resolve<UserBiz>(); }
        }
        MPUserRepo mpuserRep
        {
            get { return RepositoryContainer.Resolve<MPUserRepo>(); }
        }

        MallRepo mallRepo
        {
            get { return RepositoryContainer.Resolve<MallRepo>(); }
        }
        MallGroupRepo mallGroupRepo
        {
            get { return RepositoryContainer.Resolve<MallGroupRepo>(); }
        }
        MallSubGroupRepo mallSubRepo
        {
            get { return RepositoryContainer.Resolve<MallSubGroupRepo>(); }
        }
        #endregion

        #region 实例
        private static readonly Lazy<UserSyncGroupMallService> _lazy = new Lazy<UserSyncGroupMallService>(() => { return new UserSyncGroupMallService(); });
        public static UserSyncGroupMallService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private UserSyncGroupMallService() { }
        #endregion

        public void SyncGroupMall()
        {
        A: Console.WriteLine("请输入数字以选择需要更新的用户类型：2代表单商场用户，4代表多商场用户，6代表运营用户");
            var read = Console.ReadLine();
            if (read != "2" && read != "4" && read != "6")
            {
                Console.WriteLine("输入错误！请重新输入！");
                goto A;
            }
            var users = mpuserBiz.GetSyncGroupMallUser(int.Parse(read));
            if (users == null && users.Count == 0)
            {
                Console.WriteLine("没有需要更新的用户");
                return;
            }
            users = users.FindAll(x => x.MallIDList.Exists(m => m > 10000));
            Console.WriteLine("共有{0}条用户信息需要同步，按任意键开始同步!", users.Count);
            Console.ReadKey();
            var allMalls = mallRepo.GetAllMallList();
            var success = 0;
            var failed = 0;
            foreach (var user in users)
            {
                Console.WriteLine("开始更新用户:ID{0},Name:{1}。。。", user.ID, user.Name);
                try
                {
                    var userMalls = allMalls.FindAll(x => user.MallIDList.Contains(x.ID));
                    if (userMalls.Count > 0)
                    {
                        user.GroupIDList = userMalls.FindAll(x => x.GroupID.HasValue).Select(x => x.GroupID.Value).Distinct().ToList();
                        user.SubGroupIDList = userMalls.FindAll(x => x.SubGroupID.HasValue).Select(x => x.SubGroupID.Value).Distinct().ToList();
                    }
                    mpuserRep.UpdateOne(x => x.ID == user.ID, MPUserRepo.Update.Set(x => x.GroupIDList, user.GroupIDList).Set(x => x.SubGroupIDList, user.SubGroupIDList));
                    Console.WriteLine("更新成功！");
                    success++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("更新失败：" + ex.Message);
                    failed++;
                }

            }
            Console.WriteLine("更新完成！共{0}用户，更新成功{1}个，更新失败{2}个。", users.Count, success, failed);
        }
    }
}