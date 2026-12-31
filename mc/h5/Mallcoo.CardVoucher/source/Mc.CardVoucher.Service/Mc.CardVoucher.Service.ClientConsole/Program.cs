using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.Lapp;
using Mc.CardVoucher.Service.Client;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Service.ClientConsole
{
    class Program
    {
        static void Main(string[] args)
        {

            //List<long> list = new List<long>() { 1, 2, 3, 4, 5, 6, 7 };
            //string depaid = string.Join(",", list);
            //List<string> list1 = new List<string>(depaid.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries));
            //List<long> list2 = list1.ConvertAll<long>(x => Convert.ToInt64(x));


            string host = "http://Coupon.Service-t.Mallcoo.cn/";
            host = "http://127.0.0.1:9092/";
            var rpcHttpClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(host, timeout: 600000);
            rpcHttpClient.OnError += RpcHttpClient_OnError;
            APIClient.Init(rpcHttpClient);

            Console.WriteLine(host);

            var param = new GetCardVoucherRuleBySCIIDParam();
            param.SCIID = "57c54235bb14f12f44756daa";
            var data = APIClient.GetInstance.GetCardVoucherRuleBySCIID(param);

            //var param = new ContractModel.GetVerifyListParam();
            //param.mallID = 10008;
            //param.userID = 7739;
            //param.pageSize = 10;
            //param.pageIndex = 1;
            //var data = APIClient.GetInstance.GetVerifyList(param).Result;

            //var param = new List<ContractModel.CouponRuleInfoModel>();
            //param.Add(new ContractModel.CouponRuleInfoModel() { ID=19  });
            //var data = APIClient.GetInstance.GetCouponRuleList(param).Result;

            //var param = new ContractModel.GetCouponParam();
            //param.mallID = 10007;
            //param.picmID = 30;
            //param.userID = 1001928;
            //param.getType = Enum.OPType.Lapp;
            //param.receiveState = Enum.ReceiveState.Receive;
            //param.traceID = "checkin210";
            //var data = APIClient.GetInstance.GetCoupon_Lapp(param).Result;

            //var param = new ContractModel.ResettingPutInStockParam();
            //param.id = 21;
            //param.mallID = 10008;
            //param.userID = 6669;
            //param.userName = "mc_ln";
            //var data = APIClient.GetInstance.ResettingPutInStock(param).Result;
            Console.WriteLine(JsonConvert.SerializeObject(data));
            Console.ReadLine();

            //var param = new ContractModel.VerificationParam();
            //param.mallID = 10010;
            //param.operatorID = 7675;
            //param.operatorShopID = 1000030;
            //param.operatorName = "flshop";
            //param.vcode = "8296777188";

            //var data = APIClient.GetInstance.Verification(param).Result;
            //Console.WriteLine(JsonConvert.SerializeObject(data));
            //Console.ReadLine();

            //var data = APIClient.GetInstance.CheckVCode(86, "123456789").Result;

            //var data = APIClient.GetInstance.OperatingCouponConfig(true, true, true, 86);


            //var data = APIClient.GetInstance.GetVerifyList(10039, 5150).Result;

            //var data = APIClient.GetInstance.MallVerification(86, "test", "123456789", "18621300601", 5150, "jxd633", 86).Result;

            //var data = APIClient.GetInstance.SendSMSCode(86, "18621300601", Enum.SMSType.CheckPhoneNumber).Result;

            //var data0 = APIClient.GetInstance.GetCouponConfig(1).Result;


            //CouponSearchCriteriaModels cscm = new CouponSearchCriteriaModels();
            //cscm.MallID = 10039;
            //cscm.UserID = 1;//GetUID();
            //cscm.UseState = CardVoucher.Enum.UseCouponState.Normal;
            //cscm.State = CardVoucher.Enum.State.Normal;
            //cscm.PageSize = 9999;
            //cscm.MinID = 0;
            //cscm.VerdueTimeBegin = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00");
            //cscm.VerdueTimeEnd = Convert.ToDateTime(DateTime.Now.AddDays(3).ToString("yyyy-MM-dd") + " 23:59:59");
            //var data = APIClient.GetInstance.GetUserCouponByMallList_Lapp(cscm).Result;

            //var data = APIClient.GetInstance.GetDailyUserToShopVerifyStatistics(86, 5174, 28822).Result;

            //var data = APIClient.GetInstance.GetCouponRuleList_Lapp(10006, 1000211, new List<long>() { 84,85 }).Result;

            //var data = APIClient.GetInstance.GetCoupon_Lapp(10006, 80, 1000211, "username", "nickname", "1", "18621300601", Enum.OPType.Lapp, Enum.ReceiveState.Receive).Result;

            //CouponSearchCriteriaRequest cscm = new CouponSearchCriteriaRequest();
            //cscm.MallID = 1;
            //cscm.UserID = 1000196;
            //cscm.UseState = CardVoucher.Enum.UseCouponState.Normal;
            //cscm.State = CardVoucher.Enum.State.Normal;
            //cscm.PageSize = 9999;
            //cscm.VerdueTimeBegin = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00");
            //cscm.VerdueTimeEnd = Convert.ToDateTime(DateTime.Now.AddDays(3).ToString("yyyy-MM-dd") + " 23:59:59");

            //var data = APIClient.GetInstance.GetUserCouponByMallListSync_Lapp(cscm);
            //Console.WriteLine(JsonConvert.SerializeObject(data));

            //Console.ReadLine();

            var str = APIClient.GetInstance.test().Result;
            Console.WriteLine(str);


            Console.ReadLine();
        }

        private static void RpcHttpClient_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }
    }
}
