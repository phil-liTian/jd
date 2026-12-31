using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Concurrent;
using System.Data;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Helper;
using Mc.Util;

namespace Mc.MPUserIdentity.PMSN.SysConsole.OwnerClass
{
    public class ExportUserRolePermissionService
    {
        /// <summary>
        /// 用户数据
        /// </summary>
        private MPUserRepo mpuserRep
        {
            get { return RepositoryContainer.Resolve<MPUserRepo>(); }
        }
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
        private static readonly Lazy<ExportUserRolePermissionService> _lazy = new Lazy<ExportUserRolePermissionService>(() => { return new ExportUserRolePermissionService(); });
        public static ExportUserRolePermissionService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private ExportUserRolePermissionService() { }
        #endregion

        public void WuYueExport()
        {
            //吾悦集团的所有商场
            var WuYueMallIDS = new List<long> {11106, 11003, 11000, 10997, 10995, 10993, 10991, 10989, 10987, 10985, 10983, 10981, 10979, 10977, 10975,
                10973, 10971, 10969, 10967, 10965, 10963, 10961, 10917, 10866, 10817, 10815, 10813, 10811, 10809, 10807, 10805, 10803, 10801,
                10799, 10797, 10760, 10754, 10752, 10741, 10739, 10737, 10735, 10733, 10710, 10708, 10706, 10704, 10702, 10700, 10698, 10696,
                10694, 10692, 10690, 10687, 10685, 10683, 10681, 10679, 10677, 10675, 10673, 10658, 10656, 10654, 10653 };
            //测试商场
            var TestMallIDS = new List<long> { 10008 };
            //用户类型
            var userTypes = new List<CMSUserType> { CMSUserType.MallUser, CMSUserType.GroupMallUser, CMSUserType.ShopUser, CMSUserType.GroupShopUser, CMSUserType.MallGroupUser };

            //用户结果集
            var users = mpuserRep.GetList(
                x => x.MallIDList.Any(y => TestMallIDS.Contains(y)) && userTypes.Contains(x.IdentityType),
                x => new { x.ID, x.Name, x.NickName, x.IdentityType, x.MallIDList, x.MallName, x.ShopIDList, x.ShopName, x.RoleIDList, x.RoleName, x.Status, x.Createtime, x.LastLoginTime }
                );
            //角色结果集
            var roleIds = new List<long>();
            foreach (var user in users)
            {
                roleIds = roleIds.Union(user.RoleIDList).ToList();
            }
            var rols = roleRep.GetList(x => roleIds.Contains(x.ID));
            //权限结果集
            var permissionIds = new List<long>();
            foreach (var role in rols)
            {
                permissionIds = permissionIds.Union(role.PermissionIDList).ToList();
            }
            var permissions = perRep.GetList(x => permissionIds.Contains(x.ID));
            //当前目录
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            //文件名
            string userFileName = "吾悦用户" + GUDIHelper.GetBy16();

            Mc.Web.Util.ExcelHelper.ExportExcel(GetUserDataTable(users, rols), baseDir, userFileName + ".xls", "账号字段");

            string roleperFileName = "角色信息" + GUDIHelper.GetBy16();

            Mc.Web.Util.ExcelHelper.ExportExcel(GetRolePermissionDataTable(rols, permissions), baseDir, roleperFileName + ".xls", "角色信息");
        }


        public void CRM1UserWxport()
        {
            //吾悦集团的所有商场
            var mallIds = new List<long> { 10007, 10010, 10032, 10041, 10113, 10128, 10142, 10146, 10224, 10248, 10255, 10260, 10263, 10273, 10317,
                10318, 10325, 10335, 10367, 10371, 10436, 10460, 10484, 10520, 10535, 10537, 10554, 10557, 10560, 10663, 10670, 10677, 10716, 10717,
                10719, 10729, 10759, 10825, 10828, 10831, 10851, 10852, 10859, 10862, 10877, 10887, 10901, 10909, 10933, 10936, 10954, 11017, 11019,
                11020, 11021, 11043, 11045, 11076, 11103, 11109, 11121, 11134, 11136, 11142, 11147, 11162, 11179, 11200, 11206, 11207, 11221, 11223,
                11235, 11243, 11259, 11262, 11289, 11291, 11298, 11300, 11382, 11427, 11429, 11459, 11487, 11488, 11497, 11499, 11505, 11508, 11524,
                11561, 11565, 11567, 11579, 11581, 11599, 11615, 11621, 11630, 11680, 11707, 11871, 11891, 11900, 11923, 11935, 11973, 11975, 11976 };
            //测试商场
            var TestMallIDS = new List<long> { 10008 };

            //用户结果集
            var users = mpuserRep.GetList(
                x => x.MallIDList.Any(y => mallIds.Contains(y)) && x.IdentityType == CMSUserType.MallUser,
                x => new { x.ID, x.Name, x.NickName, x.IdentityType, x.MallIDList, x.MallName, x.RoleIDList, x.RoleName, x.Status, x.Createtime, x.LastLoginTime }
                );
            //角色结果集
            var roleIds = new List<long>();
            foreach (var user in users)
            {
                roleIds = roleIds.Union(user.RoleIDList).Distinct().ToList();
            }
            var rols = roleRep.GetList(x => roleIds.Contains(x.ID));
            ////权限结果集
            //var permissionIds = new List<long>();
            //foreach (var role in rols)
            //{
            //    permissionIds = permissionIds.Union(role.PermissionIDList).ToList();
            //}
            //var permissions = perRep.GetList(x => permissionIds.Contains(x.ID));
            //当前目录
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            //文件名
            string userFileName = "CRM1用户" + GUDIHelper.GetBy16();

            Mc.Web.Util.ExcelHelper.ExportExcel(GetUserDataTable(users, rols), baseDir, userFileName + ".xls", "账号字段");

            //string roleperFileName = "角色信息" + GUDIHelper.GetBy16();

            //Mc.Web.Util.ExcelHelper.ExportExcel(GetRolePermissionDataTable(rols, permissions), baseDir, roleperFileName + ".xls", "角色信息");
        }

