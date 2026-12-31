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
  public   class RegisterUserDailyCountV2Service
    {
        private static RegisterUserDailyCountV2Repo registerUserDailyCountV2Repo => RepositoryContainer.Resolve<RegisterUserDailyCountV2Repo>();

        /// <summary>
        /// 用户日注册列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<RegisterUserDailyV2Response> GetRegisterUserDailyList(RegisterUserDailyV2Request request)
        {
            var filter = RegisterUserDailyCountV2Repo.Filter.Where(x => x.Date == request.Date);
            var list = await registerUserDailyCountV2Repo.GetListPageAsync(pageIndex: request.PageIndex, pageSize: request.PageSize);
            //var resData = Mc.Util.ModelConverter.ConvertObject<List<ParkInfo>, List<ParkingModel>>(list.Item2);
            var resData = list.Item2.Select(o => new RegisterUserDailyV2Model()
            {
               ID =o.ID,
               MallID = o.MallID,
               MallName  = o.MallName,
               ShopID = o.ShopID,
               ShopName = o.ShopName,
               MallAreaID = o.MallAreaID,
               MallAreaName  = o.MallAreaName,
               AppSettingID = o.AppSettingID,
               Count = o.Count,
               IOSCount = o.IOSCount,
               AndroidCount = o.AndroidCount,
               LAPPCount = o.LAPPCount,
               WXCount = o.WXCount,
               KouBeiCount = o.KouBeiCount,
               DianPingCount = o.DianPingCount,
               Avg = o.Avg
      
    }).ToList();
            return new RegisterUserDailyV2Response
            {
                Data = new PageResponseDataModel<RegisterUserDailyV2Model>()
                {
                    Count = list.Item1,
                    Items = resData
                }
            };

        }
    }
}
