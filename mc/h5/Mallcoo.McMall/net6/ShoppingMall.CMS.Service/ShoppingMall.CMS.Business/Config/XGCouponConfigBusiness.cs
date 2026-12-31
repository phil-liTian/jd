using Com.Ctrip.Framework.Apollo;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.XGCoupon;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.Config;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Config
{
    /// <summary>
    /// 西瓜券配置
    /// </summary>
    public class XGCouponConfigBusiness
    {
        #region GetInstance

        private static Lazy<XGCouponConfigBusiness> _instance = new Lazy<XGCouponConfigBusiness>(() => new XGCouponConfigBusiness());
        public static XGCouponConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        private XGCouponConfigRepository xGCouponConfigRep => RepositoryContainer.Resolve<XGCouponConfigRepository>();

        #endregion

        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveConfig(XiGuaCouponConfig config, CMSUserSModel user)
        {
            if (config.MallID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误,请输入商场ID");
            }
            if (string.IsNullOrWhiteSpace(config.AppID))
            {
                return Result.Error(CodeEnum.ParamError, "请填入应用appId");
            }
            if (string.IsNullOrWhiteSpace(config.AppSecret))
            {
                return Result.Error(CodeEnum.ParamError, "请填入应用秘钥");

            }
            if (string.IsNullOrWhiteSpace(config.OrganizationRefId))
            {
                return Result.Error(CodeEnum.ParamError, "请填入西瓜侧映射商场");
            }
            if (string.IsNullOrWhiteSpace(config.Url))
            {
                return Result.Error(CodeEnum.ParamError, "请求地址不对，请联系开发人员");
            }
            config.AppID = config.AppID.Trim();
            config.AppSecret = config.AppSecret.Trim();
            config.OrganizationRefId = config.OrganizationRefId.Trim();
            config.Url = config.Url.Trim();
            var entity = xGCouponConfigRep.Get(x => x.MallID == config.MallID && x.Status == Mc.Mall.Enum.Status.Normal);
            if (entity == null)
            {
                config.Creator = user.Name;
                config.CreatorID = user.ID;
                config.Updator = user.Name;
                config.UpdatorID = user.ID;
                xGCouponConfigRep.Insert(config);
                return Result.Success();
            }
            xGCouponConfigRep.UpdateOne(x => x.MallID == config.MallID, x => x
            .Set(t => t.AppID, config.AppID)
            .Set(t => t.AppSecret, config.AppSecret)
            .Set(t => t.Url, config.Url)
            .Set(t => t.OrganizationRefId, config.OrganizationRefId)
            .Set(t => t.UpdatorID, user.ID)
            .Set(t => t.Updator, user.Name)
            .Set(t => t.UpdateTime, DateTime.Now));
            return Result.Success();
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public XiGuaCouponConfig Get(long mallID)
        {
            return xGCouponConfigRep.Get(x => x.MallID == mallID && x.Status == Mc.Mall.Enum.Status.Normal);
        }

        /// <summary>
        /// 获取西瓜券配置列表
        /// </summary>
        /// <returns></returns>
        public Result<List<GetXiGuaCouponConfigDto>> GetList()
        {
            var list = xGCouponConfigRep.GetList(x => x.Status == Mc.Mall.Enum.Status.Normal);
            var mallIdList = list.Select(x => x.MallID).ToList();
            var mallConfigList = Mc.MallService.Client.APIClient.GetInstance.GetMallList(new Mc.MallService.ContractModel.Request.GetMallListRequest
            {
                MallIDList = mallIdList,
                PageIndex = 1,
                PageSize = mallIdList.Count
            }).Data?.Data?.Data ?? new List<Mc.MallService.ContractModel.DTO.MallDTO>();
            var dtos = new List<GetXiGuaCouponConfigDto>();
            foreach (var item in list)
            {
                var dto = new GetXiGuaCouponConfigDto();
                dto.AppID = item.AppID;
                dto.AppSecret = item.AppSecret;
                dto.OrganizationRefId = item.OrganizationRefId;
                dto.Url = item.Url;
                dto.MallID = item.MallID;
                dto.MallName = mallConfigList.FirstOrDefault(x => x.ID == item.MallID)?.Name;
                dtos.Add(dto);
            }
            return Result<List<GetXiGuaCouponConfigDto>>.Success(dtos);
        }
    }
}
