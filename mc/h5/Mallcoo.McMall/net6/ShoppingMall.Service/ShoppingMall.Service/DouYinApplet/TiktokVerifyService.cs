using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.TiktokApplet.Model;
using ShoppingMall.ContractModel.TiktokApplet.Request;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.Tiktok;
using ShoppingMall.Service.Repository.Redis;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.DouYinApplet
{
    /// <summary>
    /// 抖音商品核销通知
    /// </summary>
    public class TiktokVerifyService
    {
        #region GetInstance
        private static Lazy<TiktokVerifyService> _lazy = new Lazy<TiktokVerifyService>(() => { return new TiktokVerifyService(); });
        public static TiktokVerifyService GetInstance
        {
            get { return _lazy.Value; }
        }
        private TiktokVerifyService() { }


        #endregion
        #region 仓储

        /// <summary>
        /// redis仓储
        /// </summary>
        private ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        /// <summary>
        /// 抖音订单记录
        /// </summary>
        private TiktokAppletOrderRepository tiktokAppletOrderRep => RepositoryContainer.Resolve<TiktokAppletOrderRepository>();

        private CouponOrderDetailRepository couponOrderDetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        #endregion

        private JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };


        /// <summary>
        /// 核销通知
        /// </summary>
        /// <param name="dictionary"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<TiktokBaseModel<object>> VerifyNotify(Dictionary<string, string> headerDict, TiktokNotifyRequest request)
        {
            var result = new TiktokBaseModel<object>();
            var verifyResult = TiktokRSAService.VerifySignature(request.HttpBody, headerDict);
            if (!verifyResult)
            {
                result.err_no = -1;
                result.err_tips = "验签失败";
                return result;
            }
            TiktokVerifyNotifyJsonData data = JsonConvert.DeserializeObject<TiktokVerifyNotifyJsonData>(request.Msg ?? "", jsonSerializerSettings);
            string tiktokOrderId = data.order_info.order_id;
            if (!rep_Redis.LockeTake(tiktokOrderId, "tt", 20))
            {
                result.err_no = -1;
                result.err_tips = "正在处理，请稍后";
                return result;
            }
            var ttOrder = await tiktokAppletOrderRep.GetAsync(x => x.TiktokOrderID == tiktokOrderId, readPreference: ReadPreference.PrimaryPreferred);
            if (ttOrder == null)
            {
                result.err_no = -1;
                result.err_tips = "未查询到指定订单";
                rep_Redis.LockRelease(tiktokOrderId, "tt");
                return result;
            }
            if (ttOrder.TiktokOrderType != 10)
            {
                result.err_tips = "非抖音码订单 不处理";
                return result;
            }
            var couponOrderDetails = await couponOrderDetailRep.GetListAsync(x => x.OrderID == ttOrder.OrderID, readPreference: ReadPreference.PrimaryPreferred);
            foreach (var item in data.verify_results)
            {
                if (item.result_code != 0)
                {
                    continue;
                }
                var couponOrderDetail = couponOrderDetails.FirstOrDefault(x => x.ThirdItemOrderID == item.item_order_id);
                if (couponOrderDetail == null)
                {
                    continue;
                }
                DateTime verifyTime = TimeHelper.ConvertSecondToTime(item.verify_time);

                //说明已经处理过了
                if (couponOrderDetail.UpdateTime > verifyTime)
                {
                    continue;
                }
                await couponOrderDetailRep.UpdateOneAsync(x => x.ID == couponOrderDetail.ID && x.CODetailStatus != Enum.CODetailStatus.Used
                , x => x.Set(t => t.VCode, item.code).Set(t => t.CODetailStatus, Enum.CODetailStatus.Used).Set(t => t.VerifyTime, verifyTime)
                .Set(t=>t.VerifyUser,data.verify_mode)
                .Set(t => t.VerifyMode, data.verify_mode).Set(t=>t.UpdateTime,verifyTime));
            }
            return result;
        }

        /// <summary>
        /// 券码撤销核销
        /// </summary>
        /// <param name="dictionary"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<TiktokBaseModel<object>> VerifyCancelNotify(Dictionary<string, string> headerDict, TiktokNotifyRequest request)
        {
            var result = new TiktokBaseModel<object>();
            var verifyResult = TiktokRSAService.VerifySignature(request.HttpBody, headerDict);
            if (!verifyResult)
            {
                result.err_no = -1;
                result.err_tips = "验签失败";
                return result;
            }
            TiktokVerifyCancelNotifyJsonData data = JsonConvert.DeserializeObject<TiktokVerifyCancelNotifyJsonData>(request.Msg??"", jsonSerializerSettings);
            string tiktokOrderId = data.order_info.order_id;
            if (!rep_Redis.LockeTake(tiktokOrderId, "tt", 20))
            {
                result.err_no = -1;
                result.err_tips = "正在处理，请稍后";
                return result;
            }
            var ttOrder = await tiktokAppletOrderRep.GetAsync(x => x.TiktokOrderID == tiktokOrderId, readPreference: ReadPreference.PrimaryPreferred);
            if (ttOrder == null)
            {
                result.err_no = -1;
                result.err_tips = "未查询到指定订单";
                rep_Redis.LockRelease(tiktokOrderId, "tt");
                return result;
            }
            if (ttOrder.TiktokOrderType != 10)
            {
                result.err_tips = "非抖音码订单 不处理";
                return result;
            }
            if (data.status != "SUCCESS") {
                result.err_tips = "撤销核销失败";
                return result;
            }
            var couponOrderDetails = await couponOrderDetailRep.GetListAsync(x => x.OrderID == ttOrder.OrderID, readPreference: ReadPreference.PrimaryPreferred);
         
            var couponOrderDetail = couponOrderDetails.FirstOrDefault(x => x.ThirdItemOrderID == data.item_order_id);
            if (couponOrderDetail == null)
            {
                result.err_tips = "为查询到指定券码";
                return result; 
            }
            DateTime cancelTime = TimeHelper.ConvertSecondToTime(data.cancel_time);

            //说明已经处理过了
            if (couponOrderDetail.UpdateTime > cancelTime)
            {
                result.err_tips = "非最新时间";
                return result;
            }
            await couponOrderDetailRep.UpdateOneAsync(x => x.ID == couponOrderDetail.ID && x.CODetailStatus == Enum.CODetailStatus.Used
            , x => x.Set(t => t.CODetailStatus, Enum.CODetailStatus.Sent).Set(t => t.ThirdVerifyID, "").Set(t => t.CancelTime, cancelTime)
            .Set(t => t.UpdateTime, cancelTime).Set(t=>t.UpdatorID,0).Set(t=>t.Updator,"撤销核销通知"));
            return result;
        }
    }
}
