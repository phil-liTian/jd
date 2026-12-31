using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 发券的详细信息
    /// </summary>
    public class MPPutInInfoTRuleInfoRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<MPPutInInfoTRuleInfo, long>
    {
        #region 查询
        /// <summary>
        /// 根据条件查询数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="mpputRuleID">后台发券ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="userCard">用户卡号</param>
        /// <param name="userPhone">用户手机号</param>
        /// <param name="isExptionUser">是否异常用户</param>
        /// <param name="sendStatus">发券状态</param>
        /// <returns></returns>
        public async Task<Tuple<List<MPPutInInfoTRuleInfo>,long>> GetList_Async(long mallID,long mpputRuleID,long? userId,string userCard,string userPhone,bool? isExcptionUser,bool? sendStatus,int pageIndex=1,int pageSize=10)
        {
            #region 条件拼接
            var filter = Filter.Eq(nameof(MPPutInInfoTRuleInfo.MallID), mallID) & Filter.Eq(nameof(MPPutInInfoTRuleInfo.MPPutInCouponRuleID), mpputRuleID);
            if (userId.HasValue & userId > 0)
            {
                filter = filter & Filter.Eq(nameof(MPPutInInfoTRuleInfo.UserID), userId);
            }
            if (!string.IsNullOrEmpty(userCard))
            {
                filter = filter & Filter.Eq(nameof(MPPutInInfoTRuleInfo.CardNumber), userCard);
            }
            if (!string.IsNullOrEmpty(userPhone))
            {
                filter = filter & Filter.Eq(nameof(MPPutInInfoTRuleInfo.PhoneNumber), userPhone);
            }
            if (isExcptionUser.HasValue)
            {
                filter = filter & Filter.Eq(nameof(MPPutInInfoTRuleInfo.IsEnable), isExcptionUser);
            }
            if (sendStatus.HasValue)
            {
                filter = filter & Filter.Eq(nameof(MPPutInInfoTRuleInfo.IsSuccess), sendStatus);
            }
            #endregion 
            long count = await base.CountAsync(filter: filter);
            var _skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(MPPutInInfoTRuleInfo.ID)),skip:_skip,limit:pageSize);

            return new Tuple<List<MPPutInInfoTRuleInfo>, long>(item1: list, item2: count);
        }

        #endregion 
    }
}
