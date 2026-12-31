using Mc.CardVoucher.Entity;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.Repository;
using Mc.Mall.Entity;
using Mc.OPService.Enum;
using Mc.UniqueCode.Client;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service
{
    /// <summary>
    /// 测试service
    /// </summary>
    public class TestService
    {
        #region GetInstance
        private static Lazy<TestService> _lazy = new Lazy<TestService>(() => { return new TestService(); });
        public static TestService GetInstance => _lazy.Value;
        private TestService() { }
        #endregion

        #region Repository Init
        /// <summary>
        /// 卡券自建 - 券模板表仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync RuleRepoAsync => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();

        /// <summary>
        /// 标准版生产库 - 商户表仓储
        /// </summary>
        private ShopRepositoryReaderAsync ShopRepoAsync => RepositoryContainer.Resolve<ShopRepositoryReaderAsync>();

        ///// <summary>
        ///// 卡券自建 - 券表ES仓储
        ///// </summary>
        //private CardVoucherInfoRepository_ES CouponRepoAsyncES => RepositoryContainer.Resolve<CardVoucherInfoRepository_ES>();
        #endregion

        #region 流程测试
        /// <summary>
        /// 流程测试
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<List<string>>> Flow()
        {
            APIResponse<List<string>> response = new APIResponse<List<string>>() { Data = new List<string>() };
            
            //1. 数据库测试
            bool dataBaseSuccess = await DataBase(response.Data);
            if (!dataBaseSuccess) { response.Code = APIClientCode.Failure; }

            //2. 中间件测试
            bool middlewareSuccess = Middleware(response.Data);
            if (!middlewareSuccess) { response.Code = APIClientCode.Failure; }

            //3. 各业务接口测试
            bool businessSuccess = await Business(response.Data);
            if (!businessSuccess) { response.Code = APIClientCode.Failure; }

            #region 结果集处理
            if (!dataBaseSuccess || !middlewareSuccess || !businessSuccess)
            {
                response.Code = APIClientCode.Failure;
                response.Message = response.Code.GetDesc();
            }
            #endregion

            return response;
        }
        #endregion

        #region 1. 数据库测试
        private async Task<bool> DataBase(List<string> responseList)
        {
            //流程是否全部成功（true：全部成功，false：至少有一个失败的）
            bool isAllSuccess = true;

            #region 卡券自建 数据库测试
            var ruleFilter = CardVoucherRuleRepositoryAsync.Filter.Where(x => x.ID == 100);
            var ruleProjection = CardVoucherRuleRepositoryAsync.Projection.Include(x => x.ID);
            try
            {
                CardVoucherRule rule = await RuleRepoAsync.GetAsync(filter: ruleFilter, projection: ruleProjection);
                if (rule == null || rule.ID <= 0) { throw new Exception("rule is null or rule.ID <= 0"); }
                responseList.Add("【success】卡券自建 数据库测试");
            }
            catch (Exception ex)
            {
                isAllSuccess = false;
                responseList.Add(string.Format("【error】卡券自建 数据库测试：{0}", ex));
            }
            #endregion

            #region 标准版生产库 数据库测试
            var shopFilter = ShopRepositoryReaderAsync.Filter.Where(x => x.ID == 1000030);
            var shopProjection = ShopRepositoryReaderAsync.Projection.Include(x => x.ID);
            try
            {
                Shop shop = await ShopRepoAsync.GetAsync(filter: shopFilter, projection: shopProjection);
                if (shop == null || shop.ID <= 0) { throw new Exception("shop is null or shop.ID <= 0"); }
                responseList.Add("【success】标准版生产库 数据库测试");
            }
            catch (Exception ex)
            {
                isAllSuccess = false;
                responseList.Add(string.Format("【error】标准版生产库 数据库测试：{0}", ex));
            }
            #endregion

            #region es测试
            //try
            //{
            //    CardVoucherInfo coupon = await CouponRepoAsyncES.GetByID(100);
            //    if (coupon == null || coupon.ID <= 0) { throw new Exception("coupon is null or coupon.ID <= 0"); }
            //    responseList.Add("【success】es测试");
            //}
            //catch (Exception ex)
            //{
            //    isAllSuccess = false;
            //    responseList.Add(string.Format("es测试：{0}", ex));
            //}
            #endregion

            return isAllSuccess;
        }
        #endregion

        #region 2. 中间件测试
        /// <summary>
        /// 2. 中间件测试
        /// </summary>
        /// <param name="responseList"></param>
        /// <returns></returns>
        private bool Middleware(List<string> responseList)
        {
            //流程是否全部成功（true：全部成功，false：至少有一个失败的）
            bool isAllSuccess = true;

            #region 业务rabbitMQ测试
            try
            {
                #region 1. rabbitmq测试
                //bool available = MQClient.GetClient().Available;
                //if (!available) { throw new Exception("RabbitMQ Client is not Available"); }
                //responseList.Add("【success】业务rabbitMQ测试");
                #endregion
            }
            catch (Exception ex)
            {
                responseList.Add(string.Format("【error】业务rabbitMQ测试：{0}", ex));
            }
            #endregion

            return isAllSuccess;
        }
        #endregion

        #region 3. 各业务接口测试
        /// <summary>
        /// 3. 各业务接口测试
        /// </summary>
        /// <param name="responseList">测试结果描述集合</param>
        /// <returns></returns>
        private async Task<bool> Business(List<string> responseList)
        {
            //流程是否全部成功（true：全部成功，false：至少有一个失败的）
            bool isAllSuccess = true;

            #region 获取唯一码接口
            try
            {
                var response = await UniqueCode.Client.UniqueCodeAPIClient.GetInstance.GetUniqueCodeByIDsAsync(UCodeType.CouponSys, new List<long>() { 100 }, UniqueCode.ServiceModel.UCodeCategory.Num10);
                responseList.Add("【success】获取唯一码接口");
            }
            catch (Exception ex)
            {
                isAllSuccess = false;
                responseList.Add(string.Format("【error】获取唯一码接口：{0}", ex));
            }
            #endregion

            #region OpService接口
            try
            {
                var response = await Mc.OPService.Client.APIClient.GetInstance.GetAppIDAsync(new Mc.OPService.ContractModel.GetAppIdRequest() { MallID = 10008, PlatForm = PlatForm.WeiXin });
                responseList.Add("【success】OpService接口");
            }
            catch (Exception ex)
            {
                isAllSuccess = false;
                responseList.Add(string.Format("【error】OpService接口：{0}", ex));
            }
            #endregion

            #region 用户Service接口
            try
            {
                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = 10008, Mobile = "15002193842" });
                responseList.Add("【success】用户Service接口");
            }
            catch (Exception ex)
            {
                isAllSuccess = false;
                responseList.Add(string.Format("【error】用户Service接口：{0}", ex));
            }
            #endregion

            #region 商场基础服务接口
            try
            {
                var response = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoByIDAsync(new Mall.Service.ContractModel.GetShopInfoByIDRequest() { ShopID = 1000030 });
                responseList.Add("【success】商场基础服务(mallservice)接口");
            }
            catch (Exception ex)
            {
                isAllSuccess = false;
                responseList.Add(string.Format("【error】商场基础服务(mallservice)接口：{0}", ex));
            }
            #endregion

            return isAllSuccess;
        }
        #endregion
    }
}
