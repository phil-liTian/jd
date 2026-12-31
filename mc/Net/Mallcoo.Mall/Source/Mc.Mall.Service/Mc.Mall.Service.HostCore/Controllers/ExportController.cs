using Mc.Mall.Service.ContractModel.Export;
using Mc.Mall.Service.Export;
using Mc.Mall.Service.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    [TracingLog]
    public class ExportController : BaseApiController
    {
        #region Service
        private static ExportExcelService exportExcelService = new ExportExcelService();
        #endregion

        /// <summary>
        /// 插入数据
        /// </summary>
        [HttpPost]
        public Task<AddExportExcelResponse> Insert(AddExportExcelRequest request)
        {
            return exportExcelService.Insert(request);
        }

        /// <summary>
        /// 获取数据
        /// </summary>
        [HttpPost]
        public Task<GetExportExcelResponse> Get(GetExportExcelRequest request)
        {
            return exportExcelService.Get(request);
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        [HttpPost]
        public Task<UpdateExportExcelResponse> Update(UpdateExportExcelRequest request)
        {
            return exportExcelService.Update(request);
        }


        #region 用于开放平台

        /// <summary>
        /// 插入数据
        /// </summary>
        [HttpPost]
        public Task<AddExportExcelResponse> InsertForOpen(AddExportExcelRequest2 request)
        {
            return exportExcelService.InsertForOpen(request);
        }

        /// <summary>
        /// 获取数据
        /// </summary>
        [HttpPost]
        public Task<GetExportExcelResponse> GetForOpen(GetExportExcelRequest2 request)
        {
            return exportExcelService.GetForOpen(request);
        }

        #endregion


    }
}
