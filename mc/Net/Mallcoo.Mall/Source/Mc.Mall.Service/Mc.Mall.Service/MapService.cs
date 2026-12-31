using Mc.Mall.Entity;
using Mc.Mall.Repository;
using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service
{
    /// <summary>
    /// 地图
    /// </summary>
    public class MapService
    {
        #region 实例化
        private static MapFacilityRepo MapFacilityRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MapFacilityRepo>(); }
        }
        #endregion


        /// <summary>
        /// 获取地图设备
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<List<MapFacility>> GetFacilityList(MapFacilityRequest request)
        {
            var list = await MapFacilityRepository.GetList(request.MallID);
            if (list == null || !list.Any())
            {
                list=await MapFacilityRepository.GetList(0,true);//获取默认配置
            }

            return list;
        }

    }
}
