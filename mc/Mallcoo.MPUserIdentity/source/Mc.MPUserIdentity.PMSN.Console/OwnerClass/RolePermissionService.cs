using Mc.MPUserIdentity.Repository;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.PMSN.SysConsole.OwnerClass
{
    /// <summary>
    /// 操作角色中权限点数据
    /// </summary>
    public class RolePermissionService
    {
        /// <summary>
        /// 权限点数据
        /// </summary>
        private PermissionRepo perRep
        {
            get { return RepositoryContainer.Resolve<PermissionRepo>(); }
        }

        /// <summary>
        /// 角色数据
        /// </summary>
        private RoleRepo roleRep
        {
            get { return RepositoryContainer.Resolve<RoleRepo>(); }
        }


        #region GetInstance
        private static readonly Lazy<RolePermissionService> _lazy = new Lazy<RolePermissionService>(() => { return new RolePermissionService(); });
        public static RolePermissionService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private RolePermissionService() { }
        #endregion

        public void OperateData(long oldParentID, long newParentID)
        {
            if (oldParentID < 1 || newParentID < 1)
            {
                Console.WriteLine("参数错误");
            }
            else
            {
                Stopwatch sw = new Stopwatch();
                Console.WriteLine("由于数据删除导致问题处理");
                Console.WriteLine("开始查询删除的权限点集合");
                var permissionList = perRep.GetPerListByParentID(paraentId: oldParentID);
                Console.WriteLine(string.Format("被删除的数据记录数量{0}", permissionList.Count));
                Console.WriteLine("开始查询新增的权限点集合");
                var newPermissionList = perRep.GetPerListByParentID(paraentId: newParentID);
                Console.WriteLine(string.Format("新增数据记录数量{0}", newPermissionList.Count));
                //以老数据为准,把包含新权限点的数据更改为老的权限点数据
                var index = 0;
                foreach (var item in newPermissionList)
                {
                    index++;
                    Console.WriteLine("");
                    Console.WriteLine(string.Format("开始处理第{0}条数据", index));
                    //找到与新数据对应的老数据
                    var findOldPerEn = permissionList.Find(x => x.Name.ToLower() == item.Name.ToLower());
                    if (findOldPerEn != null)
                    {
                        var roleList = roleRep.GetRoleListByPerIdList(perId: item.ID);
                        if (roleList != null && roleList.Count > 0)
                        {
                            Console.WriteLine(string.Format("权限第{0}条查询出来的角色数据共{1}条", index, roleList.Count));
                            var count = 0;
                            foreach (var roleItem in roleList)
                            {
                                count++;
                                Console.WriteLine(string.Format("处理权限第{0}条查询出来的角色第{1}条数据", index, count));
                                var perIdList = roleItem.PermissionIDList;
                                perIdList.Remove(item.ID);
                                perIdList.Add(findOldPerEn.ID);
                                bool isModify = roleRep.ModifyRolePerIdListById(id: roleItem.ID, perIdList: perIdList);
                                if (isModify)
                                {
                                    Console.WriteLine(string.Format("处理中的第{0}条角色处理成功", count));
                                    Console.WriteLine("");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("未找到角色");
                            Console.WriteLine("");
                        }
                    }
                    else
                    {
                        continue;
                    }

                }
            }
        }

        /// <summary>
        /// 同步新旧权限点
        /// </summary>
        public void SyncPermissionOldNew()
        {
            Console.WriteLine("刷数据逻辑开始执行");
            int oldSiteID = 6, newSiteID = 43;
            var PermissionNames = new string[] {
                "cv_OperationRecordExport",
                "cv_OperationRecord",
                "cv_QrCodeDays",
                "cv_SendVoucherRecordExport",
                "cv_SendVoucherRecord",
                "cv_CatSendVoucherExport",
                "cv_CatSendVoucherEdit",
                "cv_CatSendVoucherList"
            };
            Console.WriteLine("查询数据。。。");
            
            var permissions = perRep.GetList(PermissionRepo.Filter.Where(x => PermissionNames.Contains(x.Name)));
            if (permissions == null || permissions.Count <= 0)
            {
                Console.WriteLine("数据查询为空，请检查数据库");
                return;
            }
            var oldP = permissions.Where(x => x.SiteID == oldSiteID).ToDictionary(x => x.Name, x => x.ID);
            var newP = permissions.Where(x => x.SiteID == newSiteID).ToDictionary(x => x.Name, x => x.ID);
            foreach (var name in PermissionNames)
            {
                Console.WriteLine(string.Format("开始刷新{0}权限数据。。。", name));
                roleRep.UpdateMany(
                    f => f.PermissionIDList.Contains(oldP[name]),
                    u => u.AddToSet(x => x.PermissionIDList, newP[name]).AddToSet(x => x.SiteIDList, newSiteID)
                );
            }
            Console.WriteLine("执行完毕，请关闭程序！");
        }


        public void DelPermission()
        {

        }

    }
}
