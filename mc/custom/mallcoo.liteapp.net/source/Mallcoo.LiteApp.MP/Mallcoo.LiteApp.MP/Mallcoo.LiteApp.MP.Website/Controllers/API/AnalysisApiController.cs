using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.MP.Models.Model;
using Mallcoo.LiteApp.MP.Models.Params;
using Mallcoo.LiteApp.MP.Website.Models.Params;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mallcoo.LiteApp.MP.Controllers.Api
{
    public class AnalysisApiController : BasicApiController
    {
        private AnalysisService analysisService = new AnalysisService();

        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.VisitDistributionAnalysis)]
        public async Task<ResponseModel<VisitDistributeStaticsData>> GetVisitDistribution(GetVisitDistributionRequest request)
        {
            ResponseModel<VisitDistributeStaticsData> result = new ResponseModel<VisitDistributeStaticsData>()
            {
                Code = (int)ApiReponseCode.Success,
                Message = ApiReponseCode.Success.GetDesc()
            };
            result.Data = await analysisService.GetVisitDistributeData(request.AppId, request.DateRangeType, request.BeginDate, request.EndDate);
            return result;
        }

        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.VisitPageAnalysis)]
        public async Task<ResponseModel<List<VisitPageDataItemExt>>> GetVisitPage(GetVisitPageRequest request)
        {
            ResponseModel<List<VisitPageDataItemExt>> result = new ResponseModel<List<VisitPageDataItemExt>>()
            {
                Code = (int)ApiReponseCode.Success,
                Message = ApiReponseCode.Success.GetDesc()
            };
            result.Data = await analysisService.GetVisitPageData(request.AppId, request.DateRangeType, request.BeginDate, request.EndDate);

            return result;
        }

        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.BehaiverAnalysis)]
        public async Task<ResponseModel<BehaiverAnalysisData>> GetBehaiverAnalysis(GetBehaiverAnalysisRequest request)
        {
            ResponseModel<BehaiverAnalysisData> result = new ResponseModel<BehaiverAnalysisData>()
            {
                Code = (int)ApiReponseCode.Success,
                Message = ApiReponseCode.Success.GetDesc()
            };
            result.Data = await analysisService.GetBehaiverAnalysisData(request.AppId, request.DateRangeType, request.BeginDate, request.EndDate, request.IndexList);
            return result;
        }

        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.BehaiverAnalysis)]
        public async Task<ResponseModel<BehaiverAnalysisData>> GetTimeBehaiverAnalysis(GetBehaiverAnalysisRequest request)
        {
            ResponseModel<BehaiverAnalysisData> result = new ResponseModel<BehaiverAnalysisData>()
            {
                Code = (int)ApiReponseCode.Success,
                Message = ApiReponseCode.Success.GetDesc()
            };
            result.Data = await analysisService.GetBehaiverAnalysisTimeData(request.AppId, request.DateRangeType, request.IndexList.FirstOrDefault());
            return result;
        }

        #region
        /// <summary>
        /// 拉取访问数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> PullVisitDistribution(PullVisitDistributionRequest request)
        {
            try
            {
                await analysisService.PullVisitDistribution(request.AppId,request.BeginDate,request.EndDate,await GetMiniToken(request.AppId));
                return new ResponseModel()
                {
                    Code = (int)ApiReponseCode.Success,
                    Message = ApiReponseCode.Success.GetDesc()
                };
            }
            catch (Exception ex)
            {
                return new ResponseModel()
                {
                    Code = (int)ApiReponseCode.Fail,
                    Message = ex.Message
                };
            }
        }
        #endregion
    }
}