using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.Store;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Repository;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 商户自提预约时间
    /// </summary>
    public class ShopPickUpTimeConfigBusiness
    {
        #region GetInstance

        private static Lazy<ShopPickUpTimeConfigBusiness> _instance = new Lazy<ShopPickUpTimeConfigBusiness>(() => new ShopPickUpTimeConfigBusiness());
        public static ShopPickUpTimeConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        /// <summary>
        /// 商户自提预约时间配置
        /// </summary>
        private ShopPickUpTimeConfigRepository shopPickUpTimeConfigRep => RepositoryContainer.Resolve<ShopPickUpTimeConfigRepository>();

        #endregion

        /// <summary>
        /// 获取商户自提预约时间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<GetShopPickUpTimeConfigModel> GetConfig(GetShopPickUpTimeConfigRequest request)
        {
            if ((request.MallID <= 0 || request.ShopID <= 0) && request.GroupID==0)
            {
                return Result<GetShopPickUpTimeConfigModel>.Error(CodeEnum.ParamError, "参数错误");
            }
            var entity = shopPickUpTimeConfigRep.GetOne(request.GroupID, request.MallID, request.ShopID);
            if (entity != null)
            {
                return Result<GetShopPickUpTimeConfigModel>.Success(new GetShopPickUpTimeConfigModel
                {
                    LatestTime = entity.LatestTime.ToString(),
                    EarliestTime = entity.EarliestTime.ToString(),
                    LongestPeriod = entity.LongestPeriod,
                    ShortestInterval = entity.ShortestInterval,
                });
            }
            return Result<GetShopPickUpTimeConfigModel>.Success(new GetShopPickUpTimeConfigModel());
        }

        /// <summary>
        /// 保存商户自提
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result SaveConfig(SaveShopPickUpTimeConfigRequest request, long userId, string userName)
        {
            if ((request.MallID <= 0 || request.ShopID <= 0) &&request.GroupID==0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            if (!request.LatestTime.HasValue)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误-请输入最晚提货时间");
            }
            if (!request.EarliestTime.HasValue)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误-请输入每日最早可提货时间");
            }
            if (request.LongestPeriod != 0 && request.LongestPeriod != 3 && request.LongestPeriod != 5 && request.LongestPeriod != 7)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误-请输入提货时段最小间隔");
            }
            if (request.ShortestInterval <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误-请输入提货时段最小间隔");
            }
            if (request.EarliestTime.Value >= request.LatestTime.Value)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误-每日最早可提货时间必须小于最晚提货时间");
            }
            shopPickUpTimeConfigRep.SaveConfig(new ShopPickUpTimeConfig
            {
                MallID = request.MallID,
                ShopID = request.ShopID,
                GroupID = request.GroupID,
                LatestTime = request.LatestTime.Value,
                EarliestTime = request.EarliestTime.Value,
                LongestPeriod = request.LongestPeriod,
                ShortestInterval = request.ShortestInterval,
            }, userId, userName);
            return Result.Success();
        }
    }
}
