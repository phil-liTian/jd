

using System;
using System.Collections.Generic;
using System.Configuration;

namespace Mc.MPUserIdentity.PMSN.SysConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Module();
        }

        /// <summary>
        /// 控制台输出
        /// </summary>
        private static void Module()
        {
            //var oldRoleID = Convert.ToInt32(ConfigurationManager.AppSettings["OldRoleID"]);
            //var newRoleID = Convert.ToInt32(ConfigurationManager.AppSettings["NewRoleID"]);
            //var userStr = ConfigurationManager.AppSettings["UserIDList"];
            //技术
            var TechnologyRoleIDList = ConfigurationManager.AppSettings["TechnologyRoleIDList"];
            //数据
            var DataRoleIDList = ConfigurationManager.AppSettings["DataRoleIDList"];
            //区域
            var RegionRoleIDList = ConfigurationManager.AppSettings["RegionRoleIDList"];
            //项目部
            var ProjectRoleIDList = ConfigurationManager.AppSettings["ProjectRoleIDList"];
            //人事部
            var PersonnelRoleIDList = ConfigurationManager.AppSettings["PersonnelRoleIDList"];
            //其他部
            var OtherRoleIDList = ConfigurationManager.AppSettings["OtherRoleIDList"];
            //启用
            var IsUse = Convert.ToInt32(ConfigurationManager.AppSettings["IsUse"]);

            Console.WriteLine("刷数据控制台启动!");
        start: Console.WriteLine("请选择您要使用的功能：（输入功能前面的数字并按回车键确认）");
            Console.WriteLine();
            Console.WriteLine("......................................");
            Console.WriteLine("1、非超级管理员拥有超级管理员权限");
            Console.WriteLine("......................................");
            Console.WriteLine("2、角色对应权限点数据处理");
            Console.WriteLine("......................................");
            Console.WriteLine("3、运营帐号被设置为内部帐号回收");
            Console.WriteLine("......................................");
            Console.WriteLine("4、清理账号然后批量新建");
            Console.WriteLine("......................................");
            Console.WriteLine("5、批量修改问题数据");
            Console.WriteLine("......................................");
            Console.WriteLine("6、重置所有内部用户与运营用户账号密码(admin除外)");
            Console.WriteLine("......................................");
            Console.WriteLine("7、吾悦猫管家账号手机号对应刷数据");
            Console.WriteLine("......................................");
            Console.WriteLine("8、同步用户集团子集团信息");
            Console.WriteLine("......................................");
            Console.WriteLine("9、同步新旧权限点");
            Console.WriteLine("......................................");
            Console.WriteLine("10、吾悦账号权限点导出");
            Console.WriteLine("......................................");
            Console.WriteLine("11、吾悦角色权限点同步");
            Console.WriteLine("......................................");
            Console.WriteLine("12、角色类型刷新");
            Console.WriteLine("......................................");
            Console.WriteLine("13、所有角色增加敏感信息权限");
            Console.WriteLine("......................................");
            Console.WriteLine("14、为包含“车场配置编辑”权限的角色增加“各个业务商场权益配置”权限");
            Console.WriteLine("......................................");
            Console.WriteLine("15、为吾悦集团商场商家用户刷新角色数据");
            Console.WriteLine("......................................");
            Console.WriteLine("16、同步用户组织关系");
            Console.WriteLine("......................................");
            Console.WriteLine("17、CRM1.0用户导出");
            Console.WriteLine("......................................");
            Console.WriteLine("18、批量设置弱口令");
            Console.WriteLine("......................................");
            Console.WriteLine("19、批量冻结用户");
            Console.WriteLine("......................................");
        choseOpt: Console.WriteLine("请选择您要进行的操作！");

            var opt = Console.ReadLine();
            switch (opt)
            {
                case "1":
                    //OwnerClass.UserModifyService.GetInstance.OperationData();
                    Console.WriteLine("服务已经停止");
                    break;
                case "2":
                    //OwnerClass.RolePermissionService.GetInstance.OperateData(oldParentID: oldRoleID, newParentID: newRoleID);
                    Console.WriteLine("服务已经停止");
                    break;
                case "3":
                    //if (!string.IsNullOrEmpty(userStr))
                    //{
                    //    var userStrArr = userStr.Split(',');
                    //    var userIDList = new List<long>();
                    //    //var iNums = Array.ConvertAll<string, long>(userStrArr, s => long.Parse(s));
                    //    for(var i = 0; i < userStrArr.Length; i++)
                    //    {
                    //        userIDList.Add(Convert.ToInt64(userStrArr[i]));
                    //    }

                    //    OwnerClass.UserModifyService.GetInstance.ModifyUserType(userIdList: userIDList);
                    //}
                    Console.WriteLine("服务已经停止");
                    break;
                case "4":
                    //if(!string.IsNullOrEmpty(TechnologyRoleIDList) && !string.IsNullOrEmpty(DataRoleIDList) && !string.IsNullOrEmpty(RegionRoleIDList) && !string.IsNullOrEmpty(ProjectRoleIDList) && !string.IsNullOrEmpty(PersonnelRoleIDList) && !string.IsNullOrEmpty(OtherRoleIDList))
                    //{
                    //    #region 获取角色
                    //    //技术部
                    //    var _TechnologyRoleIDList = GetRoleIDList(TechnologyRoleIDList) ;
                    //    //数据部
                    //    var _DataRoleIDList = GetRoleIDList(DataRoleIDList);
                    //    //区域
                    //    var _RegionRoleIDList = GetRoleIDList(RegionRoleIDList);
                    //    //项目部
                    //    var _ProjectRoleIDList = GetRoleIDList(ProjectRoleIDList);
                    //    //人事部
                    //    var _PersonnelRoleIDList = GetRoleIDList(PersonnelRoleIDList);
                    //    //其他部门
                    //    var _OtherRoleIDList = GetRoleIDList(OtherRoleIDList);

                    //    #endregion 

                    //    OwnerClass.UserDataModifyService.GetInstance.GetExcelData(isUse:IsUse, technologyRoleIDList: _TechnologyRoleIDList,
                    //                     dataRoleIDList: _DataRoleIDList,
                    //                     regionRoleIDList: _RegionRoleIDList,
                    //                     projectRoleIDList: _ProjectRoleIDList,
                    //                     personnelRoleIDList: _PersonnelRoleIDList,
                    //                     otherRoleIDList: _OtherRoleIDList);

                    //}
                    //else
                    //{
                    //    Console.WriteLine("还为启用控制台或角色数据错误");
                    //}
                    Console.WriteLine("服务已经停止");
                    break;
                case "5":
                    //OwnerClass.UserDataModifyService.GetInstance.ModifyUserMallIDList();
                    Console.WriteLine("服务已经停止");
                    break;
                case "6":
                    //OwnerClass.UserDataModifyService.GetInstance.ModifyUserMallIDList();
                    //OwnerClass.ResetUserPwd.GetInstance.ResetUser_Pwd();
                    Console.WriteLine("服务已经停止");
                    break;
                case "7":
                    //OwnerClass.UserMobileSyncService.GetInstance.SyncMobile();
                    Console.WriteLine("服务已经停止");
                    break;
                case "8":
                    OwnerClass.UserSyncGroupMallService.GetInstance.SyncGroupMall();
                    //Console.WriteLine("服务已经停止");
                    break;
                case "9":
                    //OwnerClass.RolePermissionService.GetInstance.SyncPermissionOldNew();
                    Console.WriteLine("服务已经停止");
                    break;
                case "10":
                    //OwnerClass.ExportUserRolePermissionService.GetInstance.WuYueExport();
                    Console.WriteLine("服务已经停止");
                    break;
                case "11":
                    //OwnerClass.WuYuePermissionSync.GetInstance.SyncPermission();
                    Console.WriteLine("服务已经停止");
                    break;
                case "12":
                    //OwnerClass.RoleTypeService.GetInstance.SyncRoleType();
                    Console.WriteLine("服务已经停止");
                    break;
                case "13":
                    //OwnerClass.RoleAddPermissionService.GetInstance.AddPermission();
                    Console.WriteLine("服务已经停止");
                    break;
                case "14":
                    //OwnerClass.RoleAddPermissionService.GetInstance.AddPermission2();
                    Console.WriteLine("服务已经停止");
                    break;
                case "15":
                    //OwnerClass.WuYuePermissionSync.GetInstance.UserAddRole();
                    Console.WriteLine("服务已经停止");
                    break;
                case "16":
                    //OwnerClass.UserSyncOrganizationService.GetInstance.SyncOrganization();
                    Console.WriteLine("服务已经停止");
                    break;
                case "17":
                    //OwnerClass.ExportUserRolePermissionService.GetInstance.CRM1UserWxport();
                    Console.WriteLine("服务已经停止");
                    break;
                case "18":
                    OwnerClass.BatchWeakPwdService.GetInstance.BatchWeakPwd();
                    break;
                case "19":
                    OwnerClass.BatchFreezeUserService.GetInstance.BatchFreezeUser();
                    break;
                default:
                    Console.WriteLine("未找到对应的操作（输入操作前面的数字，并按回车键确认就行）");
                    goto choseOpt;
            }
            Console.WriteLine("");
            Console.WriteLine("两次次回车后将重新开始下次操作");
            Console.ReadLine();
            Console.ReadLine();
            goto start;
        }

        #region 通过配置获取角色数据
        /// <summary>
        /// 获取角色数据
        /// </summary>
        /// <param name="strRoleIdList"></param>
        /// <returns></returns>
        private static List<long> GetRoleIDList(string strRoleIdList)
        {
            var roleIDList = new List<long>();
            var roleIdArr = strRoleIdList.Split(',');
            for (var i = 0; i < roleIdArr.Length; i++)
            {
                roleIDList.Add(Convert.ToInt64(roleIdArr[i]));
            }
            return roleIDList;
        }
        #endregion 

        private static void StartInit()
        {

        }
    }
}
