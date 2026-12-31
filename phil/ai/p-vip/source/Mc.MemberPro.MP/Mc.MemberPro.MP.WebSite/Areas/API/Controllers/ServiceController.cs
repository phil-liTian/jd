using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.MP.Config;
using Mc.MemberPro.MP.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mc.MemberPro.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 常规服务controller
    /// </summary>
    public class ServiceController : BaseController
    {
        #region Init
        private readonly CardLevelService cardLevelService;

        private readonly PriceSpecService priceSpecService;

        public ServiceController(CardLevelService cardLevelService, PriceSpecService priceSpecService)
        {
            this.cardLevelService = cardLevelService;
            this.priceSpecService = priceSpecService;
        }
        #endregion


        /// <summary>
        /// 卡级名称自动补全
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //[HttpPost]
        //public async Task<ResponseModel<List<CardLevelDDlModel>>> AutoCardLevelDDl(long mallID, string keyword)
        //{
        //    if (string.IsNullOrEmpty(keyword)) { keyword = ""; }

        //    ResponseModel<List<CardLevelDDlModel>> response = await cardLevelService.GetListForDDL(mallID, keyword);
        //    if (response.Data == null)
        //    {
        //        response.Data = new List<CardLevelDDlModel>();
        //    }
        //    response.Data.Insert(0, new CardLevelDDlModel() { ID = -1, CardLevelName = keyword });
        //    return response;
        //}

        /// <summary>
        /// 卡级名称自动补全
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<List<DDlModel>> AutoCardLevelDDl(AutoCardLevelDDlRequest request)
        {
            if (string.IsNullOrEmpty(request.Keyword)) { request.Keyword = ""; }

            List<DDlModel> modelList = await cardLevelService.GetListForDDL(request);
            modelList.Insert(0, new DDlModel() { id = -1, name = request.Keyword });
            return modelList;
        }

        /// <summary>
        /// 规格名称自动补全
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<List<DDlModel>> AutoSkuDDl(AutoSkuDDlRequest request)
        {
            if (string.IsNullOrEmpty(request.Keyword)) { request.Keyword = ""; }

            List<DDlModel> modelList = await priceSpecService.GetListForDDL(request);
            modelList.Insert(0, new DDlModel() { id = -1, name = request.Keyword });
            return modelList;
        }
    }
}
