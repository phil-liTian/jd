using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Code;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 三五好友组局活动 相关
    /// </summary>
    public class WineActivityBusiness
    {
        #region GetInstance

        private static Lazy<WineActivityBusiness> _instance = new Lazy<WineActivityBusiness>(() => new WineActivityBusiness());
        public static WineActivityBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        /// <summary>
        /// 酒局活动仓储
        /// </summary>
        private WineActivityRepository wineActivityRep => RepositoryContainer.Resolve<WineActivityRepository>();

        /// <summary>
        /// 酒局活动参与人仓储
        /// </summary>
        private WineActParticipantRepository wineActParticipantRep => RepositoryContainer.Resolve<WineActParticipantRepository>();

        /// <summary>
        /// 酒局活动配置仓储
        /// </summary>
        private WineActConfigRepository wineActConfigRep => RepositoryContainer.Resolve<WineActConfigRepository>();

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();

        #endregion

        #region 获取酒局活动列表分页
        /// <summary>
        /// 获取酒局活动列表分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<GetWineActModel>> GetWineActList(GetWineActListRequest request)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0)
            {
                return new PageResult<List<GetWineActModel>>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }

            //获取满足条件总数量
            long totalCount = wineActivityRep.GetPageTotalCount(request.MallID, request.ActUserID, request.ActMobile, request.ActStatus, request.ActNo, request.ComposedTimeStart, request.ComposedTimeEnd);
            if (totalCount == 0)
            {
                return new PageResult<List<GetWineActModel>>();
            }

            //获取酒局活动分页集合
            List<WineActivity> wineActList = wineActivityRep.GetPage(request.MallID, request.ActUserID, request.ActMobile, request.ActStatus, request.ActNo, request.ComposedTimeStart, request.ComposedTimeEnd, request.PageIndex, request.PageSize);

            //拼接数据
            List<GetWineActModel> modelList = new List<GetWineActModel>(wineActList.Count);
            foreach (WineActivity wineAct in wineActList)
            {
                GetWineActModel model = ModelConverter.ConvertObject<WineActivity, GetWineActModel>(wineAct);
                model.ActStatusDesc = wineAct.ActStatus.GetDesc();
                model.ActivityTimeDesc = wineAct.ActivityTime.ToString("yyyy年MM月");
                model.LocationDesc = $"{wineAct.Province} {wineAct.City}";
                if (wineAct.ActStatus == Enum.Custom.WineActivityStatus.Composed)
                {
                    model.ComposedTimeDesc = wineAct.ComposedTime.ToString("yyyy-MM-dd HH:mm:ss");
                }
                modelList.Add(model);
            }

            return new PageResult<List<GetWineActModel>>() { Count = (int)totalCount, Data = modelList };
        }
        #endregion

        #region 获取酒局活动对应的参与人列表
        /// <summary>
        /// 获取酒局活动对应的参与人列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<List<WineActParticipantModel>> GetWinePartListByWa(GetWinePartListByWaRequest request)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || request.WaID <= 0)
            {
                return new Result<List<WineActParticipantModel>>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }

            List<WineActParticipant> wineActPartList = wineActParticipantRep.GetListByWa(request.MallID, request.WaID);
            List<WineActParticipantModel> modelList = ModelConverter.ConvertObject<List<WineActParticipant>, List<WineActParticipantModel>>(wineActPartList);

            return new Result<List<WineActParticipantModel>>() { Data = modelList };
        }
        #endregion

        #region 导出excel
        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="request"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <param name="user"></param>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<Result> ExportExcel(GetWineActListRequest request, int exportMaxCount, string uploadUrl, string uploadBaseKey, CMSUserSModel user)
        {

            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.WineActivity;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/WineActivity/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = wineActivityRep.GetPageTotalCount(request.MallID, request.ActUserID, request.ActMobile, request.ActStatus, request.ActNo, request.ComposedTimeStart, request.ComposedTimeEnd);
            if (totalCount <= 0)
            {
                result.Code = BusinessModel.CodeEnum.Error;
                result.Message = "暂无数据，无法导出Excel";
                await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
                return result;
            }
            //临时目录，导出完成后会删除
            string fileName = string.Empty;
            #region 按批次循环导出
            int batchCount = (int)totalCount / exportMaxCount + 1;
            for (int i = 0; i < batchCount; i++)
            {
                fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                request.PageIndex = i + 1;
                request.PageSize = exportMaxCount;

                var searchResult = this.GetWineActList(request);

                if (searchResult.Code != BusinessModel.CodeEnum.Success)
                {
                    throw new Exception("获取订单数据异常");
                }

                if (searchResult == null || searchResult.Data.Count == 0)
                {
                    continue;
                }

                ToExcel(searchResult.Data, tempFilePath, fileName);
            }
            //将生成的多个文件打包成一个压缩包并上传到文件服务器上
            var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order");

            //将导出任务置为成功
            await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);

            #endregion

            return result;
        }

        private void ToExcel(List<GetWineActModel> data, string tempFilePath, string fileName)
        {
            List<WineActParticipant> allWineActPartList = wineActParticipantRep.GetListByWas(data.First().MallID, data.Select(x => x.ID));

            List<GetWineActExcelModel> table = new List<GetWineActExcelModel>();
            foreach (var item in data)
            {
                GetWineActExcelModel m = ModelConverter.ConvertObject<GetWineActModel, GetWineActExcelModel>(item);
                List<WineActParticipant> wineActPartList = allWineActPartList.Where(x => x.WaID == item.ID).ToList();
                if (wineActPartList.Count > 0)
                {
                    m.ParticipantDesc = string.Join(",", wineActPartList.Select(x => x.NickName));
                }

                table.Add(m);
            }
            new ExcelUtils<GetWineActExcelModel>().SetHeader().SetRows(table).WriteToFile(tempFilePath, fileName);
        }
        #endregion

        #region 酒局配置相关

        /// <summary>
        /// 获取对应酒局配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<WineActConfigModel> GetWineActConfig(GetWineActConfigRequest request)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0)
            {
                return new Result<WineActConfigModel>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }

            WineActConfig wineActConfig = wineActConfigRep.GetByMall(request.MallID);
            if (wineActConfig == null)
            {
                return new Result<WineActConfigModel>();
            }

            return new Result<WineActConfigModel>() { Data = ConvertConfigModel(wineActConfig) };
        }

        /// <summary>
        /// 保存酒局配置
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="user">当前登录用户</param>
        /// <returns></returns>
        public Result<WineActConfigModel> SaveWineActConfig(SaveWineActConfigRequest request, CMSUserSModel user)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || request.StoreCount < 0 || string.IsNullOrWhiteSpace(request.RoundNo) || request.UserLimitCount <= 0)
            {
                return new Result<WineActConfigModel>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }
            if (request.ActStartTime >= request.ActEndTime)
            {
                return new Result<WineActConfigModel>() { Code = BusinessModel.CodeEnum.ParamError, Message = "单次活动有效期的开始时间要比结束时间小" };
            }

            //获取当前商场对应的酒局配置，以处理新增或者修改
            WineActConfig wineActConfig = wineActConfigRep.GetByMall(request.MallID);
            if (wineActConfig == null)
            {
                //新增
                wineActConfig = new WineActConfig()
                {
                    MallID = request.MallID,
                    StoreCount = request.StoreCount,
                    StoreOverCount = request.StoreCount,
                    RoundNo = request.RoundNo,
                    UserLimitCount = request.UserLimitCount,
                    ActStartTime = request.ActStartTime,
                    ActEndTime = request.ActEndTime
                };
                wineActConfig.CreatorID = wineActConfig.UpdatorID = user.ID;
                wineActConfig.Creator = wineActConfig.Updator = user.Name;
                wineActConfig.CreateTime = wineActConfig.UpdateTime = DateTime.Now;

                wineActConfigRep.Add(wineActConfig);
            }
            else
            {
                //修改（updateStoreCount正数是加库存，负数是减库存）
                int updateStoreCount = request.StoreCount - wineActConfig.StoreCount;
                wineActConfig = wineActConfigRep.UpdateConfig(wineActConfig.ID, request.StoreCount, updateStoreCount, request.RoundNo, request.UserLimitCount, request.ActStartTime, request.ActEndTime, user.ID, user.Name);
                if (wineActConfig == null)
                {
                    return new Result<WineActConfigModel>() { Code = BusinessModel.CodeEnum.Error, Message = "剩余库存不足，保存失败" };
                }
            }

            return new Result<WineActConfigModel>() { Data = ConvertConfigModel(wineActConfig) };
        }

        /// <summary>
        /// 重置库存
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result<WineActConfigModel> ResetWineActStore(ResetWineActStoreRequest request, CMSUserSModel user)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0)
            {
                return new Result<WineActConfigModel>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }

            WineActConfig config = wineActConfigRep.GetByMall(request.MallID);
            if (config == null)
            {
                return new Result<WineActConfigModel>() { Code = BusinessModel.CodeEnum.Error, Message = "您还未配置过库存，无需重置" };
            }

            //重置库存
            config = wineActConfigRep.ResetStore(config.ID, user.ID, user.Name);

            return new Result<WineActConfigModel>() { Data = ConvertConfigModel(config) };
        }

        /// <summary>
        /// 将酒局配置实体转换为model对象
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        private WineActConfigModel ConvertConfigModel(WineActConfig config)
        {
            WineActConfigModel configModel = ModelConverter.ConvertObject<WineActConfig, WineActConfigModel>(config);
            //configModel.ActStartTime = config.ActStartTime.ToString("yyyy-MM-dd HH:mm:ss");
            //configModel.ActEndTime = config.ActEndTime.ToString("yyyy-MM-dd HH:mm:ss");

            return configModel;
        }
        #endregion
    }
}
