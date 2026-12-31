using Mallcoo.Lib.Enum;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.CMS.Repository.Redis;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 线下付款配置
    /// </summary>
    public class PayConfigBusiness
    {
        #region GetInstance

        private static Lazy<PayConfigBusiness> _instance = new Lazy<PayConfigBusiness>(() => new PayConfigBusiness());
        public static PayConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        PayConfigRepository payConfigRep => RepositoryContainer.Resolve<PayConfigRepository>();

        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        #endregion

        /// <summary>
        /// 获取线下支付配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Result<PayConfig> GetConfig(long mallId)
        {
            var result = new Result<PayConfig>();
            result.Data = payConfigRep.Get(x => x.MallID == mallId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            return result;
        }



        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveConfig(SavePayConfigRequest request, CMSUserSModel user)
        {
            var result = new Result();
            if (request.MallID < 1000 || string.IsNullOrWhiteSpace(request.AccountName) || string.IsNullOrWhiteSpace(request.AccountNbr) || string.IsNullOrWhiteSpace(request.Bank) || string.IsNullOrWhiteSpace(request.BankAddr) || string.IsNullOrWhiteSpace(request.CopyWriter))
            {
                result.SetError("参数不能为空");
                return result;
            }
            if (request.ValidTime <= 0)
            {
                result.SetError("线下转账时效必须大于0");
                return result;
            }
            var info = payConfigRep.Get(x => x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (info == null)
            {
                var entity = new PayConfig();
                entity.MallID = request.MallID;
                entity.AccountName = request.AccountName;
                entity.AccountNbr = request.AccountNbr;
                entity.Bank = request.Bank;
                entity.BankAddr = request.BankAddr;
                entity.CopyWriter = request.CopyWriter;
                entity.ValidTime = request.ValidTime;
                entity.Creator = user.Name;
                entity.Updator = user.Name;
                entity.CreatorID = user.ID;
                entity.UpdatorID = user.ID;
                payConfigRep.Insert(entity);
                return result;
            }
            payConfigRep.UpdateOne(x => x.ID == info.ID, x => x.Set(t => t.AccountName, request.AccountName).Set(t => t.AccountNbr, request.AccountNbr)
            .Set(t=>t.ValidTime,request.ValidTime)
            .Set(t => t.Bank, request.Bank).Set(t => t.BankAddr, request.BankAddr).Set(t => t.CopyWriter, request.CopyWriter)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            return result;
        }

        /// <summary>
        /// 线下收款 确认
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result ConfirmRemit(ConfirmRemitRequest request, CMSUserSModel currentCMSUser)
        {
            var result = new Result();
            OrderTrade orderTrade = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderTrade = work.orderTradeRep.Get(x => x.MallID == request.MallID && x.ID == request.OrderTradeID);
            }
            if (orderTrade == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            if (orderTrade.OrderPayStatus != Enum.OrderPayStatus.Unpay)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "订单状态有误，请刷新后重试";
                return result;
            }
            var locked = rep_Redis.LockeTake(request.OrderTradeID.ToString(), "ConfirmRemit");
            if (!locked)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("正在处理，请稍后"));
                return result;
            }

            var req = new ContractModel.ShoppingService.Order.PayCallBackRequest
            {
                Amount = orderTrade.TotalAmount,
                OrderNo = orderTrade.OrderTradeNo,
                PayChannel = (int)PayType.OfflineRemit,
                PaymentTime = DateTime.Now,
            };
            req.Sign = SignAndValidateHelper.SignRequest(req, "mallcoo_paycallback");
            var rep = ShoppingMall.Service.Client.APIClient.GetInstance.PayNotifyBySign(req);
            if (rep.Code != 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = rep.Message;
                rep_Redis.LockRelease(request.OrderTradeID.ToString(), "ConfirmRemit");
                return result;
            }
            customOrderRep.UpdateMany(x => x.OrderTradeID == orderTrade.ID, t => t.Set(x => x.RemitStatus, RemitStatusEnum.Completed)
            .Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, currentCMSUser.Name).Set(x => x.UpdatorID, currentCMSUser.ID));
            rep_Redis.LockRelease(request.OrderTradeID.ToString(), "ConfirmRemit");
            return result;
        }
    }
}
