using Mc.MPUserIdentity.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mc.MPUserIdentity.PMSN.SysConsole.OwnerClass
{
    public class RoleAddPermissionService
    {
        private RoleRepo roleRep
        {
            get { return RepositoryContainer.Resolve<RoleRepo>(); }
        }
        #region GetInstance
        private static readonly Lazy<RoleAddPermissionService> _lazy = new Lazy<RoleAddPermissionService>(() => { return new RoleAddPermissionService(); });
        public static RoleAddPermissionService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private RoleAddPermissionService() { }
        #endregion

        public void AddPermission()
        {
            System.Console.WriteLine("开始为所有角色增加敏感信息权限");
            try
            {
                var permissionId = 2176;
                var filter = RoleRepo.Filter.Empty;
                var update = RoleRepo.Update.AddToSet(x => x.PermissionIDList, permissionId);
                roleRep.UpdateMany(filter, update);
            }
            catch (Exception ex)
            {
                Console.WriteLine("执行失败！原因：" + ex.Message);
            }

            System.Console.WriteLine("执行成功！程序结束。。。");
        }

        /// <summary>
        /// 为包含某的权限点的角色增加另一个权限点
        /// </summary>
        public void AddPermission2()
        {
            System.Console.WriteLine("开始为角色增加权限");
            try
            {
                //MallParkEdit 车场配置编辑
                var existsPermissionId = 1192;
                //MallDiscountConfig  各个业务商场权益配置
                var addPermissionId = 2336;
                //新增权限点对应的站点
                var addSiteID = 2;


                var filter = RoleRepo.Filter.Where(x => x.PermissionIDList.Contains(existsPermissionId));
                var count = roleRep.Count(filter);
                Console.WriteLine("共有{0}个角色需要刷入“各个业务商场权益配置”权限，按任意键确认",count);
                Console.ReadKey();
                var update = RoleRepo.Update.Pull(x => x.PermissionIDList, addPermissionId)
                    .AddToSet(x => x.SiteIDList, addSiteID);
                roleRep.UpdateMany(filter, update);
            }
            catch (Exception ex)
            {
                Console.WriteLine("执行失败！原因：" + ex.Message);
            }

            System.Console.WriteLine("执行成功！程序结束。。。");
        }
    }
}