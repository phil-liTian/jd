using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace Mc.CatCoupon.MP.Repository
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
        public async Task<Tuple<List<CatSendCouponRecord>, long>> GetList_Async(long mallId, string cvrNo, VerificationType? verType, string verficationName, string sendName, string phone, string userCard, CatSendCouponType? sendType, string sendResult, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 10)
        {
            int validays = await catConfigRepAsync.GetValiday(mallId);
            var filter = GetListFilter(mallId, cvrNo, verType, verficationName, sendName, phone, userCard, sendType, sendResult, startTime, endTime, validays);
            var _skip = (pageIndex - 1) * pageSize;
            long count = await base.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(x => x.OperateTime), limit: pageSize, skip: _skip);
            if (list.Count > 0)
            {
                foreach (var item in list)
                {
                    if (item.SendCouponType == CatSendCouponType.LongTermQRCode && item.SendResult == "待领取" && item.OperateTime <= DateTime.Now.AddDays(-validays))
                    {
                        item.SendResult = "超时未领取";
                    }
                }
            }

            return new Tuple<List<CatSendCouponRecord>, long>(list, count);
        }

        /// <summary>
        /// 获取列表的查询条件json
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="cvrNo"></param>
        /// <param name="verType"></param>
        /// <param name="verficationName"></param>
        /// <param name="sendName"></param>
        /// <param name="phone"></param>
        /// <param name="userCard"></param>
        /// <param name="sendType"></param>
        /// <param name="sendResult"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<string> GetListFilterJson(long mallId, string cvrNo, VerificationType? verType, string verficationName, string sendName, string phone, string userCard, CatSendCouponType? sendType, string sendResult, DateTime? startTime, DateTime? endTime)
        {
            int validays = await catConfigRepAsync.GetValiday(mallId);
            var filter = GetListFilter(mallId, cvrNo, verType, verficationName, sendName, phone, userCard, sendType, sendResult, startTime, endTime, validays);

            var filterJson = filter.Render(BsonSerializer.LookupSerializer<CatSendCouponRecord>(), BsonSerializer.SerializerRegistry).ToJson();
            return filterJson;
        }

        /// <summary>
        /// 获取列表查询条件对象
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="cvrNo"></param>
        /// <param name="verType"></param>
        /// <param name="verficationName"></param>
        /// <param name="sendName"></param>
        /// <param name="phone"></param>
        /// <param name="userCard"></param>
        /// <param name="sendType"></param>
        /// <param name="sendResult"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        private FilterDefinition<CatSendCouponRecord> GetListFilter(long mallId, string cvrNo, VerificationType? verType, string verficationName, string sendName, string phone, string userCard, CatSendCouponType? sendType, string sendResult, DateTime? startTime, DateTime? endTime, int validays)
        {
            //是否有长效二维码超时未领取的查询
            bool isLongOutTime = false;
            if (sendResult == "超时未领取")
            {
                isLongOutTime = true;
            }
            
            var filter = Filter.Eq(nameof(CatSendCouponRecord.MallID), mallId);
            if (!string.IsNullOrEmpty(cvrNo))
            {
                filter = filter & Filter.Eq(nameof(CatSendCouponRecord.CardVoucherRuleNO), cvrNo);
            }
            if (verType.HasValue && verType.Value > 0)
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
            if (sendType.HasValue && sendType.Value > 0)
            {
                filter = filter & Filter.Eq(nameof(CatSendCouponRecord.SendCouponType), sendType.Value);
            }
            //发券结果
            if (!string.IsNullOrEmpty(sendResult))
            {
                if (isLongOutTime)
                {
                    filter = filter & Filter.Where(x => x.SendCouponType == CatSendCouponType.LongTermQRCode && x.SendResult == "待领取"
                    && x.OperateTime <= DateTime.Now.AddDays(-validays));
                }
                else
                {
                    filter = filter & Filter.Eq(nameof(CatSendCouponRecord.SendResult), sendResult);
                }
            }

            if (startTime.HasValue)
            {
                filter = filter & Filter.Gte(nameof(CatSendCouponRecord.OperateTime), startTime.Value);
            }
            if (endTime.HasValue)
            {
                filter = filter & Filter.Lt(nameof(CatSendCouponRecord.OperateTime), endTime.Value.AddSeconds(1));
            }

            return filter;
        }
        #endregion

        #region 判断记录是否已经增加过
        /// <summary>
        /// 判断数据是否已经增加过
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="guid"></param>
        /// <returns></returns>
        public async Task<List<CatSendCouponRecord>> IsExists(long mallID, string guid)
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
        public async Task<bool> IsQrExists(long mallid, long freezeID)
        {
            var filter = Filter.Eq(nameof(CatSendCouponRecord.MallID), mallid) & Filter.Eq(nameof(CatSendCouponRecord.FreezeID), freezeID);
            var count = await base.CountAsync(filter);
            return (count > 0);
        }

        #endregion

        #region 通过ID修改发券结果
        /// <summary>
        /// 通过ID修改发券结果非长效
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="desc">结果</param>
        /// <returns></returns>
        public async Task<bool> ModifySendRecord(long id, string desc)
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
        public async Task<bool> ModifySendRecordOfLongQCode(long id, string nickName, long operaID, string operaName, string sendDesc, string userCard, string userPhone, string vcode, string verName, string guid, VerificationType type, DateTime reciveTime)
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
        public async Task ModifyRecordStatus(long mallID, long freezeID, string sendResult)
        {
            var filter = Filter.Eq(nameof(CatSendCouponRecord.MallID), mallID) & Filter.Eq(nameof(CatSendCouponRecord.FreezeID), freezeID);
            var update = Update.Set(nameof(CatSendCouponRecord.SendResult), sendResult);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #region 数据导入

        ///// <summary>
        ///// 获取ID大于14136569的数据
        ///// </summary>
        ///// <returns></returns>
        //public async Task<List<CatSendCouponRecord>> GetImportData()
        //{
        //    var filter = Filter.Gt(nameof(CatSendCouponRecord.ID), 14136569);
        //    var list = await base.GetListAsync(filter: filter);
        //    return list;
        //}

        ///// <summary>
        ///// 获取OperatTime大于2019-10-24 06:53:08的数据
        ///// </summary>
        ///// <returns></returns>
        //public async Task<List<CatSendCouponRecord>> GetImportDataForDate()
        //{
        //    var filter = Filter.Lt(nameof(CatSendCouponRecord.OperateTime), "2019-10-24 06:53:08");
        //    var list = await base.GetListAsync(filter: filter);
        //    return list;
        //}

        #endregion

        #region 数据导出

        //public async Task<List<CatSendCouponRecord>> GetExportList10582()
        //{
        //    DateTime b = new DateTime(2019,10,1);
        //    DateTime e = new DateTime(2019, 11, 1);
        //    var filter = Filter.Eq(nameof(CatSendCouponRecord.MallID), 10582) & Filter.Gte(nameof(CatSendCouponRecord.OperateTime), b) & Filter.Lt(nameof(CatSendCouponRecord.OperateTime), e);
        //    var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(x => x.ID));
        //    return list;
        //}

        //public async Task<List<CatSendCouponRecord>> GetExportList11152()
        //{
        //    DateTime b = new DateTime(2019, 10, 1);
        //    DateTime e = new DateTime(2019, 11, 1);
        //    var filter = Filter.Eq(nameof(CatSendCouponRecord.MallID), 11152) & Filter.Gte(nameof(CatSendCouponRecord.OperateTime), b) & Filter.Lt(nameof(CatSendCouponRecord.OperateTime), e);
        //    var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(x => x.ID));
        //    return list;
        //}

        #endregion

    }
}
