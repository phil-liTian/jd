using Mc.Coupon.Weixin.Entity.SPMall;
using Mc.Coupon.Weixin.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.MP.Service
{
    public class MallService
    {
        #region 仓储
        private MallRepoAsync mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepoAsync>();
            }
        }
        #endregion

        /// <summary>
        /// 查找商场
        /// </summary>
        /// <param name="name"></param>
        /// <param name="city"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public Task<List<Mall>> GetMallList(string name, int page = 1, int limit = 10)
        {
            return mallRepo.GetList(name,page,limit);
        }
    }
}