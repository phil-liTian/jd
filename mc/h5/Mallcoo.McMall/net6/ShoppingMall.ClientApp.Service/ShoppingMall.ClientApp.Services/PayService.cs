using Mall.Entity;
using Mc.Mall.Enum;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Web;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.Entity;
using System.Net.Http;
using System.Net.Http.Headers;
using ShoppingMall.ClientApp.ServiceModel.Group;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 支付
    /// </summary>
    public class PayService : IBaseService
    {
        /// <summary>
        /// 订单等待支付时间（分钟）
        /// </summary>
        public static readonly double WaitPayTime = Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["WaitPayTime"]);

        /// <summary>
        /// Mallcoo.API目录地址
        /// </summary>
        public static readonly string SiteDomain_MallcooAPI = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_MallcooAPI"];

        #region 支付





        /// <summary>
        /// 支付
        /// </summary>
        /// <param name="m">UID</param>
        /// <param name="oid">订单集合ID(OrderCollect)</param>
        /// <param name="pt">支付方式(2:支付宝,5：银联,6：电影会员支付,8:微信公众平台支付,9:微信开放平台支付,10:支付宝wap,11:银联控件)</param>
        /// <param name="openid">微信openid，微信公众号支付时必传</param>
        /// <param name="_at">应用类型，默认值猫酷（ID为1）</param> 
        /// <param name="curl">成功后跳转地址</param>
        /// <param name="murl">终止付款跳转地址</param>
        /// <param name="resultURL">支付结果通知地址</param>
        /// <returns>m, d|{sn|银联签名,no|订单流水号,ct|订单创建时间,n|名称,p|价格}</returns>
        public JObject GetPayToken(long m, long mid, long orderId, Mc.Mall.Enum.PayType pt = Mc.Mall.Enum.PayType.UnionPay,
            string openid = "", int _at = 1, Mc.Mall.Enum.DataSource _s = Mc.Mall.Enum.DataSource.Android, string _pm = "", string _pv = "",
            string _c = "", string _i = "", string _av = "", string _mc = "", string curl = null, string murl = null,
            string resultURL = "", string md5Str = "")
        {
            string strError = string.Empty;
            string strSign = string.Empty;
            string strPaydata = string.Empty;

            //获取商品订单信息
            OrderTrade orderTrade = OrderBusiness.GetInstance.GetOrderTradeDetail(orderId);

            JObject jErr = new JObject();
            if (orderTrade == null)
            {
                jErr["m"] = 0;
                jErr["e"] = "找不到该订单";
            }
            if (orderTrade.OrderPayStatus != OrderPayStatus.Unpay)
            {
                jErr["m"] = 0;
                jErr["e"] = "只有待支付状态才能进行支付";
            }

            if (orderTrade.UID != m)
            {
                jErr["m"] = 0;
                jErr["e"] = "您不是该订单的下单人,无法对该订单进行操作";
            }

            var user = new UserInfoService().GetUserByUid(m, mid);
            if (user == null)
            {
                jErr["m"] = 0;
                jErr["e"] = "用户信息不存在";
            }
            if (user.Status != Status.Normal)
            {
                jErr["m"] = 0;
                jErr["e"] = "用户非正常状态，无法进行操作";
            }

            //判断不同支付方式的特殊验证逻辑
            switch (pt)
            {
                //判断当pt是wap阿里支付的时候采用专用判断进行操作
                case PayType.AliPayWap:
                    if (string.IsNullOrWhiteSpace(curl))
                    {
                        jErr["m"] = 0;
                        jErr["e"] = "请设置支付成功跳转地址:curl";
                    }

                    if (string.IsNullOrWhiteSpace(murl))
                    {
                        jErr["m"] = 0;
                        jErr["e"] = "请设置支付中断跳转地址:murl";
                    }

                    if (DateTime.Now > orderTrade.CreateTime.ToLocalTime().AddMinutes(WaitPayTime))
                    {
                        jErr["m"] = 0;
                        jErr["e"] = WaitPayTime + "分钟内未完成支付，该订单已经被取消";
                    }
                    break;
                case PayType.UnionPayControl:
                    if (!(_s == DataSource.Android || _s == DataSource.IOS) && string.IsNullOrWhiteSpace(resultURL))
                    {
                        jErr["m"] = 0;
                        jErr["e"] = "请设置支付结果通知地址";
                    }
                    break;
            }
            if (jErr["m"] != null && jErr["m"].ToString() == "0")
            {
                return jErr;
            }
            string requestUrl = "";
            //统一判断完毕后进行更新productOrder信息
            OrderBusiness.GetInstance.UpdateTradePayType(orderId, pt);
            PayTokenSModel payToken = new PayTokenSModel();
            #region 调用api的支付接口
            try
            {
                string orderTradeNo = orderTrade.OrderTradeNo;
                //银联全渠道支付传过去的支付单号不支持特殊字符
                if (pt == PayType.UnionPayAllWay)
                {
                    orderTradeNo = orderTradeNo.Replace("_", "");
                }
                requestUrl = string.Format("{0}/MMall/Pay/GetPayToken_v3?pt={1}&curl={2}&murl={3}&_s={4}&_at={5}&_pv={6}&_mc={7}" +
                   "&mid={8}&orderId={9}&orderNo={10}&createTime={11}&openid={12}&totalAmount={13}&m={14}&md5Str={15}", SiteDomain_MallcooAPI, pt, curl, murl,
                   _s, _at, _pv, _mc, mid, orderTrade.ID, orderTradeNo, orderTrade.CreateTime, openid, orderTrade.TotalAmount, m, md5Str);
                string result = "";
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(SiteDomain_MallcooAPI);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    using (HttpResponseMessage response1 = client.GetAsync(requestUrl).Result)
                    {
                        result = response1.Content.ReadAsStringAsync().Result;
                    }
                }

                if (!string.IsNullOrEmpty(result))
                {
                    JObject contentJO = JObject.Parse(result);
                    return contentJO;
                }
            }
            catch (Exception ex)
            {
                jErr["m"] = 0;
                jErr["e"] = "支付出错，请重试";
            }
            #endregion
            jErr["m"] = 0;
            jErr["e"] = "支付出错，请重试";
            return jErr;
        }





        #region 葛炼修改前备份（2015-9-24 14:40）
        ///// <summary>
        ///// 支付
        ///// </summary>
        ///// <param name="m">UID</param>
        ///// <param name="oid">订单集合ID(OrderCollect)</param>
        ///// <param name="pt">支付方式(2:支付宝,5：银联,6：电影会员支付,8:微信公众平台支付,9:微信开放平台支付,10:支付宝wap,11:银联控件)</param>
        ///// <param name="openid">微信openid，微信公众号支付时必传</param>
        ///// <param name="_at">应用类型，默认值猫酷（ID为1）</param> 
        ///// <param name="curl">成功后跳转地址</param>
        ///// <param name="murl">终止付款跳转地址</param>
        ///// <param name="resultURL">支付结果通知地址</param>
        ///// <returns>m, d|{sn|银联签名,no|订单流水号,ct|订单创建时间,n|名称,p|价格}</returns>
        //public ResponseModel<PayTokenSModel> GetPayToken(long m, long mid, long orderId, Mc.Mall.Enum.PayType pt = Mc.Mall.Enum.PayType.UnionPay,
        //    string openid = "", int _at = 1, Mc.Mall.Enum.DataSource _s = Mc.Mall.Enum.DataSource.Android, string _pm = "", string _pv = "",
        //    string _c = "", string _i = "", string _av = "", string _mc = "", string curl = null, string murl = null,
        //    string resultURL = "")
        //{
        //    string strError = string.Empty;
        //    string strSign = string.Empty;
        //    string strPaydata = string.Empty;

        //    //获取商品订单信息
        //    OrderTrade orderTrade = OrderBusiness.GetInstance.GetOrderTradeDetail(orderId);

        //    //OrderSModel order = new OrderService().Get(oid);
        //    //Order order = orderRep.Get(oid);

        //    if (orderTrade == null)
        //    {
        //        return new ResponseModel<PayTokenSModel> { Code = 0, Message = "找不到该订单" };
        //    }
        //    if (orderTrade.OrderPayStatus != OrderPayStatus.Unpay)
        //    {
        //        return new ResponseModel<PayTokenSModel> { Code = 0, Message = "只有待支付状态才能进行支付" };
        //    }

        //    if (orderTrade.UID != m)
        //    {
        //        return new ResponseModel<PayTokenSModel> { Code = 0, Message = "您不是该订单的下单人,无法对该订单进行操作" };
        //    }

        //    var user = new UserService().GetUserByUid(m);
        //    if (user == null)
        //    {
        //        return new ResponseModel<PayTokenSModel> { Code = 0, Message = "用户信息不存在" };
        //    }
        //    if (user.Status != Status.Normal)
        //    {
        //        return new ResponseModel<PayTokenSModel> { Code = 0, Message = "用户非正常状态，无法进行操作" };
        //    }

        //    //判断不同支付方式的特殊验证逻辑
        //    switch (pt)
        //    {
        //        //判断当pt是wap阿里支付的时候采用专用判断进行操作
        //        case PayType.AliPayWap:
        //            if (string.IsNullOrWhiteSpace(curl))
        //            {
        //                return new ResponseModel<PayTokenSModel> { Code = CodeEnum.ConfigOrDataError, Message = "请设置支付成功跳转地址:curl" };
        //            }

        //            if (string.IsNullOrWhiteSpace(murl))
        //            {
        //                return new ResponseModel<PayTokenSModel> { Code = CodeEnum.ConfigOrDataError, Message = "请设置支付中断跳转地址:murl" };
        //            }

        //            if (DateTime.Now > orderTrade.CreateTime.ToLocalTime().AddMinutes(WaitPayTime))
        //            {
        //                return new ResponseModel<PayTokenSModel> { Code = CodeEnum.ConfigOrDataError, Message = "15分钟内未完成支付，该订单已经被取消" };
        //            }
        //            break;
        //        case PayType.UnionPayControl:
        //            if (!(_s == DataSource.Android || _s == DataSource.IOS) && string.IsNullOrWhiteSpace(resultURL))
        //            {
        //                return new ResponseModel<PayTokenSModel> { Code = 0, Message = "请设置支付结果通知地址" };
        //            }
        //            break;
        //    }
        //    string requestUrl = "";
        //    //统一判断完毕后进行更新productOrder信息
        //    OrderBusiness.GetInstance.UpdateTradePayType(orderId, pt);

        //    ResponseModel<PayTokenSModel> response = new ResponseModel<PayTokenSModel>();
        //    PayTokenSModel payToken = new PayTokenSModel();
        //    #region 调用api的支付接口
        //    //GetPayToken_v2(PayType pt, string curl, string murl, Mc.Mall.Enum.MMall.DataSource _s,
        //    //string _at, string _pv, string _mc, long mid, long orderId, string orderNo, string createTime, string openid,
        //    //double totalAmount, long m)
        //    try
        //    {
        //        requestUrl = string.Format("{0}/MMall/Pay/GetPayToken_v2?pt={1}&curl={2}&murl={3}&_s={4}&_at={5}&_pv={6}&_mc={7}" +
        //           "&mid={8}&orderId={9}&orderNo={10}&createTime={11}&openid={12}&totalAmount={13}&m={14}", SiteDomain_MallcooAPI, pt, curl, murl,
        //           _s, _at, _pv, _mc, mid, orderTrade.ID, orderTrade.OrderTradeNo, orderTrade.CreateTime, openid, orderTrade.TotalAmount, m);
        //        //WebClient webClient = new WebClient();
        //        //string result = webClient.DownloadString(requestUrl);
        //        string result = "";
        //        using (HttpClient client = new HttpClient())
        //        {
        //            client.BaseAddress = new Uri(SiteDomain_MallcooAPI);
        //            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        //            using (HttpResponseMessage response1 = client.GetAsync(requestUrl).Result)
        //            {
        //                result = response1.Content.ReadAsStringAsync().Result;
        //            }
        //        }

        //        if (!string.IsNullOrEmpty(result))
        //        {
        //            JObject contentJO = JObject.Parse(result);

        //            if (contentJO["m"].ToString() == "1")
        //            {
        //                switch (pt)
        //                {
        //                    case PayType.AliPay:
        //                    case PayType.AliPayWap:
        //                        payToken.OrderID = Convert.ToInt32(contentJO["d"]["oid"].ToString());
        //                        payToken.OrderNo = contentJO["d"]["no"].ToString();
        //                        payToken.createTime = contentJO["d"]["ct"].ToString();
        //                        payToken.PaySign = contentJO["d"]["sn"].ToString();
        //                        break;
        //                    case PayType.WeixinPay:
        //                        payToken.OrderID = Convert.ToInt32(contentJO["oid"].ToString());
        //                        payToken.OrderNo = contentJO["no"].ToString();
        //                        payToken.createTime = orderTrade.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
        //                        payToken.Name = "商品支付";
        //                        payToken.Price = orderTrade.TotalAmount.ToString();
        //                        payToken.AppId = contentJO["d"]["appId"].ToString();
        //                        payToken.TimeStamp = contentJO["d"]["timeStamp"].ToString();
        //                        payToken.NonceStr = contentJO["d"]["nonceStr"].ToString();
        //                        //payToken.Package = contentJO["d"]["package"].ToString();
        //                        payToken.SignType = "MD5";
        //                        payToken.PaySign = contentJO["d"]["sign"].ToString();
        //                        break;
        //                    case PayType.MpPay:
        //                        payToken.OrderID = Convert.ToInt32(contentJO["d"]["oid"].ToString());
        //                        payToken.OrderNo = contentJO["d"]["no"].ToString();
        //                        payToken.createTime = contentJO["d"]["ct"].ToString();
        //                        payToken.Name = string.IsNullOrWhiteSpace(contentJO["d"]["n"].ToString()) ? contentJO["d"]["n"].ToString() : "";
        //                        payToken.Price = contentJO["d"]["p"].ToString();
        //                        payToken.AppId = contentJO["d"]["appId"].ToString();
        //                        payToken.TimeStamp = contentJO["d"]["timeStamp"].ToString();
        //                        payToken.NonceStr = contentJO["d"]["nonceStr"].ToString();
        //                        payToken.Package = contentJO["d"]["package"].ToString();
        //                        payToken.SignType = contentJO["d"]["signType"].ToString();
        //                        payToken.PaySign = contentJO["d"]["paySign"].ToString();
        //                        break;
        //                }
        //            }
        //            else
        //            {
        //                response.Code = 0;
        //                if (!string.IsNullOrWhiteSpace(contentJO["_e"].ToString()))
        //                {
        //                    response.Message = contentJO["_e"].ToString();
        //                }
        //                else
        //                {
        //                    response.Message = "支付出错啦~";
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Code = 0;
        //        response.Message = ex.Message;
        //    }
        //    #endregion

        //    response.Data = payToken;

        //    return response;
        //}
        #endregion

        #endregion

        #region 获取支付方式
        /// <summary>
        /// 获取支付方式
        /// </summary>
        /// <param name="mid">商场id</param>
        /// <param name="sid">商户id</param>
        /// <param name="datasource"></param>
        /// <returns>m|接口访问结果,d|支付方式列表[{pt|支付方式(2:支付宝,5:银联,8:微信公众平台,9:微信开放平台,10:支付宝wap,11:银联控件,99:会员积分),pn|支付方式名称}]</returns>
        public ResponseModel<List<PayTypeSModel>> GetPayType(long mid, long sid = 0, DataSource datasource = DataSource.Web)
        {
            PayTarget pt = PayTarget.MMall;
            List<PayTypeSModel> payList = new List<PayTypeSModel>();
            var paytypeConfig = PayTypeConfigBusiness.GetInstance.GetByMallID(mid);

            //猫酷支付方式配置
            var mallCooPaytypeConfig = PayTypeConfigBusiness.GetInstance.GetByMallID(1);

            var payTypeList = paytypeConfig != null ? paytypeConfig.PayTargetPayTypeList.FirstOrDefault(p => p.PayTarget == pt) : null;
            if (payTypeList == null)
            {
                payTypeList = mallCooPaytypeConfig.PayTargetPayTypeList.FirstOrDefault(p => p.PayTarget == pt);
            }

            if (payTypeList != null)
            {
                if (payTypeList.WebPayTypeList != null && payTypeList.WebPayTypeList.Count > 0)
                {
                    foreach (Mc.Mall.Enum.PayType type in payTypeList.WebPayTypeList)
                    {
                        PayTypeSModel payModel = new PayTypeSModel()
                        {
                            PayType = type,
                            PayTypeName = DataDict.PayTypeDict[type]
                        };
                        payList.Add(payModel);
                    }
                }
                if (datasource == Mc.Mall.Enum.DataSource.Android || datasource == Mc.Mall.Enum.DataSource.IOS)
                {
                    if (payTypeList.AppPayTypeList != null && payTypeList.AppPayTypeList.Count > 0)
                    {
                        foreach (Mc.Mall.Enum.PayType type in payTypeList.AppPayTypeList)
                        {
                            PayTypeSModel payModel = new PayTypeSModel()
                            {
                                PayType = type,
                                PayTypeName = DataDict.PayTypeDict[type]
                            };
                            payList.Add(payModel);
                        }
                    }
                }
            }

            /*
             * 因为后台不好配置标准版商场的积分支付方式，所以在此处用代码动态给予其会员积分支付方式
             * add  葛炼  2016-9-19
             */
            PayType memberType = PayType.MemberPoint;
            if (Mc.Util.Version.IsSPMall(mid) && payList.Where(x => x.PayType == memberType).FirstOrDefault() == null)
            {
                payList.Add(new PayTypeSModel()
                {
                    PayType = memberType,
                    PayTypeName = DataDict.PayTypeDict[memberType]
                });
            }

            ResponseModel<List<PayTypeSModel>> response = new ResponseModel<List<PayTypeSModel>>();
            response.Data = payList;
            return response;
        }
        #endregion

        #region 根据支付配置类型、支付对象获取公众平台配置对象
        /// <summary>
        /// 根据支付配置类型、支付对象获取公众平台配置对象
        /// </summary>
        /// <param name="target"></param>
        /// <param name="configType"></param>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public ResponseModel<MpPayConfigSModel> GetPayConfigByPayTargetAndConfigType(PayTarget target, PayConfigType configType, long? mid, long? sid = null)
        {
            MpPayConfig detail = PayTypeConfigBusiness.GetInstance.GetPayConfigByPayTargetAndConfigType(target, configType, mid, sid);

            ResponseModel<MpPayConfigSModel> response = new ResponseModel<MpPayConfigSModel>();
            response.Data = ModelConverter.ConvertObject<MpPayConfig, MpPayConfigSModel>(detail);
            return response;

        }
        #endregion

        #region 订单支付结果查询
        /// <summary>
        /// 查询支付结果
        /// </summary>
        /// <param name="mallID">猫酷商场ID</param>
        /// <param name="tradeNo">猫酷支付单ID</param>
        /// <returns></returns>
        public ResponseModel<OrderPayResultSModel> GetPayResult(long mallID, string tradeNo)
        {
            ResponseModel<OrderPayResultSModel> response = new ResponseModel<OrderPayResultSModel>();
            var orderTrade = OrderBusiness.GetInstance.GetOrderTradeByOrderTradeNo(tradeNo);
            if (orderTrade == null)
            {
                response.Code = CodeEnum.Error;
                response.Message = "找不到订单";
                return response;
            }

            response.Data = new OrderPayResultSModel() { PayOrderState = 999 };

            #region 如果有支付中心的支付单ID，且支付金额大于0，则去支付中心查询支付单状态
            if (!string.IsNullOrWhiteSpace(orderTrade.PayOrderID) && orderTrade.TotalAmount > 0)
            {
                Mc.PayCenter.Enum.Std.PayState PayState = Mc.PayCenter.Enum.Std.PayState.None;

                if (orderTrade.IsCombinePay)
                {
                    var orderQueryRequest = new Mc.PayCenter.Protocol.Std.OrderQueryRequest()
                    {
                        MallId = mallID,
                        OrderNo = tradeNo
                    };
                    var orderQueryResponse = Mc.PayCenter.Client.PayService.Instance.OrderNewStateQuery(orderQueryRequest);
                    if (orderQueryResponse.Code != (int)CodeEnum.Success)
                    {
                        System.Threading.Thread.Sleep(100);
                        //防止数据没有及时更新 需要尝试再次调用接口
                        orderQueryResponse = Mc.PayCenter.Client.PayService.Instance.OrderNewStateQuery(orderQueryRequest);
                        if (orderQueryResponse.Code != (int)CodeEnum.Success)
                        {
                            response.Code = (CodeEnum)orderQueryResponse.Code;
                            response.Message = orderQueryResponse.Message;
                            return response;
                        }
                    }

                    PayState = orderQueryResponse.Data.SubPayOrderStatus.FirstOrDefault().PayOrderState;
                }
                else
                {

                    var orderQueryRequest = new Mc.PayCenter.Protocol.Std.OrderQueryRequest()
                    {
                        MallId = mallID,
                        OrderNo = tradeNo
                    };
                    var orderQueryResponse = Mc.PayCenter.Client.PayService.Instance.OrderStateQuery(orderQueryRequest);
                    if (orderQueryResponse.Code != (int)CodeEnum.Success)
                    {
                        response.Code = (CodeEnum)orderQueryResponse.Code;
                        response.Message = orderQueryResponse.Message;
                        return response;
                    }
                    PayState = orderQueryResponse.Data.PayOrderState;
                }

                #region 支付状态赋值
                switch (PayState)
                {
                    case Mc.PayCenter.Enum.Std.PayState.Watting:
                        response.Data.PayOrderState = 1;
                        break;
                    case Mc.PayCenter.Enum.Std.PayState.Paying:
                        response.Data.PayOrderState = 2;
                        break;
                    case Mc.PayCenter.Enum.Std.PayState.Success:
                        response.Data.PayOrderState = 3;
                        break;
                    default:
                        response.Data.PayOrderState = 999;
                        break;
                }
                #endregion
            }
            else //如果没有跟支付中心交互，则表示不用付现金，直接从OrderTrade中取支付状态即可
            {
                if (orderTrade.OrderPayStatus == OrderPayStatus.Payed)
                {
                    response.Data.PayOrderState = 3;
                }
            }
            #endregion

            #region 拼团订单，需要返回拼团订单信息、商品信息
            var orders = OrderBusiness.GetInstance.GetOrdersByOrderTradeNo(tradeNo);
            if (orders != null && orders.FirstOrDefault().OrderType == OrderType.Group)
            {
                var order = orders.FirstOrDefault();//拼团订单，有且仅有一个订单
                #region 拼团订单信息

                var gJoin = GroupBusiness.GetInstance.GetGJoinByOrderNo(orders.FirstOrDefault().OrderNo);

                if (gJoin != null)
                {
                    GroupOrderSModel groupOrderSModel = GroupBusiness.GetInstance.GetGroupOrderSModel(gJoin.GroupOrderNo, 0, false, true);

                    if (groupOrderSModel != null)
                    {
                        #region 拼团商品信息

                        ///获取订单明细
                        var orderDetail = OrderBusiness.GetInstance.GetDetailListByOrderId(order.ID).FirstOrDefault();

                        ///获取拼团邀请价
                        var gLadderItem = GroupBusiness.GetInstance.GetInvitePrice(groupOrderSModel.GAID, groupOrderSModel.GLadderID, orderDetail.PropertyValueIds);

                        OrderPayResultProductSModel pSModel = new OrderPayResultProductSModel
                        {
                            ProductID = orderDetail.ProductID,
                            ProductName = orderDetail.ProductName,
                            MarketPrice = orderDetail.MarketPrice,
                            Price = orderDetail.SalePrice,
                            Point = orderDetail.Points,
                            InviteMarketPrice = orderDetail.MarketPrice,
                            InvitePrice = gLadderItem.Price,
                            InvitePoint = gLadderItem.Points,
                            InviteShopID = orderDetail.ShopID
                        };
                        var photo = PhotoBusiness.GetInstance.GetPhotoDefault(orderDetail.ProductID, ShoppingMall.Enum.PhotoType.ProductPhoto);
                        if (photo != null)
                        {
                            pSModel.Photo = photo.Url;
                        }
                        response.Data.GProductDetail = pSModel;
                        #endregion

                        response.Data.JoinType = gJoin.JoinType;
                        response.Data.GroupOrderDetail = groupOrderSModel;

                    }
                }

                #endregion
                

                response.Data.OrderType = OrderType.Group;
            }

            #endregion

            #region 拼接返回结果
            response.Data.OrderTradeID = orderTrade.ID;
            response.Data.PayOrderID = orderTrade.PayOrderID;
            response.Data.TradeNo = orderTrade.OrderTradeNo;
            response.Data.CreateTime = orderTrade.CreateTime;
            response.Data.OrderTypeDesc = "积分商城";
            response.Data.TotalPoint = orderTrade.TotalPoints;
            response.Data.TotalPrice = orderTrade.TotalAmount;
            #endregion

            return response;
        }
        #endregion

        #region 订单支付结果查询
        /// <summary>
        /// 查询支付结果
        /// </summary>
        /// <param name="mallID">猫酷商场ID</param>
        /// <param name="tradeNo">猫酷支付单ID</param>
        /// <returns></returns>
        public ResponseModel<BCOrderPayResultSModel> GetBCPayResult(long mallID, string tradeNo)
        {
            ResponseModel<BCOrderPayResultSModel> response = new ResponseModel<BCOrderPayResultSModel>();
            var orderTrade = OrderBusiness.GetInstance.GetOrderTradeByOrderTradeNo(tradeNo);
            if (orderTrade == null)
            {
                response.Code = CodeEnum.Error;
                response.Message = "找不到订单";
                return response;
            }

            response.Data = new BCOrderPayResultSModel() { PayOrderState = 999 };

            #region 如果有支付中心的支付单ID，且支付金额大于0，则去支付中心查询支付单状态
            if (!string.IsNullOrWhiteSpace(orderTrade.PayOrderID) && orderTrade.TotalAmount > 0)
            {
                Mc.PayCenter.Enum.Std.PayState PayState = Mc.PayCenter.Enum.Std.PayState.None;

                if (orderTrade.IsCombinePay)
                {
                    var orderQueryRequest = new Mc.PayCenter.Protocol.Std.OrderQueryRequest()
                    {
                        MallId = mallID,
                        OrderNo = tradeNo
                    };
                    var orderQueryResponse = Mc.PayCenter.Client.PayService.Instance.OrderNewStateQuery(orderQueryRequest);
                    if (orderQueryResponse.Code != (int)CodeEnum.Success)
                    {
                        System.Threading.Thread.Sleep(100);
                        //防止数据没有及时更新 需要尝试再次调用接口
                        orderQueryResponse = Mc.PayCenter.Client.PayService.Instance.OrderNewStateQuery(orderQueryRequest);
                        if (orderQueryResponse.Code != (int)CodeEnum.Success)
                        {
                            response.Code = (CodeEnum)orderQueryResponse.Code;
                            response.Message = orderQueryResponse.Message;
                            return response;
                        }
                    }

                    PayState = orderQueryResponse.Data.SubPayOrderStatus.FirstOrDefault().PayOrderState;
                }
                else
                {

                    var orderQueryRequest = new Mc.PayCenter.Protocol.Std.OrderQueryRequest()
                    {
                        MallId = mallID,
                        OrderNo = tradeNo
                    };
                    var orderQueryResponse = Mc.PayCenter.Client.PayService.Instance.OrderStateQuery(orderQueryRequest);
                    if (orderQueryResponse.Code != (int)CodeEnum.Success)
                    {
                        response.Code = (CodeEnum)orderQueryResponse.Code;
                        response.Message = orderQueryResponse.Message;
                        return response;
                    }
                    PayState = orderQueryResponse.Data.PayOrderState;
                }

                #region 支付状态赋值
                switch (PayState)
                {
                    case Mc.PayCenter.Enum.Std.PayState.Watting:
                        response.Data.PayOrderState = 1;
                        break;
                    case Mc.PayCenter.Enum.Std.PayState.Paying:
                        response.Data.PayOrderState = 2;
                        break;
                    case Mc.PayCenter.Enum.Std.PayState.Success:
                        response.Data.PayOrderState = 3;
                        break;
                    default:
                        response.Data.PayOrderState = 999;
                        break;
                }
                #endregion
            }
            else //如果没有跟支付中心交互，则表示不用付现金，直接从OrderTrade中取支付状态即可
            {
                if (orderTrade.OrderPayStatus == OrderPayStatus.Payed)
                {
                    response.Data.PayOrderState = 3;
                }
            }
            #endregion

            #region 拼接返回结果
            response.Data.OrderTradeID = orderTrade.ID;
            response.Data.PayOrderID = orderTrade.PayOrderID;
            response.Data.TradeNo = orderTrade.OrderTradeNo;
            response.Data.CreateTime = orderTrade.CreateTime;
            response.Data.OrderTypeDesc = "积分商城";
            response.Data.TotalPoint = orderTrade.TotalPoints;
            response.Data.TotalPrice = orderTrade.TotalAmount;
            #endregion

            return response;
        }
        #endregion
    }
}
