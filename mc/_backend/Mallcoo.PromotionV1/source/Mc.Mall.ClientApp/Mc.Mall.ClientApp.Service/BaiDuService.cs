using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Config.Entity;
using Mc.Util;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 百度
    /// </summary>
    public class BaiDuService
    {
        private static BaiDuStatisticsRepo baiduStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BaiDuStatisticsRepo>();
            }
        }

        /// <summary>
        /// 根据MallID获取百度统计
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetBaiDuStatisticsResponse> GetStatisticsByMallID(GetBaiDuStatisticsRequest request)
        {
            GetBaiDuStatisticsResponse result = new GetBaiDuStatisticsResponse();
            var res = await baiduStatisticsRepo.GetByMallID(request.MallID);
            if (res == null)
            {
                result.Code = -1;
                result.Message = "请检查百度统计的配置是否正确";
                return result;
            }
            result.Data = ModelConverter.ConvertObject<BaiDuStatistics, BaiDuStatisticsModel>(res);
            return result;
        }
    }
}
