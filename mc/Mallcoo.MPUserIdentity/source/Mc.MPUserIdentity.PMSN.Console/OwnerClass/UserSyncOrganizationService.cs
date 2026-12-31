using Mc.Mall.Entity;
using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Mc.MPUserIdentity.Helper;
using Mc.MPUserIdentity.Entity;

namespace Mc.MPUserIdentity.PMSN.SysConsole.OwnerClass
{
    public class UserSyncOrganizationService
    {
        #region 仓储
        UserBiz mpuserBiz
        {
            get { return ServiceContainer.Resolve<UserBiz>(); }
        }
        OrganizationRepository orgRepo
        {
            get { return ServiceContainer.Resolve<OrganizationRepository>(); }
        }
        #endregion

        #region 实例
        private static readonly Lazy<UserSyncOrganizationService> _lazy = new Lazy<UserSyncOrganizationService>(() => { return new UserSyncOrganizationService(); });
        public static UserSyncOrganizationService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private UserSyncOrganizationService() { }
        #endregion

        public void SyncOrganization()
        {
            Console.WriteLine("开始执行组织架构数据数据同步功能。。。");
            Console.WriteLine("查询组织信息。。。");
            //组织架构数据
            var organization = orgRepo.GetAllOrgList();
            if (organization.Count == 0)
            {
                Console.WriteLine("无法查询组织信息，请确认组织架构数据已生成！");
                Console.WriteLine("按任意键结束！");
                Console.ReadKey();
                return;
            }
            var groupCount = organization.Count(x => x.Type == 1);
            var mallCount = organization.Count(x => x.Type == 3);
            var projectGroupCount = organization.Count(x => x.Type == 2);
            Console.WriteLine("共查询到组织架构数据{0}条，其中集团{1}条、项目组{2}条，商场{3}条，输入Y继续执行。。。", organization.Count, groupCount, projectGroupCount, mallCount);
            var read = Console.ReadLine();
            if (read != "Y")
            {
                return;
            }
            Console.WriteLine("开始刷新运营用户数据。。。");
            //运营用户
            var optionUser = mpuserBiz.GetCMSUserListByUserType(Enum.CMSUserType.OperatingUser);
            //optionUser = optionUser.FindAll(x => x.ID == 23802);
            GetUserOrganization(optionUser, organization);
            var updateResult1 = mpuserBiz.SaveUserOrganization(optionUser);
            Console.WriteLine("运营用户共{0},成功{1}，失败{2}", optionUser.Count, updateResult1.Item1, updateResult1.Item2);

            Console.WriteLine("开始刷新集团用户数据。。。");
            //集团用户
            var groupUser = mpuserBiz.GetCMSUserListByUserType(Enum.CMSUserType.MallGroupUser);
            GetUserOrganization(groupUser, organization);
            var updateResult2 = mpuserBiz.SaveUserOrganization(groupUser);
            Console.WriteLine("集团用户共{0},成功{1}，失败{2}", groupUser.Count, updateResult2.Item1, updateResult2.Item2);

            Console.WriteLine("开始刷多商场用户数据。。。");
            //多商场用户
            var mallgroupUser = mpuserBiz.GetCMSUserListByUserType(Enum.CMSUserType.GroupMallUser);
            GetUserOrganization(mallgroupUser, organization);
            var updateResult3 = mpuserBiz.SaveUserOrganization(mallgroupUser);
            Console.WriteLine("多商场用户共{0},成功{1}，失败{2}", mallgroupUser.Count, updateResult3.Item1, updateResult3.Item2);
        }
        
        //只同步商场的组织，不考虑全选问题
        public void GetUserOrganization(List<CMSUser> users, List<Organization> organizations)
        {
            foreach (var user in users)
            {
                var userOrgs = new List<Organization>();

                if (user.MallIDList != null && user.MallIDList.Count > 0)
                {
                    var mallOrgs = organizations.FindAll(x => user.MallIDList.Contains(x.Code));
                    userOrgs.AddRange(mallOrgs);
                }
                user.OrgIDList = userOrgs.Select(x => x.ID).ToList();
                user.OrgName = userOrgs.Select(x => x.Name).ToList().JoinWith(',');
            }
        }
    }
}