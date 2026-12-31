using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Repository.App;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Mc.PayCenter.Service
{

    [DependencyIoc(typeof(MallAccountService))]
    public class MallAccountService
    {
        private MallAccountRepositoryAsync _repository = new MallAccountRepositoryAsync();
        private static MallAccountService _instance = new MallAccountService();

        private OPLogRepoAsync _oprepo
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<OPLogRepoAsync>(); }
        }

        public static MallAccountService Instance
        {
            get { return _instance; }
        }

        public async Task<MallAccount> GetById(long id)
        {
            return await _repository.GetAsync(id);
        }

        public async Task<long> Delete(long id,long opid,string opname)
        {
            var result = await _repository.DeleteOneAsync(id, WriteConcern.Acknowledged);
            Dictionary<string, string> after = new Dictionary<string, string>();
            after.Add("商场账号[商场ID]", id.ToString());
            await _oprepo.Add(new OPLog()
            {
                OPID = opid,
                OPName = opname,
                TableName = TableName.MallAccount.Description(),
                Type = LogType.Delete,
                ContentAfter = after
            });
            return result.DeletedCount;
        }

        public async Task<bool> IsMallExists(long id)
        {
            return await _repository.IsMallExists(id);
        }

        public async Task<List<MallAccount>> GetAll()
        {
            return await _repository.GetListAsync();
        }

        public async Task Add(MallAccount entity)
        {
            await _repository.Add(entity);
            Dictionary<string, string> after = new Dictionary<string, string>();
            after.Add("商场ID", entity.ID.ToString());
            after.Add("商场名", entity.Name);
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
            after.Add("微信公众账号[证书文件]", entity.PayAccount.MpPay.Certificate==null?"":Convert.ToBase64String(entity.PayAccount.MpPay.Certificate));
            after.Add("微信公众账号[证书密钥]", entity.PayAccount.MpPay.CertificatePwd);
            after.Add("微信公众账号[是否子账号]", entity.PayAccount.MpPay.IsSubAccount ? "是" : "否");
            after.Add("微信公众账号[商户号]", entity.PayAccount.MpPay.MchId);
            after.Add("微信公众账号[支付密钥]", entity.PayAccount.MpPay.PayKey);
            after.Add("微信开放平台账号[AppId]", entity.PayAccount.OpenPay.AppId);
            after.Add("微信开放平台账号[获取Accesstoken密钥]", entity.PayAccount.OpenPay.AppSecret);
            after.Add("微信开放平台账号[证书文件]", entity.PayAccount.OpenPay.Certificate==null?"":Convert.ToBase64String(entity.PayAccount.OpenPay.Certificate));
            after.Add("微信开放平台账号[证书密钥]", entity.PayAccount.OpenPay.CertificatePwd);
            after.Add("微信开放平台账号[是否子账号]", entity.PayAccount.OpenPay.IsSubAccount ? "是" : "否");
            after.Add("微信开放平台账号[商户号]", entity.PayAccount.OpenPay.MchId);
            after.Add("微信开放平台账号[支付密钥]", entity.PayAccount.OpenPay.PayKey);
            //after.Add("支持的支付渠道", GetChannelsString(entity.PayAccount.AllowChannels));

            await _oprepo.Add(new OPLog()
            {
                OPID = entity.UpdateUserId,
                OPName = entity.UpdateUserName,
                TableName = TableName.MallAccount.Description(),
                Type = LogType.Add,
                ContentAfter = after
            });
        }

        public async Task Edit(MallAccount entity)
        {
            var t = await _repository.GetAsync(entity.ID);
            await _repository.Edit(entity);
            Dictionary<string, string> before = new Dictionary<string, string>();
            before.Add("商场Id", t.ID.ToString());
            before.Add("商场名", t.Name);
            before.Add("支付宝账号[合作商户ID]", t.PayAccount.Alipay.AppId);
            before.Add("支付宝账号[支付私钥]", t.PayAccount.Alipay.PrivateKey);
            before.Add("支付宝账号[支付公钥]", t.PayAccount.Alipay.PublicKey);
            before.Add("支付宝账号[卖家账号]", t.PayAccount.Alipay.SellerId);
            before.Add("支付宝开放平台账号[AppId]", t.PayAccount.AliOpenPay.AppId);
            before.Add("支付宝开放平台账号[支付私钥]", t.PayAccount.AliOpenPay.PrivateKey);
            before.Add("支付宝开放平台账号[支付公钥]", t.PayAccount.AliOpenPay.PublicKey);
            before.Add("支付宝开放平台账号[卖家账号]", t.PayAccount.AliOpenPay.SellerId);
            before.Add("微信公众账号[AppId]", t.PayAccount.MpPay.AppId);
            before.Add("微信公众账号[获取Accesstoken密钥]", t.PayAccount.MpPay.AppSecret);
            before.Add("微信公众账号[证书文件]", t.PayAccount.MpPay.Certificate==null?"": Convert.ToBase64String(t.PayAccount.MpPay.Certificate));
            before.Add("微信公众账号[证书密钥]", t.PayAccount.MpPay.CertificatePwd);
            before.Add("微信公众账号[是否子账号]", t.PayAccount.MpPay.IsSubAccount ? "是" : "否");
            before.Add("微信公众账号[商户号]", t.PayAccount.MpPay.MchId);
            before.Add("微信公众账号[支付密钥]", t.PayAccount.MpPay.PayKey);
            before.Add("微信开放平台账号[AppId]", t.PayAccount.OpenPay.AppId);
            before.Add("微信开放平台账号[获取Accesstoken密钥]", t.PayAccount.OpenPay.AppSecret);
            before.Add("微信开放平台账号[证书文件]", t.PayAccount.OpenPay.Certificate==null?"":Convert.ToBase64String(t.PayAccount.OpenPay.Certificate));
            before.Add("微信开放平台账号[证书密钥]", t.PayAccount.OpenPay.CertificatePwd);
            before.Add("微信开放平台账号[是否子账号]", t.PayAccount.OpenPay.IsSubAccount ? "是" : "否");
            before.Add("微信开放平台账号[商户号]", t.PayAccount.OpenPay.MchId);
            before.Add("微信开放平台账号[支付密钥]", t.PayAccount.OpenPay.PayKey);
            //before.Add("支持的支付渠道", GetChannelsString(t.PayAccount.AllowChannels));

            Dictionary <string, string> after = new Dictionary<string, string>();
            after.Add("商场Id", entity.ID.ToString());
            after.Add("商场名", entity.Name);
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
            after.Add("微信公众账号[证书文件]", entity.PayAccount.MpPay.Certificate==null?"":Convert.ToBase64String(entity.PayAccount.MpPay.Certificate));
            after.Add("微信公众账号[证书密钥]", entity.PayAccount.MpPay.CertificatePwd);
            after.Add("微信公众账号[是否子账号]", entity.PayAccount.MpPay.IsSubAccount ? "是" : "否");
            after.Add("微信公众账号[商户号]", entity.PayAccount.MpPay.MchId);
            after.Add("微信公众账号[支付密钥]", entity.PayAccount.MpPay.PayKey);
            after.Add("微信开放平台账号[AppId]", entity.PayAccount.OpenPay.AppId);
            after.Add("微信开放平台账号[获取Accesstoken密钥]", entity.PayAccount.OpenPay.AppSecret);
            after.Add("微信开放平台账号[证书文件]", entity.PayAccount.OpenPay.Certificate==null?"":Convert.ToBase64String(entity.PayAccount.OpenPay.Certificate));
            after.Add("微信开放平台账号[证书密钥]", entity.PayAccount.OpenPay.CertificatePwd);
            after.Add("微信开放平台账号[是否子账号]", entity.PayAccount.OpenPay.IsSubAccount ? "是" : "否");
            after.Add("微信开放平台账号[商户号]", entity.PayAccount.OpenPay.MchId);
            after.Add("微信开放平台账号[支付密钥]", entity.PayAccount.OpenPay.PayKey);
            //after.Add("支持的支付渠道", GetChannelsString(entity.PayAccount.AllowChannels));

            await _oprepo.Add(new OPLog()
            {
                OPID = entity.UpdateUserId,
                OPName = entity.UpdateUserName,
                TableName = TableName.MallAccount.Description(),
                Type = LogType.Update,
                ContentBefore = before,
                ContentAfter = after
            });
        }

        public Task<Tuple<List<MallAccount>, long>> GetList(long id, int skip = 0, int limit = 10)
        {
            return _repository.GetList(id, skip: skip, limit: limit);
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