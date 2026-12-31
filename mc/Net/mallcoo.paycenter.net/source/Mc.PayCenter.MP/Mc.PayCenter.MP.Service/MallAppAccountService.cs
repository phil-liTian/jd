using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Mc.PayCenter.Service
{

    [DependencyIoc(typeof(MallAppAccountService))]
    public class MallAppAccountService
    {
        private MallAppAccountRepositoryAsync _repository
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<MallAppAccountRepositoryAsync>(); }
        }

        private OPLogRepoAsync _oprepo
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<OPLogRepoAsync>(); }
        }


        public async Task<MallAppAccount> GetById(string id)
        {
            return await _repository.GetAsync(id);
        }

        /// <summary>
        /// 根据商场ID查询商场应用配置信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<MallAppAccount>> GetbyMallID(long mallId)
        {
            return await _repository.GetListAsync(x => x.MallId == mallId);
        }

        public async Task<long> Delete(string id, long opid, string opname)
        {
            var result = await _repository.DeleteOneAsync(id, WriteConcern.Acknowledged);
            Dictionary<string, string> after = new Dictionary<string, string>();
            after.Add("商场应用账号[标识ID]", id.ToString());
            await _oprepo.Add(new OPLog()
            {
                OPID = opid,
                OPName = opname,
                TableName = TableName.MallAppAccount.Description(),
                Type = LogType.Delete,
                ContentAfter = after
            });
            return result.DeletedCount;
        }

        public async Task<bool> IsMallAppExists(string id)
        {
            return await _repository.IsMallAppExists(id);
        }

        public async Task<List<MallAppAccount>> GetAll()
        {
            return await _repository.GetListAsync();
        }

        public async Task Add(MallAppAccount entity)
        {
            await _repository.Add(entity);
            Dictionary<string, string> after = new Dictionary<string, string>();
            after.Add("标识ID", entity.ID.ToString());
            after.Add("商场ID", entity.MallId.ToString());
            after.Add("商场名", entity.Name);
            after.Add("应用编号", entity.AppId.ToString());
            after.Add("支付账号", entity.CustomPayAccount ? "商场支付账号" : "自定义支付账号");
            after.Add("启用状态", entity.Enabled ? "启用" : "关闭");
            after.Add("支付宝账号[合作商户ID]", entity.PayAccount.Alipay.AppId);
            after.Add("支付宝账号[支付私钥]", entity.PayAccount.Alipay.PrivateKey);
            after.Add("支付宝账号[支付公钥]", entity.PayAccount.Alipay.PublicKey);
            after.Add("支付宝账号[卖家账号]", entity.PayAccount.Alipay.SellerId);
            after.Add("支付宝开放平台账号[AppId]", entity.PayAccount.AliOpenPay.AppId);
            after.Add("支付宝开放平台账号[支付私钥]", entity.PayAccount.AliOpenPay.PrivateKey);
            after.Add("支付宝开放平台账号[支付公钥]", entity.PayAccount.AliOpenPay.PublicKey);
            after.Add("支付宝开放平台账号[卖家账号]", entity.PayAccount.AliOpenPay.SellerId);
            after.Add("微信公众账号[AppId]", entity.PayAccount.MpPay.AppId);
            after.Add("微信公众账号[获取Accesstoken密钥]", entity.PayAccount.MpPay.AppSecret);
            after.Add("微信公众账号[证书文件]", entity.PayAccount.MpPay.Certificate == null ? "" : Convert.ToBase64String(entity.PayAccount.MpPay.Certificate));
            after.Add("微信公众账号[证书密钥]", entity.PayAccount.MpPay.CertificatePwd);
            after.Add("微信公众账号[是否子账号]", entity.PayAccount.MpPay.IsSubAccount ? "是" : "否");
            after.Add("微信公众账号[商户号]", entity.PayAccount.MpPay.MchId);
            after.Add("微信公众账号[支付密钥]", entity.PayAccount.MpPay.PayKey);
            after.Add("微信开放平台账号[AppId]", entity.PayAccount.OpenPay.AppId);
            after.Add("微信开放平台账号[获取Accesstoken密钥]", entity.PayAccount.OpenPay.AppSecret);
            after.Add("微信开放平台账号[证书文件]", entity.PayAccount.OpenPay.Certificate == null ? "" : Convert.ToBase64String(entity.PayAccount.OpenPay.Certificate));
            after.Add("微信开放平台账号[证书密钥]", entity.PayAccount.OpenPay.CertificatePwd);
            after.Add("微信开放平台账号[是否子账号]", entity.PayAccount.OpenPay.IsSubAccount ? "是" : "否");
            after.Add("微信开放平台账号[商户号]", entity.PayAccount.OpenPay.MchId);
            after.Add("微信开放平台账号[支付密钥]", entity.PayAccount.OpenPay.PayKey);
            //after.Add("支持的支付渠道", GetChannelsString(entity.PayAccount.AllowChannels));
            await _oprepo.Add(new OPLog()
            {
                OPID = entity.UpdateUserId,
                OPName = entity.UpdateUserName,
                TableName = TableName.MallAppAccount.Description(),
                Type = LogType.Add,
                ContentAfter = after
            });
        }

        public async Task<MallAppAccount> Edit(MallAppAccount entity)
        {
            var t = await _repository.GetAsync(entity.ID);
            var modifyEn = await _repository.Edit(entity);
            #region tracing记录
            Dictionary<string, string> before = new Dictionary<string, string>();
            var beforeAplipay = new AliPayAccount();//支付宝账号
            var beforeAoiOpenPay = new AliPayAccount();//支付宝开放平台
            var beforeMpPay = new WxPayAccount();//微信公众号
            var beforeOpenKey = new WxPayAccount();//微信开放平台账号
            if (t.PayAccount.Alipay != null)
            {
                beforeAplipay = t.PayAccount.Alipay;
            }
            if (t.PayAccount.AliOpenPay != null)
            {
                beforeAoiOpenPay = t.PayAccount.AliOpenPay;
            }
            if (t.PayAccount.MpPay != null)
            {
                beforeMpPay = t.PayAccount.MpPay;
            }
            if (t.PayAccount.OpenPay != null)
            {
                beforeOpenKey = t.PayAccount.OpenPay;
            }

            before.Add("标识ID", t.ID.ToString());
            before.Add("商场ID", t.MallId.ToString());
            before.Add("商场名", t.Name);
            before.Add("应用编号", t.AppId.ToString());
            before.Add("支付账号", t.CustomPayAccount ? "商场支付账号" : "自定义支付账号");
            before.Add("启用状态", t.Enabled ? "启用" : "关闭");
            before.Add("支付宝账号[合作商户ID]", beforeAplipay.AppId);
            before.Add("支付宝账号[支付私钥]", beforeAplipay.PrivateKey);
            before.Add("支付宝账号[支付公钥]", beforeAplipay.PublicKey);
            before.Add("支付宝账号[卖家账号]", beforeAplipay.SellerId);
            before.Add("支付宝开放平台账号[AppId]", beforeAoiOpenPay.AppId);
            before.Add("支付宝开放平台账号[支付私钥]", beforeAoiOpenPay.PrivateKey);
            before.Add("支付宝开放平台账号[支付公钥]", beforeAoiOpenPay.PublicKey);
            before.Add("支付宝开放平台账号[卖家账号]", beforeAoiOpenPay.SellerId);
            before.Add("微信公众账号[AppId]", beforeMpPay.AppId);
            before.Add("微信公众账号[获取Accesstoken密钥]", beforeMpPay.AppSecret);
            before.Add("微信公众账号[证书文件]", beforeMpPay.Certificate == null ? "" : Convert.ToBase64String(beforeMpPay.Certificate));
            before.Add("微信公众账号[证书密钥]", beforeMpPay.CertificatePwd);
            before.Add("微信公众账号[是否子账号]", beforeMpPay.IsSubAccount ? "是" : "否");
            before.Add("微信公众账号[商户号]", beforeMpPay.MchId);
            before.Add("微信公众账号[支付密钥]", beforeMpPay.PayKey);
            before.Add("微信开放平台账号[AppId]", beforeOpenKey.AppId);
            before.Add("微信开放平台账号[获取Accesstoken密钥]", beforeOpenKey.AppSecret);
            before.Add("微信开放平台账号[证书文件]", beforeOpenKey.Certificate == null ? "" : Convert.ToBase64String(beforeOpenKey.Certificate));
            before.Add("微信开放平台账号[证书密钥]", beforeOpenKey.CertificatePwd);
            before.Add("微信开放平台账号[是否子账号]", beforeOpenKey.IsSubAccount ? "是" : "否");
            before.Add("微信开放平台账号[商户号]", beforeOpenKey.MchId);
            before.Add("微信开放平台账号[支付密钥]", beforeOpenKey.PayKey);
            //before.Add("支持的支付渠道", GetChannelsString(t?.PayAccount?.AllowChannels));
            Dictionary<string, string> after = new Dictionary<string, string>();

            var afterAplipay = new AliPayAccount();//支付宝账号
            var afterAoiOpenPay = new AliPayAccount();//支付宝开放平台
            var afterMpPay = new WxPayAccount();//微信公众号
            var afterOpenKey = new WxPayAccount();//微信开放平台账号
            if (entity.PayAccount.Alipay != null)
            {
                afterAplipay = entity.PayAccount.Alipay;
            }
            if (entity.PayAccount.AliOpenPay != null)
            {
                afterAoiOpenPay = entity.PayAccount.AliOpenPay;
            }
            if (entity.PayAccount.MpPay != null)
            {
                afterMpPay = entity.PayAccount.MpPay;
            }
            if (entity.PayAccount.OpenPay != null)
            {
                afterOpenKey = entity.PayAccount.OpenPay;
            }

            after.Add("标识ID", entity.ID.ToString());
            after.Add("商场ID", entity.MallId.ToString());
            after.Add("商场名", entity.Name);
            after.Add("应用编号", entity.AppId.ToString());
            after.Add("支付账号", entity.CustomPayAccount ? "商场支付账号" : "自定义支付账号");
            after.Add("启用状态", entity.Enabled ? "启用" : "关闭");
            after.Add("支付宝账号[合作商户ID]", afterAplipay.AppId);
            after.Add("支付宝账号[支付私钥]", afterAplipay.PrivateKey);
            after.Add("支付宝账号[支付公钥]", afterAplipay.PublicKey);
            after.Add("支付宝账号[卖家账号]", afterAplipay.SellerId);
            after.Add("支付宝开放平台账号[AppId]", afterAoiOpenPay.AppId);
            after.Add("支付宝开放平台账号[支付私钥]", afterAoiOpenPay.PrivateKey);
            after.Add("支付宝开放平台账号[支付公钥]", afterAoiOpenPay.PublicKey);
            after.Add("支付宝开放平台账号[卖家账号]", afterAoiOpenPay.SellerId);
            after.Add("微信公众账号[AppId]", afterMpPay.AppId);
            after.Add("微信公众账号[获取Accesstoken密钥]", afterMpPay.AppSecret);
            after.Add("微信公众账号[证书文件]", afterMpPay.Certificate == null ? "" : Convert.ToBase64String(afterMpPay.Certificate));
            after.Add("微信公众账号[证书密钥]", afterMpPay.CertificatePwd);
            after.Add("微信公众账号[是否子账号]", afterMpPay.IsSubAccount ? "是" : "否");
            after.Add("微信公众账号[商户号]", afterMpPay.MchId);
            after.Add("微信公众账号[支付密钥]", afterMpPay.PayKey);
            after.Add("微信开放平台账号[AppId]", afterOpenKey.AppId);
            after.Add("微信开放平台账号[获取Accesstoken密钥]", afterOpenKey.AppSecret);
            after.Add("微信开放平台账号[证书文件]", afterOpenKey.Certificate == null ? "" : Convert.ToBase64String(afterOpenKey.Certificate));
            after.Add("微信开放平台账号[证书密钥]", afterOpenKey.CertificatePwd);
            after.Add("微信开放平台账号[是否子账号]", afterOpenKey.IsSubAccount ? "是" : "否");
            after.Add("微信开放平台账号[商户号]", afterOpenKey.MchId);
            after.Add("微信开放平台账号[支付密钥]", afterOpenKey.PayKey);
            //after.Add("支持的支付渠道", GetChannelsString(entity?.PayAccount?.AllowChannels));
            await _oprepo.Add(new OPLog()
            {
                OPID = entity.UpdateUserId,
                OPName = entity.UpdateUserName,
                TableName = TableName.MallAppAccount.Description(),
                Type = LogType.Update,
                ContentBefore = before,
                ContentAfter = after
            });
            #endregion

            return modifyEn;
        }

        public Task<Tuple<List<MallAppAccount>, long>> GetList(long mallID, int appId, bool? enabled, bool? customPayAccount, int skip = 0, int limit = 10)
        {
            return _repository.GetList(mallID, appId, enabled, customPayAccount, skip: skip, limit: limit);
        }

        string GetChannelsString(PayChannel[] channels)
        {
            if (channels == null || channels.Length == 0)
                return null;
            else
                return string.Join(",", channels);
        }
    }
}