        private DataTable GetUserDataTable(List<CMSUser> userList, List<Role> roles)
        {
            var roleDic = roles.ToDictionary(x => x.ID, x => x.Name);
            var table = new DataTable();
            table.Columns.Add("用户ID", typeof(string));
            table.Columns.Add("账号", typeof(string));
            table.Columns.Add("昵称", typeof(string));
            table.Columns.Add("用户类型", typeof(string));
            table.Columns.Add("商场ID", typeof(string));
            //table.Columns.Add("商场名称", typeof(string));
            //table.Columns.Add("店铺权限", typeof(string));
            table.Columns.Add("功能角色", typeof(string));
            table.Columns.Add("状态", typeof(string));
            table.Columns.Add("创建时间", typeof(string));
            table.Columns.Add("上次登录时间", typeof(string));

            foreach (var user in userList)
            {
                DataRow row = table.NewRow();
                row["用户ID"] = user.ID;
                row["账号"] = user.Name;
                row["昵称"] = user.NickName;
                row["用户类型"] = GetIdentityCN(user.IdentityType);
                row["商场ID"] = user.MallIDList.JoinWith(',');
                //row["商场名称"] = user.ShopName;
                row["功能角色"] = GetRoleNames(user.RoleIDList, roleDic);
                row["状态"] = GetStatusCN(user.Status);
                row["创建时间"] = user.Createtime.ToString("yyyy-MM-dd HH:mm:ss");
                row["上次登录时间"] = user.LastLoginTime.HasValue ? user.LastLoginTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                table.Rows.Add(row);
            }
            return table;
        }

        private DataTable GetRolePermissionDataTable(List<Role> roleList, List<Permission> perList)
        {

            var perDic = perList.ToDictionary(x => x.ID, x => x.Desc);
            var table = new DataTable();
            table.Columns.Add("角色", typeof(string));
            table.Columns.Add("权限", typeof(string));
            foreach (var role in roleList)
            {
                DataRow row = table.NewRow();
                row["角色"] = role.Name;
                row["权限"] = GetPermissionCN(role.PermissionIDList, perDic);
                table.Rows.Add(row);
            }
            return table;
        }

        private string GetIdentityCN(CMSUserType identity)
        {
            switch (identity)
            {
                case CMSUserType.InnerUser:
                    return "内部用户";
                case CMSUserType.MallUser:
                    return "单商场用户";
                case CMSUserType.ShopUser:
                    return "单商户用户";
                case CMSUserType.GroupMallUser:
                    return "多商场用户";
                case CMSUserType.GroupShopUser:
                    return "多商户用户";
                case CMSUserType.OperatingUser:
                    return "运营用户";
                case CMSUserType.SupplierUser:
                    return "供应商用户";
                case CMSUserType.MallGroupUser:
                    return "集团用户";
                default:
                    return string.Empty;
            }
        }

        private string GetStatusCN(int status)
        {
            switch (status)
            {
                case 1:
                    return "正常";
                case 0:
                    return "未启用";
                case -1:
                    return "禁用";
                default:
                    return "";
            }

        }

        private string GetRoleNames(List<long> roleId, Dictionary<long, string> roleDic)
        {
            var roleNameList = new List<string>();
            foreach (var id in roleId)
            {
                if (roleDic.ContainsKey(id))
                {
                    roleNameList.Add(roleDic[id]);
                }
            }
            return roleNameList.JoinWith(',');
        }

        private string GetPermissionCN(List<long> perIds, Dictionary<long, string> perDic)
        {
            var perCNList = new List<string>(); ;
            foreach (var id in perIds)
            {
                if (perDic.ContainsKey(id))
                {
                    perCNList.Add(perDic[id]);
                }
            }
            return perCNList.JoinWith(',');
        }
    }
}