using Mc.MemberPro.ContractModel.Service.V1.Privilege;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using NPOI.SS.Formula.Functions;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.LaXin;
using ShoppingMall.Enum;
using ShoppingMall.General.Kuaidi100.SDK.Request;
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
    /// 员工分享官开单作业活动
    /// </summary>
    public class StaffLaXinActivityBusiness
    {
        #region GetInstance

        private static Lazy<StaffLaXinActivityBusiness> _instance = new Lazy<StaffLaXinActivityBusiness>(() => new StaffLaXinActivityBusiness());
        public static StaffLaXinActivityBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        private StaffLaXinActivityRepository staffLaXinActivityRep => RepositoryContainer.Resolve<StaffLaXinActivityRepository>();
        private StaffLaXinActItemRepository staffLaXinActItemRep => RepositoryContainer.Resolve<StaffLaXinActItemRepository>();
        private StaffLaXinActConfigRepository staffLaXinActConfigRep => RepositoryContainer.Resolve<StaffLaXinActConfigRepository>();

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();

        #endregion

        /// <summary>
        /// 获取员工开单作业活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<Page<StaffLaXinActivityModel>> GetPageList(StaffLaXinActListRequest request)
        {
            var retult = new Result<Page<StaffLaXinActivityModel>>();
            var filter = StaffLaXinActivityRepository.Filter.Where(x => x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (!string.IsNullOrWhiteSpace(request.Mobile))
            {
                filter &= StaffLaXinActivityRepository.Filter.Where(x => x.Mobile == request.Mobile);
            }
            if (request.UID > 0)
            {
                filter &= StaffLaXinActivityRepository.Filter.Where(x => x.UID == request.UID);
            }
            if (!string.IsNullOrWhiteSpace(request.Batch))
            {
                filter &= StaffLaXinActivityRepository.Filter.Where(x => x.Batch == request.Batch);
            }
            if (request.StartTime.HasValue)
            {
                filter &= StaffLaXinActivityRepository.Filter.Where(x => x.CompletedTime.HasValue && x.CompletedTime >= request.StartTime.Value);
            }
            if (request.EndTime.HasValue)
            {
                filter &= StaffLaXinActivityRepository.Filter.Where(x => x.CompletedTime.HasValue && x.CompletedTime <= request.EndTime.Value);
            }
            if (request.Status > 0)
            {
                bool isCompleted = request.Status == 2;
                filter &= StaffLaXinActivityRepository.Filter.Where(x => x.IsCompleted == isCompleted);
            }
            var sort = StaffLaXinActivityRepository.Sort.Descending(x => x.ID);
            retult.Data = new Page<StaffLaXinActivityModel>();
            retult.Data.Count = staffLaXinActivityRep.Count(filter);
            var data = staffLaXinActivityRep.GetList(filter, sort: sort, skip: (request.PageIndex - 1) * request.PageSize, limit: request.PageSize);
            retult.Data.Data = ModelConverter.ConvertObject<List<StaffLaXinActivity>, List<StaffLaXinActivityModel>>(data);
            return retult;
        }

        /// <summary>
        /// 获取参与用户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<List<StaffLaXinActItemModel>> GetItemList(StaffLaXinActItemListRequest request)
        {
            var retult = new Result<List<StaffLaXinActItemModel>>();
            var filter = StaffLaXinActItemRepository.Filter.Where(x => x.MallID == request.MallID && x.IsReceived && x.ActID == request.ActID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var sort = StaffLaXinActItemRepository.Sort.Descending(x => x.ID);
            var data = staffLaXinActItemRep.GetList(filter, sort: sort, skip: (request.PageIndex - 1) * request.PageSize, limit: request.PageSize);
            retult.Data = ModelConverter.ConvertObject<List<StaffLaXinActItem>, List<StaffLaXinActItemModel>>(data);
            return retult;
        }

        /// <summary>
        /// 获取活动配置实体
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Result<StaffLaXinActConfigModel> GetInfo(long mallId)
        {
            var entity = staffLaXinActConfigRep.Get(x => x.MallID == mallId && x.Status == Mallcoo.Lib.Enum.Status.Normal) ?? new StaffLaXinActConfig();
            return Result<StaffLaXinActConfigModel>.Success(ModelConverter.ConvertObject<StaffLaXinActConfig, StaffLaXinActConfigModel>(entity));
        }

        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public Result SaveConfig(StaffLaXinActConfigRequest request, long userId, string userName)
        {
            //数据验证
            Result result = CheckData(request);
            if (result.Code != CodeEnum.Success) { return result; }
            var entity = staffLaXinActConfigRep.Get(x => x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (entity == null)
            {
                entity = new StaffLaXinActConfig();
                entity.MallID = request.MallID;
                entity.RemainQty = request.Qty;
                entity.Qty = request.Qty;
                entity.Batch = request.Batch;
                entity.ShareQty = request.ShareQty;
                entity.CreatorID = userId;
                entity.Creator = userName;
                entity.Updator = userName;
                entity.UpdatorID = userId;
                entity.StartTime = request.StartTime;
                entity.EndTime = request.EndTime;
                staffLaXinActConfigRep.Insert(entity);
                return Result.Success();
            }
            int incQty = request.Qty - entity.Qty;
            var laxinActConfig = staffLaXinActConfigRep.UpdateConfig(entity.ID, request.Batch, incQty, request.StartTime
                , request.EndTime, request.ShareQty, userId, userName);
            if (laxinActConfig == null)
            {
                return Result.Error(CodeEnum.Error, "剩余库存不足，保存失败");
            }
            return Result.Success();
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result CheckData(StaffLaXinActConfigRequest request)
        {
            if (request.MallID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            if (request.ShareQty <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误-分享次数不能小于等于0");
            }
            if (request.Qty <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误-参与名额不能小于等于0");
            }
            if (string.IsNullOrWhiteSpace(request.Batch))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误-请输入批次号");
            }
            if (request.StartTime == default(DateTime))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误-请输入活动开始时间");
            }
            if (request.EndTime == default(DateTime))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误-请输入活动结束时间");
            }
            if (request.StartTime >= request.EndTime)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误-活动开始时间不能大于结束时间");
            }
            return Result.Success();
        }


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
        public async Task<Result> ExportExcel(StaffLaXinActListRequest request, int exportMaxCount, string uploadUrl, string uploadBaseKey, CMSUserSModel user)
        {

            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.StaffActivity;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/WineActivity/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = GetPageList(request).Data.Count;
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

                var searchResult = this.GetPageList(request);

                if (searchResult.Code != BusinessModel.CodeEnum.Success)
                {
                    throw new Exception("获取订单数据异常");
                }

                if (searchResult == null || searchResult.Data.Count == 0)
                {
                    continue;
                }

                ToExcel(searchResult.Data.Data, request.MallID, tempFilePath, fileName);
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

        private void ToExcel(List<StaffLaXinActivityModel> data, long mallID, string tempFilePath, string fileName)
        {
            List<StaffLaXinActItem> allActPartList = staffLaXinActItemRep.GetListByIds(mallID, data.Select(x => x.ID).Distinct().ToList());

            List<StaffLaXinActivityExcelModel> table = new List<StaffLaXinActivityExcelModel>();
            foreach (var item in data)
            {
                StaffLaXinActivityExcelModel m = ModelConverter.ConvertObject<StaffLaXinActivityModel, StaffLaXinActivityExcelModel>(item);
                List<StaffLaXinActItem> items = allActPartList.Where(x => x.ActID == item.ID).ToList();
                if (items.Count > 0)
                {
                    m.ReceivedNbrDesc = string.Join(",", items.Where(x => x.IsReceived).Select(x => x.NickName));
                    m.NoReceivedNbrDesc = string.Join(",", items.Where(x => !x.IsReceived).Select(x => x.NickName));
                }
                m.ComposedTimeDesc = item.CompletedTime.HasValue ? item.CompletedTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                m.StatusDesc = item.IsCompleted ? "已完成" : "进行中";
                m.StartTimeDesc = item.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
                m.EndTimeDesc = item.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
                table.Add(m);
            }
            new ExcelUtils<StaffLaXinActivityExcelModel>().SetHeader().SetRows(table).WriteToFile(tempFilePath, fileName);
        }
        #endregion


        /// <summary>
        /// 重置库存
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result<StaffLaXinActConfigModel> ResetWineActStore(ResetWineActStoreRequest request, CMSUserSModel user)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0)
            {
                return new Result<StaffLaXinActConfigModel>() { Code = BusinessModel.CodeEnum.ParamError, Message = "参数错误" };
            }

            var config = staffLaXinActConfigRep.Get(x => x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (config == null)
            {
                return new Result<StaffLaXinActConfigModel>() { Code = BusinessModel.CodeEnum.Error, Message = "您还未配置过库存，无需重置" };
            }

            //重置库存
            config = staffLaXinActConfigRep.ResetStore(config.ID, user.ID, user.Name);
            return Result<StaffLaXinActConfigModel>.Success(ModelConverter.ConvertObject<StaffLaXinActConfig, StaffLaXinActConfigModel>(config));
        }

    }
}
