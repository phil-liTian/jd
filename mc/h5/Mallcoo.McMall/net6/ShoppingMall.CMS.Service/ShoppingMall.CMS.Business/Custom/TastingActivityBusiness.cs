using Mallcoo.LiteApp.Service.ContractModel.Std.DTO;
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
using ShoppingMall.General.Custom;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 品鉴会组局活动 相关
    /// </summary>
    public class TastingActivityBusiness
    {
        #region GetInstance

        private static Lazy<TastingActivityBusiness> _instance = new Lazy<TastingActivityBusiness>(() => new TastingActivityBusiness());
        public static TastingActivityBusiness GetInstance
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
        private TastingActivityRepository tastingActivityRep => RepositoryContainer.Resolve<TastingActivityRepository>();

        /// <summary>
        /// 酒局活动参与人仓储
        /// </summary>
        private WineActParticipantRepository wineActParticipantRep => RepositoryContainer.Resolve<WineActParticipantRepository>();

        /// <summary>
        /// 酒局活动配置仓储
        /// </summary>
        private TastingActConfigRepository tastingActConfigRep => RepositoryContainer.Resolve<TastingActConfigRepository>();

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();

        #endregion


        #region 获取品鉴会活动配置列表分页
        /// <summary>
        /// 获取品鉴会活动配置列表分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<TastingActConfigModel>> GetTastingActConfigList(GetTastingActConfigListRequest request)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0)
            {
                return new PageResult<List<TastingActConfigModel>>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }

            //获取满足条件总数量
            long totalCount = tastingActConfigRep.GetPageTotalCount(request.MallID, request.ID, request.OrganizerName, request.Mobile, request.OrganizerType, request.ConfigStatus);
            if (totalCount == 0)
            {
                return new PageResult<List<TastingActConfigModel>>();
            }

            //获取活动配置分页集合
            List<TastingActConfig> tastingActConfigList = tastingActConfigRep.GetPage(request.MallID, request.ID, request.OrganizerName, request.Mobile, request.OrganizerType, request.ConfigStatus, request.PageIndex, request.PageSize);

            //拼接数据
            List<TastingActConfigModel> modelList = new List<TastingActConfigModel>(tastingActConfigList.Count);
            foreach (TastingActConfig config in tastingActConfigList)
            {
                TastingActConfigModel model = ConvertConfigModel(config);
                model.OrganizerTypeDesc = config.OrganizerType.GetDesc();
                model.OnlineStateDesc = config.OnlineState.GetDesc();
                model.ActTimeDesc = $"{config.ActStartTime:yyyy-MM-dd HH:mm:ss}-{config.ActEndTime:yyyy-MM-dd HH:mm:ss}";
                model.ConfigStatusDesc = TastingActHelper.GetConfigStatusDesc(config.ActStartTime, config.ActEndTime);
                modelList.Add(model);
            }

            return new PageResult<List<TastingActConfigModel>>() { Count = (int)totalCount, Data = modelList };
        }
        #endregion


        #region 获取酒局活动列表分页
        /// <summary>
        /// 获取酒局活动列表分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<GetTastingActModel>> GetTastingActList(GetTastingActListRequest request)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0)
            {
                return new PageResult<List<GetTastingActModel>>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }

            //获取满足条件总数量
            long totalCount = tastingActivityRep.GetPageTotalCount(request.MallID, request.ActUserID, request.ActMobile, request.ActStatus, request.TacID
                , request.ComposedTimeStart, request.ComposedTimeEnd, request.OrganizerType, request.OrganizerMobile, request.OrganizerName);
            if (totalCount == 0)
            {
                return new PageResult<List<GetTastingActModel>>();
            }

            //获取酒局活动分页集合
            List<TastingActivity> tastingActList = tastingActivityRep.GetPage(request.MallID, request.ActUserID, request.ActMobile, request.ActStatus, request.TacID
                , request.ComposedTimeStart, request.ComposedTimeEnd, request.ComposedTimeEnd, request.OrganizerType, request.OrganizerMobile, request.OrganizerName, request.PageIndex, request.PageSize);

            //拼接数据
            List<GetTastingActModel> modelList = new List<GetTastingActModel>(tastingActList.Count);
            foreach (TastingActivity tastingAct in tastingActList)
            {
                GetTastingActModel model = ModelConverter.ConvertObject<TastingActivity, GetTastingActModel>(tastingAct);
                model.ActStatusDesc = tastingAct.ActStatus.GetDesc();
                model.ActivityTimeDesc = tastingAct.ActivityTime.ToString("yyyy年MM月");
                model.LocationDesc = $"{tastingAct.Province} {tastingAct.City}";
                if (tastingAct.ActStatus == Enum.Custom.WineActivityStatus.Composed)
                {
                    model.ComposedTimeDesc = tastingAct.ComposedTime.ToString("yyyy-MM-dd HH:mm:ss");
                }

                model.OrganizerTypeDesc = tastingAct.OrganizerType.GetDesc();

                modelList.Add(model);
            }

            return new PageResult<List<GetTastingActModel>>() { Count = (int)totalCount, Data = modelList };
        }
        #endregion

        #region 获取酒局活动对应的参与人列表
        /// <summary>
        /// 获取酒局活动对应的参与人列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<List<WineActParticipantModel>> GetTastingPartListByTa(GetTastingPartListByTaRequest request)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || request.TaID <= 0)
            {
                return new Result<List<WineActParticipantModel>>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }

            List<WineActParticipant> wineActPartList = wineActParticipantRep.GetListByWa(request.MallID, request.TaID);
            List<WineActParticipantModel> modelList = ModelConverter.ConvertObject<List<WineActParticipant>, List<WineActParticipantModel>>(wineActPartList);

            return new Result<List<WineActParticipantModel>>() { Data = modelList };
        }
        #endregion

        #region 导出品鉴会活动Excel
        /// <summary>
        /// 导出用户参与记录Excel
        /// </summary>
        /// <param name="request"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <param name="user"></param>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<Result> ExportConfigExcel(GetTastingActConfigListRequest request, int exportMaxCount, string uploadUrl, string uploadBaseKey, CMSUserSModel user)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.TastingActConfig;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/TastingActConifg/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = tastingActConfigRep.GetPageTotalCount(request.MallID, request.ID, request.OrganizerName, request.Mobile, request.OrganizerType, request.ConfigStatus);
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

                var searchResult = this.GetTastingActConfigList(request);

                if (searchResult.Code != BusinessModel.CodeEnum.Success)
                {
                    throw new Exception("获取订单数据异常");
                }

                if (searchResult == null || searchResult.Data.Count == 0)
                {
                    continue;
                }

                ToConfigExcel(searchResult.Data, tempFilePath, fileName);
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

        private void ToConfigExcel(List<TastingActConfigModel> data, string tempFilePath, string fileName)
        {
            List<GetTastingActConfigExcelModel> table = new List<GetTastingActConfigExcelModel>();
            foreach (var item in data)
            {
                GetTastingActConfigExcelModel m = ModelConverter.ConvertObject<TastingActConfigModel, GetTastingActConfigExcelModel>(item);
                table.Add(m);
            }
            new ExcelUtils<GetTastingActConfigExcelModel>().SetHeader().SetRows(table).WriteToFile(tempFilePath, fileName);
        }
        #endregion

        #region 导出用户参与记录Excel
        /// <summary>
        /// 导出用户参与记录Excel
        /// </summary>
        /// <param name="request"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <param name="user"></param>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<Result> ExportTastingActListExcel(GetTastingActListRequest request, int exportMaxCount, string uploadUrl, string uploadBaseKey, CMSUserSModel user)
        {

            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.TastingActivity;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/TastingActivity/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = tastingActivityRep.GetPageTotalCount(request.MallID, request.ActUserID, request.ActMobile, request.ActStatus, request.TacID
                , request.ComposedTimeStart, request.ComposedTimeEnd, request.OrganizerType, request.OrganizerMobile, request.OrganizerName);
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

                var searchResult = this.GetTastingActList(request);

                if (searchResult.Code != BusinessModel.CodeEnum.Success)
                {
                    throw new Exception("获取订单数据异常");
                }

                if (searchResult == null || searchResult.Data.Count == 0)
                {
                    continue;
                }

                ToExcelActListExcel(searchResult.Data, tempFilePath, fileName);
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

        private void ToExcelActListExcel(List<GetTastingActModel> data, string tempFilePath, string fileName)
        {
            List<WineActParticipant> allTastingActPartList = wineActParticipantRep.GetListByWas(data.First().MallID, data.Select(x => x.ID));

            List<GetTastingActExcelModel> table = new List<GetTastingActExcelModel>();
            foreach (var item in data)
            {
                GetTastingActExcelModel m = ModelConverter.ConvertObject<GetTastingActModel, GetTastingActExcelModel>(item);
                List<WineActParticipant> wineActPartList = allTastingActPartList.Where(x => x.WaID == item.ID).ToList();
                if (wineActPartList.Count > 0)
                {
                    m.ParticipantDesc = string.Join(",", wineActPartList.Select(x => x.NickName));
                }

                table.Add(m);
            }
            new ExcelUtils<GetTastingActExcelModel>().SetHeader().SetRows(table).WriteToFile(tempFilePath, fileName);
        }
        #endregion

        #region 酒局配置相关

        /// <summary>
        /// 获取对应酒局配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<TastingActConfigModel> GetTastingActConfig(GetTastingActConfigRequest request)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.TacID))
            {
                return new Result<TastingActConfigModel>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }

            TastingActConfig tastingActConfig = tastingActConfigRep.GetByID(request.TacID, request.MallID);
            if (tastingActConfig == null)
            {
                return new Result<TastingActConfigModel>();
            }

            return new Result<TastingActConfigModel>() { Data = ConvertConfigModel(tastingActConfig) };
        }

        /// <summary>
        /// 保存酒局配置
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="user">当前登录用户</param>
        /// <returns></returns>
        public async Task<Result<TastingActConfigModel>> SaveTastingActConfig(SaveTastingActConfigRequest request, CMSUserSModel user)
        {
            //基础入参校验
            Result checkRequestResult = CheckSaveRequest(request);
            if (checkRequestResult.Code != BusinessModel.CodeEnum.Success)
            {
                return new Result<TastingActConfigModel>() { Code = checkRequestResult.Code, Message = checkRequestResult.Message };
            }

            #region 经销商身份获取及校验
            string originName = "酉无忌平台";
            long originUserID = 0;
            if (request.OrganizerType == Enum.Custom.TastingActOrganizerType.Agency)
            {
                var getYODUserInfoRequest = new ThirdParty.Service.Impl.ShoppingDistribute.Request.GetUserInfoRequest()
                {
                    ProjectID = request.MallID,
                    Mobile = request.Mobile
                };
                var getYODUserInfoResult = await GetUserInfoService.GetInstance.Execute(getYODUserInfoRequest, request.MallID, request.Mobile);
                if (getYODUserInfoResult.BizCode != (int)BusinessModel.CodeEnum.Success || getYODUserInfoResult.Data == null
                    || getYODUserInfoResult.Data.Type != 3)
                {
                    return new Result<TastingActConfigModel>() { Code = (BusinessModel.CodeEnum)getYODUserInfoResult.BizCode, Message = "经销商联系人手机号有误，请核对后重试" };
                }
                originName = getYODUserInfoResult.Data.Company;
                originUserID = getYODUserInfoResult.Data.UserID;
            }
            #endregion

            //获取当前商场对应的酒局配置，以处理新增或者修改
            TastingActConfig tastingActConfig = tastingActConfigRep.GetByID(request.TacID, request.MallID);
            if (tastingActConfig == null)
            {
                //新增
                tastingActConfig = GetTastingActConfigEntity(request, user, originName, originUserID);
                tastingActConfigRep.Add(tastingActConfig);
            }
            else
            {
                //修改（updateStoreCount正数是加库存，负数是减库存）
                int updateStoreCount = request.StoreCount - tastingActConfig.StoreCount;
                tastingActConfig = tastingActConfigRep.UpdateConfig(tastingActConfig.ID, request.StoreCount, updateStoreCount, request.UserLimitCount
                    , request.ActStartTime, request.ActEndTime, originName, request.Mobile, originUserID
                    , request.EnChatCodeID, request.IsUniqueCode, user.ID, user.Name);
                if (tastingActConfig == null)
                {
                    return new Result<TastingActConfigModel>() { Code = BusinessModel.CodeEnum.Error, Message = "剩余库存不足，保存失败" };
                }
            }

            return new Result<TastingActConfigModel>() { Data = ConvertConfigModel(tastingActConfig) };
        }

        /// <summary>
        /// 获取品鉴会活动配置实体
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <param name="originName"></param>
        /// <param name="originUserID"></param>
        /// <returns></returns>
        private static TastingActConfig GetTastingActConfigEntity(SaveTastingActConfigRequest request, CMSUserSModel user, string originName, long originUserID)
        {
            TastingActConfig tastingActConfig = new TastingActConfig()
            {
                ID = TastingActHelper.GetTastingActNo(request.OrganizerType),
                MallID = request.MallID,
                OrganizerType = request.OrganizerType,
                OrganizerName = originName,
                Mobile = request.Mobile,
                OrganizerUserID = originUserID,
                StoreCount = request.StoreCount,
                StoreOverCount = request.StoreCount,
                UserLimitCount = request.UserLimitCount,
                ActStartTime = request.ActStartTime,
                ActEndTime = request.ActEndTime,
                EnChatCodeID = request.EnChatCodeID,
                RefID = request.RefID,
                IsUniqueCode = request.IsUniqueCode,
                OnlineState = Enum.Custom.TastingActOnlineState.Offline
            };
            tastingActConfig.CreatorID = tastingActConfig.UpdatorID = user.ID;
            tastingActConfig.Creator = tastingActConfig.Updator = user.Name;
            tastingActConfig.CreateTime = tastingActConfig.UpdateTime = DateTime.Now;
            return tastingActConfig;
        }

        /// <summary>
        /// 保存活动信息接口入参校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result CheckSaveRequest(SaveTastingActConfigRequest request)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || request.StoreCount < 0 || request.UserLimitCount <= 0
                || string.IsNullOrWhiteSpace(request.EnChatCodeID) || request.OrganizerType < 0)
            {
                return new Result() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }
            if (request.ActStartTime >= request.ActEndTime)
            {
                return new Result() { Code = BusinessModel.CodeEnum.ParamError, Message = "单次活动有效期的开始时间要比结束时间小" };
            }

            return new Result();
        }

        ///// <summary>
        ///// 重置库存
        ///// </summary>
        ///// <param name="request"></param>
        ///// <param name="user"></param>
        ///// <returns></returns>
        //public Result<TastingActConfigModel> ResetTastingActStore(ResetTastingActStoreRequest request, CMSUserSModel user)
        //{
        //    //基础参数校验
        //    if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.TaID))
        //    {
        //        return new Result<TastingActConfigModel>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
        //    }

        //    TastingActConfig config = tastingActConfigRep.GetByID(request.TaID, request.MallID);
        //    if (config == null)
        //    {
        //        return new Result<TastingActConfigModel>() { Code = BusinessModel.CodeEnum.Error, Message = "未找到对应活动信息，无法重置库存" };
        //    }

        //    //重置库存
        //    config = tastingActConfigRep.ResetStore(config.ID, user.ID, user.Name);

        //    return new Result<TastingActConfigModel>() { Data = ConvertConfigModel(config) };
        //}

        /// <summary>
        /// 上下线
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result OnOffLine(TastingActOnOffLineRequest request, CMSUserSModel user)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.TacID) || request.OnlineState <= 0)
            {
                return new Result<TastingActConfigModel>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }

            //上下线
            tastingActConfigRep.OnOffLine(request.TacID, request.MallID, request.OnlineState, user.ID, user.Name);

            return new Result();
        }


        /// <summary>
        /// 新增活动前检查活动是否有重叠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<TastingActConfigModel> CheckConfigOverlap(SaveTastingActConfigRequest request)
        {
            //基础入参校验
            Result checkRequestResult = CheckSaveRequest(request);
            if (checkRequestResult.Code != BusinessModel.CodeEnum.Success)
            {
                return new Result<TastingActConfigModel>() { Code = checkRequestResult.Code, Message = checkRequestResult.Message };
            }

            TastingActConfig config = tastingActConfigRep.GetOverlap(request.TacID, request.MallID, request.Mobile, request.OrganizerType, request.ActStartTime, request.ActEndTime);
            if (config != null)
            {
                return new Result<TastingActConfigModel>() { Data = ConvertConfigModel(config), Code = BusinessModel.CodeEnum.TastingActHadOverlay, Message = "当前时段相同主办方已经创建了活动" };
            }

            return new Result<TastingActConfigModel>();
        }

        /// <summary>
        /// 将酒局配置实体转换为model对象
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        private TastingActConfigModel ConvertConfigModel(TastingActConfig config)
        {
            TastingActConfigModel configModel = ModelConverter.ConvertObject<TastingActConfig, TastingActConfigModel>(config);
            //configModel.ActStartTime = config.ActStartTime.ToString("yyyy-MM-dd HH:mm:ss");
            //configModel.ActEndTime = config.ActEndTime.ToString("yyyy-MM-dd HH:mm:ss");

            return configModel;
        }
        #endregion

        #region 导出台卡素材
        /// <summary>
        /// 导出台卡素材
        /// </summary>
        /// <param name="request"></param>
        /// <param name="response"></param>
        /// <param name="miniappID"></param>
        /// <param name="miniAppUrlTemp"></param>
        /// <returns></returns>
        public Result<string> ExportTableCard(TastingActExportTableCardRequest request, string miniappID, string miniAppUrlTemp, string uploadUrl, string uploadBaseKey, CMSUserSModel user)
        {
            //基础入参校验
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.TacID))
            {
                return new Result<string>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }

            TastingActConfig config = tastingActConfigRep.GetByID(request.TacID, request.MallID);
            if (config == null)
            {
                return new Result<string>() { Code = BusinessModel.CodeEnum.ParamError, Message = "未找到对应活动" };
            }

            DateTime nowTime = DateTime.Now;

            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/TastingActTableCard/" + request.TacID + "/" + Guid.NewGuid().ToString("N") + "/";

            //获取小程序码文件路径
            Result<string> getliteppCodeImgResult = GetLiteappCodeImg(request.MallID, config.ID, tempFilePath, miniappID, miniAppUrlTemp);
            if (getliteppCodeImgResult.Code != BusinessModel.CodeEnum.Success)
            {
                return getliteppCodeImgResult;
            }

            //台卡文件
            string tableCardFullPath = AppDomain.CurrentDomain.BaseDirectory + "Content/img/tablecard.png";

            //TODO 将台卡和小程序码合并成一个图片文件


            //将生成的多个文件打包成一个压缩包并上传到文件服务器上
            string downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order");

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);

            return new Result<string>() { Data = downloadUrl };
        }

        /// <summary>
        /// 获取指定小程序码的本地文件完整路径
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tacID"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="miniappID"></param>
        /// <param name="miniAppUrlTemp"></param>
        /// <returns>本地文件完整路径</returns>
        private Result<string> GetLiteappCodeImg(long mallID, string tacID, string tempFilePath, string miniappID, string miniAppUrlTemp)
        {
            string miniAppUrl = miniAppUrlTemp.Replace("[mallid]", mallID.ToString()).Replace("[appid]", miniappID).Replace("[tacid]", tacID);
            var request = new GetWxMiniAppWxaCodePathRequest()
            {
                MallId = mallID,
                MiniAppId = miniappID,
                Path = miniAppUrl
            };
            var response = Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.GetInstance.GetPathWxaCode(request);
            if (response.Code != Mallcoo.LiteApp.Code.Std.ApiReponseCode.Success)
            {
                return new Result<string>() { Code = (BusinessModel.CodeEnum)(int)response.Code, Message = response.Message };
            }
            if (response.Data == null || string.IsNullOrWhiteSpace(response.Data.ImageBASE64Data))
            {
                return new Result<string>() { Code = BusinessModel.CodeEnum.Error, Message = "获取到的小程序码图片为空" };
            }

            string fullPath = ImageUtility.SaveBase64Image(response.Data.ImageBASE64Data, tempFilePath, "miniappcode.jpg");
            return new Result<string>() { Data = fullPath };
        }
        #endregion
    }
}
