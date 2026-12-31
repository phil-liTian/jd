using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel.Kuaidi100;
using ShoppingMall.Entity;
using System;
using System.Configuration;

using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using ShoppingMall.General;
using ShoppingMall.Repository;
using Mall.Entity;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.General
{
    public static class Helper
    {
        /// <summary>
        /// 回调地址
        /// </summary>
        public static string CallBackUrl = ConfigurationManager.AppSettings["expresscallbackurl"];

        private static OrderRepository _orderRep =  new OrderRepository(new EFContext());

        public static SubscribeRequest ToRequest(this Express express)
        {
            if (string.IsNullOrWhiteSpace(express.CompanyCode))
            {
                throw new Exception("快递公司编号CompanyCode为空,ExpressId:" + express.ID);
            }
            if (string.IsNullOrWhiteSpace(express.AddressTo))
            {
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
            SubscribeRequest subscribeRequest= new SubscribeRequest()
            {
                company = express.CompanyCode,
                from = express.AddressFrom,
                to = express.AddressTo,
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
                    var orderUser =CommonHelper.GetUserByID(order.MallID, order.UID);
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
    }
}
