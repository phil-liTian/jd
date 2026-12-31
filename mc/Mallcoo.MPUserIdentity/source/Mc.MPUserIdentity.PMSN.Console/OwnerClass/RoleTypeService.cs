using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.PMSN.SysConsole.OwnerClass
{
    public class RoleTypeService
    {
        /// <summary>
        /// 角色数据
        /// </summary>
        private RoleRepo roleRep
        {
            get { return RepositoryContainer.Resolve<RoleRepo>(); }
        }

        #region GetInstance
        private static readonly Lazy<RoleTypeService> _lazy = new Lazy<RoleTypeService>(() => { return new RoleTypeService(); });
        public static RoleTypeService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private RoleTypeService() { }
        #endregion

        /// <summary>
        /// 同步角色权限类型
        /// </summary>
        public void SyncRoleType()
        {
            try
            {
                Console.WriteLine("正在同步通用角色");
                var filter1 = RoleRepo.Filter.Where(x => (x.MallGroupID == null || x.MallGroupID == 0) && (x.MallID == null || x.MallID == 0));
                var update1 = RoleRepo.Update.Set(x => x.RoleType, Enum.RoleType.Currency);
                var count1 = roleRep.Count(filter1);
                Console.WriteLine("共有" + count1 + "个通用角色需要同步");
                var result1 = roleRep.UpdateMany(filter1, update1);
                Console.WriteLine("通用角色同步完成");

                Console.WriteLine("正在同步集团角色");
                var filter2 = RoleRepo.Filter.Where(x => x.MallGroupID != null && x.MallGroupID > 0 && (x.MallID == null || x.MallID == 0));
                var update2 = RoleRepo.Update.Set(x => x.RoleType, Enum.RoleType.MallGroup);
                var count2 = roleRep.Count(filter2);
                Console.WriteLine("共有" + count2 + "个集团角色需要同步");
                var result2 = roleRep.UpdateMany(filter2, update2);
                Console.WriteLine("集团角色同步完成");

                Console.WriteLine("正在同步商场角色");
                var filter3 = RoleRepo.Filter.Where(x => (x.MallGroupID == null || x.MallGroupID == 0) && x.MallID != null && x.MallID > 0);
                var update3 = RoleRepo.Update.Set(x => x.RoleType, Enum.RoleType.Mall);
                var count3 = roleRep.Count(filter3);
                Console.WriteLine("共有" + count3 + "个商场角色需要同步");
                var result3 = roleRep.UpdateMany(filter3, update3);
                Console.WriteLine("商场角色同步完成");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
}
