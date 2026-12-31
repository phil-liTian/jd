using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.CM;
using Mc.Content.Enum.CM;
using Mc.Content.Enum.Common;
using MongoDB.Driver;

namespace Mc.Content.ClientApp.Repository.CM
{
    public class CMCustomerRepo: ContentBaseRepository_Mongo<CMCustomer, long>
    {
        private CMManagerRepo cmManagerRepo = new CMManagerRepo();

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMCustomer> GetCMCustomer(long userID,long mallID)
        {
            var filter = Filter.Where(c => c.UserID == userID &&c.MallID== mallID && c.Status==Status.Normal && c.IsDelete ==false);

            var result = await GetAsync(filter);
            return result;
        }

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMCustomer> GetCMCustomerDetial(long ID, long mallID)
        {
            var filter = Filter.Where(c => c.ID == ID && c.MallID == mallID && c.Status == Status.Normal && c.IsDelete == false);

            var result = await GetAsync(filter);
            return result;
        }


        /// <summary>
        /// 获取客户经理对应客户列表
        /// </summary>
        /// <param name="RoleType">根据角色判断获取自己的还是全部的(暂时不用，代码保留)</param>
        /// <param name="userID"></param>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public async Task<List<CMCustomer>> GetCMCustomerList(RoleType RoleType,long userID, long mallID,string mobile )
        {
            var filter = Filter.Where(c =>c.MallID == mallID && c.Status == Status.Normal && c.IsDelete == false);
            filter = Filter.And(filter, Filter.Where(c => c.CmsUserID == userID));
            if (mobile!="") {
                filter = Filter.And(filter, Filter.Where(c => c.UserMobile == mobile));
            }
            SortDefinition<CMCustomer> sort = Sort.Descending(t => t.ID);
            var result = await GetListAsync(filter, sort: sort);

            return result;
        }

        /// <summary>
        /// 通过手机号获取对应的客户信息
        /// </summary>
        /// <param name="mobile"></param>
        /// <param name="managerID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<CMCustomer> GetCMCustomerByMobile(string mobile,long userID, long mallID)
        {
            var filter = Filter.Where(c => c.UserMobile == mobile && c.CmsUserID == userID && c.MallID == mallID  && c.Status== Status.Normal && c.IsDelete==false);
            var result = await GetAsync(filter);
            return result;
        }
    }
}
