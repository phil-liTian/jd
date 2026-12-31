using Newtonsoft.Json;
//using ShoppingMall.CMS.BusinessModel.Kuaidi100;
using ShoppingMall.Entity;
using System;
using System.Configuration;
//using ShoppingMall.CMS.Repository;
using ShoppingMall.Repository;
using System.Collections.Generic;
using ShoppingMall.General.Kuaidi100.SDK.Response;
using ShoppingMall.General.Kuaidi100.SDK.Request;
using ShoppingMall.General.GeneralRepository;

namespace ShoppingMall.General
{
    public static class Helper
    {
        /// <summary>
        /// 回调地址
        /// </summary>
        public static string CallBackUrl = ConfigurationManager.AppSettings["expresscallbackurl"];
        public static string CallBack_Url = ConfigurationManager.AppSettings["expresscallback_Url"];

        private static OrderGeneralRepository _orderRep = new OrderGeneralRepository(new EFContext(), new List<BaseContext>() { new ReadOnlyContext() });

        public static SubscribeRequest ToRequest(this Express express)
        {
            if (string.IsNullOrWhiteSpace(express.CompanyCode))
            {
                throw new Exception("快递公司编号CompanyCode为空,ExpressId:" + express.ID);
            }
            if (express.ReturnOrderID <= 0 && string.IsNullOrWhiteSpace(express.AddressTo))
            {
                //退货时的AddressTo可以不填
                throw new Exception("快递收货地AddressTo为空,ExpressId:" + express.ID);
            }
            if (string.IsNullOrWhiteSpace(express.ExpressNumber))
            {
                throw new Exception("快递单号ExpressNumber为空,ExpressId:" + express.ID);
            }
            if (string.IsNullOrWhiteSpace(CallBackUrl))
            {
                throw new Exception("回调地址为空,ExpressId:" + express.ID);
            }
            SubscribeRequest subscribeRequest = new SubscribeRequest()
            {
                company = express.CompanyCode,
                //from = express.AddressFrom,
                //to = express.AddressTo,
                from = "",//可不填，只有地图模式需要填写
                to = "",//可不填，只有地图模式需要填写
                number = express.ExpressNumber,
                key = "rfVlOUrI4360",
                parameters = new Parameter()
                {
                    callbackurl = string.Format(CallBackUrl, express.OrderID)
                }
            };

            //由于顺丰接口调整，订阅推送接口和实时查询接口均需上传收寄件人的电话号码（2选1），否则无法正常订阅和查询顺丰信息；
            //快递100快递公司编码-标准国际类，顺丰快递编码为shunfeng,顺丰国际快递编码为shunfengen
            if (express.CompanyCode.ToLower().Trim() == "shunfeng")
            {
                Order order = _orderRep.Get(express.OrderID);

                if (order == null)
                {
                    throw new Exception("订单不存在");
                }

                var mobiletelephone = order.ReceiverPhone;
                if (string.IsNullOrWhiteSpace(mobiletelephone))
                {
                    var orderUser = CommonHelper.GetUserByID(order.MallID, order.UID);
                    if (orderUser != null)
                    {
                        mobiletelephone = orderUser.Mobile;
                    }
                }

                subscribeRequest.parameters.mobiletelephone = mobiletelephone;
            }

            return subscribeRequest;
        }


        public static void SubscribeKuaidi100(Express express)
        {
            if (express.CompanyCode == "SendByShop")
            {
                return;
            }
            var entity = express.ToRequest();
            System.Net.WebClient WebClientObj = new System.Net.WebClient();
            System.Collections.Specialized.NameValueCollection PostVars = new System.Collections.Specialized.NameValueCollection();
            PostVars.Add("schema", "json");
            PostVars.Add("param", Newtonsoft.Json.JsonConvert.SerializeObject(entity));
            try
            {
                byte[] byRemoteInfo = WebClientObj.UploadValues("http://www.kuaidi100.com/poll", "POST", PostVars);
                var response = System.Text.Encoding.UTF8.GetString(byRemoteInfo);
                var receive = JsonConvert.DeserializeObject<SubscribeReceive>(response, new JsonSerializerSettings()
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                receive.IsOk();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        #region 重载
        public static SubscribeRequest ToRequest(this Express express, string mobiletelephone)
        {

            SubscribeRequest subscribeRequest = new SubscribeRequest()
            {
                company = express.CompanyCode,
                //from = express.AddressFrom,
                //to = express.AddressTo, 
                from = "",//可不填，地图模式必填
                to = "",//可不填，地图模式必填
                number = express.ExpressNumber,
                key = "rfVlOUrI4360",
                parameters = new Parameter()
                {
                    callbackurl = string.Format(CallBack_Url, express.ID),
                    mobiletelephone = mobiletelephone
                }
            };

            return subscribeRequest;
        }

        public static void SubscribeKuaidi100(Express express, string mobiletelephone)
        {
            if (express.CompanyCode == "SendByShop")
            {
                return;
            }

            var entity = express.ToRequest(mobiletelephone);
            System.Net.WebClient WebClientObj = new System.Net.WebClient();
            System.Collections.Specialized.NameValueCollection PostVars = new System.Collections.Specialized.NameValueCollection();
            PostVars.Add("schema", "json");
            PostVars.Add("param", Newtonsoft.Json.JsonConvert.SerializeObject(entity));
            try
            {
                byte[] byRemoteInfo = WebClientObj.UploadValues("http://www.kuaidi100.com/poll", "POST", PostVars);
                var response = System.Text.Encoding.UTF8.GetString(byRemoteInfo);
                var receive = JsonConvert.DeserializeObject<SubscribeReceive>(response, new JsonSerializerSettings()
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                receive.IsOk();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        public static void SubscribeKuaidi100NoCheckOrder(Express express, string mobiletelephone)
        {
            if (express.CompanyCode == "SendByShop")
            {
                return;
            }
            SubscribeRequest entity = new SubscribeRequest()
            {
                company = express.CompanyCode,
                from = express.AddressFrom,
                to = express.AddressTo,
                number = express.ExpressNumber,
                key = "rfVlOUrI4360",
                parameters = new Parameter()
                {
                    callbackurl = string.Format(CallBackUrl, express.OrderID),
                    mobiletelephone = mobiletelephone
                }
            };
            System.Net.WebClient WebClientObj = new System.Net.WebClient();
            System.Collections.Specialized.NameValueCollection PostVars = new System.Collections.Specialized.NameValueCollection();
            PostVars.Add("schema", "json");
            PostVars.Add("param", Newtonsoft.Json.JsonConvert.SerializeObject(entity));
            try
            {
                byte[] byRemoteInfo = WebClientObj.UploadValues("http://www.kuaidi100.com/poll", "POST", PostVars);
                var response = System.Text.Encoding.UTF8.GetString(byRemoteInfo);
                var receive = JsonConvert.DeserializeObject<SubscribeReceive>(response, new JsonSerializerSettings()
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                receive.IsOk();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
