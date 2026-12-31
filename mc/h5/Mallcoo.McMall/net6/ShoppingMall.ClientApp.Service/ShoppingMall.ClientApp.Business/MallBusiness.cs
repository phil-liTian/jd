using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Enum;
using Microsoft.Extensions.Caching.Memory;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.Cache.Cache.ExpireTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallBusiness
    {
        #region GetInstance

        private static Lazy<MallBusiness> _instance = new Lazy<MallBusiness>(() => new MallBusiness());
        public static MallBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region Init
        private ShopShowConfigRepository ShopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        private ShareConfigRepository shareConfigRep => RepositoryContainer.Resolve<ShareConfigRepository>();
        #endregion

        private MallBusiness()
        {

        }

        private Lazy<IMemoryCache> memoryCache = new Lazy<IMemoryCache>(() => new MemoryCache(new MemoryCacheOptions()));

        //MallRepository MallRep
        //{
        //    get { return RepositoryContainer.Resolve<MallRepository>(); }
        //}

        /// <summary>
        /// 获取商场 实体
        /// </summary>
        /// <param name="mid">商场ID(MallID)</param>
        /// <returns></returns>
        public Mc.Mall.Entity.Mall Get(long mid)
        {
            return CommonBusiness.GetInstance.Get(mid);
            //return MallRep.Get(mid);
        }

        /// <summary>
        /// 获取商场名称，如果需要其它信息，可以将回参string 做成一个新model返回
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public string GetMallName(long mid)
        {
            var mallName = "";
            string cacheKey = $"{mid}_name";
            memoryCache.Value.TryGetValue(cacheKey, out mallName);
            if (!string.IsNullOrWhiteSpace(mallName))
            {
                return mallName;
            }
            try
            {
                var local = ShopShowConfigRep.Get(x => x.MallID == mid && string.IsNullOrEmpty(x.MallName) != false);

                if (local == null || string.IsNullOrEmpty(local.MallName))
                {
                    var mall_mp = Get(mid);
                    mallName = mall_mp.Name;
                }
                else
                {
                    mallName = local.MallName;
                }
                DateTime expireTime = ExpireTimeUtil.GetNextExpireTime(20, IntervalType.Second).AddSeconds(7);
                memoryCache.Value.Set(cacheKey, mallName, expireTime);
            }
            catch (Exception)
            {
            }

            return mallName;
        }


        /// <summary>
        /// 获取商品卡等级配置
        /// </summary>
        /// <param name="mallId"></param>
        public Result<List<GetMallCardConfigModel>> GetMallCardConfig(long mallId)
        {
            var result = new Result<List<GetMallCardConfigModel>>();
            var res = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfig(new MemberCardConfigRequest
            {
                MallID = mallId
            });
            if (res.Code != 1)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "获取商场卡等级数据失败";
                return result;
            }
            result.Data = ModelConverter.ConvertObject<List<MemberCardConfigModel>, List<GetMallCardConfigModel>>(res.Data);
            return result;
        }

        /// <summary>
        /// 获取商场分享配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Result<GetShareConfigDto> GetShareConfig(long mallId)
        {
            var result = new Result<GetShareConfigDto>();
            var config = shareConfigRep.Get(x => x.MallID == mallId);
            if (config == null) { return result; }
            result.Data = ModelConverter.ConvertObject<ShareConfig, GetShareConfigDto>(config);
            return result;
        }
    }
}
