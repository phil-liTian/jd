using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 京东聚合支付修改结算信息请求参数
    /// </summary>
    public class JdAModifySettleInfoData
    {
        /// <summary>
        /// 结算编号
        /// </summary>
        [JsonProperty("settleNum")]
        public string SettleNum { get; set; }
        /// <summary>
        /// 商户编号
        /// </summary>
        [JsonProperty("customerNum")]
        public string CustomerNum { get; set; }
        /// <summary>
        /// 银行账户名称
        /// </summary>
        [JsonProperty("bankAccountName")]
        public string BankAccountName { get; set; }
        /// <summary>
        /// 银行账户卡号
        /// </summary>
        [JsonProperty("bankAccountNum")]
        public string BankAccountNum { get; set; }
        /// <summary>
        /// 商户所属省份
        /// </summary>
        [JsonProperty("province")]
        public string Province { get; set; }
        /// <summary>
        /// 商户所属城市
        /// </summary>
        [JsonProperty("city")]
        public string City { get; set; }
        /// <summary>
        /// 银行名称
        /// </summary>
        [JsonProperty("bankName")]
        public string BankName { get; set; }
        /// <summary>
        /// 银行支行名称
        /// </summary>
        [JsonProperty("bankBranchName")]
        public string BankBranchName { get; set; }
        /// <summary>
        /// 起结金额
        /// </summary>
        [JsonProperty("settleAmount")]
        public string SettleAmount { get; set; }

        /// <summary>
        /// 支付类型
        /// </summary>
        [JsonProperty("payBankList")]
        public List<JdAPayBankDetail> PayBankList { get; set; }
        /// <summary>
        /// 账户类型
        /// </summary>
        [JsonProperty("accountType")]
        public string AccountType { get; set; }
        /// <summary>
        /// 账户类型
        /// </summary>
        [JsonProperty("privateType")]
        public string PrivateType { get; set; }
        /// <summary>
        /// 银行预留手机号
        /// </summary>
        [JsonProperty("phone")]
        public string Phone { get; set; }
        /// <summary>
        /// 结算人身份证号
        /// </summary>
        [JsonProperty("settlerCertificateCode")]
        public string SettlerCertificateCode { get; set; }
        /// <summary>
        /// 结算人身份证开始时间
        /// </summary>
        [JsonProperty("settlerCertificateStartDate")]
        public string SettlerCertificateStartDate { get; set; }
        /// <summary>
        /// 结算人身份证结束时间
        /// </summary>
        [JsonProperty("settlerCertificateEndDate")]
        public string SettlerCertificateEndDate { get; set; }
        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="settleAccount"></param>
        /// <param name="account"></param>
        /// <param name="body"></param>
        public JdAModifySettleInfoData(JdaShopApplyMentsInfo info, Entity.Apply.JdaApplyAccount account, JdAQuerytBankListResult payBankInfoList)
        {

            List<JdAPayBankDetail> payBankList = new List<JdAPayBankDetail>();

            if (account.ApplyChannel == Enum.ApplyChannelType.JdaWhiteBill)
            {
                //白条费率
                var payBankDetail = new JdAPayBankDetail()
                {
                    RateMode = "RANGE",
                    Num = "10031414639876930831017",
                    RateRanges = new List<RateRangeDetail>()
                };
                //不分期则收取相应手续费
                payBankDetail.RateRanges.Add(new RateRangeDetail()
                {
                    Rate = "0.40",
                    Stages = "0"
                });
                //分期不收手续费
                payBankDetail.RateRanges.Add(new RateRangeDetail()
                {
                    Rate = "0.00",
                    Stages = "3"
                });
                payBankDetail.RateRanges.Add(new RateRangeDetail()
                {
                    Rate = "0.00",
                    Stages = "6"
                });
                payBankList.Add(payBankDetail);
            }
            else if (account.ApplyChannel == Enum.ApplyChannelType.JdaHeLiQrPay)
            {
                if (payBankInfoList != null && payBankInfoList.PayBankList != null && payBankInfoList.PayBankList.Count > 0)
                {
                    var payBankDetail = new JdAPayBankDetail();
                    //码付微信费率
                    var wxPayBank = payBankInfoList.PayBankList.Where(p => p.Name == "微信").FirstOrDefault();
                    if (wxPayBank != null)
                    {
                        payBankDetail = new JdAPayBankDetail()
                        {
                            Num = wxPayBank.Num,
                            Rate = "0.38",
                        };
                        payBankList.Add(payBankDetail);
                    }
                    //码付支付宝费率
                    var aLiPayBank = payBankInfoList.PayBankList.Where(p => p.Name == "支付宝").FirstOrDefault();
                    if (aLiPayBank != null)
                    {
                        payBankDetail = new JdAPayBankDetail()
                        {
                            Num = aLiPayBank.Num,
                            Rate = "0.38",
                        };
                        payBankList.Add(payBankDetail);
                    }
                    //码付银联费率
                    var umsPayBank = payBankInfoList.PayBankList.Where(p => p.Name == "银联").FirstOrDefault();
                    if (umsPayBank != null)
                    {
                        payBankDetail = new JdAPayBankDetail()
                        {
                            Num = umsPayBank.Num,
                            Rate = "0.38",
                        };
                        payBankList.Add(payBankDetail);
                    }
                    //码付微信小程序费率
                    var wxMinPayBank = payBankInfoList.PayBankList.Where(p => p.Name == "微信小程序").FirstOrDefault();
                    if (wxMinPayBank != null)
                    {
                        payBankDetail = new JdAPayBankDetail()
                        {
                            Num = wxMinPayBank.Num,
                            Rate = "0.38",
                        };
                        payBankList.Add(payBankDetail);
                    }
                }
            }
            else if (account.ApplyChannel == Enum.ApplyChannelType.JdaHeLiPosPay)
            {
                if (payBankInfoList != null && payBankInfoList.PayBankList != null && payBankInfoList.PayBankList.Count > 0)
                {
                    //Pos费率
                    var posPayBank = payBankInfoList.PayBankList.Where(p => p.Name == "POS机").FirstOrDefault();

                    if (posPayBank != null)
                    {
                        var payBankDetail = new JdAPayBankDetail()
                        {
                            RateMode = "RANGE",
                            Num = posPayBank.Num,
                            Rate = "0.38",
                            RateRanges = new List<RateRangeDetail>()
                        };
                        //贷记卡
                        payBankDetail.RateRanges.Add(new RateRangeDetail()
                        {
                            Rate = "0.55",
                            Cardtype = "CREDIT"
                        });
                        //借记卡
                        payBankDetail.RateRanges.Add(new RateRangeDetail()
                        {
                            Rate = "0.45",
                            Cardtype = "DEBIT",
                            LimitRate = "19"
                        });
                        //云闪付
                        payBankDetail.RateRanges.Add(new RateRangeDetail()
                        {
                            MinAmount = "0",
                            Rate = "0.38",
                            Cardtype = "UNIONPAY",
                            MaxAmount = "1000"
                        });
                        payBankDetail.RateRanges.Add(new RateRangeDetail()
                        {
                            MinAmount = "1000",
                            Rate = "0.51",
                            Cardtype = "UNIONPAY",
                            MaxAmount = "99999999"
                        });
                        payBankList.Add(payBankDetail);
                    }
                }
            }

            CustomerNum = info.CustomerNum;
            SettleNum = info.SettleNum;

            BankAccountName = info.BankAccountName;
            BankAccountNum = info.BankAccountNum;
            Province = info.Province;
            City = info.City;
            BankName = info.BankName;
            BankBranchName = info.BankBranchName;
            SettleAmount ="1.0";
            PayBankList = payBankList;
            AccountType = System.Enum.GetName(typeof(JdAAccountType), info.AccountType);

            Phone = info.Phone;
            SettlerCertificateCode = info.SettlerCertCode;
            SettlerCertificateStartDate = info.SettlerCertStartDate == DateTime.MinValue ? "" : info.SettlerCertStartDate.ToString("yyyy-MM-dd");
            SettlerCertificateEndDate = info.SettlerCertEndDate == DateTime.MinValue ? "" : info.SettlerCertEndDate.ToString("yyyy-MM-dd");

            //判断账户类型，获取对私账户归属
            if (info.AccountType == JdAAccountType.PRIVATE && info.PrivateType != ApplyPrivateType.None)
            {
                PrivateType = System.Enum.GetName(typeof(ApplyPrivateType), info.PrivateType);
            }
        }
    }
}
