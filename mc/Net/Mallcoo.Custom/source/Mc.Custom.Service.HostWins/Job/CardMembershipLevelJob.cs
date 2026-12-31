using Mc.Custom.ClientApp.Service.ContractModel.BI;
using Mc.Custom.Entity.BI;
using Mc.Custom.MP.Repository.BI;
using Mc.Custom.MP.Repository.Lease;
using Mc.Custom.Service.HostWins.Util;
using MongoDB.Repository;
using Newtonsoft.Json;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Mc.Custom.Service.HostWins.Job
{
    public class CardMembershipLevelJob : IJob
    {
        LeaseConfigRepository leaseConfigRepository => RepositoryContainer.Resolve<LeaseConfigRepository>();

        CardMemberShipLevelCountRepository cardMemberShipLevelCountRepository => RepositoryContainer.Resolve<CardMemberShipLevelCountRepository>();
        private static BIRequestConfigRepository biRequestConfigRepository => RepositoryContainer.Resolve<BIRequestConfigRepository>();
        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                try
                {
                    await ExecuteAsync(context);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
                }
            };
            ac.Invoke();
        }
        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            var configs = await leaseConfigRepository.GetListAsync(o => o.MallID > 0);

          
          
            //上周数据
            var CardMemberList = await BIAPI_New<CardMemberLevelInfo, BIRequest>(new BIRequest()
            {
                ProjectId = 736,
                APIId = "5dea0a3bf90e533f0cd3182f",
                Action = "query/GetBookmarkAttributeResult",
                StartDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"),
                EndDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"),
                APIType = "Attribute",
            });

            CardMemberShipLevelCount cardMemberShipLevelCount = new CardMemberShipLevelCount();
            foreach (var item in CardMemberList)
            {
                switch (item._member_card_title_dim)
                {
                    case "电子会员":
                        cardMemberShipLevelCount.ElectronicMemberCount = item.index_count;
                        break;
                    case "尊享会员":
                        cardMemberShipLevelCount.RespectingMemberCount = item.index_count;
                        break;
                    case "铂金会员":
                        cardMemberShipLevelCount.PlatinumMemberCount = item.index_count;
                        break;
                    case "钻石会员":
                        cardMemberShipLevelCount.MasonryMemberCount = item.index_count;
                        break;
                    default:
                        break;
                }
              
            }
            cardMemberShipLevelCount.TotalCount = CardMemberList.Sum(x => x.index_count);
            cardMemberShipLevelCount.Date = DateTime.Now.AddDays(-1);
            await cardMemberShipLevelCountRepository.InsertAsync(cardMemberShipLevelCount);
            
        }


        public async static Task<List<TResponseItemModel>> BIAPI_New<TResponseItemModel, TRequest>(TRequest request)
              where TRequest : BIRequest
              where TResponseItemModel : class
        {
            //if (request.SelectedGroups != null && request.SelectedGroups.Count == 0)
            //{
            //    request.SelectedGroups = null;
            //}

            //if (request.FilterConditions != null && request.FilterConditions[0] != null && request.FilterConditions[0].Conditions != null && request.FilterConditions[0].Conditions.Count == 0)
            //{
            //    request.FilterConditions = null;
            //}

            //if (request.ConditionGroup != null && request.ConditionGroup.Conditions != null && request.ConditionGroup.Conditions.Count == 0)
            //{
            //    request.ConditionGroup = null;
            //}

#if DEBUG
            switch (request.APIType)
            {
                case "Attribute":
                    var biAttributeResponse = await LocalGetBIData<BIAttributeResponse<TResponseItemModel>, BIRequest>(request);
                    if (biAttributeResponse.code == 0)
                    {
                        return new List<TResponseItemModel>();
                    }
                    return biAttributeResponse.table;
                default:
                    var biResponse = await LocalGetBIData<BIResponse<TResponseItemModel>, BIRequest>(request);
                    if (biResponse.code == 0)
                    {
                        return new List<TResponseItemModel>();
                    }
                    return biResponse.table.current.Result;
            }
#endif
            switch (request.APIType)
            {
                case "Attribute":
                    var biAttributeResponse = await BIAPI<BIAttributeResponse<TResponseItemModel>, BIRequest>(request);
                    if (biAttributeResponse == null)
                    {
                        return new List<TResponseItemModel>();
                    }
                    return biAttributeResponse.table;
                default:
                    var biResponse = await BIAPI<BIResponse<TResponseItemModel>, BIRequest>(request);
                    if (biResponse == null)
                    {
                        return new List<TResponseItemModel>();
                    }
                    return biResponse.table.current.Result;
            }

        }
