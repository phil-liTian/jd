using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.ChannelPay;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;
using NPOI.HSSF.Record;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider.ApplyProvider
{

    /// <summary>
    /// 通联支付进件相关
    /// </summary>
    [DependencyIoc(typeof(IApplyProvider), ApplyChannelType.AllInSharing)]
    public class AllInBusinessApplyProvider : BaseApplyProvider<AllInApplyAccount>
    {


        public AllInBusinessApplyProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
        }

        /// <summary>
        /// 绑定账号
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="body"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override async Task<ChannelRspResult> AddShareProfitReceiver(ShopAccount shopAccount, string body, AllInApplyAccount account)
        {
            //渠道更新结果
            ChannelRspResult response = new ChannelRspResult()
            {
                IsSuccess = false,
                Message = "绑定失败"
            };

            //获取商圈收付通添加分账接收方请求
            var allInReq = BsonSerializer.Deserialize<AllInApplyAccount>(body);
            if (allInReq == null)
            {
                response.Message = "进件材料转换失败。";
                return response;
            }
            if (string.IsNullOrWhiteSpace(allInReq.MchNo)) {
                response.Message = "请填写商户号。";
                return response;
            }
            //商户号验证
            var res= await ChannelPayService.Instance.GetAllInPayBalance(allInReq.MchNo, account.OrgId, PayChannel.AllInSharing.ToString());
            if (res.Code != 1 || res.Data == null) {
                response.Message = "不是有效账户";
                return response;
            }
            ////拼接
            string id = $"{shopAccount.ID}_{(int)ApplyChannelType.AllInSharing}";
            //创建进件记录
            ShopApplyRecord record = new ShopApplyRecord
            {
                MallId = shopAccount.MallId,
                ShopAccountId = shopAccount.ID,
                ShopId = shopAccount.ShopID,
                ShopShortName = "",
                OrganizationType = (int)ReceiversType.MERCHANT_ID ,
                Name = shopAccount.ShopName,
                AccountType = shopAccount.AccountType,
                ChannelMerchantNum = allInReq.MchNo,
                ChannelShopNum = "",
                ChannelSettleNum = "",
                ChannelMchId = allInReq.MchNo,
                ApplyChannel = ApplyChannelType.AllInSharing,
                UpdateTime = DateTime.Now,
                UpdatorId = shopAccount.UpdatorId,
                Updator = shopAccount.Updator,
                ID = id,
                ApplyMentStatus =allInReq.Enable? ApplyMentStatus.ApplyFinished:ApplyMentStatus.WaitApply,
            };
            await _shopPayAccountService.UpdateApplyRecord(record);

            //新增商户渠道支付账号配置
            ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
            {

                ID = $"{shopAccount.ID}_{(int)PayChannel.AllInSharing}",
                MallId = shopAccount.MallId,
                MchNum = allInReq.MchNo,
                ShopAccountId = shopAccount.ID,
                ShopID = shopAccount.ShopID,
                Channel = (int)PayChannel.AllInSharing,
                ShopNum = "",
                CustomerNum = allInReq.MchNo,
                SettleNum = "",
                UpdateTime = DateTime.Now,
                ChannelAccountExt = null,
                IsDel=!allInReq.Enable
            };
            await _shopPayAccountService.UpdateShopChannelPayAccountConfig(channelPayAccount);

            //添加进件账号配置表
            ApplyAccountConfig applyAccountConfig = new ApplyAccountConfig
            {
                ChannelMerchantNum = allInReq.MchNo,
                ShopDepositType = ShopDepositType.Mall,
                ApplyCategories = ApplyCategories.AllInSharing,
                MallId = shopAccount.MallId,
                UpdateTime = DateTime.Now,
                ApplyAccountExtend = null
            };
            //插入数据
            await _shopPayAccountService.InsertOrUpdateApplyAccountConfig(applyAccountConfig);

            //添加关联关系
            if (applyAccountConfig.ID > 0)
            {
                ShopApplyConfigRelation relation = new ShopApplyConfigRelation()
                {
                    ID = $"{shopAccount.ID}_{(int)ApplyCategories.AllInSharing}",
                    ShopAccountId = shopAccount.ID,
                    ApplyConfigId = applyAccountConfig.ID,
                    MallId = shopAccount.MallId,
                    ApplyCategories = ApplyCategories.AllInSharing,
                    UpdateTime = DateTime.Now,
                    Updator = shopAccount.Updator,
                    UpdatorId = shopAccount.UpdatorId
                };
                //插入数据
                await _shopPayAccountService.InsertOrUpdateShopApplyConfigRelation(relation);
            }
            //只有待激活得商户，需要更新支付业务状态
            if (shopAccount.PayBusinessStatus == PayBusinessStatus.WaitActive && allInReq.Enable)
            {
                //更改商户表支付业务状态
                await _shopPayAccountService.SuccessDoSetShopAccount(shopAccount.ID);
            }
            response.IsSuccess = true;
            return response;
        }

        public override Task<ChannelRspResult> ApplyMentOrderSubmit(ShopAccount shopAccount, AllInApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> ApplyWhiteBillSign(long accountId, AllInApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> AttachUpload(ShopAccount shopAccount, AllInApplyAccount account, string body)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> ModifySettlement(long accountId, AllInApplyAccount account, string body)
        {
            throw new NotImplementedException();
        }

        public override Task QueryAddtionalProductApplyState(ShopAccount shopAccount, AllInApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<QueryApplyMentStateResult> QueryApplyState(ShopAccount shopAccount, AllInApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> QuerySettlementInfo(long accountId, AllInApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> QuerySignInfo(long accountId, AllInApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> QuerySubMchId(long accountId, AllInApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> QuerySubMchIdByProductType(long accountId, string productType, AllInApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> SubmitAddtionalProduct(ShopAccount shopAccount, AllInApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> SubmitVerifyAmount(long accountId, AllInApplyAccount account, string body)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> SyncAddtionalOpenOrder(long accountId)
        {
            throw new NotImplementedException();
        }
    }
}
