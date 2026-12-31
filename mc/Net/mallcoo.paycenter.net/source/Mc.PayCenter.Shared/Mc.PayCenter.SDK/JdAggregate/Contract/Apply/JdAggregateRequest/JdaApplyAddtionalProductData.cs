using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 增开支付产品请求参数
    /// </summary>
    public class JdaApplyAddtionalProductData : JdaBaseRequestModel
    {
        /// <summary>
        /// 支付类型
        /// </summary>
        [JsonProperty("payBankList")]
        public List<JdAPayBankDetail> PayBankList { get; set; }


        /// <summary>
        /// 扩展字段,备用扩展字段: json {key:value} 说明：开通白条产品 时需要增加白条项目 编号jiouItemNo
        /// </summary>
        [JsonProperty("extraInfo")]
        public JdaExtraInfo ExtraInfo { get; set; }
        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="info"></param>
        /// <param name="account"></param>
        public JdaApplyAddtionalProductData(JdaShopApplyMentsInfo info, Entity.Apply.JdaApplyAccount account,JdAQuerytBankListResult payBankInfoList)
        {
            List<JdAPayBankDetail> payBankList = new List<JdAPayBankDetail>();

            if (account.ApplyChannel == Enum.ApplyChannelType.JdaWhiteBill)
            {

                JdaExtraInfo jdaExtraInfo = new JdaExtraInfo() { 
                
                    JiouItemNo= "6001"
                };
                //白条添加扩展信息
                ExtraInfo = jdaExtraInfo;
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
                            Rate = "0.38",
                            Cardtype = "UNIONPAY",
                            MaxAmount = "99999999"
                        });
                        payBankList.Add(payBankDetail);
                    }
                }
            }
            PayBankList = payBankList;
            AgentNum = account.AgentNum;
            CustomerNum = info.CustomerNum;
        }

    }

    /// <summary>
    /// 聚合扩展信息
    /// </summary>
    public class JdaExtraInfo
    {

        /// <summary>
        /// 项目编号
        /// </summary>
        [JsonProperty("jiouItemNo")]
        public string JiouItemNo { get; set; }
    }
}