#if DEBUG
        private async static Task<TResponse> LocalGetBIData<TResponse, TRequest>(TRequest request)
             where TRequest : BIRequest
            where TResponse : BIResponse
        {
            if (request.SelectedGroups != null && request.SelectedGroups.Count == 0)
            {
                request.SelectedGroups = null;
            }

            if (request.FilterConditions[0].Conditions.Count == 0)
            {
                request.FilterConditions = null;
            }

            if (request.ConditionGroup.Conditions.Count == 0)
            {
                request.ConditionGroup = null;
            }

            string url = "https://customapi.mallcoo.cn/wuyuepark/api/bi/developbi";
            var request2 = new BaseBIAPIRequest();
            request2.StartDate = request.Action;
            request2.DateType = JsonConvert.SerializeObject(request);
            var responseStr = await PostAsync(url, JsonConvert.SerializeObject(request2));
            //m,d,e
            var mde = new { m = 0, d = "", e = "" };
            var resMde = JsonConvert.DeserializeAnonymousType(responseStr, mde);
            //var res = JsonConvert.DeserializeObject<Raven.Rpc.IContractModel.ResponseModel<string>>(responseStr);
            if (resMde.m == 1)
            {
                return JsonConvert.DeserializeObject<TResponse>(resMde.d);
            }
            var r = System.Activator.CreateInstance<TResponse>();
            r.msg = resMde.e;
            return r;
        }
#endif

        /// <summary>
        /// Post提交[异步]
        /// </summary>
        /// <param name="url">地址</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <returns></returns>
        private async static Task<string> PostAsync(string url, string JsonData)
        {
            ////设置HttpClientHandler的AutomaticDecompression
            ////var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };
            var handler = new HttpClientHandler();
            using (var http = new HttpClient(handler))
            {
#if DEBUG
                http.DefaultRequestHeaders.Add("mp-session", "824B12BA5CAD52FD7976CB15BB0E7D8488963ECDBA0AB06DACB514BAD3AC86538BD4B8F3171D1EE23769EA693CE22E0F28E72ABADEDBCBD4");
#endif
                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                var response = await http.PostAsync(url, content);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
        }

        public async static Task<TResponse> BIAPI<TResponse, TRequest>(TRequest request)
          where TRequest : BaseBIRequest
          where TResponse : BIResponse
        {
            if (request.SelectedGroups != null && request.SelectedGroups.Count == 0)
            {
                request.SelectedGroups = null;
            }

            if (request.FilterConditions[0].Conditions.Count == 0)
            {
                request.FilterConditions = null;
            }

            if (request.ConditionGroup.Conditions.Count == 0)
            {
                request.ConditionGroup = null;
            }

#if DEBUG
            //测试
            //request.APIId = BIAPIClient.BIAPIID.APIID[request.APIKey];
            string url = "https://customapi.mallcoo.cn/wuyuepark/api/bi/developbi";
            var request2 = new BaseBIAPIRequest();
            request2.StartDate = request.Action;
            request2.DateType = JsonConvert.SerializeObject(request);
            var responseStr = await PostAsync(url, JsonConvert.SerializeObject(request2));
            //m,d,e
            var mde = new { m = 0, d = "", e = "" };
            var resMde = JsonConvert.DeserializeAnonymousType(responseStr, mde);
            //var res = JsonConvert.DeserializeObject<Raven.Rpc.IContractModel.ResponseModel<string>>(responseStr);
            if (resMde.m == 1)
            {
                return JsonConvert.DeserializeObject<TResponse>(resMde.d);
            }
            var r = System.Activator.CreateInstance<TResponse>();
            r.msg = resMde.e;
            return r;
#endif
            //需要验证
            return await BIAPIClient.APIClient.GetInstance.BIAPI<TResponse, TRequest>(request);

        }
    }
    public class CardMemberLevelInfo
    {
        public int index_count { get; set; }
        public string _member_card_title_dim { get; set; }
    }
}
