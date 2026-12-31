using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using Mc.Mall.ViewModel;
using MongoDB.Repository;

namespace Mc.Mall.MP.Business
{
    public class OperationBusiness
    {
        private MallRepo mallRepo = new MallRepo();
        private MaintenanceRepo maintenanceRepo = new MaintenanceRepo();
        private SPRegionRepo regionRepo = new SPRegionRepo();

        /// <summary>
        /// 运营管理列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="product"></param>
        /// <param name="signAreaID"></param>
        /// <param name="areaID"></param>
        /// <param name="projectTypeID"></param>
        /// <param name="projectLevelID"></param>
        /// <param name="loss"></param>
        /// <param name="stopStartTime"></param>
        /// <param name="stopEndTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<OperationViewModel>, long>> GetMallList(long? mallID, List<long> product, long? signAreaID, long? areaID, long? projectTypeID, long? projectLevelID, long? loss, DateTime? stopStartTime, DateTime? stopEndTime, int pageIndex = 1, int pageSize = 10)
        {
            var result = await mallRepo.GetMallList(mallID, product, signAreaID, areaID, projectTypeID, projectLevelID, loss, stopStartTime, stopEndTime, pageIndex, pageSize);

            var operationModel = Mc.Util.ModelConverter.ConvertObject<List<Entity.Mall>, List<OperationViewModel>>(result.Item1);
            if (operationModel != null && operationModel.Count > 0)
            {
                foreach (var item in operationModel)
                {
                    var region = await regionRepo.GetAsync(t => t.ID == item.CityID);
                    if (region != null && region.ID > 0)
                    {
                        item.CityLevel = region.CityLevel;
                    }
                    // 重新组成流失原因分类 用于显示及导出
                    item.LossType = GetLossTypeString(item.LossTypeID, item.LossType);
                }
            }

            return new Tuple<List<OperationViewModel>, long>(operationModel, result.Item2);

        }

        /// <summary>
        /// 高级查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="city"></param>
        /// <param name="mallStatus"></param>
        /// <param name="keywords"></param>
        /// <param name="maintenanceStatus"></param>
        /// <param name="maintenanceIsEmergencyDelay"></param>
        /// <param name="maintenanceAreaID"></param>
        /// <param name="maintenanceRenewal"></param>
        /// <param name="maintenanceStartTime"></param>
        /// <param name="maintenanceEndTime"></param>
        /// <param name="maintenanceOnlineStartTime"></param>
        /// <param name="maintenanceOnlineEndTime"></param>
        /// <param name="product"></param>
        /// <param name="areaID"></param>
        /// <param name="cityAreaID"></param>
        /// <param name="projectTypeID"></param>
        /// <param name="projectLevelID"></param>
        /// <param name="loss"></param>
        /// <param name="stopStartTime"></param>
        /// <param name="stopEndTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<OperationViewModel>, long>> GetSeniorMallList(long? mallID, string city, bool? isOnline, Enum.Status? mallStatus, string keywords, MaintenanceStatus? maintenanceStatus,
            bool? maintenanceIsEmergencyDelay, long? maintenanceAreaID, string maintenanceRenewal, DateTime? maintenanceStartTime, DateTime? maintenanceEndTime, DateTime? maintenanceOnlineStartTime, DateTime? maintenanceOnlineEndTime,
            List<long> product, long? areaID, long? cityAreaID, long? projectTypeID, long? projectLevelID, long? loss, DateTime? stopStartTime, DateTime? stopEndTime, int pageIndex = 1, int pageSize = 10)
        {
            var result = await mallRepo.GetSeniorMallList(mallID, city, isOnline, mallStatus, keywords, maintenanceStatus, maintenanceIsEmergencyDelay, maintenanceAreaID, maintenanceRenewal, maintenanceStartTime, maintenanceEndTime,
                maintenanceOnlineStartTime, maintenanceOnlineEndTime, product, areaID, cityAreaID, projectTypeID, projectLevelID, loss, stopStartTime, stopEndTime, pageIndex, pageSize);

            var operationModel = Mc.Util.ModelConverter.ConvertObject<List<Entity.Mall>, List<OperationViewModel>>(result.Item1);
            if (operationModel != null && operationModel.Count > 0)
            {
                foreach (var item in operationModel)
                {
                    var region = await regionRepo.GetAsync(t => t.ID == item.CityID);
                    if (region != null && region.ID > 0)
                    {
                        item.CityLevel = region.CityLevel;
                    }

                }
            }

            return new Tuple<List<OperationViewModel>, long>(operationModel, result.Item2);

        }

        public string GetLossTypeString(int? lossTypeId, string lossType)
        {
            switch (lossTypeId)
            {
                case 0:
                    return "其他：" + lossType;
                case 1:
                    return "被收购";
                case 2:
                    return "倒闭";
                case 3:
                    return "更换供应商";
                case 4:
                    return "经营问题";
                case 5:
                    return "未知原因";
                case 6:
                    return "项目夭折";
                case 7:
                    return "业务剥离";
                case 8:
                    return "资金断裂";
                case 9:
                    return "自建平台";
                default:
                    return lossType;
            }
        }
    }
}
