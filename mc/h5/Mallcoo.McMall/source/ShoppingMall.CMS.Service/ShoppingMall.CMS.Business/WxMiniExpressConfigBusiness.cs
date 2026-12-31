using Com.Ctrip.Framework.Apollo;
using Mallcoo.Lib.Enum;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using NPOI.SS.Formula.Udf;
using RabbitMQ.Client.Framing.Impl;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.BusinessModel.WxMiniExpress;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.Redis;
using ShoppingMall.Entity;
using ShoppingMall.General;
using ShoppingMall.General.Kuaidi100.SDK.Request;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.OP.Service;
using ShoppingMall.ThirdParty.Service.Impl.WxMini.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{

    /// <summary>
    /// 微信物流助手相关配置
    /// </summary>
    public class WxMiniExpressConfigBusiness
    {
        #region GetInstance

        private static Lazy<WxMiniExpressConfigBusiness> _instance = new Lazy<WxMiniExpressConfigBusiness>(() => new WxMiniExpressConfigBusiness());
        public static WxMiniExpressConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 微信物流助手配置
        /// </summary>
        private WxMiniExpressConfigRepository wxMiniExpressConfigRepo => RepositoryContainer.Resolve<WxMiniExpressConfigRepository>();


        /// <summary>
        /// redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        WxMiniDeliveryCompanyRepository wxMiniDeliveryCompanyRepo => RepositoryContainer.Resolve<WxMiniDeliveryCompanyRepository>();
        WxMiniExpressPrinterRepository wxMiniExpressPrinterRep => RepositoryContainer.Resolve<WxMiniExpressPrinterRepository>();


        /// <summary>
        /// 获取配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="isShop"></param>
        /// <returns></returns>
        public PageResult<List<WxMiniExpressConfig>> GetList(GetWxMiniExpressConfigRequest request, bool isShop)
        {
            var result = new PageResult<List<WxMiniExpressConfig>>();
            if (isShop && (request.MallID <= 0 || request.ShopID <= 0))
            {
                result.SetError("参数错误");
                return result;
            }
            if (!isShop && request.MallID <= 0)
            {
                result.SetError("参数错误");
                return result;
            }

            var filter = WxMiniExpressConfigRepository.Filter.Where(x => x.MallID == request.MallID && x.Status != Status.Deleted);
            if (isShop)
            {
                filter &= WxMiniExpressConfigRepository.Filter.Where(x => x.ShopID == request.ShopID && x.Type == 2);
            }
            else
            {
                filter &= WxMiniExpressConfigRepository.Filter.Where(x => x.Type == 1);
            }
            result.Count = (int)wxMiniExpressConfigRepo.Count(filter);
            var sort = WxMiniExpressConfigRepository.Sort.Descending(x => x.ID);
            result.Data = wxMiniExpressConfigRepo.GetList(filter: filter, sort: sort, limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            return result;
        }


        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="isShop"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Result> SaveConfig(WxMiniExpressConfig config, bool isShop, CMSUserSModel user)
        {
            var result = new Result();

            if (config.MallID <= 0 || string.IsNullOrWhiteSpace(config.DeliveryID) || string.IsNullOrWhiteSpace(config.DeliveryName) || string.IsNullOrWhiteSpace(config.BizID))
            {
                result.SetError("参数错误");
                return result;
            }
            if (isShop && (config.MallID <= 0 || config.ShopID <= 0))
            {
                result.SetError("参数错误");
                return result;
            }
            if (!rep_Redis.LockeTake(config.MallID + config.DeliveryID + config.ShopID, "WxMiniExpressConfig", 1))
            {
                result.SetError("正在执行，请勿重复操作");
                return result;
            }
            var mallConfig = MallConfigBusiness.GetInstance.Get(config.MallID)?.Data ?? new MallConfig();
            if (!mallConfig.OpenWxMiniExpress)
            {
                result.SetError("当前未开始微信物流助手");
                return result;
            }
            var entity = this.wxMiniExpressConfigRepo.Get(r => r.MallID == config.MallID && r.ShopID == config.ShopID && r.DeliveryID == config.DeliveryID && r.Status != Status.Deleted);
            if (isShop && entity?.ShopID == 0)
            {
                entity = null;
            }
            if (config.ID <= 0 && entity != null)
            {
                result.SetError("当前物流公司已存在，请勿重复操作");
                return result;
            }
            var shopShowConfig = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(config.MallID, config.ShopID)?.Data ?? new BusinessModel.Config.ShopShowListModel();
            if (!shopShowConfig.OpenWxExpress)
            {
                result.SetError("当前商户未开启微信物流助手");
                return result;
            }

            if (shopShowConfig.WxExpressType == 1)
            {
                result.SetError("当前微信物流助手已配置商场签约无需调整");
                return result;
            }
            if (entity == null)
            {

                config.Creator = user.Name;
                config.CreatorID = user.ID;
                config.Updator = user.Name;
                config.UpdatorID = user.ID;
                config.BindTime = DateTime.Now;
                config.Type = isShop ? 2 : 1;

                //绑定
                var res = await BindWxMiniExpressDelivery(config, mallConfig);
                if (res.Code != CodeEnum.Success)
                {
                    return res;
                }
                //秘钥不保存
                config.BizPwd = "";
                this.wxMiniExpressConfigRepo.Insert(config);
            }
            else
            {
                config.DeliveryID = config.DeliveryID.Trim();
                config.BizID = config.BizID.Trim();
                config.DeliveryName = config.DeliveryName.Trim();
                if (entity.DeliveryID != config.DeliveryID || entity.BizID != config.BizID)
                {
                    //绑定
                    var res = await BindWxMiniExpressDelivery(config, mallConfig);
                    if (res.Code != CodeEnum.Success)
                    {
                        return res;
                    }
                }
                this.wxMiniExpressConfigRepo.UpdateOne(r => r.ID == entity.ID, r => r.Set(t => t.Updator, user.Name)
                 .Set(t => t.UpdatorID, user.ID)
                 .Set(t => t.DeliveryID, config.DeliveryID)
                 .Set(t => t.DeliveryName, config.DeliveryName)
                 .Set(t => t.BizID, config.BizID)
                );

            }
            return result;
        }

        /// <summary>
        /// 绑定快递公司
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="mallConfig"></param>
        /// <returns></returns>
        private async Task<Result> BindWxMiniExpressDelivery(WxMiniExpressConfig entity, MallConfig mallConfig)
        {
            var result = new Result();
            var accessTokenRes = await GetMiniAccessTokenService.GetInstance.Execute(new ThirdParty.Service.Impl.OP.Request.GetMiniAccessTokenRequest { AppID = mallConfig.WxMiniAppID }, entity.MallID);
            if (accessTokenRes.Code != 1)
            {
                result.SetError("获取token失败：" + accessTokenRes.Msg);
                return result;
            }

            var res = await ExpressAccountBindService.GetInstance.Execute(new ThirdParty.Service.Impl.WxMini.Request.ExpressAccountBindRequest
            {
                biz_id = entity.BizID,
                delivery_id = entity.DeliveryID,
                password = entity.BizPwd,
                //remark_content = "电话：18221874232, 联系人：倪小东 服务类型：快递，发货地址：不确定"
            }, entity.MallID, accessTokenRes.Data, entity.BizID);

            if (!res.IsSuccess() && res.errcode != 9300529) //9300529 表示已绑定
            {
                result.SetError("绑定失败：" + res.errmsg);

            }
            return result;
        }


        /// <summary>
        /// 更新配置状态
        /// </summary>
        /// <param name="request"></param>
        /// <param name="status"></param>
        /// <param name="isShop"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result UpdConfigStatus(UpdWxMiniExpressConfigRequest request, bool isShop, CMSUserSModel user)
        {
            var result = new Result();
            if (isShop && (request.MallID <= 0 || request.ShopID <= 0))
            {
                result.SetError("参数错误");
                return result;
            }
            if (!isShop && request.MallID <= 0)
            {
                result.SetError("参数错误");
                return result;
            }
            var filter = WxMiniExpressConfigRepository.Filter.Where(x => x.MallID == request.MallID && x.ID == request.ConfigID && x.Status != Status.Deleted);
            if (isShop)
            {
                filter &= WxMiniExpressConfigRepository.Filter.Where(x => x.ShopID == request.ShopID);
            }
            var config = wxMiniExpressConfigRepo.Get(filter);
            if (config == null)
            {
                result.SetError("参数错误:未查询到指定配置");
                return result;
            }
            wxMiniExpressConfigRepo.UpdateOne(x => x.ID == request.ConfigID, x => x.Set(t => t.Status, request.Status)
            .Set(t => t.UpdateTime, DateTime.Now)
            .Set(t => t.Updator, user.Name)
            .Set(t => t.UpdatorID, user.ID));
            return result;
        }

        /// <summary>
        /// 获取物流公司
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<Result<List<WxDeliveryModel>>> GetExpressCompany(long mallId, long shopId)
        {
            var result = new Result<List<WxDeliveryModel>>();
            var config = MallConfigBusiness.GetInstance.Get(mallId)?.Data ?? new MallConfig();
            if (!config.OpenWxMiniExpress)
            {
                result.SetError("当前未开启物流助手服务");
                return result;
            }
            if (shopId > 0)
            {
                var shopConfig = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(mallId, shopId)?.Data ?? new BusinessModel.Config.ShopShowListModel();
                if (!shopConfig.OpenWxExpress)
                {
                    result.SetError("当前未开启物流助手配置");
                    return result;
                }
                if (shopConfig.WxExpressType == 1)
                {
                    result.SetError("当前已使用商场物流配置，无需配置");
                    return result;
                }
            }
            var deliveryCompanyList = wxMiniDeliveryCompanyRepo.GetAll();

            result.Data = deliveryCompanyList.Select(x => new WxDeliveryModel
            {
                DeliveryId = x.DeliveryID,
                DeliveryName = x.DeliveryName
            }).ToList();
            return result;

        }

        /// <summary>
        /// 获取商品的微信小程序appid
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<Result<List<string>>> GetMallWxAppID(long mallId)
        {
            var result = new Result<List<string>>();
            var res = await GetWxAppIDListService.GetInstance.Execute(new ThirdParty.Service.Impl.OP.Request.GetWxAppIDListRequest { MallID = mallId }, mallId);
            if (res.Code != 1)
            {
                result.SetError("获取商场微信小程序失败：" + res.Msg);
                return result;
            }
            result.Data = res.Data?.Select(x => x.Authorizer_AppId).ToList() ?? new List<string>();
            return result;
        }

        /// <summary>
        /// 获取已配置物流账号信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<Result<List<WxDeliveryCompanyModel>>> GetConfigDelivery(long mallId, long shopId)
        {
            var result = new Result<List<WxDeliveryCompanyModel>>();
            result.Data = new List<WxDeliveryCompanyModel>();
            var mallConfig = MallConfigBusiness.GetInstance.Get(mallId)?.Data ?? new MallConfig();
            if (!mallConfig.OpenWxMiniExpress)
            {
                result.SetError("当前商场未开启微信物流助手");
                return result;
            }
            var shopShowConfig = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(mallId, shopId)?.Data ?? new BusinessModel.Config.ShopShowListModel();
            if (!shopShowConfig.OpenWxExpress)
            {
                result.SetError("当前商户未开启物流助手");
                return result;
            }
            List<WxMiniExpressConfig> wxMiniExpressConfigs = new List<WxMiniExpressConfig>();
            if (shopShowConfig.WxExpressType == 2)
            {
                wxMiniExpressConfigs = wxMiniExpressConfigRepo.GetList(x => x.MallID == mallId && x.ShopID == shopId && x.Type == 2 && x.Status == Status.Normal).ToList();
            }
            else
            {
                wxMiniExpressConfigs = wxMiniExpressConfigRepo.GetList(x => x.MallID == mallId && x.Type == 1 && shopShowConfig.DeliveryIdList.Contains(x.DeliveryID) && x.Status == Status.Normal).ToList();
            }
            var wxDeliveryCompanyList = wxMiniDeliveryCompanyRepo.GetAll();

            foreach (var config in wxMiniExpressConfigs)
            {
                var account = wxDeliveryCompanyList.FirstOrDefault(x => x.DeliveryID == config.DeliveryID);
                var model = new WxDeliveryCompanyModel();
                model.DeliveryId = config.DeliveryID;
                model.DeliveryName = config.DeliveryName;
                model.ServiceTypeList = account.ServiceTypes.Select(x => new ServiceTypeInfo
                {
                    Type = x.ServiceType,
                    Name = x.ServiceName
                }).ToList();
                result.Data.Add(model);
            }
            return result;
        }


        /// <summary>
        /// 获取微信助手配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="deliveryId"></param>
        /// <returns></returns>
        public WxMiniExpressConfig GetConfigDeliveryByDeliveryID(long mallId, long shopId, string deliveryId)
        {

            var filter = WxMiniExpressConfigRepository.Filter.Where(x => x.MallID == mallId && x.Status != Status.Deleted && x.DeliveryID == deliveryId);
            if (shopId > 0)
            {
                filter &= WxMiniExpressConfigRepository.Filter.Where(x => x.ShopID == shopId && x.Type == 2);
            }
            else
            {
                filter &= WxMiniExpressConfigRepository.Filter.Where(x => x.Type == 1);
            }

            return wxMiniExpressConfigRepo.Get(filter);
        }

        /// <summary>
        /// 判断是否有菜单权限
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public Result CheckPermission(long mallId, long shopId)
        {
            var mallconfig = MallConfigBusiness.GetInstance.Get(mallId)?.Data ?? new MallConfig();
            if (!mallconfig.OpenWxMiniExpress)
            {
                return Result.Error(CodeEnum.Error, "未开启");
            }
            if (shopId > 0)
            {
                var shopConfig = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(mallId, shopId)?.Data ?? new BusinessModel.Config.ShopShowListModel();
                if (!shopConfig.OpenWxExpress)
                {
                    return Result.Error(CodeEnum.Error, "未开启");
                }
                //if (shopConfig.WxExpressType == 1)
                //{
                //    return Result.Error(CodeEnum.Error, "无需开启");
                //}
            }
            return Result.Success();
        }

        /// <summary>
        /// 配置面单打印员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Result> UpdatePrinter(WxMiniExpressUpdatePrinterRequest request, string type, CMSUserSModel currentCMSUser)
        {
            if (request.MallID <= 0 || request.ShopID <= 0)
            {
                return Result.Error(CodeEnum.Error, "参数错误");
            }
            if (string.IsNullOrWhiteSpace(request.Mobile))
            {
                return Result.Error(CodeEnum.Error, "参数错误:手机号必须");
            }
            if (type == "bind" && string.IsNullOrWhiteSpace(request.Name))
            {
                return Result.Error(CodeEnum.Error, "参数错误:打印员姓名必须");
            }
            string wxMiniAppID = MallConfigBusiness.GetInstance.Get(request.MallID)?.Data?.WxMiniAppID ?? "";
            if (string.IsNullOrWhiteSpace(wxMiniAppID))
            {
                return Result.Error(CodeEnum.Error, "微信物流助手未绑定微信小程序appid");
            }
            if (!rep_Redis.LockeTake(request.MallID + request.ShopID + request.Mobile.Trim(), "WxMiniExpressConfig", 1))
            {
                return Result.Error(CodeEnum.Error, "正在执行，请勿重复操作"); ;
            }
            var printer = wxMiniExpressPrinterRep.Get(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.Status == Status.Normal);
            if (printer != null && type == "bind")
            {
                return Result.Error(CodeEnum.Error, "当前用户已绑定，请勿重复操作");
            }
            if (printer == null && type == "unbind")
            {
                return Result.Error(CodeEnum.Error, "当前记录不存在，无需解绑");
            }
            //获取用户的OpenID
            var userRes = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(new Mc.ClientUser.Service.ContractModel.UserGetRequest
            {
                MallID = request.MallID,
                Mobile = request.Mobile.Trim()
            });
            if (userRes.Code != 1)
            {
                return Result.Error(CodeEnum.Error, "获取用户信息失败:" + userRes.Message);
            }
            long uid = userRes.Data.ID;

            //获取用户的openid
            var snsInfo = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetNewUserSNSInfo(new Mc.ClientUser.Service.ContractModel.GetNewUserSNSInfoRequest
            {
                MallID = request.MallID,
                UserID = uid,
                SNSType = Mc.Mall.Enum.SNSType.WeiXin
            });
            string openId = "";
            foreach (var item in snsInfo?.Data ?? new List<Mc.ClientUser.Service.ContractModel.NewUserSNSInfoCModel>())
            {
                openId = item.SubInfoList?.FirstOrDefault(x => x.AppID == wxMiniAppID)?.MiniOpenID ?? "";
                if (!string.IsNullOrWhiteSpace(openId)) { break; }
            }
            if (string.IsNullOrEmpty(openId))
            {
                return Result.Error(CodeEnum.Error, "该前手机号未授权微信小程序");
            }

            var res = await GetMiniAccessTokenService.GetInstance.Execute(new ThirdParty.Service.Impl.OP.Request.GetMiniAccessTokenRequest { AppID = wxMiniAppID }, request.MallID, wxMiniAppID);
            if (res.Code != 1)
            {
                return Result.Error(CodeEnum.Error, "获取token失败:" + res.Msg);
            }
            string token = res.Data;
            var wxRes = await UpdatePrinterService.GetInstance.Execute(new ThirdParty.Service.Impl.WxMini.Request.UpdatePrinterRequest
            {
                openid = openId,
                tagid_list = request.ShopID.ToString(),
                update_type = type
            }, request.MallID, token, request.Mobile);
            if (!wxRes.IsSuccess())
            {
                return Result.Error(CodeEnum.Error, "操作失败:" + wxRes.errmsg);
            }
            // 添加记录
            if (type == "bind")
            {
                var entity = new WxMiniExpressPrinter(request.MallID, request.ShopID, request.Mobile, uid, request.Name, wxMiniAppID);
                entity.Creator = entity.Updator = currentCMSUser.NickName;
                entity.CreatorID = entity.UpdatorID = currentCMSUser.ID;
                wxMiniExpressPrinterRep.Insert(entity);
            }
            else
            {
                wxMiniExpressPrinterRep.UpdateOne(x => x.ID == printer.ID, x => x.Set(t => t.Status, Status.Deleted)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, currentCMSUser.NickName).Set(t => t.UpdatorID, currentCMSUser.ID));
            }
            return Result.Success();
        }

        /// <summary>
        /// 获取打印员列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public Result<List<WxMiniExpressPrinter>> GetPrinterList(long mallId, long shopId)
        {
            return Result<List<WxMiniExpressPrinter>>.Success(wxMiniExpressPrinterRep.GetList(x => x.MallID == mallId && x.ShopID == shopId && x.Status == Status.Normal));
        }
    }
}
