using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using Mc.Mall.Service.ContractModel.Export;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.Export
{
    public class ExportExcelService
    {
        private static ExportExcelRepo exportExcelRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ExportExcelRepo>(); }
        }

        public async Task<AddExportExcelResponse> Insert(AddExportExcelRequest request)
        {
            AddExportExcelResponse response = new AddExportExcelResponse();
            try
            {
                response.Code = 1;
                #region 每间隔5分钟可导出一次 5分钟之内不让导出
                bool flag = await exportExcelRepo.SearchByTimeSlot(request.UserID, request.FilterExp, 5,request.ExportExcelType);
                if (flag) //直接返回
                {
                    response.Code = 0;
                    response.Message = "5分钟内已下载过,请去下载中心下载";
                }
                #endregion
                else
                {
                    #region 若在5分钟之外则存储查询条件，待任务处理
                    ExportExcel exportexcel = new ExportExcel();
                    exportexcel.UID = request.UserID;
                    exportexcel.MallID = request.MallID;
                    exportexcel.ExportType = request.ExportExcelType;
                    exportexcel.FilterExp = request.FilterExp;
                    exportexcel.ExportExcelStatus = ExportExcelStatus.Queue;
                    exportexcel.ExportInTime = DateTime.Now;
                    await exportExcelRepo.InsertAsync(exportexcel);
                    #endregion
                    response.Data = exportexcel.ID;
                    response.Message = "请等待一段时间后去下载中心下载";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return response;
        }

        public async Task<GetExportExcelResponse> Get(GetExportExcelRequest request)
        {
            GetExportExcelResponse response = new GetExportExcelResponse();
            try
            {
                response.Code = 1;
                ExportExcel export = await exportExcelRepo.GetOneOfExportExcel(request.ExportExcelType);
                ExportExcelModel exportModel = ModelConvertJson.ConvertModel<ExportExcel, ExportExcelModel>(export);
                response.Data = exportModel;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return response;
        }

        public async Task<UpdateExportExcelResponse> Update(UpdateExportExcelRequest request)
        {
            UpdateExportExcelResponse response = new UpdateExportExcelResponse();
            try
            {
                response.Code = 1;
                await exportExcelRepo.ModifyStatus(id: request.ID, status: request.Status, url: request.Url, desc: request.Desc);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return response;
        }

        #region 用于开放平台

        /// <summary>
        /// 新增下载记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AddExportExcelResponse> InsertForOpen(AddExportExcelRequest2 request)
        {
            AddExportExcelResponse response = new AddExportExcelResponse();
            response.Code = 1;

            try
            {
               
                #region 每间隔5分钟可导出一次 5分钟之内不让导出
                bool flag = await exportExcelRepo.SearchByTimeSlot2(request.UserName, request.FilterExp, 5, request.ExportExcelType);
                if (flag) //直接返回
                {
                    response.Code = 0;
                    response.Message = "5分钟内已下载过,请稍后再试";
                }
                #endregion
                else
                {
                    #region 若在5分钟之外则存储查询条件，待任务处理
                    ExportExcel exportexcel = new ExportExcel();
                    exportexcel.UserName = request.UserName;
                    exportexcel.MallID = request.MallID;
                    exportexcel.ExportType = request.ExportExcelType;
                    exportexcel.FilterExp = request.FilterExp;
                    exportexcel.ExportExcelStatus = ExportExcelStatus.ExportSuccess;
                    exportexcel.ExportInTime = DateTime.Now;
                    exportexcel.DownloadUrl = request.Url;
                    exportexcel.Desc = request.Desc;

                    await exportExcelRepo.InsertAsync(exportexcel);
                    #endregion
              
                    response.Data = exportexcel.ID;
                    response.Message = "下载数据提交成功";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return response;
        }

        /// <summary>
        /// 获取下载记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetExportExcelResponse> GetForOpen(GetExportExcelRequest2 request)
        {
            GetExportExcelResponse response = new GetExportExcelResponse();
            response.Code = 1;
            response.Message = "成功";

            try
            {
                ExportExcel export = await exportExcelRepo.GetxportExcel(request.ID, request.UserName,request.ExportExcelType);
                ExportExcelModel exportModel = ModelConvertJson.ConvertModel<ExportExcel, ExportExcelModel>(export);
                
                response.Data = exportModel;
                            }
            catch (Exception ex)
            {
                throw ex;
            }

            return response;
        }

        #endregion

    }
}
