using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 开户信息
    /// </summary>
    public class OpenUserBiz
    {
        /// <summary>
        /// 开户信息
        /// </summary>
        OpenUserRepo openUserRep
        {
            get { return RepositoryContainer.Resolve<OpenUserRepo>(); }
        }

        /// <summary>
        /// 批量开户
        /// </summary>
        /// <param name="entity"></param>
        public void Insert_Async(OpenUser entity)
        {
            openUserRep.Insert_Async(entity: entity);
        }

        /// <summary>
        /// 批量开户
        /// </summary>
        /// <param name="list"></param>
        public void Insert_Batch(List<OpenUser> list)
        {
            openUserRep.Insert_Batch(list: list);
        }

        /// <summary>
        /// 把已经修改密码的开户信息删掉
        /// </summary>
        /// <param name="userId">用户ID</param>
        public void ModifyOpenUser(long userId)
        {
            openUserRep.ModifyOpenUser(userId: userId);
        }

        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public OpenUser GetByUserId(long userId)
        {
            return openUserRep.GetByUserId(userId: userId);
        }

        /// <summary>
        /// 根据批次查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="guid">批次编号</param>
        /// <returns></returns>
        public List<OpenUser> GetOpenUserList(long mallId, long? userId, string guid)
        {
            return openUserRep.GetOpenUserList(mallId: mallId,userId:userId, guid: guid);
        }


        /// <summary>
        /// 根据批次查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="userList">用户ID</param>
        /// <returns></returns>
        public List<OpenUser> GetOpenUserList(long mallId, List<long> userList)
        {
            return openUserRep.GetOpenUserList(mallId: mallId, userList: userList);
        }
    }
}
