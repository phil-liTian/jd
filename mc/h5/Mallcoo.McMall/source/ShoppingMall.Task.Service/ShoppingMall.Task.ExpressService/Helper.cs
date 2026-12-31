using Newtonsoft.Json;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.ExpressService
{
    public static class Helper
    {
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
            if (string.IsNullOrWhiteSpace(ConfigHelper.CallBackUrl))
            {
                throw new Exception("回调地址为空,ExpressId:" + express.ID);
            }
            return new SubscribeRequest()
            {
                company = express.CompanyCode,
                from = express.AddressFrom,
                to = express.AddressTo,
                number = express.ExpressNumber,
                key = "rfVlOUrI4360",
                parameters = new Parameter()
                {
                    callbackurl = string.Format(ConfigHelper.CallBackUrl, express.OrderID)
                }
            };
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
