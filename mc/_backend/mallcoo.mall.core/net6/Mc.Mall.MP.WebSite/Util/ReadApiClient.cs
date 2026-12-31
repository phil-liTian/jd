using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using Mc.Mall.ViewModel;
using Mc.MPUserIdentity.AuthService.Client;

namespace Mc.Mall.MP.WebSite.Util
{
    /// <summary>
    /// 读取抽奖数据
    /// </summary>
    public class ReadApiClient
    {
        Raven.Rpc.HttpProtocol.RpcHttpClient client = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.loadUrl);

        #region GetInstance

        private static Lazy<ReadApiClient> _instance = new Lazy<ReadApiClient>(() => new ReadApiClient());
        public static ReadApiClient GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        /// <summary>
        /// 注册事件
        /// </summary>
        private ReadApiClient()
        {
            client.RequestContentDataHandler += Client_RequestContentDataHandler;
        }

        /// <summary>
        /// RequestContentDataHandler
        /// </summary>
        /// <param name="data"></param>
        private void Client_RequestContentDataHandler(ref object data)
        {
            Raven.Rpc.IContractModel.RequestModel res = data as Raven.Rpc.IContractModel.RequestModel;
            if (res != null)
            {
                if (res.Header == null)
                {
                    res.Header = new Raven.Rpc.IContractModel.Header();
                }
                res.Header.Token = HttpContextData.Token;
            }
        }
        #endregion

        #region 获取商场抽奖列表

        /// <summary>
        /// 获取商场抽奖列表
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public List<InterfaceDataModel> GetLotteryList(long mid)
        {
            List<InterfaceDataModel> lotteryList = new List<InterfaceDataModel>();
            CResponseModel<List<LotterModel>> result = client.Invoke<CResponseModel<List<LotterModel>>>(url: string.Format("api/lottery/GetLotteryList?mallID={0}&type=1", mid), httpMethod: HttpMethod.Get);

            if (result.Code == Mc.MPUserIdentity.Code.CodeEnum.Success)
            {
                var list = result.Data;
                foreach (var item in list)
                {
                    lotteryList.Add(new InterfaceDataModel()
                    {
                        ID = item.ID,
                        Name = item.Name,
                        TypeName = GetTypeName(item.Type),
                        TicketTime = item.DisplayTimeBegin.ToString("yyyy-MM-dd HH:mm:ss") + "|" + item.DisplayTimeEnd.ToString("yyyy-MM-dd HH:mm:ss"),
                        DisplayTime = item.ListDisplayTimeBegin.HasValue ? item.ListDisplayTimeBegin.Value.ToString("yyyy-MM-dd HH:mm:ss") + "|" + item.ListDisplayTimeEnd.Value.ToString("yyyy-MM-dd HH:mm:ss") : ""
                    });
                }
            }
            return lotteryList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private string GetTypeName(int type)
        {
            var str = string.Empty;
            switch (type)
            {
                case 4://大转盘
                    str = "大转盘";
                    break;
                case 5://刮刮乐
                    str = "刮刮乐";
                    break;
                case 6://老虎机
                    str = "老虎机";
                    break;
                case 9://摇一摇
                    str = "摇一摇";
                    break;
            }
            return str;
        }

        #endregion

    }
}