using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.PMSN.SysConsole.OwnerClass
{
    /// <summary>
    /// 把超级管理员角色回收
    /// </summary>
    public class UserModifyService
    {
        #region 仓储
        private MPUserRepo mpuserRep
        {
            get { return RepositoryContainer.Resolve<MPUserRepo>(); }
        }
        #endregion

        #region GetInstance
        private static readonly Lazy<UserModifyService> _lazy = new Lazy<UserModifyService>(() => { return new UserModifyService(); });
        public static UserModifyService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private UserModifyService() { }
        #endregion

        /// <summary>
        /// 处理超级管理员角色用户
        /// </summary>
        public void OperationData()
        {
            Stopwatch sw = new Stopwatch();
            Console.WriteLine("由于老数据问题，清理超级管理员数据");
            Console.WriteLine("开始查询总共需要更改记录数量");
            var list = mpuserRep.GetUserListByRole();
            Console.WriteLine(string.Format("需要更改的数据共{0}条包括超级管理员", list.Count));
            int index = 0;
            foreach(var item in list)
            {
                index++;
                Console.WriteLine(string.Format("开始处理第{0}条数据", index));
                if (item.ID == 1)
                {
                    Console.WriteLine(string.Format("{0},超级管理员用户不做处理", item.Name));
                    continue;
                }
                var roleIdList = item.RoleIDList;
                if (roleIdList.Contains(1))
                {
                    Console.WriteLine(string.Format("{0}用户包含了超级管理员权限RoleIdList包含{1}个角色",item.Name,roleIdList.Count));
                    bool isRemove= roleIdList.Remove(1);
                    Console.WriteLine(string.Format("{0}用户清理后RoleIdList包含{1}个角色", item.Name, roleIdList.Count));
                    if (isRemove)
                    {
                      bool isModify=  mpuserRep.ModifyUserRoleById(id: item.ID, roleIdList: roleIdList);
                        if (isModify)
                        {
                            Console.WriteLine(string.Format("{0}用户用户数据修改完成", item.Name));
                        }
                    }
                }
            }
            Console.WriteLine("处理结束");
        }


        public void ModifyUserType(List<long> userIdList)
        {
            Stopwatch sw = new Stopwatch();
            Console.WriteLine("处理列出来的帐号，并把这些帐号全部更改为运营帐号，且管理商场设置为10008");
            Console.WriteLine("");
            if (userIdList==null || userIdList.Count < 1)
            {
                Console.WriteLine("没有需要处理的数据");
                return;
            }
            Console.WriteLine(string.Format("传入的需要处理的帐号共有{0}个", userIdList.Count));
            Console.WriteLine("");
            Console.WriteLine("开始综合条件查询需要处理的帐号");
            Console.WriteLine("");
            var userList = mpuserRep.GetList(x =>userIdList.Contains(x.ID) && x.IdentityType == Enum.CMSUserType.InnerUser && x.Status == 1);
            Console.WriteLine(string.Format("综合查询条件需要处理的帐号共有{0}个", userList.Count));
            Console.WriteLine("");
            if (userIdList.Count < 1)
            {
                Console.WriteLine("");
                Console.WriteLine(string.Format("无数据需要处理"));
                return;
            }
            var mallIdList = new List<long>();
            mallIdList.Add(10008);
            var index = 0;
            foreach(var item in userList)
            {
                index++;
                Console.WriteLine("");
                Console.WriteLine(string.Format("开始处理第{0}个",index));
                if (userIdList.Contains(item.ID))
                {
                    mpuserRep.ModifyUserRoleAndIdentity(id: item.ID, identityType: Enum.CMSUserType.OperatingUser, mallIdList: mallIdList);
                    Console.WriteLine(string.Format("第{0}个处理完成", index));
                }
            }
            Console.WriteLine("");
            Console.WriteLine("处理完成");

        }


    }
}
