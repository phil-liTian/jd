using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    public class MPPutInInfoTRuleInfoService
    {
        /// <summary>
        /// 后台发券详情信息-异步仓储
        /// </summary>
        private MPPutInInfoTRuleInfoRepositoryAsync infoRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<MPPutInInfoTRuleInfoRepositoryAsync>();
            }
        }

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
        public async Task<Tuple<List<MPPutInInfoTRuleInfo>, long>> GetList_Async(long mallID, long mpputRuleID, long? userId, string userCard, string userPhone, bool? isExcptionUser, bool? sendStatus, int pageIndex = 1, int pageSize = 10)
        {
            return await infoRepAsync.GetList_Async(mallID: mallID, mpputRuleID: mpputRuleID, userId: userId, userCard: userCard, userPhone: userPhone, isExcptionUser: isExcptionUser, sendStatus: sendStatus,pageIndex:pageIndex,pageSize:pageSize);
        }

    }
}
