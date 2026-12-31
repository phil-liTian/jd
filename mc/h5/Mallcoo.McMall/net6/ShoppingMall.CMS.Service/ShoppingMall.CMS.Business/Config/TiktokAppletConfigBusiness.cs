using Com.Ctrip.Framework.Apollo;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
using System;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 抖音小程序配置
    /// </summary>
    public class TiktokAppletConfigBusiness
    {
        #region GetInstance

        private static Lazy<TiktokAppletConfigBusiness> _instance = new Lazy<TiktokAppletConfigBusiness>(() => new TiktokAppletConfigBusiness());
        public static TiktokAppletConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        private TiktokAppletConfigRepository tiktokAppletConfigRep => RepositoryContainer.Resolve<TiktokAppletConfigRepository>();

        private TiktokAppletQueryTaskRepository tiktokAppletQueryTaskRep => RepositoryContainer.Resolve<TiktokAppletQueryTaskRepository>();
        #endregion

        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveConfig(TiktokAppletConfig config, CMSUserSModel user)
        {
            if (config.MallID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            if (string.IsNullOrWhiteSpace(config.AppID))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误:请输入小程序AppID");
            }
            if (string.IsNullOrWhiteSpace(config.AppSecret))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误:请输入小程序AppSecret");
            }
            if (string.IsNullOrWhiteSpace(config.AccountID))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误:请输入抖音来客账户ID");
            }
            if (string.IsNullOrWhiteSpace(config.ThirdShopID))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误:请输入商场收款门店ID");
            }
            var entity = tiktokAppletConfigRep.Get(x => x.MallID == config.MallID);
            if (entity == null)
            {
                config.Creator = user.Name;
                config.CreatorID = user.ID;
                config.Updator = user.Name;
                config.UpdatorID = user.ID;
                tiktokAppletConfigRep.Insert(config);
                return Result.Success();
            }
            if (!string.IsNullOrWhiteSpace(config.TiktokNo))
            {
                config.TiktokNo = config.TiktokNo.Trim();
            }
            tiktokAppletConfigRep.UpdateOne(x => x.MallID == config.MallID, x => x.Set(t => t.AppID, config.AppID)
            .Set(t => t.UpdatorID, user.ID)
            .Set(t => t.Updator, user.Name)
            .Set(t => t.UpdateTime, DateTime.Now)
            .Set(t => t.AppID, config.AppID)
            .Set(t => t.AppSecret, config.AppSecret)
            .Set(t => t.OpenSubAccount, config.OpenSubAccount)
            .Set(t => t.ThirdShopID, config.ThirdShopID)
            .Set(t => t.TiktokNo, config.TiktokNo)
            .Set(t => t.KfTiktokNo, config.KfTiktokNo)
            .Set(t => t.RefundApprove, config.RefundApprove)
            .Set(t => t.AccountID, config.AccountID));
            return Result.Success();
        }

        /// <summary>
        /// 获取抖音配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Result<TiktokAppletConfig> GetOne(long mallId)
        {
            var config = tiktokAppletConfigRep.Get(x => x.MallID == mallId && x.Status == Mc.Mall.Enum.Status.Normal) ?? new TiktokAppletConfig();
            config.MallID = mallId;
            return Result<TiktokAppletConfig>.Success(config);
        }

        /// <summary>
        /// 刷数据接口
        /// </summary>
        /// <param name="orderId"></param>
        public void UpdateQueryTask(string orderId)
        {
            tiktokAppletQueryTaskRep.UpdateOne(x => x.OrderID == orderId, x => x.Set(x => x.ExecuteTime, DateTime.Now).Set(x => x.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.WaitExecute));
        }

        /// <summary>
        /// 删除抖音配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public string DeleteConfig(long mallId)
        {
            if (mallId == 0)
            {
                return "mallId为0，风险太高，需走邮件删除";
            }
            var config = tiktokAppletConfigRep.Get(x => x.MallID == mallId && x.Status == Mc.Mall.Enum.Status.Normal);
            if (config == null)
            {
                return "未查到知道配置";
            }
            tiktokAppletConfigRep.DeleteOne(x => x.ID == config.ID);
            return $"已删除：{JsonConvert.SerializeObject(config)}";
        }

        /// <summary>
        /// 更新版本号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public string UpdateVersion(long mallId, int version)
        {
            var config= tiktokAppletConfigRep.FindOneAndUpdate(x => x.MallID == mallId && x.Status == Mc.Mall.Enum.Status.Normal, x => x.Set(t => t.Version, version));
            return config == null ? "失败" : "成功";
        }
    }
}
