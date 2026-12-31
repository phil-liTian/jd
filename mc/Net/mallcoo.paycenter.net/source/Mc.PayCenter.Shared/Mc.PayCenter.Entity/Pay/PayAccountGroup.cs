using System.Collections.Generic;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System.Linq;
using MongoDB.Bson;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 支付账号组
    /// 新增通用账号配置功能
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PayAccountGroup
    {
        /// <summary>
        /// 支持的支付渠道
        /// </summary>
        public int[] AllowChannels { get; set; }

        /// <summary>
        /// 支付宝账号
        /// </summary>
        public AliPayAccount Alipay { get; set; }
        /// <summary>
        /// 支付宝开放平台
        /// </summary>
        public AliPayAccount AliOpenPay { get; set; }
        /// <summary>
        /// 微信公众账号
        /// </summary>
        public WxPayAccount MpPay { get; set; }
        /// <summary>
        /// 微信开放平台账号
        /// </summary>
        public WxPayAccount OpenPay { get; set; }
        /// <summary>
        /// 银联支付账号
        /// </summary>
        public UnionPayAccount UnionPay { get; set; }
        /// <summary>
        /// 平安付账号
        /// </summary>
        public PaPayAccount PaPayAccount { get; set; }
        /// <summary>
        /// 银联微信支付
        /// </summary>
        public UmsWxPayAccount UmsWxPayAccount { get; set; }
        /// <summary>
        /// 银联微信小程序支付
        /// </summary>
        public UmsWxPayAccount UmsWxMinPayAccount { get; set; }
        /// <summary>
        /// 威富通微信支付
        /// </summary>
        public WftWxAccount WftWxPayAccount { get; set; }
        /// <summary>
        /// 微信小程序支付
        /// </summary>
        public WxPayAccount WxMinPayAccount { get; set; }

        /// <summary>
        /// 微信小程序支付组
        /// </summary>
        public List<WxPayAccount> WxMinPayAccounts { get; set; }

        /// <summary>
        /// 招商银行一网通支付
        /// </summary>
        public CmbPayAccount CmbPayAccount { get; set; }

        /// <summary>
        /// 京东支付
        /// </summary>
        public JdPayAccount JdPayAccount { get; set; }
        /// <summary>
        /// 京东免密支付
        /// </summary>
        public JdNoSecPayAccount JdNoSecPayAccount { get; set; }

        /// <summary>
        /// 建行微信小程序支付
        /// </summary>
        public CCBWxPayAccount CCBWxMinPayAccount { get; set; }

        /// <summary>
        /// 通联支付
        /// </summary>
        public AllInPayAccount AllInPayAccount { get; set; }

        /// <summary>
        /// 全民付移动支付
        /// </summary>
        public QmfPayAccount QmfPayAccount { get; set; }

        /// <summary>
        /// 江苏银行一码付
        /// </summary>
        public JsbPayAccount JsbPayAccount { get; set; }
        /// <summary>
        /// 卓悦汇微信小程序支付
        /// </summary>
        public InJoyPayAccount InJoyWxminPay { get; set; }

        /// <summary>
        /// 支付宝小程序支付组
        /// </summary>
        public List<AliMinPayAccount> AliMinPayAccounts { get; set; }

        /// <summary>
        /// 全民付微信公众号支付
        /// </summary>
        public QmfWxPayAccount QmfWxPayAccount { get; set; }

        /// <summary>
        /// 云闪付小程序支付
        /// </summary>
        public YunShanFuPayAccount YSFMinPayAccount { get; set; }

        /// <summary>
        /// 这边取出来
        /// </summary>
        public List<CommonPayAccount> CommonPayAccountList { get; set; }

        [BsonIgnore]
        public int Version { get; set; }

        /// <summary>
        /// 所有账号
        /// </summary>
        [BsonIgnore]
        public List<BasePayAccount> Accounts
        {
            get
            {
                var list = new List<BasePayAccount>();
                if (Alipay != null && Alipay.Enabled)
                {
                    list.Add(Alipay.Copy(PayChannel.AliAppPayV1));
                    list.Add(Alipay.Copy(PayChannel.AliWapPayV1));
                    list.Add(Alipay.Copy(PayChannel.AliNoSec));
                }
                if (AliOpenPay != null && AliOpenPay.Enabled)
                {
                    list.Add(AliOpenPay.Copy(PayChannel.AliAppPay));
                    list.Add(AliOpenPay.Copy(PayChannel.AliWapPay));
                    var jsPay = AliOpenPay.Copy(PayChannel.AliJsPay);
                    jsPay.SellerId = Alipay?.AppId;
                    list.Add(jsPay);
                }
                if (MpPay != null && MpPay.Enabled)
                {
                    MpPay.Channel = (int)PayChannel.WxMpPay;
                    list.Add(MpPay);
                    list.Add(MpPay.Copy(PayChannel.WxNoSec));
                    list.Add(MpPay.Copy(PayChannel.WxPointNoSec));
                }
                if (OpenPay != null && OpenPay.Enabled)
                {
                    OpenPay.Channel = (int)PayChannel.WxOpenPay;
                    list.Add(OpenPay);
                }
                if (PaPayAccount != null && PaPayAccount.Enabled)
                {
                    PaPayAccount.Channel = (int)PayChannel.PaPay;
                    list.Add(PaPayAccount);
                }
                if (UnionPay != null && UnionPay.Enabled)
                {
                    UnionPay.Channel = (int)PayChannel.UnionPay;
                    list.Add(UnionPay);
                }
                if (UmsWxPayAccount != null && UmsWxPayAccount.Enabled)
                {
                    UmsWxPayAccount.Channel = (int)PayChannel.UmsWxPay;
                    list.Add(UmsWxPayAccount);
                    list.Add(UmsWxPayAccount.Copy(PayChannel.UmsAliPay));
                }
                if (WftWxPayAccount != null && WftWxPayAccount.Enabled)
                {
                    WftWxPayAccount.Channel = (int)PayChannel.WftWx;
                    list.Add(WftWxPayAccount);
                }
                if (WxMinPayAccount?.Enabled == true || (WxMinPayAccounts != null && WxMinPayAccounts.Count > 0 && WxMinPayAccounts.Any(l => l.Enabled == true)))
                {
                    WxMinPayAccount.Channel = (int)PayChannel.WxMin;
                    WxMinPayAccounts?.ForEach(l => l.Channel = (int)PayChannel.WxMin);

                    //兼容以前的数据
                    if (WxMinPayAccounts?.Count > 0)
                    {
                        list.AddRange(WxMinPayAccounts);
                    }
                    else
                    {
                        list.Add(WxMinPayAccount);
                    }
                }

                if (CmbPayAccount != null && CmbPayAccount.Enabled)
                {
                    CmbPayAccount.Channel = (int)PayChannel.CmbPay;
                    list.Add(CmbPayAccount);

                    list.Add(CmbPayAccount.Copy(PayChannel.CmbNoSecPay));
                    list.Add(CmbPayAccount.Copy(PayChannel.CmbQRPay));
                }

                if (UmsWxMinPayAccount != null && UmsWxMinPayAccount.Enabled)
                {
                    UmsWxMinPayAccount.Channel = (int)PayChannel.UmsMinPay;
                    list.Add(UmsWxMinPayAccount);
                }

                if (JdPayAccount != null && JdPayAccount.Enabled)
                {
                    JdPayAccount.Channel = (int)PayChannel.JdPay;
                    list.Add(JdPayAccount);
                }

                if (JdNoSecPayAccount != null && JdNoSecPayAccount.Enabled)
                {
                    JdNoSecPayAccount.Channel = (int)PayChannel.JdNoSecPay;
                    list.Add(JdNoSecPayAccount);
                }
                //建行微信小程序
                if (CCBWxMinPayAccount != null && CCBWxMinPayAccount.Enabled)
                {
                    CCBWxMinPayAccount.Channel = (int)PayChannel.CCBWxMinPay;
                    list.Add(CCBWxMinPayAccount);
                }
                //通联支付
                if (AllInPayAccount != null && AllInPayAccount.Enabled)
                {
                    AllInPayAccount.Channel = (int)PayChannel.AllInWxPay;
                    list.Add(AllInPayAccount);
                }
                //全民付移动支付
                if (QmfPayAccount != null && QmfPayAccount.Enabled)
                {
                    QmfPayAccount.Channel = (int)PayChannel.QmfMinPay;
                    list.Add(QmfPayAccount);
                }
                //江苏银行一码付
                if (JsbPayAccount != null && JsbPayAccount.Enabled)
                {
                    JsbPayAccount.Channel = (int)PayChannel.JsbWxPay;
                    list.Add(JsbPayAccount);
                }
                //支付宝小程序
                if (AliMinPayAccounts != null && AliMinPayAccounts.Count > 0 && AliMinPayAccounts.Any(l => l.Enabled == true))
                {
                    AliMinPayAccounts?.ForEach(l => l.Channel = (int)PayChannel.AliMinPay);
                    list.AddRange(AliMinPayAccounts);
                }
                //卓悦汇微信小程序支付
                if (InJoyWxminPay != null && InJoyWxminPay.Enabled)
                {
                    InJoyWxminPay.Channel = (int)PayChannel.InJoyWxMinPay;
                    list.Add(InJoyWxminPay);
                }
                //云闪付小程序支付
                if (YSFMinPayAccount != null && YSFMinPayAccount.Enabled)
                {
                    YSFMinPayAccount.Channel = (int)PayChannel.YunShanFuMinPay;
                    list.Add(YSFMinPayAccount);
                }
                //全民付微信公众号支付
                if (QmfWxPayAccount != null && QmfWxPayAccount.Enabled)
                {
                    QmfWxPayAccount.Channel = (int)PayChannel.QmfWxPay;
                    list.Add(QmfWxPayAccount);
                }

                //通用账号体系
                if (CommonPayAccountList != null && CommonPayAccountList.Count > 0)
                {
                    foreach (var item in CommonPayAccountList)
                    {
                        list.Add(item);
                    }
                }
                return list;
            }
        }

    }
}
