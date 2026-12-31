using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.CardVoucher.Enum;

namespace Mc.CardVoucher.ControlSystem.Repository
{
    /// <summary>
    /// 
    /// </summary>
    public class CardVoucherInfoRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CardVoucherInfo, long>
    {
        /// <summary>
        /// 获取指定用户需要补全的券数据集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetListByUserComplement(long mallID, long userID)
        {
            var filter = Filter.Where(x => x.UserID == userID && x.MallID == mallID && x.CardNo == null);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID)
                .Include(x => x.UserID);

            return await GetListAsync(filter, projection, limit: 9999);
        }

        /// <summary>
        /// 批量变更指定券上的用户会员卡号
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="cardNo"></param>
        /// <returns></returns>
        public async Task BatchUpdateCardNo(IEnumerable<long> ids, string cardNo)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = Update.Set(x => x.CardNo, cardNo).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateManyAsync(filter, update);
        }



        #region 新城
        private readonly List<long> xincheng_MallIDList = new List<long>() { 12617, 12613, 12603, 12605, 12592, 12564, 12556, 12518, 12509, 12448, 12442, 12422, 12429, 12430, 12404, 12395, 12378, 12352, 12338, 12331, 12323, 12324, 12325, 12322, 12302, 12303, 12296, 12297, 12298, 12299, 12300, 12301, 12258, 10809, 12112, 12085, 12079, 12067, 12061, 12024, 11915, 11869, 11742, 11741, 11740, 11739, 11738, 11737, 11736, 11735, 11734, 11733, 11732, 11731, 11730, 11729, 11728, 11727, 11726, 11725, 11724, 11723, 11661, 11656, 11588, 11469, 11381, 11379, 11377, 11375, 11372, 11369, 11367, 11365, 11362, 11361, 11359, 11357, 11355, 11353, 11351, 11349, 11347, 11345, 11343, 11341, 11339, 11337, 11335, 11333, 11330, 11329, 11327, 11325, 11323, 11321, 11319, 11317, 11315, 11313, 11311, 11003, 11000, 10997, 10995, 10993, 10991, 10989, 10987, 10985, 10983, 10981, 10979, 10977, 10975, 10973, 10971, 10969, 10967, 10965, 10963, 10961, 10866, 10817, 10815, 10813, 10807, 10805, 10803, 10801, 10799, 10797, 10741, 10739, 10737, 10735, 10733, 10760, 10754, 10752, 10710, 10708, 10706, 10704, 10702, 10700, 10698, 10696, 10694, 10692, 10690, 10687, 10685, 10683, 10681, 10679, 10675, 10673, 10658, 10656, 10654, 10653 };
        private readonly DateTime xincheng_OverdueTime = new DateTime(2024, 1, 8, 23, 59, 59);

        /// <summary>
        /// 获取新城一批券明细
        /// </summary>
        /// <param name="maxId"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> XinCheng_GetListByUnExpire(long maxId, int limit)
        {
            var filter = Filter.Where(x => xincheng_MallIDList.Contains(x.MallID) && x.UseState == Enum.UseCouponState.Normal && x.OverdueTime > xincheng_OverdueTime
            && x.ID > maxId);
            var projection = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.CardVoucherRuleID).Include(x => x.Type)
                .Include(x => x.PutInChannelID).Include(x => x.MallID).Include(x => x.MallName).Include(x => x.UserID).Include(x => x.Mobile)
                .Include(x => x.EnableTime).Include(x => x.OverdueTime).Include(x => x.VCode).Include(x => x.CreateTime).Include(x => x.UseState)
                .Include(x => x.ThirdPartyID).Include(x => x.ThirdPartyName).Include(x => x.ThirdPartyItemID).Include(x => x.BussinessID);
            var sort = Sort.Ascending(x => x.ID);

            return await GetListAsync(filter, projection, sort, limit);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="mallIdList"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> XinCheng_GetListByIdsAndNormal(IEnumerable<long> ids, List<long> mallIdList)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID) && mallIdList.Contains(x.MallID) && x.UseState == Enum.UseCouponState.Normal);
            var projection = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.CardVoucherRuleID).Include(x => x.Type)
                .Include(x => x.PutInChannelID).Include(x => x.MallID).Include(x => x.MallName).Include(x => x.UserID).Include(x => x.Mobile)
                .Include(x => x.EnableTime).Include(x => x.OverdueTime).Include(x => x.VCode).Include(x => x.CreateTime).Include(x => x.UseState)
                .Include(x => x.ThirdPartyID).Include(x => x.ThirdPartyName).Include(x => x.ThirdPartyItemID).Include(x => x.BussinessID);

            return await GetListAsync(filter, projection);
        }


        /// <summary>
        /// 新城券批量变更过期时间
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="mallIdList"></param>
        /// <param name="overdueTime"></param>
        /// <returns></returns>
        public async Task XinCheng_BatchUpdateExpire(IEnumerable<long> ids, List<long> mallIdList, DateTime overdueTime)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID) && mallIdList.Contains(x.MallID));
            var update = Update.Set(x => x.OverdueTime, overdueTime).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateManyAsync(filter, update);
        }
        #endregion


        #region P1岭南站停车场 券核销处理
        private const long MALL_ID = 10778;
        private const string MALL_NAME = "岭南天地";
        private const string OPERATOR_NAME = "车场-商场";
        /// <summary>
        /// 可以刷成核销的券状态集合
        /// </summary>
        private readonly List<UseCouponState> canUseList = new List<UseCouponState>() { UseCouponState.Normal, UseCouponState.Expire };
        /// <summary>
        /// 根据券码刷新指定
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="vcode"></param>
        /// <param name="useTime"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<CardVoucherInfo> UpdateUseStateByVCode(long userID, string vcode, DateTime useTime, string orderNo)
        {
            var filter = Filter.Where(x => x.MallID == MALL_ID && x.UserID == userID && x.VCode == vcode && canUseList.Contains(x.UseState));
            var update = Update.Set(x => x.OperatorMallID, MALL_ID)
                .Set(x => x.OperatorMallName, MALL_NAME)
                .Set(x => x.OperatorID, userID)
                .Set(x => x.OperatorName, OPERATOR_NAME)
                .Set(x => x.OperatorTime, useTime)
                .Set(x => x.VerificationSource, CouponChangeChannelV2.Parking)
                .Set(x => x.OrderNo, orderNo)
                .Set(x => x.UseState, UseCouponState.Used)
                .Set(x => x.UpdateTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }
        #endregion


        #region 将指定一批已作废的券变更为逻辑删除
        /// <summary>
        /// 将指定一批已作废的券变更为逻辑删除
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="vcodes"></param>
        /// <returns></returns>
        public async Task<long> BatchDeleteByVCodesAndInvalid(long mallId, IEnumerable<string> vcodes)
        {
            var filter = Filter.Where(x => vcodes.Contains(x.VCode) && x.MallID == mallId && x.UseState == UseCouponState.GroupbuyCancel && x.State == State.Normal);
            var update = Update.Set(x => x.State, State.Deleted).Set(x => x.UpdateTime, DateTime.Now);

            var updateResult = await UpdateManyAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
            return updateResult.ModifiedCount;
        }
        #endregion
    }
}
