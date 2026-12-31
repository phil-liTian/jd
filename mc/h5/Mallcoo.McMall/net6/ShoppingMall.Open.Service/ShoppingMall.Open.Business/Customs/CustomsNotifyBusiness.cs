using ShoppingMall.Open.Business.Model.Customs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ShoppingMall.OpenService.Repository;
using ShoppingMall.OpenService.Repository.HaiGuan;
using ShoppingMall.Repository;
using ShoppingMall.Entity.HaiGuan;
using ShoppingMall.Entity;
using ShoppingMall.Web.Util;
using System.Web;
using ShoppingMall.Open.Business.JDHK;
using Mallcoo.LiteApp.Service.ContractModel.Std.DTO;
using log4net;

namespace ShoppingMall.Open.Business.Customs
{
    /// <summary>
    /// 海关 相关
    /// </summary>
    public class CustomsNotifyBusiness
    {
        #region GetInstance

        private static Lazy<CustomsNotifyBusiness> _instance = new Lazy<CustomsNotifyBusiness>(() => new CustomsNotifyBusiness());
        public static CustomsNotifyBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        /// <summary>
        /// 上报海关任务
        /// </summary>
        private ReportCustomsTaskRepository reportCustomsTaskRep => RepositoryContainer.Resolve<ReportCustomsTaskRepository>();


        /// <summary>
        /// 交易分账表仓储
        /// </summary>
        private TradeRebateRepository tradeRebaeRep => RepositoryContainer.Resolve<TradeRebateRepository>();

        #endregion

        /// <summary>
        /// 海关通知上报
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<CustomsResult> Notify(CustomsNotifyParam param, string clientUrl)
        {
            CustomsNotifyBody body = JsonConvert.DeserializeObject<CustomsNotifyBody>(param.OpenReq, new JsonSerializerSettings()
            {
                NullValueHandling = NullValueHandling.Ignore
            });
            using (UnitOfWork work = new UnitOfWork())
            {
                Order order = work.OrderRep.GetByOrderNo(body.OrderNo);
                if (order == null)
                {
                    return CustomsResult.Fail("20001", "订单不存在");
                }
                TradeRebate tradeRebate = tradeRebaeRep.GetListByPayOrderTradeID(order.OrderTradeID);
                if (tradeRebate == null)
                {
                    return CustomsResult.Fail("20001", "交易分账单不存在");
                }

                var request = new Mc.PayCenter.Protocol.Std.CustomDeclare.GetCustomDeclareOrderInfoRequest();
                request.CustomDeclareOrderNo = order.OrderNo;
                request.MallId = order.MallID;
                request.OrderNo = tradeRebate.TradeRebateNo;
                request.PayTarget = 8;

                //支付中心接口上线
                var res = await Mc.PayCenter.Client.PayService.Instance.GetCustomDeclareOrderInfoAsync(request);
                if (res.Code != 1)
                {
                    return CustomsResult.Fail("20001", "查询数据错误");
                }
                var data = res.Data;
                PayExchangeInfoHeadModel headModel = GetPayInfoHeadModel(order, data ?? new Mc.PayCenter.Protocol.Std.CustomDeclare.GetCustomDeclareOrderInfoReponse());
                List<PayExchangeInfo> payExchangeInfos = GetExchangeInfos(work, order, clientUrl, data?.PayExchangeInfoList ?? new List<Mc.PayCenter.Protocol.Std.CustomDeclare.PayExchangeInfo>());
                reportCustomsTaskRep.Add(order.MallID, order.OrderNo, body.SessionID
                    , Web.Util.TimeHelper.ConvertStringToDateTime(body.ServiceTime)
                    , headModel, payExchangeInfos);
            }

            return CustomsResult.Success();
        }

