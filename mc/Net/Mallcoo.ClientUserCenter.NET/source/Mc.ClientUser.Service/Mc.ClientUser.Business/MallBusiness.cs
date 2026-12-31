
using Mc.ClientUser.Repository;
using Mc.Mall.Code;
using Mc.ClientUser.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;
using Mc.Mall.Enum;
using MongoDB.Repository;

namespace Mc.ClientUser.Business
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallBusiness
    {
        public static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        //private static MallSubGroupRepo mallSubGroupRepo
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<MallSubGroupRepo>();
        //    }
        //}

        #region 获取商场信息
        /// <summary>
        /// 获取商场信息
        /// </summary>
        /// <param name="entity"></param>
        public async Task<Mc.Mall.Entity.Mall> GetMall(long mid)
        {
            return await mallRepo.GetAsync(x => x.ID == mid && x.Status == Status.Normal);
        }
        #endregion

        #region 集团判断
        /// <summary>
        /// 是否是集团会员
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        //public async Task<bool> IsGroupMember(long mid)
        //{
        //    //商场
        //    var mall = await mallRepo.GetAsync(x => x.ID == mid && x.Status == Status.Normal);
        //    if (mall == null)
        //    {
        //        return false;
        //    }
        //    //子集团
        //    var mallSubGroup = await mallSubGroupRepo.GetAsync(t => t.ID == mall.SubGroupID && t.GroupID == mall.GroupID && t.Status == Status.Normal);
        //    if (mallSubGroup == null)
        //    {
        //        return false;
        //    }
        //    return true;
        //}
        #endregion
    }
}
