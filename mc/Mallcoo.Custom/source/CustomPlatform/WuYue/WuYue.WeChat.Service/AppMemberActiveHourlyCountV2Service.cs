using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.ContractModel;
using WuYue.WeChat.Repository;

namespace WuYue.WeChat.Service
{
  public class AppMemberActiveHourlyCountV2Service
    {
        private static AppMemberActiveHourlyCountV2Repo appMemberActiveHourlyCountV2Repo => RepositoryContainer.Resolve<AppMemberActiveHourlyCountV2Repo>();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<AppMemberActiveHourlyV2Response> GetAppMemberActiveHourlyV2List(AppMemberActiveHourlyV2Request request)
        {
         
            var list = await appMemberActiveHourlyCountV2Repo.GetListPageAsync(pageIndex: request.PageIndex, pageSize: request.PageSize);
            //var resData = Mc.Util.ModelConverter.ConvertObject<List<ParkInfo>, List<ParkingModel>>(list.Item2);
            var resData = list.Item2.Select(o => new AppMemberActiveHourlyV2Model()
            {
                ID = o.ID,
                MallID = o.MallID,
                MallName = o.MallName,
                Date  = o.Date,
               CreateTime  = o.CreateTime,
              AppSettingID  = o.AppSettingID,
                Count = o.Count,
               Hour  = o.Hour,
               Type = o.Type,
      

    }).ToList();
            return new AppMemberActiveHourlyV2Response
            {
                Data = new PageResponseDataModel<AppMemberActiveHourlyV2Model>()
                {
                    Count = list.Item1,
                    Items = resData
                }
            };

        }

    }
}
