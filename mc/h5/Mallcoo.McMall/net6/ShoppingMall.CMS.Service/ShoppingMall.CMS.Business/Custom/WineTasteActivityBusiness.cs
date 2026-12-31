using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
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
    /// 品鉴会申请Business
    /// </summary>
    public class WineTasteActivityBusiness
    {
        #region GetInstance
        private static Lazy<WineTasteActivityBusiness> lazy = new Lazy<WineTasteActivityBusiness>(() => { return new WineTasteActivityBusiness(); });
        private WineTasteActivityBusiness() { }
        public static WineTasteActivityBusiness GetInstance => lazy.Value;
        #endregion

        #region Init
        /// <summary>
        /// 品鉴会申请表仓储
        /// </summary>
        private WineTasteActivityRepository wineTasteActivityRep => RepositoryContainer.Resolve<WineTasteActivityRepository>();

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();
        #endregion

        #region 获取品鉴会活动申请记录列表
        /// <summary>
        /// 获取品鉴会活动申请记录列表
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public PageResult<List<GetWineTasteActModel>> GetWineTasteActList(GetWineTasteActListRequest request)
        {
            //基础入参校验
            if (request == null || request.MallID <= 0)
            {
                return new PageResult<List<GetWineTasteActModel>>() { Code = CodeEnum.ParamError, Message = "参数错误" };
            }

            //获取满足条件总数量
            long totalCount = wineTasteActivityRep.GetTotalCount(request.MallID, request.ID, request.ApplicantMobile, request.Sponsor, request.Mobile);
            if (totalCount == 0)
            {
                return new PageResult<List<GetWineTasteActModel>>();
            }

            //获取酒局活动分页集合
            List<WineTasteActivity> wineTasteActList = wineTasteActivityRep.GetList(request.MallID, request.ID, request.ApplicantMobile, request.Sponsor, request.Mobile
                , request.PageSize, request.PageIndex);

            //拼接数据
            List<GetWineTasteActModel> modelList = ModelConverter.ConvertObject<List<WineTasteActivity>, List<GetWineTasteActModel>>(wineTasteActList);

            return new PageResult<List<GetWineTasteActModel>>() { Data = modelList, Count = (int)totalCount };
        }
        #endregion

        #region 创建品鉴会三五好友活动成功后记录
        /// <summary>
        /// 创建品鉴会三五好友活动成功后记录
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveAddConfigSuccess(SaveAddConfigSuccessRequest request, CMSUserSModel user)
        {
            //基础入参校验
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.WtaID) || string.IsNullOrWhiteSpace(request.TacID))
            {
                return new Result() { Code = CodeEnum.ParamError, Message = "参数错误" };
            }

            wineTasteActivityRep.SaveAddConfigSuccess(request.MallID, request.WtaID, request.TacID, user.ID, user.Name);

            return new Result();
        }
        #endregion


        #region 导出Excel
        /// <summary>
        /// 导出Excel
        /// </summary>
        /// <param name="request"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <param name="user"></param>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<Result> ExportExcel(GetWineTasteActListRequest request, int exportMaxCount, string uploadUrl, string uploadBaseKey, CMSUserSModel user)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.WineTasteActivity;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/WineTasteActivity/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = wineTasteActivityRep.GetTotalCount(request.MallID, request.ID, request.ApplicantMobile, request.Sponsor, request.Mobile);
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

                var searchResult = this.GetWineTasteActList(request);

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

        /// <summary>
        /// 转换成excel对象
        /// </summary>
        /// <param name="data"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        private void ToExcel(List<GetWineTasteActModel> data, string tempFilePath, string fileName)
        {
            List<GetWineTasteActExcelModel> table = new List<GetWineTasteActExcelModel>(data.Count);
            foreach (var item in data)
            {
                GetWineTasteActExcelModel m = ModelConverter.ConvertObject<GetWineTasteActModel, GetWineTasteActExcelModel>(item);
                table.Add(m);
            }
            new ExcelUtils<GetWineTasteActExcelModel>().SetHeader().SetRows(table).WriteToFile(tempFilePath, fileName);
        }
        #endregion
    }
}
