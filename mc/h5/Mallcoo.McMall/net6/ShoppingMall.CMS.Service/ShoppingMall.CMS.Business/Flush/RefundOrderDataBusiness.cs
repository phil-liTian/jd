using Raven.Rpc.HttpProtocol;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush
{
    public class RefundOrderDataBusiness
    {
        #region GetInstance
        private static Lazy<RefundOrderDataBusiness> _lazy = new Lazy<RefundOrderDataBusiness>(() => { return new RefundOrderDataBusiness(); });
        public static RefundOrderDataBusiness GetInstance => _lazy.Value;
        private RefundOrderDataBusiness() { }
        #endregion

        public static readonly string ShoppingMallService_Secret = ConfigurationManager.AppSettings[nameof(ShoppingMallService_Secret)];

        public static readonly string ShoppingServiceUrl = ConfigurationManager.AppSettings[nameof(ShoppingServiceUrl)];

        public static List<RefundNotifyRequest> ReturnOrderData = new List<RefundNotifyRequest> {
        new RefundNotifyRequest{RefundNo="rfd1343E2A1023110013610",TransactionId="4349000622202009259679311127",RefundTime=Convert.ToDateTime("2020/10/2 9:21:36"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E2A1023110013600",TransactionId="4300400103202009252306077421",RefundTime=Convert.ToDateTime("2020-10-02 08:21:01"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E2A1023110013602",TransactionId="4300400103202009252306077421",RefundTime=Convert.ToDateTime("2020/10/2 8:21"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E2A1023110013604",TransactionId="4300400103202009252306077421",RefundTime=Convert.ToDateTime("2020-10-02 08:21:13"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013511",TransactionId="4334100624202009241990721914",RefundTime=Convert.ToDateTime("2020-10-01 10:17:29"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013512",TransactionId="4334100624202009241990721914",RefundTime=Convert.ToDateTime("2020/10/1  10:17:39"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013505",TransactionId="4351000101202009247290690258",RefundTime=Convert.ToDateTime("2020-10-01 10:16:43"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013491",TransactionId="4335100652202009246034943173",RefundTime=Convert.ToDateTime("2020/10/1  10:11:02"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013470",TransactionId="4319600652202009248220026170",RefundTime=Convert.ToDateTime("2020-10-01 10:06:50"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013458",TransactionId="4302000102202009246766404688",RefundTime=Convert.ToDateTime("2020/10/1  10:06:01"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013447",TransactionId="4302900625202009247997258020",RefundTime=Convert.ToDateTime("2020-10-01 10:04:31"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013409",TransactionId="4340000653202009249584548223",RefundTime=Convert.ToDateTime("2020-10-01 10:01:05"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013410",TransactionId="4340000653202009249584548223",RefundTime=Convert.ToDateTime("2020-10-01 10:01:11"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013411",TransactionId="4340000653202009249584548223",RefundTime=Convert.ToDateTime("2020/10/1  10:01:17"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013413",TransactionId="4340000653202009249584548223",RefundTime=Convert.ToDateTime("2020-10-01 10:01:27"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013415",TransactionId="4340000653202009249584548223",RefundTime=Convert.ToDateTime("2020-10-01 10:01:38"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013417",TransactionId="4340000653202009249584548223",RefundTime=Convert.ToDateTime("2020-10-01 10:01:49"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013420",TransactionId="4340000653202009249584548223",RefundTime=Convert.ToDateTime("2020/10/1 10:02:05"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013421",TransactionId="4340000653202009249584548223",RefundTime=Convert.ToDateTime("2020/10/1 10:02:11"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013424",TransactionId="4340000653202009249584548223",RefundTime=Convert.ToDateTime("2020/10/1 10:02:27"),RefundId="0" },
        new RefundNotifyRequest{RefundNo="rfd1343E291023110013425",TransactionId="4340000653202009249584548223",RefundTime=Convert.ToDateTime("2020/10/1 10:02:33"),RefundId="0" }
        };


        /// <summary>
        /// 刷数据
        /// </summary>
        public void Flush()
        {
            Console.WriteLine("开始刷数据");
            try
            {
                ShoppingMall.Service.Client.APIClient.Init(new RpcHttpClient(ShoppingServiceUrl));

                //退款单处于退款中的订单，并且实际退款金额已经返还给用户
                ReturnOrderDataFlush();

                Console.WriteLine("恭喜，流程全部完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine("执行报错，错误信息：{0}", ex);
            }
        }

        /// <summary>
        /// 刷新退款单处于退款中的订单，并且实际退款金额已经返还给用户
        /// </summary>
        private void ReturnOrderDataFlush()
        {
            foreach (var item in ReturnOrderData)
            {
                try
                {
                    var request = new RefundNotifyRequest()
                    {
                        Timestamp = DateTime.UtcNow.ToString(),
                        RefundNo = item.RefundNo,
                        TransactionId = item.TransactionId,
                        RefundId = item.RefundId,
                        RefundTime = item.RefundTime,
                        NotifySource = Enum.NotifySource.PayCenter,
                        ErrMsg = "",
                        Success = true,
                        IsCheckLock = false
                    };
                    request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");
                    var result = ShoppingMall.Service.Client.APIClient.GetInstance.RefundNotifySigned(request);
                    if (result.Code != 1)
                    {
                        Console.WriteLine($"执行错误RefundNo：{item.RefundNo},error:{result.Message}");
                    }
                }
                catch (Exception ex)
                {

                    Console.WriteLine($"Exception：{ex.Message}，执行错误RefundNo：{item.RefundNo}");
                }
              
            }
        }
    }
}
