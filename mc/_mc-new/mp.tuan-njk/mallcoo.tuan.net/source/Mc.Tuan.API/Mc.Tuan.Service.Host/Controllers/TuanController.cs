using Mc.Mall.Code;
using Mc.Tuan.API.ContractModel;
using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.API.ContractModel.TuanDetail;
using Mc.Tuan.API.ContractModel.TuanList;
using Mc.Tuan.Code;
using Mc.Tuan.Config;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.Service.Host.Controllers
{

    [ApiController]
    [Route("[controller]/[action]")]
    public class TuanController : ControllerBase
    {
        ITuanQueryService _tuanQueryService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanQueryService>();
        ICategoryRepository _categoryRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ICategoryRepository>();

        ITuanActivityService _tuanActivityService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanActivityService>();

        /// <summary>
        /// 获取团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TuanListResult> GetList(GetTuanList param)
        {
            return await _tuanQueryService.GetTuanList(param);
        }

        /// <summary>
        /// 通过商场列表查询团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TuanListResult> GetTuanListByMallIds(GetTuanListByMallIdsRequest param) 
        {
            return await _tuanQueryService.GetTuanListByMallIds(param);
        }

        /// <summary>
        /// 获取商户团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TuanListResult> GetShopTuanList(GetShopTuanListRequest param)
        {
            return await _tuanQueryService.GetShopTuanList(param);
        }

        /// <summary>
        /// 获取团购分类
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<API.ContractModel.ResponseModel<List<CategoryDto>>> GetCategorys(GetCategoryList param)
        {
            var res = new API.ContractModel.ResponseModel<List<CategoryDto>>();
            res.Code = APIResponseCode.Success.GetValue();
            res.Message = APIResponseCode.Success.GetDesc();
            var categoryList = await _categoryRepository.GetCategoryList(param.MallID);
            if (categoryList != null)
            {
                res.Data = new List<CategoryDto>(categoryList.Count);
                categoryList.ForEach(x =>
                {
                    CategoryDto cgDto = new CategoryDto();
                    cgDto.Id = x.ID;
                    cgDto.Name = x.Name;
                    cgDto.Weight = x.Weight;
                    res.Data.Add(cgDto);
                });
            }
            return res;
        }

        /// <summary>
        /// 获取团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TuanResultDto> GetTuan(TuanDetailRequest param)
        {
            var tuan = await _tuanQueryService.GetTuanAsync(param.TuanId);
            if (tuan == null)
            {
                return new TuanResultDto { Code = 404, Message = $"未找到Id为{param.TuanId}的团购" };
            }

            var detail = await _tuanQueryService.GetTuanDetailById(tuan.ID);
            var dto = new TuanResultModel
            {
                ID = tuan.ID,
                BeginTime = tuan.BeginTime,
                BigImage = tuan.BigImage,
                CategoryId = tuan.CategoryId,
                CreateID = tuan.CreateID,
                CreateTime = tuan.CreateTime,
                Creator = tuan.Creator,
                EndTime = tuan.EndTime,
                MallId = tuan.MallId,
                Name = tuan.Name,
                ShelfStatus = tuan.ShelfStatus,
                ShowBeginTime = tuan.ShowBeginTime,
                ShowEndTime = tuan.ShowEndTime,
                SmallImage = tuan.SmallImage,
                Status = tuan.Status,
                Stock = tuan.Stock,
                UpdateID = tuan.UpdateID,
                Price = tuan.Price,
                Type = tuan.Type,
                UpdateTime = tuan.UpdateTime,
                TuanUrl = GetTuanUrl(tuan.MallId, tuan.ID),
                Updator = tuan.Updator,
                Weight = tuan.Weight,
                MarketPrice = tuan.MarketPrice,
                Showable = !tuan.IsNotShow,
                Saled = tuan.PreSaled + tuan.Saled,
                Refundable = tuan.CanRefund,
                BuyLimit = tuan.BuyLimit,
                BuyMinLimit = tuan.BuyMinLimit,
                NeedMallCard = tuan.NeedMallCard,
                MallCardIDs = tuan.MallCardTypes.Select(c => c.Id).ToArray(),
                TuanDetail = detail?.Detail,
                TuanReadme = detail?.Readme,

                //补充字段
                //拼团相关价格
                GroupPrice = tuan.GroupPrice,
                GroupMasterPrice = tuan.GroupMasterPrice,
                //旧版积分抵扣
                MaxDeductScore = tuan.MaxDeductScore,
                MinDeductScore = tuan.MinDeductScore,
                //是否允许抵扣积分
                IsAllowScoreDeduct = tuan.IsAllowScoreDeduct,
                IsAllowDynamicDeduct = tuan.IsAllowDynamicDeduct == true,
                IsCompatFullScore = tuan.IsAllowDynamicDeduct.HasValue,
                //动态抵扣积分相关
                GroupMasterPayAmount = tuan.GroupMasterPayAmount,
                GroupMasterPayScore = tuan.GroupMasterPayScore,
                GroupPayAmount = tuan.GroupPayAmount,
                GroupPayScore = tuan.GroupPayScore,
                TuanPayAmount = tuan.TuanPayAmount,
                TuanPayScore = tuan.TuanPayScore,
            };
            return new TuanResultDto
            {
                Code = 1,
                Message = "ok",
                Data = dto
            };
        }

        string GetTuanUrl(long mallId, long tid)
        {
            var domain = "m-t";
            var env = ConfigContainer.Enviroment;
            if (env == "1") domain = "m-p";
            else if (env == "2") domain = "m";
            return $"https://{domain}.mallcoo.cn/a/tuan/{mallId}/tuan/detail?tid={tid}";
        }


        /// <summary>
        /// 根据TuanIds获取团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TuanListResult> GetTuanListByIds(GetTuanListByIdsRequest param)
        {
            return await _tuanQueryService.GetTuanListByIds(param);
        }

        /// <summary>
        /// 获取商品限购机会活动列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetGoodsLimitActivityListResult> GetGoodsLimitChanceActivityList(GetGoodsLimitActivityListRequest param)
        {
            return await _tuanActivityService.GetGoodsLimitChanceActivityList(param);
        }

        /// <summary>
        /// 添加用户购买机会
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AddUserExtraBuyChance(AddUserBuyChanceRequest param)
        {
            return await _tuanActivityService.AddUserExtraBuyChance(param);
        }

        /// <summary>
        /// 根据Ids获取商品限购机会活动列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TuanActivityListResult> GetTuanActivityListByIds(GetActivityListByIdsRequest param)
        {
            return await _tuanActivityService.GetTuanActivityListByIds(param);
        }


    }
}
