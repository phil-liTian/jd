using Mc.ClientUser.Service.ContractModel;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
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
        private ShopShowConfigRepository ShopShowConfigRep => MongoDB.Repository.RepositoryContainer.Resolve<ShopShowConfigRepository>();
        
        private ShareConfigRepository shareConfigRep => MongoDB.Repository.RepositoryContainer.Resolve<ShareConfigRepository>();
        #endregion

        private MallBusiness()
        {

        }

        //MallRepository MallRep
        //{
        //    get { return RepositoryContainer.Resolve<MallRepository>(); }
        //}

        /// <summary>
        /// 获取商场 实体
        /// </summary>
        /// <param name="mid">商场ID(MallID)</param>
        /// <returns></returns>
        public Mall.Entity.Mall Get(long mid)
        {
            return CommonServiceRepository.GetInstance.Get(mid);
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
            if (res.Code != 1) {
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
        public Result<GetShareConfigDto> GetShareConfig(long mallId) {
            var result = new Result<GetShareConfigDto>();
            var config=shareConfigRep.Get(x => x.MallID == mallId);
            if (config == null) { return result; }
            result.Data = ModelConverter.ConvertObject<ShareConfig, GetShareConfigDto>(config);
            return result;
        }
    }
}
