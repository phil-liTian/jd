using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 活动报名记录
    /// </summary>
    public class PromotionSignRepo : MallSPBaseRepository_Mongo<PromotionSign, long>
    {
        /// <summary>
        /// 根据商场ID与(活动、优惠)ID查询报名数量
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="pid">(活动、优惠)ID</param>
        /// <returns></returns>
        public Task<long> GetCountByPID(long mid, long pid)
        {
            return CountAsync(x => x.MallID == mid && x.PromotionID == pid && (x.AuditStatus == null || x.AuditStatus == Enum.AuditStatus.AuditYes) && x.Status == Enum.Status.Normal);
        }

        /// <summary>
        /// 判断是否已经报名
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<bool> IsSignUp(long mid, long pid, long uid)
        {
            var model = await GetAsync(x => x.MallID == mid && x.PromotionID == pid && x.UID == uid && x.Status == Enum.Status.Normal);
            if (model != null)
                return true;
            else
                return false;
        }

        /// <summary>
        /// 获取报名信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<PromotionSign> SignUpInfo(long mid, long pid, long uid)
        {
            var model = await GetAsync(x => x.MallID == mid && x.PromotionID == pid && x.UID == uid && x.Status == Enum.Status.Normal);
            return model;
        }
    }
}
