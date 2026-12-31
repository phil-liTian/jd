using Mallcoo.Lib.Enum;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Repository;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.CMS.Repository.Redis;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Custom
{
    public class WineBlessActivityBusiness
    {
        #region GetInstance

        private static Lazy<WineBlessActivityBusiness> _instance = new Lazy<WineBlessActivityBusiness>(() => new WineBlessActivityBusiness());
        public static WineBlessActivityBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        private WineBlessActivityRepository wineBlessActivityRep => RepositoryContainer.Resolve<WineBlessActivityRepository>();
        private WineBlessActConfigRepository wineBlessActConfigRep => RepositoryContainer.Resolve<WineBlessActConfigRepository>();
        private WineBlessActivityDetailsRepository wineBlessActDetailsRep => RepositoryContainer.Resolve<WineBlessActivityDetailsRepository>();
        private WineBlessContentTempRepository wineBlessContentTempRep => RepositoryContainer.Resolve<WineBlessContentTempRepository>();
        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();
        private static WineBlessRepository_Redis wineBlessRedis => RepositoryContainer.Resolve<WineBlessRepository_Redis>();

        #endregion

        /// <summary>
        /// 获取敬酒送祝福活动列表分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<GetWineBlessActModel>> GetWineBlessActList(GetWineBlessActListRequest request)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0)
            {
                return new PageResult<List<GetWineBlessActModel>>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }

            //获取满足条件总数量
            long totalCount = wineBlessActivityRep.GetPageTotalCount(request.MallID, request.NickName, request.Mobile, request.UserType, request.FirstTimeStart, request.FirstTimeEnd);
            if (totalCount == 0)
            {
                return new PageResult<List<GetWineBlessActModel>>();
            }

            //获取活动分页集合
            List<WineBlessActivity> wineActList = wineBlessActivityRep.GetPage(request.MallID, request.NickName, request.Mobile, request.UserType, request.FirstTimeStart, request.FirstTimeEnd, request.PageIndex, request.PageSize);

            //拼接数据
            List<GetWineBlessActModel> modelList = new List<GetWineBlessActModel>(wineActList.Count);
            foreach (WineBlessActivity wineBlessAct in wineActList)
            {
                var actConfig = wineBlessActConfigRep.Get(wineBlessAct.ActConfigID);
                GetWineBlessActModel model = ModelConverter.ConvertObject<WineBlessActivity, GetWineBlessActModel>(wineBlessAct);
                model.UserLimitCount = actConfig.UserLimitCount;
                model.ActStartTimeDesc = actConfig.ActStartTime.ToString("yyyy-MM-dd HH:mm:ss");
                model.ActEndTimeDesc = actConfig.ActEndTime.ToString("yyyy-MM-dd HH:mm:ss");
                model.ActStatus = GetActStatus(actConfig.ActStartTime, actConfig.ActEndTime);
                model.FirstTimeDesc = wineBlessAct.FirstTime.ToString("yyyy-MM-dd HH:mm:ss");

                try
                {
                    long sortNum = wineBlessRedis.GetBlessSortedSetRank(wineBlessAct.ActConfigID, wineBlessAct.UID);
                    model.BlessSortNum = sortNum.TryInt();
                }
                catch (Exception)
                {
                }

                modelList.Add(model);
            }

            return new PageResult<List<GetWineBlessActModel>>() { Count = (int)totalCount, Data = modelList };
        }

        /// <summary>
        /// 获取下一期的活动期数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<string> GetNextActConfigRoundNo(GetActConfigRoundNoRequest request)
        {
            int maxRoundNo = wineBlessActConfigRep.GetMaxRoundNo(request.MallID);
            string no = (maxRoundNo + 1).ToString("000");
            return new Result<string>() { Data = no };
        }

        /// <summary>
        /// 保存活动期数配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<WineBlessActConfigModel> UpdateActConfig(UpdateActConfigRequest request, CMSUserSModel user)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || request.UserLimitCount <= 0 || string.IsNullOrWhiteSpace(request.RoundNo))
            {
                return new Result<WineBlessActConfigModel>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }
            if (request.ActStartTime >= request.ActEndTime)
            {
                return new Result<WineBlessActConfigModel>() { Code = BusinessModel.CodeEnum.ParamError, Message = "活动结束时间必须大于活动开始时间" };
            }

            Result<WineBlessActConfigModel> result = new Result<WineBlessActConfigModel>();

            var config = wineBlessActConfigRep.GetByRoundNo(request.MallID, request.RoundNo);
            if (config == null)
            {
                //活动时间不能重叠
                bool exists = wineBlessActConfigRep.ExistsByActTime(null, request.MallID, request.ActStartTime, request.ActEndTime);
                if (exists)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前活动时间段已被占用，请选择其他期间段";
                    return result;
                }

                //新增
                config = new WineBlessActConfig();
                config.MallID = request.MallID;
                config.RoundNo = request.RoundNo;
                config.UserLimitCount = request.UserLimitCount;
                config.ActStartTime = request.ActStartTime;
                config.ActEndTime = request.ActEndTime;
                config.CreateTime = config.UpdateTime = DateTime.Now;
                config.Creator = config.Updator = user.Name;
                config.CreatorID = config.UpdatorID = user.ID;

                wineBlessActConfigRep.Add(config);
            }
            else
            {
                //活动时间不能重叠
                bool exists = wineBlessActConfigRep.ExistsByActTime(config.ID, request.MallID, request.ActStartTime, request.ActEndTime);
                if (exists)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前活动时间段已被占用，请选择其他期间段";
                    return result;
                }

                //编辑
                config = wineBlessActConfigRep.UpdateOne(request.MallID, request.RoundNo, request.UserLimitCount, request.ActStartTime, request.ActEndTime, user.ID, user.Name);
            }

            result.Data = ModelConverter.ConvertObject<WineBlessActConfig, WineBlessActConfigModel>(config);

            return result;
        }

        /// <summary>
        /// 获取期数列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<List<WineBlessActConfigModel>> GetWineBlessActConfigList(GetWineBlessActConfigListRequest request)
        {
            Result<List<WineBlessActConfigModel>> result = new Result<List<WineBlessActConfigModel>>();
            result.Data = new List<WineBlessActConfigModel>();

            var configList = wineBlessActConfigRep.GetList(request.MallID);
            if (configList == null || configList.Count == 0)
            {
                return result;
            }

            foreach (var item in configList)
            {
                var model = ModelConverter.ConvertObject<WineBlessActConfig, WineBlessActConfigModel>(item);
                model.ActStartTimeDesc = model.ActStartTime.ToString("yyyy-MM-dd HH:mm:ss");
                model.ActEndTimeDesc = model.ActEndTime.ToString("yyyy-MM-dd HH:mm:ss");
                result.Data.Add(model);
            }

            return result;
        }

        /// <summary>
        /// 获取祝福详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<WineBlessDetailModel>> GetWineBlessDetail(GetWineBlessDetailRequest request)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || request.UID <= 0 || string.IsNullOrWhiteSpace(request.RoundNo))
            {
                return new PageResult<List<WineBlessDetailModel>>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }

            long totalCount = wineBlessActDetailsRep.GetPageTotalCount(request.MallID, request.RoundNo, request.UID, request.Type);
            List<WineBlessActivityDetails> list = wineBlessActDetailsRep.GetPage(request.MallID, request.RoundNo, request.UID, request.Type, request.PageIndex, request.PageSize);

            List<WineBlessDetailModel> models = new List<WineBlessDetailModel>();
            foreach (var item in list)
            {
                WineBlessDetailModel model = ModelConverter.ConvertObject<WineBlessActivityDetails, WineBlessDetailModel>(item);
                model.FirstTimeDesc = model.FirstTime.ToString("yyyy-MM-dd HH:mm:ss");
                model.FirstAcceptTimeDesc = model.FirstAcceptTime?.ToString("yyyy-MM-dd HH:mm:ss");
                models.Add(model);
            }

            return new PageResult<List<WineBlessDetailModel>>() { Count = (int)totalCount, Data = models };
        }

        /// <summary>
        /// 获取祝福得券数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<WineBlessCouponDetail> GetWineBlessCouponDetail(GetWineBlessCouponDetailRequest request)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || request.UID <= 0 || string.IsNullOrWhiteSpace(request.RoundNo))
            {
                return new Result<WineBlessCouponDetail>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }

            long sendCount = wineBlessActDetailsRep.Count(x => x.MallID == request.MallID && x.ActConfigRoundNo == request.RoundNo && x.UID == request.UID && x.IsGetCoupon && x.Status == Status.Normal);
            long acceptCount = wineBlessActDetailsRep.Count(x => x.MallID == request.MallID && x.ActConfigRoundNo == request.RoundNo && x.AcceptUID == request.UID && x.IsAcceptBless && x.Status == Status.Normal);

            WineBlessCouponDetail detail = new WineBlessCouponDetail();
            detail.SendBlessCouponCount = sendCount;
            detail.AcceptBlessCouponCount = acceptCount;

            return new Result<WineBlessCouponDetail>() { Data = detail };
        }


        /// <summary>
        /// 查询祝福发出Excel列表数据
        /// </summary>
        private List<WineBlessActivityDetailsSendExcelModel> GetWineBlessDetailSendExcelList(long mallID, string nickName, string mobile, bool? isDistributor, DateTime? firstTimeStart, DateTime? firstTimeEnd, int pageIndex, int pageSize)
        {
            List<WineBlessActivityDetails> list = wineBlessActDetailsRep.GetPage(mallID, nickName, mobile, isDistributor, firstTimeStart, firstTimeEnd, true, pageIndex, pageSize);

            List<WineBlessActivityDetailsSendExcelModel> models = new List<WineBlessActivityDetailsSendExcelModel>();
            foreach (var item in list)
            {
                var model = ModelConverter.ConvertObject<WineBlessActivityDetails, WineBlessActivityDetailsSendExcelModel>(item);
                var config = wineBlessActConfigRep.GetByRoundNo(item.MallID, item.ActConfigRoundNo);
                if (config != null)
                {
                    model.ActStartTimeDesc = config.ActStartTime.ToString("yyyy-MM-dd HH:mm:ss");
                    model.ActEndTimeDesc = config.ActEndTime.ToString("yyyy-MM-dd HH:mm:ss");
                    model.ActStatus = GetActStatus(config.ActStartTime, config.ActEndTime);
                    model.UserLimitCount = config.UserLimitCount;
                }
                model.FirstTimeDesc = item.FirstTime.ToString("yyyy-MM-dd HH:mm:ss");
                model.FirstAcceptTimeDesc = item.FirstAcceptTime?.ToString("yyyy-MM-dd HH:mm:ss");
                model.IsAccetpBlessDesc = item.IsAccetpBless ? "是" : "否";
                model.IsGetCouponDesc = item.IsGetCoupon ? "是" : "否";
                models.Add(model);
            }

            return models;
        }

        /// <summary>
        /// 查询祝福收下Excel列表数据
        /// </summary>
        private List<WineBlessActivityDetailsAcceptExcelModel> GetWineBlessDetailAcceptExcelList(long mallID, string nickName, string mobile, bool? isDistributor, DateTime? firstTimeStart, DateTime? firstTimeEnd, int pageIndex, int pageSize)
        {
            List<WineBlessActivityDetails> list = wineBlessActDetailsRep.GetPage(mallID, nickName, mobile, isDistributor, firstTimeStart, firstTimeEnd, false, pageIndex, pageSize);

            List<WineBlessActivityDetailsAcceptExcelModel> models = new List<WineBlessActivityDetailsAcceptExcelModel>();
            foreach (var item in list)
            {
                var model = ModelConverter.ConvertObject<WineBlessActivityDetails, WineBlessActivityDetailsAcceptExcelModel>(item);
                var config = wineBlessActConfigRep.GetByRoundNo(item.MallID, item.ActConfigRoundNo);
                if (config != null)
                {
                    model.ActStartTimeDesc = config.ActStartTime.ToString("yyyy-MM-dd HH:mm:ss");
                    model.ActEndTimeDesc = config.ActEndTime.ToString("yyyy-MM-dd HH:mm:ss");
                    model.ActStatus = GetActStatus(config.ActStartTime, config.ActEndTime);
                    model.UserLimitCount = config.UserLimitCount;
                }
                model.FirstTimeDesc = item.FirstTime.ToString("yyyy-MM-dd HH:mm:ss");
                model.FirstAcceptTimeDesc = item.FirstAcceptTime?.ToString("yyyy-MM-dd HH:mm:ss");
                model.IsAcceptBlessDesc = item.IsAcceptBless ? "是" : "否";
                models.Add(model);
            }

            return models;
        }

        /// <summary>
        /// 导入excel
        /// </summary>
        public async Task<Result> ExportExcel(GetWineBlessActListRequest request, int exportMaxCount, string uploadUrl, string uploadBaseKey, CMSUserSModel user)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.WineBlessActivity;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/WineBlessActivity/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";

            #region 查询并导出送祝福活动主列表
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = wineBlessActivityRep.GetPageTotalCount(request.MallID, request.NickName, request.Mobile, request.UserType, request.FirstTimeStart, request.FirstTimeEnd);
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
                fileName = string.Format("祝福活动记录{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                request.PageIndex = i + 1;
                request.PageSize = exportMaxCount;

                var searchResult = this.GetWineBlessActList(request);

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
            #endregion

            #endregion

            bool? isDistributor = null;
            if (request.UserType.HasValue && request.UserType > 0)
            {
                isDistributor = request.UserType.Value == 2;
            }

            #region 导出祝福发出列表
            long sendTotalCount = wineBlessActDetailsRep.GetPageTotalCount(request.MallID, request.NickName, request.Mobile, isDistributor, request.FirstTimeStart, request.FirstTimeEnd, true);
            //临时目录，导出完成后会删除
            string sendFileName = string.Empty;
            #region 按批次循环导出
            int sendPageIndex = 0;
            int sendBatchCount = (int)sendTotalCount / exportMaxCount + 1;
            for (int i = 0; i < sendBatchCount; i++)
            {
                sendFileName = string.Format("祝福发出记录{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                sendPageIndex = i + 1;
                var sendResult = this.GetWineBlessDetailSendExcelList(request.MallID, request.NickName, request.Mobile, isDistributor, request.FirstTimeStart, request.FirstTimeEnd, sendPageIndex, exportMaxCount);

                if (sendResult == null || sendResult.Count == 0)
                {
                    continue;
                }

                ToSendExcel(sendResult, tempFilePath, sendFileName);
            }
            #endregion
            #endregion

            #region 导出祝福收下列表
            long acceptCount = wineBlessActDetailsRep.GetPageTotalCount(request.MallID, request.NickName, request.Mobile, isDistributor, request.FirstTimeStart, request.FirstTimeEnd, false);
            //临时目录，导出完成后会删除
            string acceptFileName = string.Empty;
            #region 按批次循环导出
            int acceptPageIndex = 0;
            int acceptBatchCount = (int)acceptCount / exportMaxCount + 1;
            for (int i = 0; i < sendBatchCount; i++)
            {
                acceptFileName = string.Format("祝福收下记录{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                acceptPageIndex = i + 1;

                var acceptResult = this.GetWineBlessDetailAcceptExcelList(request.MallID, request.NickName, request.Mobile, isDistributor, request.FirstTimeStart, request.FirstTimeEnd, acceptPageIndex, exportMaxCount);

                if (acceptResult == null || acceptResult.Count == 0)
                {
                    continue;
                }

                ToAcceptExcel(acceptResult, tempFilePath, acceptFileName);
            }
            #endregion
            #endregion

            //将生成的多个文件打包成一个压缩包并上传到文件服务器上
            var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order");

            //将导出任务置为成功
            await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);

            return result;
        }

        private void ToExcel(List<GetWineBlessActModel> data, string tempFilePath, string fileName)
        {
            List<GetWineBlessActExcelModel> table = new List<GetWineBlessActExcelModel>();
            foreach (var item in data)
            {
                GetWineBlessActExcelModel m = ModelConverter.ConvertObject<GetWineBlessActModel, GetWineBlessActExcelModel>(item);
                m.Distributor = item.IsDistributor ? "分享官" : "普通用户";
                table.Add(m);
            }
            new ExcelUtils<GetWineBlessActExcelModel>().SetHeader().SetRows(table).WriteToFile(tempFilePath, fileName);
        }

        private void ToSendExcel(List<WineBlessActivityDetailsSendExcelModel> data, string tempFilePath, string fileName)
        {
            new ExcelUtils<WineBlessActivityDetailsSendExcelModel>().SetHeader().SetRows(data).WriteToFile(tempFilePath, fileName);
        }

        private void ToAcceptExcel(List<WineBlessActivityDetailsAcceptExcelModel> data, string tempFilePath, string fileName)
        {
            new ExcelUtils<WineBlessActivityDetailsAcceptExcelModel>().SetHeader().SetRows(data).WriteToFile(tempFilePath, fileName);
        }

        /// <summary>
        /// 更新祝福语模板库
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result UpdateWineBlessContentTemp(UpdateWineBlessContentTempRequest request, CMSUserSModel user)
        {
            if (request == null || request.Content == null || request.Content.Count == 0)
            {
                return new Result() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }

            if (request.IsDeleted)
            {
                wineBlessContentTempRep.DeleteMany(x => x.MallID == request.MallID && x.RoundNo == request.RoundNo);
            }

            List<WineBlessContentTemp> temps = new List<WineBlessContentTemp>();
            foreach (var item in request.Content)
            {
                WineBlessContentTemp temp = new WineBlessContentTemp();
                temp.MallID = request.MallID;
                temp.RoundNo = request.RoundNo;
                temp.BlessMsg = item;
                temp.CreatorID = user.ID;
                temp.Creator = user.Name;
                temp.CreateTime = DateTime.Now;
                temp.UpdatorID = user.ID;
                temp.Updator = user.Name;
                temp.UpdateTime = DateTime.Now;
                temps.Add(temp);
            }

            wineBlessContentTempRep.InsertBatch(temps);

            return new Result();
        }

        private string GetActStatus(DateTime startTime, DateTime endTime)
        {
            var now = DateTime.Now;

            if (now < startTime)
            {
                return "未开始";
            }
            if (now > endTime)
            {
                return "已结束";
            }
            return "进行中";
        }
    }
}
