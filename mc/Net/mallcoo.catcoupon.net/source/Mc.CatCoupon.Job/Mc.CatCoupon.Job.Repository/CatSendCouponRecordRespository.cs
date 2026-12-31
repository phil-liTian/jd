using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Mc.CatCoupon.Job.Repository
{
    /// <summary>
    /// 发券记录
    /// </summary>
    [DependencyIoc(typeof(CatSendCouponRecordRespository))]
    public class CatSendCouponRecordRespository : CatCouponBaseRepositoryAsync_Mongo<CatSendCouponRecord, long>
    {
        /// <summary>
        /// 商场配置  如:获取长效二维码 
        /// </summary>
        private CatCouponConfigRespository catConfigRepAsync
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<CatCouponConfigRespository>(); }
        }

        #region 后台查询

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="vcode">券编号</param>
        /// <param name="verType">发券方</param>
        /// <param name="verficationName">发券方名称</param>
        /// <param name="sendName">发放人</param>
        /// <param name="phone">手机号</param>
        /// <param name="userCard">用户卡号</param>
        /// <param name="sendType">发送类型</param>
        /// <param name="sendResult">发送结果</param>
        /// <param name="startTime">发券开始时间</param>
        /// <param name="endTime">发券结束时间</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<CatSendCouponRecord>,long>> GetList_Async(long mallId,string cvrNo, VerificationType? verType,string verficationName,string sendName, string phone,string userCard, CatSendCouponType? sendType,string sendResult,DateTime? startTime,DateTime? endTime,int pageIndex=1,int pageSize=10)
        {
            var filter = Filter.Eq(nameof(CatSendCouponRecord.MallID), mallId);
            if (!string.IsNullOrEmpty(cvrNo))
            {
                filter = filter & Filter.Eq(nameof(CatSendCouponRecord.CardVoucherRuleNO), cvrNo);
            }
            if(verType.HasValue && verType.Value > 0)
            {
                filter = filter & Filter.Eq(nameof(CatSendCouponRecord.Verification), verType.Value);
            }
            if (!string.IsNullOrEmpty(verficationName))
            {
                filter = filter & Filter.Eq(nameof(CatSendCouponRecord.VerificationName), verficationName);
            }
            if (!string.IsNullOrEmpty(sendName))
            {
                filter = filter & Filter.Eq(nameof(CatSendCouponRecord.OperatorName), sendName);
            }
            if (!string.IsNullOrEmpty(phone))
            {
                filter = filter & Filter.Eq(nameof(CatSendCouponRecord.UserPhone), phone);
            }
            if (!string.IsNullOrEmpty(userCard))
            {
                filter = filter & Filter.Eq(nameof(CatSendCouponRecord.UserCard), userCard);
            }
            if(sendType.HasValue && sendType.Value > 0)
            {
                filter = filter & Filter.Eq(nameof(CatSendCouponRecord.SendCouponType), sendType.Value);
            }
            //发券结果
            if(!string.IsNullOrEmpty(sendResult))
            {
                filter = filter & Filter.Eq(nameof(CatSendCouponRecord.SendResult), sendResult);
            }

            if (startTime.HasValue)
            {
                filter = filter & Filter.Gte(nameof(CatSendCouponRecord.OperateTime), startTime.Value);
            }
            if (endTime.HasValue)
            {
                filter = filter & Filter.Lt(nameof(CatSendCouponRecord.OperateTime), endTime.Value.AddSeconds(1));
            }

            var _skip = (pageIndex - 1) * pageSize;
            long count = await base.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(x => x.ID), limit: pageSize, skip: _skip);
            return new Tuple<List<CatSendCouponRecord>, long>(list, count);
        }

        #endregion

        #region 判断记录是否已经增加过
        /// <summary>
        /// 判断数据是否已经增加过
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="guid"></param>
        /// <returns></returns>
        public async Task<List<CatSendCouponRecord>> IsExists(long mallID,string guid)
        {
            var filter = Filter.Eq(nameof(CatSendCouponRecord.MallID), mallID) & Filter.Eq(nameof(CatSendCouponRecord.GUID), guid);
            return await base.GetListAsync(filter);            
        }

        public async Task<List<CatSendCouponRecord>> GetListByFreezeID(long mallID, long freezeID)
        {
            var filter = Filter.Eq(nameof(CatSendCouponRecord.MallID), mallID) & Filter.Eq(nameof(CatSendCouponRecord.FreezeID), freezeID);
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 查询当前长效二维码是否已经插入记录
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="freezeID"></param>
        /// <returns></returns>
        public async Task<bool> IsQrExists(long mallid,long freezeID)
        {
            var filter = Filter.Eq(nameof(CatSendCouponRecord.MallID), mallid) & Filter.Eq(nameof(CatSendCouponRecord.FreezeID), freezeID);
            var count = await base.CountAsync(filter);
            return (count>0);
        }

        #endregion

        #region 通过ID修改发券结果
        /// <summary>
        /// 通过ID修改发券结果非长效
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="desc">结果</param>
        /// <returns></returns>
        public async Task<bool> ModifySendRecord(long id,string desc)
        {
            var filter = Filter.Eq(nameof(CatSendCouponRecord.ID), id);
            var update = Update.Set(nameof(CatSendCouponRecord.SendResult), desc).Set(nameof(CatSendCouponRecord.ReceiveTime), DateTime.Now);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (findEn != null) return true; else return false;
        }

        #endregion

        #region 通过ID修改发券结果
        /// <summary>
        /// 通过ID修改发券结果长效
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="desc">结果</param>
        /// <returns></returns>
        public async Task<bool> ModifySendRecordOfLongQCode(long id,string nickName,long operaID,string operaName,string sendDesc,string userCard,string userPhone,string vcode,string verName,string guid, VerificationType type,DateTime reciveTime)
        {
            var filter = Filter.Eq(nameof(CatSendCouponRecord.ID), id);
            var update = Update.Set(nameof(CatSendCouponRecord.SendResult), sendDesc).Set(nameof(CatSendCouponRecord.NickName), nickName).Set(nameof(CatSendCouponRecord.UserCard), userCard).Set(nameof(CatSendCouponRecord.UserPhone), userPhone).Set(nameof(CatSendCouponRecord.VCode), vcode).Set(nameof(CatSendCouponRecord.GUID), guid).Set(nameof(CatSendCouponRecord.ReceiveTime), reciveTime);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (findEn != null) return true; else return false;
        }

        #endregion

        #region 放弃发券时修改记录状态
        /// <summary>
        /// 修改发券记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="freezeID">冻结表ID</param>
        /// <param name="sendResult">结果</param>
        /// <returns></returns>
        public async Task ModifyRecordStatus(long mallID, long freezeID,string sendResult)
        {
            var filter = Filter.Eq(nameof(CatSendCouponRecord.MallID), mallID) & Filter.Eq(nameof(CatSendCouponRecord.FreezeID), freezeID);
            var update = Update.Set(nameof(CatSendCouponRecord.SendResult), sendResult);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        public  async Task<List<CatSendCouponRecord>> GetPageListAsync(FilterDefinition<CatSendCouponRecord> filter,long mallId, long lastId, int pageSize)
        {
            filter = filter & Filter.Gt(nameof(CatSendCouponRecord.ID), lastId);
            var list = await base.GetListAsync(filter: filter, sort: Sort.Ascending(nameof(CatSendCouponRecord.OperateTime)), limit: pageSize).ConfigureAwait(false);
            if (list.Count > 0)
            {
                int validay = await catConfigRepAsync.GetValiday(mallId);
                foreach (var item in list)
                {
                    //获取长效二维码的过期时间（OperateTime 当作生成二维码时间）
                    DateTime expireTime = Convert.ToDateTime(item.OperateTime.AddDays(validay).ToString("yyyy-MM-dd") + " 23:59:59");
                    //if (item.SendCouponType == CatSendCouponType.LongTermQRCode && item.SendResult == "待领取" && item.OperateTime <= DateTime.Now.AddDays(-validay))
                    if (item.SendCouponType == CatSendCouponType.LongTermQRCode && item.SendResult == "待领取" && expireTime <= DateTime.Now)
                    {
                        item.SendResult = "超时未领取";
                    }
                }
            }
            return list;
        }

    }
}
