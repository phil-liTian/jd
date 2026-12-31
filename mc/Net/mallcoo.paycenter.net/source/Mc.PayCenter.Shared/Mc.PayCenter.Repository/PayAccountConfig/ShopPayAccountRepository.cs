using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.PayAccountConfig
{
    /// <summary>
    /// 商户支付账号仓储
    /// </summary>
    [DependencyIoc(typeof(ShopPayAccountRepository))]
    public class ShopPayAccountRepository : BaseRepositoryAsync<Entity.PayAccountConfig.ShopPayAccount, long>
    {
        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopName"></param>
        /// <param name="accountType"></param>
        /// <param name="orgType"></param>
        /// <param name="applyMentStatus"></param>
        /// <param name="wxMchId"></param>
        /// <param name="platAccountId"></param>
        /// <param name="shopId"></param>
        /// <param name="payBusinessStatus"></param>
        /// <param name="shopStatus"></param>
        /// <param name="jdaWhiteBillMchId"></param>
        /// <param name="jdaOrgType"></param>
        /// <param name="jdaApplyStatus"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<ShopPayAccount>, long>> GetPage(long mallId, string shopName, string accountType, string orgType, string applyMentStatus, string wxMchId,
                                 long platAccountId, long shopId, string payBusinessStatus, string shopStatus, string jdaWhiteBillMchId, string jdaOrgType,
                      string jdaApplyStatus, string jdaQrApplyStatus, string jdaPosApplyStatus, int pageIndex, int pageSize)
        {
            var filter = Filter.Empty;
            if (mallId > 0)
            {
                if (platAccountId > 0)
                {
                    filter = Filter.And(filter, Filter.Or(
                                                Filter.Where(x => x.MallId == mallId),
                                                Filter.Where(x => x.PlatformAccountID == platAccountId && x.MallId <= 0)
                                                ));
                }
                else
                {
                    filter = Filter.And(filter,
                             Filter.Where(x => x.MallId == mallId));
                }
            }

            if (!string.IsNullOrEmpty(shopName))
                filter = Filter.And(filter,
                     Filter.Where(x => x.ShopName.Contains(shopName)));
 
            if (!string.IsNullOrEmpty(accountType))
            {
                filter = Filter.And(filter,
                   Filter.Where(x => x.AccountType == (MerchantAccountType)int.Parse(accountType)));
            }

            if (!string.IsNullOrEmpty(payBusinessStatus))
            {
                PayBusinessStatus ps = (PayBusinessStatus)int.Parse(payBusinessStatus);

                switch (ps)
                {
                    case PayBusinessStatus.Normal:
                    case PayBusinessStatus.Stoped:
                        filter = Filter.And(filter, Filter.Where(x => x.PayBusinessStatus == ps));
                        break;
                    case PayBusinessStatus.WaitActive:

                        PayBusinessStatus[] businessStatus = { PayBusinessStatus.Normal, PayBusinessStatus.Stoped };
                        filter = Filter.And(filter, Filter.Where(x => !businessStatus.Contains(x.PayBusinessStatus)));
                        break;
                    default:
                        break;
                }
            }
            if (shopId > 0)
                filter = Filter.And(filter,
                    Filter.Where(x => x.ShopID == shopId));

            if (!string.IsNullOrEmpty(shopStatus))
            {
                filter = Filter.And(filter,
                Filter.Where(x => x.ShopStatus == (Enum.ShopPayAccount.ShopState)int.Parse(shopStatus)));
            }

            //微信收付通查询条件
            if (!string.IsNullOrEmpty(orgType) || !string.IsNullOrEmpty(applyMentStatus) || !string.IsNullOrEmpty(wxMchId))
            {
                filter = Filter.And(filter,
                      Filter.Where(x => x.AccountGroup != null && x.AccountGroup.WxApplyAccount != null));
                if (!string.IsNullOrEmpty(wxMchId))
                    filter = Filter.And(filter,
                        Filter.Where(x => x.AccountGroup.WxApplyAccount.WxMchId == wxMchId));

                if (!string.IsNullOrEmpty(applyMentStatus))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.AccountGroup.WxApplyAccount.ApplyMentStatus == (ApplyMentStatus)int.Parse(applyMentStatus)));
                }
                if (!string.IsNullOrEmpty(orgType))
                    filter = Filter.And(filter,
                        Filter.Where(x => x.AccountGroup.WxApplyAccount.OrganizationType == (OrganizationType)int.Parse(orgType)));
            }
            //京东聚合白条查询条件
            if (!string.IsNullOrEmpty(jdaWhiteBillMchId)||!string.IsNullOrEmpty(jdaOrgType)||!string.IsNullOrEmpty(jdaApplyStatus))
            {
                filter = Filter.And(filter,
                      Filter.Where(x => x.AccountGroup != null && x.AccountGroup.JdaWhiteBillApplyAccount != null));
                if (!string.IsNullOrEmpty(jdaWhiteBillMchId))
                    filter = Filter.And(filter,
                        Filter.Where(x=> x.AccountGroup.JdaWhiteBillApplyAccount.WhiteBillMchId == jdaWhiteBillMchId));

                if (!string.IsNullOrEmpty(jdaOrgType))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.AccountGroup.JdaWhiteBillApplyAccount.OrganizationType == (JdACustomerType)int.Parse(jdaOrgType)));
                }
                if (!string.IsNullOrEmpty(jdaApplyStatus))
                    filter = Filter.And(filter,
                        Filter.Where(x => x.AccountGroup.JdaWhiteBillApplyAccount.ApplyMentStatus == (ApplyMentStatus)int.Parse(jdaApplyStatus)));
            }

            if (!string.IsNullOrEmpty(jdaQrApplyStatus))
            {
                var qrApplyMentStatus = (ApplyMentStatus)int.Parse(jdaQrApplyStatus);

                if (qrApplyMentStatus == ApplyMentStatus.WaitApply)
                {
                    filter = Filter.And(filter,
                                         Filter.Where(x => x.AccountGroup != null &&(x.AccountGroup.JdaHeLiQrApplyAccount == null ||x.AccountGroup.JdaHeLiQrApplyAccount.ApplyMentStatus == qrApplyMentStatus)));
                }
                else
                {
                    filter = Filter.And(filter,
                      Filter.Where(x => x.AccountGroup != null && x.AccountGroup.JdaHeLiQrApplyAccount != null && x.AccountGroup.JdaHeLiQrApplyAccount.ApplyMentStatus == qrApplyMentStatus));
                }
            }
            if (!string.IsNullOrEmpty(jdaPosApplyStatus))
            {
                var posApplyMentStatus = (ApplyMentStatus)int.Parse(jdaPosApplyStatus);

                if (posApplyMentStatus == ApplyMentStatus.WaitApply)
                {
                    filter = Filter.And(filter,
                                         Filter.Where(x => x.AccountGroup != null && (x.AccountGroup.JdaHeLiPosApplyAccount == null || x.AccountGroup.JdaHeLiPosApplyAccount.ApplyMentStatus == posApplyMentStatus)));
                }
                else
                {
                    filter = Filter.And(filter,
                      Filter.Where(x => x.AccountGroup != null && x.AccountGroup.JdaHeLiPosApplyAccount != null && x.AccountGroup.JdaHeLiPosApplyAccount.ApplyMentStatus == posApplyMentStatus));
                }
            }
            var sort = Sort.Descending(nameof(ShopPayAccount.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<ShopPayAccount>, long>(list, count);
        }

        /// <summary>
        /// 通过商户名称，获取商户账号，用于查询
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopName"></param>
        /// <param name="platAccountId"></param>
        /// <returns></returns>
        public async Task<ShopPayAccount> GetPayAccountByShopName(long mallId, string shopName, long platAccountId)
        {
            //var filter = Filter.Where(x => x.ShopStatus == Enum.ShopPayAccount.ShopState.Normal);
            var filter = Filter.Or(
                                Filter.Where(x => x.MallId == mallId),
                                Filter.Where(x => x.PlatformAccountID == platAccountId && x.MallId <= 0)
                                );

            if (!string.IsNullOrEmpty(shopName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopName.Contains(shopName)));
            }

            var list = await GetListAsync(filter);
            return await GetAsync(filter);
        }


        /// <summary>
        /// 商场收款账号列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopName"></param>
        /// <param name="accountType"></param>
        /// <param name="applyMentStatus"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<ShopPayAccount>, long>> GetPopList(long mallId, string shopName, string accountType,
          string applyMentStatus, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(x => x.ShopStatus == Enum.ShopPayAccount.ShopState.Normal);
            if (mallId > 0)
                filter = Filter.And(filter,
                     Filter.Where(x => x.MallId == mallId));
            if (!string.IsNullOrEmpty(shopName))
                filter = Filter.And(filter,
                     Filter.Where(x => x.ShopName.Contains(shopName)));
            if (!string.IsNullOrEmpty(accountType))
            {
                filter = Filter.And(filter,
                   Filter.Where(x => x.AccountType == (MerchantAccountType)int.Parse(accountType)));
            }
            if (!string.IsNullOrEmpty(applyMentStatus))
                filter = Filter.And(filter,
                    Filter.Where(x => x.WxApplyMentStatus == (ApplyMentStatus)int.Parse(applyMentStatus)));
            var sort = Sort.Descending(nameof(ShopPayAccount.ID));

            var projection = Projection.Include(nameof(Entity.PayAccountConfig.ShopPayAccount.ID))
                           .Include(nameof(Entity.PayAccountConfig.ShopPayAccount.MallName))
                           .Include(nameof(Entity.PayAccountConfig.ShopPayAccount.ShopName))
                           .Include(nameof(Entity.PayAccountConfig.ShopPayAccount.AccountType))
                           .Include(nameof(Entity.PayAccountConfig.ShopPayAccount.WxApplyMentStatus))
                           .Include(nameof(Entity.PayAccountConfig.ShopPayAccount.ShopID));
            var list = await GetListAsync(filter, projection, sort, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<ShopPayAccount>, long>(list, count);
        }

        /// <summary>
        /// 根据shopId获取商户支付账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ShopPayAccount> GetShopPayAccountByShopId(long shopId, long mallId)
        {
            var filter = Filter.Empty;
            if (mallId > 0)
                filter = Filter.And(filter,
                     Filter.Where(x => x.MallId == mallId));
            if (shopId > 0)
                filter = Filter.And(filter,
                     Filter.Where(x => x.ShopID == shopId));
            return await GetAsync(filter);
        }
        /// <summary>
        /// 获取商户支付账号
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ShopPayAccount> GetNormalShopPayAccountByShopId(long shopId)
        {
            var filter = Filter.Where(x => x.ShopID == shopId && x.ShopStatus == Enum.ShopPayAccount.ShopState.Normal && x.AccountType == MerchantAccountType.Shop);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 根据商户Id获取商户支付账号
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ShopPayAccount> GetShopPayAccountByShopId(long shopId)
        {
            var filter = Filter.Where(x => x.ShopID == shopId);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 重置支付账号
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="updator"></param>
        /// <param name="updatorId"></param>
        /// <returns></returns>
        public async Task<bool> ResetShopPayAccount(long shopAccountId, int channel, bool isNeedEdit, string updator, long updatorId)
        {
            UpdateDefinitionBuilder<ShopPayAccount> Update = new UpdateDefinitionBuilder<ShopPayAccount>();
      
            if (channel == (int)PayChannel.JdaWhiteBill)
            {
                JdaWhiteBillSettleAccount jdAccount = new JdaWhiteBillSettleAccount()
                {
                    ApplyMentStatus = ApplyMentStatus.WaitApply,
                    Channel = (int)PayChannel.JdaWhiteBill,
                    MerchantFee=false,
                    BankAccountNum="",
                    CustomerNum="",
                    ShopNum="",
                    SettleNum="",
                    BankName=""
                };
                var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                         .Set(x => x.Updator, updator)
                         .Set(x => x.UpdatorId, updatorId)
                         .Set(x => x.AccountGroup.JdaWhiteBillApplyAccount, jdAccount)
                         .Set(x => x.UpdatorId, updatorId)
                         .Inc(x => x.Version, 1);
                //需要改变支付业务状态
                if (isNeedEdit)
                {
                    update = update.Set(x => x.PayBusinessStatus, PayBusinessStatus.WaitActive);
                }
                return await FindOneAndUpdateAsync(filterExp: x => x.ID == shopAccountId, update: update) != null;
            }
            else
            {
                WxSettleAccount wxAccount = new WxSettleAccount
                {
                    ApplyMentStatus = ApplyMentStatus.WaitApply,
                    Channel = (int)PayChannel.WxPayNew,
                    WxMchId = "",
                    AccountBank = Enum.ShopPayAccount.BankType.None,
                    PlatformAccountID = 0,
                    BankAccountNum = "",
                    OrganizationType = OrganizationType.None
                };

                var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                              .Set(x => x.OrganizationType, OrganizationType.None)
                              .Set(x => x.WxMchId, "")
                              .Set(x => x.Updator, updator)
                              .Set(x => x.UpdatorId, updatorId)
                              .Set(x => x.WxPayBankAccount, null)
                              .Set(x => x.WxApplyMentStatus, ApplyMentStatus.WaitApply)
                              .Set(x => x.PayBusinessStatus, PayBusinessStatus.WaitActive)
                              .Set(x => x.AccountGroup.WxApplyAccount, wxAccount)
                              .Inc(x => x.Version, 1);

                //需要改变支付业务状态
                if (isNeedEdit)
                {
                    update = update.Set(x => x.PayBusinessStatus, PayBusinessStatus.WaitActive);
                }
                return await FindOneAndUpdateAsync(filterExp: x => x.ID == shopAccountId, update: update) != null;
            }  
        }


        /// <summary>
        /// 更新支付业务状态
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="updator"></param>
        /// <param name="updatorId"></param>
        /// <returns></returns>
        public async Task<bool> ChangeBusinessStatus(long shopAccountId, PayBusinessStatus status, string updator, long updatorId)
        {
            UpdateDefinitionBuilder<ShopPayAccount> Update = new UpdateDefinitionBuilder<ShopPayAccount>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.PayBusinessStatus, status)
                               .Set(x => x.Updator, updator)
                               .Set(x => x.UpdatorId, updatorId)
                               .Inc(x => x.Version, 1); ;
            return await FindOneAndUpdateAsync(filterExp: x => x.ID == shopAccountId, update: update) != null;
        }


        /// <summary>
        /// 商户保证金设置
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="type"></param>
        /// <param name="depositAmount"></param>
        /// <param name="updator"></param>
        /// <param name="updatorId"></param>
        /// <returns></returns>
        public async Task<bool> EditShopDepositInfo(long shopAccountId, ShopDepositType type, decimal depositAmount, string updator, long updatorId)
        {
            UpdateDefinitionBuilder<ShopPayAccount> Update = new UpdateDefinitionBuilder<ShopPayAccount>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.ShopDepositType, type)
                               .Set(x => x.ShopDepositAmount, depositAmount)
                               .Set(x => x.Updator, updator)
                               .Set(x => x.UpdatorId, updatorId)
                               .Inc(x => x.Version, 1); ;
            return await FindOneAndUpdateAsync(filterExp: x => x.ID == shopAccountId, update: update) != null;
        }

        /// <summary>
        /// 更新京东支付账号
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="jdAccount"></param>
        /// <returns></returns>
        public async Task<bool> DoSetJdaShopPayAccount(long shopAccountId, JdaWhiteBillSettleAccount jdAccount)
        {
            UpdateDefinitionBuilder<ShopPayAccount> Update = new UpdateDefinitionBuilder<ShopPayAccount>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.AccountGroup.JdaWhiteBillApplyAccount, jdAccount)
                               .Inc(x => x.Version, 1);
            return await FindOneAndUpdateAsync(filterExp: x => x.ID == shopAccountId, update: update) != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="jdQrAccount"></param>
        /// <param name="jdPosAccount"></param>
        /// <returns></returns>
        public async Task<bool> DoSetJdaShopPayAccount(long shopAccountId, SettleAccountGroup group)
        {
            UpdateDefinitionBuilder<ShopPayAccount> Update = new UpdateDefinitionBuilder<ShopPayAccount>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.AccountGroup.JdaHeLiPosApplyAccount, group.JdaHeLiPosApplyAccount)
                               .Set(x => x.AccountGroup.JdaHeLiQrApplyAccount, group.JdaHeLiQrApplyAccount)
                               .Set(x => x.AccountGroup.JdaWhiteBillApplyAccount, group.JdaWhiteBillApplyAccount)
                               .Inc(x => x.Version, 1);
            return await FindOneAndUpdateAsync(filterExp: x => x.ID == shopAccountId, update: update) != null;
        }

        /// <summary>
        /// 更新白条支付账号
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="jdAccount"></param>
        /// <returns></returns>
        public async Task<bool> DoSetJdaWhiteBillShopPayAccount(long shopAccountId, JdaWhiteBillSettleAccount jdAccount)
        {
            UpdateDefinitionBuilder<ShopPayAccount> Update = new UpdateDefinitionBuilder<ShopPayAccount>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.AccountGroup.JdaWhiteBillApplyAccount, jdAccount)
                               .Inc(x => x.Version, 1);
            return await FindOneAndUpdateAsync(filterExp: x => x.ID == shopAccountId, update: update) != null;
        }

        /// <summary>
        /// 更新合利宝Qr支付账号
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="jdAccount"></param>
        /// <returns></returns>
        public async Task<bool> DoSetJdaQrShopPayAccount(long shopAccountId, JdaHeLiQrSettleAccount jdQrAccount)
        {
            UpdateDefinitionBuilder<ShopPayAccount> Update = new UpdateDefinitionBuilder<ShopPayAccount>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.AccountGroup.JdaHeLiQrApplyAccount, jdQrAccount)
                               .Inc(x => x.Version, 1);
            return await FindOneAndUpdateAsync(filterExp: x => x.ID == shopAccountId, update: update) != null;
        }


        /// <summary>
        /// 更改息费承担状态
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="isMerchantFee"></param>
        /// <param name="updator"></param>
        /// <param name="updatorId"></param>
        /// <returns></returns>
        public async Task<bool> ChangeMerchantFee(long shopAccountId,bool isMerchantFee, string updator, long updatorId)
        {
            UpdateDefinitionBuilder<ShopPayAccount> Update = new UpdateDefinitionBuilder<ShopPayAccount>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.AccountGroup.JdaWhiteBillApplyAccount.MerchantFee, isMerchantFee)
                               .Set(x => x.Updator, updator)
                               .Set(x => x.UpdatorId, updatorId)
                               .Inc(x => x.Version, 1); ;
            return await FindOneAndUpdateAsync(filterExp: x => x.ID == shopAccountId, update: update) != null;
        }
    }
}
