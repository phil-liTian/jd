using Mc.Custom.Entity;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Custom.MP.WebSite.Util
{
    public  class CommonCacheUtil
    {
        /// <summary>
        /// 查询指定商场下的商场信息
        /// </summary>
        /// <param name="mallids"></param>
        /// <returns></returns>
        public static async Task<List<SimpleMallModel>> GetMallList(List<long> mallids)
        {
            var malls_key = "Custom:SimpleMallList";
            var mallList_res = await Mc.Custom.Client.APIClient.GetInstance.GetRedisData(new ClientApp.Service.ContractModel.RedisRequest
            {
                Key = malls_key
            });
            var allMallList = new List<SimpleMallModel>();
            if (string.IsNullOrEmpty(mallList_res.Data))
            {
                var mallList = await Mc.Mall.Client.APIClient.GetInstance.GetAllMallListAsync(new Mall.Service.ContractModel.GetAllMallListRequest { 
                });
                if (mallList.Code != 1)
                {
                   return new List<SimpleMallModel>();
                }
                allMallList = mallList.Data.Select(e => new SimpleMallModel
                {
                    ID = e.MallID,
                    Name = e.MallName,
                }).ToList();
                await Mc.Custom.Client.APIClient.GetInstance.SetRedisData(new ClientApp.Service.ContractModel.RedisRequest
                {
                    Key = malls_key,
                    Minutes = 10,
                    Value = JsonConvert.SerializeObject(allMallList)
                });
            }
            else
            {
                allMallList = JsonConvert.DeserializeObject<List<SimpleMallModel>>(mallList_res.Data);
            }
            if (mallids != null && mallids.Count > 0)
            {
                allMallList = allMallList.Where(e => mallids.Contains(e.ID)).ToList();
            }
            return allMallList;
        }
    }
}