        private List<PayExchangeInfo> GetExchangeInfos(UnitOfWork work, Order order, string clientUrl, List<Mc.PayCenter.Protocol.Std.CustomDeclare.PayExchangeInfo> payExchangeInfos)
        {
            var payExchangeInfo = payExchangeInfos.FirstOrDefault() ?? new Mc.PayCenter.Protocol.Std.CustomDeclare.PayExchangeInfo();
            var list = new List<PayExchangeInfo>();
            var info = new PayExchangeInfo();
            info.OrderNo = payExchangeInfo.OrderNo;
            info.RecpAccount = payExchangeInfo.RecpMchNo;
            info.RecpCode = payExchangeInfo.RecpCode;
            info.RecpName = payExchangeInfo.RecpName;
            var products = work.OrderDetailRep.GetList(x => x.OrderID == order.ID&&x.Quantity>x.BackQuantity).Select(x => new
            {
                x.ProductID,
                x.ProductName
            }).ToList();
            products = products.Distinct().ToList();

            foreach (var item in products)
            {
                info.GoodsInfo.Add(new Goods
                {
                    GName = item.ProductName,
                    ItemLink = $"{clientUrl}a/shopping/{order.MallID}/Product/Detail?id={item.ProductID}"
                });
            }
            list.Add(info);
            return list;
        }

        private PayExchangeInfoHeadModel GetPayInfoHeadModel(Order order, Mc.PayCenter.Protocol.Std.CustomDeclare.GetCustomDeclareOrderInfoReponse data)
        {
            var headModel = new PayExchangeInfoHeadModel();
            headModel.Guid = Guid.NewGuid().ToString().ToUpper();
            headModel.TotalAmount = order.TotalPrice;
            headModel.TradingTime = Web.Util.TimeStampHelper.GetTimeStampByDT(order.PayTime.Value).ToString();
            headModel.InitalRequest = data.InitalRequest;
            headModel.InitalResponse = data.InitalResponse;
            headModel.PayCode = data.PayCode;
            headModel.PayTransactionId = data.PayTransactionId;
            headModel.VerDept = data.VerDept.ToString();
            headModel.Currency = data.Currency;
            return headModel;
        }



        /// <summary>
        /// 获取小程序Scheme Url 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<GetSchemeUrlResult> GetScheme(GetSchemeUrlRequest request)
        {
            bool checkSign = CheckSign(request);
            if (!checkSign)
            {
                return new GetSchemeUrlResult(-1, "验签失败");
            }
            var mallID = GetMallID();

            /** 测试写死，发布后需要去掉 **/
            //request.OriginId = "gh_f6e86a35a591";
            //mallID = 10365;
            /** 测试写死，发布后需要去掉 **/

            string query = "";
            if (!string.IsNullOrWhiteSpace(request.Query))
            {
                var list = request.Query.Split('&');
                foreach (var item in list)
                {
                    if (item.StartsWith("q="))
                    {
                        query = item;
                        break;
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(query))
            {
                query = query.Split('=')[1];
                query = HttpUtility.UrlDecode(query);
            }
            else
            {
                query = $"https://m.mallcoo.cn/a/home/{mallID}/";
            }
            var res = await Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.GetInstance.GenerateSchemeAsync(new GenerateSchemeRequest
            {
                ExpireTime = DateTime.Now.AddDays(1),
                IsExpire = false,
                MallId = mallID,
                Url = query,
                UserName = request.OriginId
            });
            if (res.Code != Mallcoo.LiteApp.Code.Std.ApiReponseCode.Success || res.Data == null || string.IsNullOrWhiteSpace(res.Data.SchemaUrl))
            {
                return new GetSchemeUrlResult(-1, "获取SchemeUrl失败");
            }
            var result = new GetSchemeUrlResult();
            result.Result.Scheme = res.Data.SchemaUrl;
            return result;
        }

        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private bool CheckSign(GetSchemeUrlRequest request)
        {
            var now = DateTime.Now;
            var currentTime = TimeHelper.ConvertStringToDateTime(request.CurrentTime.ToString());
            if (Math.Abs((now - currentTime).TotalSeconds) > 5)
            {
                return false;
            }
            string signStr = $"currentTime={request.CurrentTime}&originId={request.OriginId}";
            var sign = Common.Md5Hex(signStr.ToLower());
            return sign == request.Sign;
        }

        /// <summary>
        /// 获取mallID 暂时写死 12317
        /// </summary>
        /// <returns></returns>
        private long GetMallID()
        {
            return 12317;
        }
    }
}
