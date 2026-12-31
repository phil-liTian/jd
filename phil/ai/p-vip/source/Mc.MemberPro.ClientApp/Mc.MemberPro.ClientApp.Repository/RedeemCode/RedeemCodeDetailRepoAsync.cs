using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 兑换码明细
    /// </summary>
    public class RedeemCodeDetailRepoAsync : MemberPro_ExtBaseRepository_Mongo<RedeemCodeDetail, long>
    {
        /// <summary>
        /// 获取单个兑换码明细
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="redeemCode"></param>
        /// <returns></returns>
        public RedeemCodeDetail GetCodeByID(long mallID, string redeemCode)
        {
            return base.Get(A => A.MallID == mallID && A.RedeemCode == redeemCode);
        }
       
    }
}
