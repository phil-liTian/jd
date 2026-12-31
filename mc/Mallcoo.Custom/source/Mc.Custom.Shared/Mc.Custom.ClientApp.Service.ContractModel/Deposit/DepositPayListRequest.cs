using Mc.Custom.Entity.Deposit;
using Mc.Custom.Enum.Deposit;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Mc.Custom.ClientApp.Service.ContractModel.Deposit
{

    public class DepositRequest : BusinessSourceModel, ISearchKey
    {
        public long? ShareUID { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 卡号 
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        #region 现金充值
        /// <summary>
        /// 充值金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 支付方式  现金 礼品卡
        /// </summary>
        public int PayType { get; set; }
        /// <summary>
        /// 支付成功URL
        /// </summary>
        public string CallbackUrl { get; set; }
        /// <summary>
        /// 推荐人编号
        /// </summary>
        public string RecommenderNo { get; set; }//
        #endregion


        #region 礼品卡 充值
        /// <summary>
        /// 礼品卡 id
        /// </summary>
        public string GiftCardNo { get; set; }
        public string GiftCardPwd { get; set; }
        #endregion

        /// <summary>
        /// 卡信息 
        /// </summary>
        public string CardInfo { get; set; }

        #region 重置密码
        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 新密码 
        /// </summary>
        public string NewPwd { get; set; }
        #endregion

        /// <summary>
        /// SKUID
        /// </summary>
        public string AmountID { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        public string Signature { get; set; }
        /// <summary>
        /// 提交时间
        /// </summary>
        public string Timestamp { get; set; }

        /// <summary>
        /// 储蓄卡号 
        /// </summary>
        //public string DepositNo { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }

    public class DepositGiftCardRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 卡号 
        /// </summary>
        public string CardNo { get; set; }

        public string GiftCardNo { get; set; }
        public string GiftCardPwd { get; set; }


        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }


    public class DepositCouponRequest : BusinessSourceModel, ISearchKey
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 卡号 
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 被赠送人会员ID recipientvipcode
        /// </summary>
        public string RecipientCardNo { get; set; }

        /// <summary>
        /// 被赠送人手机号
        /// </summary>
        public string RecipientMobile { get; set; }

        /// <summary>
        /// 券号  electronicvoucherid
        /// </summary>
        public string CouponNo { get; set; }

        /// <summary>
        /// 扫码领取批次ID  batchid
        /// </summary>
        public string BatchID { get; set; }





        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }

    public class DepositRedEnvelopeRequest : BusinessSourceModel, ISearchKey
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 卡号 
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 红包类型（默认 01）	01 
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 红包金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 红包ID
        /// </summary>
        public string RedEnvelopeID { get; set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 支付成功URL
        /// </summary>
        public string CallbackUrl { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }


    public class DepositRedEnvelopeByMallRequest : BusinessSourceModel, ISearchKey
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 卡号 
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 红包ID
        /// </summary>
        public string BatchID { get; set; }


        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }

    /// <summary>
    /// 兑换积分
    /// </summary>
    public class DepositExchangeBonusRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        public string Pwd { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 兑换积分
        /// </summary>
        public double Bonus { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }


    #region Config


    public class DepositConfigResponse : ResponseModel<DepositConfigModel>
    {
    }
    public class DepositConfigModel
    {

        public long ID { get; set; }

        public long MallID { get; set; }

        /// <summary>
        /// 用户咨询电话
        /// </summary>
        public int TelType { get; set; } = 1;

        /// <summary>
        /// 固话代码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 固话号码
        /// </summary>
        public string CodeNumber { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// 注意事项
        /// </summary>
        public string Notes { get; set; }

        /// <summary>
        /// 储值卡卡样 图片
        /// </summary>
        public string CardImage { get; set; }

        /// <summary>
        /// 储值卡使用说明
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 储值卡开通协议
        /// </summary>
        public string Agreement { get; set; }

        public List<DepositRechargeModel> RechargeList { get; set; }

    }

    #endregion

    #region PayList
    public class DepositPayRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }


        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 20;

        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }


    public class DepositPayListResponse : ResponseModel<List<DepositPayListModel>>
    {
    }
    public class DepositPayListModel
    {

        public long ID { get; set; }
        public long MallID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }//  

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }

        public DateTime? PayTime { get; set; }// 可空    
        public DateTime? UpdateTime { get; set; }//   可空  

        /// <summary>
        /// 充值订单创建时间
        /// </summary>
        public DateTime? CreateTime { get; set; }//可空

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal PayMoney { get; set; }//    

        /// <summary>
        /// 储值卡余额
        /// </summary>
        public decimal Balance { get; set; }//    

        /// <summary>
        /// 状态
        /// </summary>
        public DepositPayStatus Status { get; set; }//    

        /// <summary>
        /// 充值方式
        /// </summary>
        public DepositPayType PayType { get; set; }//    

        /// <summary>
        /// 支付渠道
        /// </summary>
        public DepositPayChannel PayChannel { get; set; }//   

        /// <summary>
        /// 支付结束时间
        /// </summary>
        public DateTime? PayEndTime
        {
            get
            {
                if (this.Status == DepositPayStatus.WaitPay)
                {
                    if (this.CreateTime.HasValue)
                    {
                        return this.CreateTime.Value.AddMinutes(15);

                    }
                    return null;
                }
                else
                {
                    return null;
                }
            }
        }
    }

    #endregion

    #region StoredList
    /// <summary>
    /// 
    /// </summary>
    public class DepositStoredListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 卡号 
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string starttime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string endtime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class DepositStoredListResponse : ResponseModel<List<StoredListModel>>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class StoredListModel
    {
        /// <summary>
        /// 
        /// </summary>
        public string TXDATE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string AMOUNT { get; set; }
    }

    public class StoredList
    {
        public string code { get; set; }
        public string msg { get; set; }
        public List<StoredListModel> data { get; set; }
    }
    #endregion

    #region MemberInfo

    public class DepositUserInfoResponse : ResponseModel<DepositUserInfoModel>
    {
    }
    public class DepositUserInfoModel
    {
        //
        // 摘要:
        //     /// 卡号 （会员卡卡号） ///
        public string CardNo { get; set; }

        //
        // 摘要:
        //     /// 当前会员卡名称（等级） ///
        public string CardTitle { get; set; }

        //
        // 摘要:
        //     /// 待支付订单 ///
        public int WaitPayCount { get; set; } = 0;

        //
        // 摘要:
        //     /// 当前储值卡 余额 ///
        public decimal Aomunt { get; set; }

    }

    public class DepositMemberInfoResponse : ResponseModel<DepositMemberInfoModel>
    {
    }

    public class DepositMemberInfoModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        public long MallID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }//

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }//  

        /// <summary>
        /// 储值卡卡号
        /// </summary>
        //public string DepositNo { get; set; }//      

        /// <summary>
        /// 储值卡开通时间
        /// </summary>
        //public string OpenCardTime { get; set; }//  
        /// <summary>
        ///储值卡开通时间
        /// </summary>
        public DateTime? OpenCardTime { get; set; }

        /// <summary>
        /// 储值卡余额
        /// </summary>
        public decimal Balance { get; set; }//   

        /// <summary>
        /// 储值卡密码
        /// </summary>
        public string CardPwd { get; set; }//   

        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }//      

        /// <summary>
        /// 性别
        /// </summary>
        public GenderType? Gender { get; set; }//     

        /// <summary>
        /// 生日
        /// </summary>
        public string Birthday { get; set; }//  

        /// <summary>
        /// 城市地区
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// 城市代码
        /// </summary>
        public string CityCodes { get; set; }
        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }//     

        /// <summary>
        /// 推荐人姓名
        /// </summary>
        //public string Referrer { get; set; }//    

        /// <summary>
        /// 推荐人手机号
        /// </summary>
       //public string ReferrerNumber { get; set; }//

        /// <summary>
        /// 状态
        /// </summary>
        public int? Status { get; set; } = 1;//  

        /// <summary>
        /// 证件类型
        /// </summary>
        public string CertificateType { get; set; }//  

        /// <summary>
        /// 证件号码
        /// </summary>
        public string IdentificationNumber { get; set; }// 

        /// <summary>
        /// 推荐人编号
        /// </summary>
        public string RecommenderNo { get; set; }//

        /// <summary>
        /// 是否有子女 0：无，1：一个，2：两个 -1:未填写
        /// </summary>
        public int HadChild { get; set; } = -1;

        /// <summary>
        /// 子女数量
        /// </summary>
       // public string ChildrenNumber { get; set; }//     

        /// <summary>
        /// 子女信息
        /// </summary>
        public List<Child> Children { get; set; }
    }
    public class Child
    {
        /// <summary>
        /// 宝宝姓名
        /// </summary>
        public string CName { get; set; }//   

        /// <summary>
        /// 宝宝性别
        /// </summary>
        public GenderType CGender { get; set; }//   

        /// <summary>
        /// 宝宝生日
        /// </summary>
        public string CBirthday { get; set; }//   

        /// <summary>
        /// 宝宝就读学校
        /// </summary>
        public string CSchool { get; set; }//   
    }
    #endregion

    #region 
    public class AccountQueryInfo
    {
        public int code { get; set; }
        public string msg { get; set; }
        public List<MemberAomunt> data { get; set; }
    }
    public class MemberAomunt
    {
        public decimal AOMUNT { get; set; }
    }
    public class AccountSaleID
    {
        public string code { get; set; }
        public string msg { get; set; }
        public List<MemberSaleID> data { get; set; }
    }
    public class MemberSaleID
    {
        public string SALEID { get; set; }
    }

    public class VerificationCodeModel
    {
        public string code { get; set; }
        public string msg { get; set; }
        public VerificationCodeString data { get; set; }
    }

    public class VerificationCodeString
    {
        public string VerificationCode { get; set; }
    }

    public class GiftCardVerificationModel
    {
        public string code { get; set; }
        public string msg { get; set; }
        public string data { get; set; }
    }

    public class AccountRechargeModel
    {
        public string code { get; set; }
        public string msg { get; set; }
        public RechargeModel data { get; set; }
    }

    public class RechargeModel
    {
        /// <summary>
        /// 	储值卡余额
        /// </summary>
        public decimal BALANCEAMOUNT { get; set; }

    }


    public class DepositExpenseListResponse : ResponseModel<List<ExpenseModel>>
    {
    }
    public class ExpenseListModel
    {
        public string code { get; set; }
        public string msg { get; set; }
        public List<ExpenseModel> data { get; set; }
    }

    public class ExpenseModel
    {
        public string LEDGER_DATE { get; set; }
        public decimal AMOUNT { get; set; }
        public string STORECODE { get; set; }
        public string STORENAME { get; set; }
        public string YKSTORECODE { get; set; }
        public string YKSTORENAME { get; set; }
    }


    public class DepositPayModel
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
    }

    #endregion

    #region User Info 
    public class DepositMemberUserInfoModel
    {

        //
        // 摘要:
        //     /// 详细地址 ///
        public string Address { get; set; }
        //
        // 摘要:
        //     /// 生日 ///
        public string Birthday { get; set; }

        //
        // 摘要:
        //     /// 子女个数 ///
        public int? ChildrenCount { get; set; }

        //
        // 摘要:
        //     /// 性别 ///
        public GenderType Gender { get; set; }
        //
        // 摘要:
        //     /// 是否有子女 /// 0无，1有
        public int HasChildren { get; set; }

        //
        // 摘要:
        //     /// 身份证件号码 ///
        public string IDNum { get; set; }

        //
        // 摘要:
        //     /// 手机（登录账号） ///
        public string Mobile { get; set; }

        //
        // 摘要:
        //     /// 省市区域{"ProvinceID":1,"CityID":2,"DistrictsID":3,"Province":"省","City":"市","Districts":"区"}
        //     ///
        public string ProvincialAreas { get; set; }
        //
        // 摘要:
        //     /// 推荐人 ///
        public string Reference { get; set; }
        //
        // 摘要:
        //     /// 备用字段1 ///
        public string Remark1 { get; set; }
        //
        // 摘要:
        //     /// 备用字段10 ///
        public string Remark10 { get; set; }
        //
        // 摘要:
        //     /// 备用字段11 ///
        public string Remark11 { get; set; }
        //
        // 摘要:
        //     /// 备用字段12 ///
        public string Remark12 { get; set; }
        //
        // 摘要:
        //     /// 备用字段13 ///
        public string Remark13 { get; set; }
        //
        // 摘要:
        //     /// 备用字段14 ///
        public string Remark14 { get; set; }
        //
        // 摘要:
        //     /// 备用字段2 ///
        public string Remark2 { get; set; }
        //
        // 摘要:
        //     /// 备用字段3 ///
        public string Remark3 { get; set; }
        //
        // 摘要:
        //     /// 备用字段4 ///
        public string Remark4 { get; set; }
        //
        // 摘要:
        //     /// 备用字段5 ///
        public string Remark5 { get; set; }
        //
        // 摘要:
        //     /// 备用字段6 ///
        public string Remark6 { get; set; }
        //
        // 摘要:
        //     /// 备用字段7 ///
        public string Remark7 { get; set; }
        //
        // 摘要:
        //     /// 备用字段8 ///
        public string Remark8 { get; set; }
        //
        // 摘要:
        //     /// 备用字段9 ///
        public string Remark9 { get; set; }
        //
        // 摘要:
        //     /// 姓名 ///
        public string UserName { get; set; }
        //
        // 摘要:
        //     /// 更新时间 ///
        public DateTime? UpdateTime { get; set; }

    }

    public class DepositCityModel
    {
        //{ ProvinceID = cityCodes[0], CityID = cityCodes[1], DistrictsID = cityCodes[2], Province = citys[0], City = citys[1], Districts = citys[2]}
        public string ProvinceID { get; set; }
        public string CityID { get; set; }
        public string DistrictsID { get; set; }
        public string Province { get; set; }
        public string City { get; set; }
        public string Districts { get; set; }

    }


    #endregion

    #region coupon 电子券
    public class DepositCouponResponse : ResponseModel<List<DepositCouponModel>>
    {
    }
    public class DepositCouponModel
    {
        /// <summary>
        /// 电子券ID
        /// </summary>
        public string ElectronicVoucherID { get; set; }

        /// <summary>
        /// 电子券名称
        /// </summary>
        public string ElectronicVoucherName { get; set; }

        /// <summary>
        /// 券面值
        /// </summary>
        public string Amount { get; set; }

        /// <summary>
        /// 券余额
        /// </summary>
        public string BalanceAmount { get; set; }

        /// <summary>
        ///  生效日期
        /// </summary>
        public string EffectiveDate { get; set; }

        /// <summary>
        /// 失效日期
        /// </summary>
        public string ExpiryDate { get; set; }


    }

    public class DepositCouponSaleIDResponse : ResponseModel<List<DepositCouponSaleIDModel>>
    {
    }
    public class DepositCouponSaleIDModel
    {
        /// <summary>
        /// 
        /// </summary>
        public string SaleID { get; set; }

    }

    #endregion

    #region 红包
    public class DepositRedEnvelopeResponse : ResponseModel<List<DepositRedEnvelopeModel>>
    {
    }
    public class DepositRedEnvelopeModel
    {
        /// <summary>
        /// 状态(00：未领取，01：已领取，02：退款中，03：已退款)
        /// </summary>
        public string Status { get; set; }

    }

    #endregion


    #region 储值卡核销

    public class GetMyCouponsRequest : BaseMallIdRequest
    {
        public long ShopID { get; set; }

    }
    public class CouponOrderRequest : BaseMallIdRequest
    {
        public long ID { get; set; }
        public string VCode { get; set; }

        public string CouponRuleNo { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
        public string CouponName { get; set; }
        public long ShopID { get; set; }
        public string ShopName { get; set; }
        public string Pwd { get; set; }
        public decimal Amount { get; set; }
        public decimal DiscountAmount { get; set; }
        public int PageSize { get; set; } = 10;
        public int PageIndex { get; set; } = 1;
        public decimal PayAmount { get; set; }
    }
    public class CouponOrderModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal DiscountAmount { get; set; }
        public decimal PayAmount { get; set; }

        public long ShopID { get; set; }
        public string ShopLogo { get; set; }
        public string ShopName { get; set; }

        public DepositCouponOrderStatus OrderStatus { get; set; }
        public string CouponRuleNo { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
        public string CouponName { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }


    #endregion

    #region Exchange Config
    public class DepositExchangeConfigResponse : ResponseModel<DepositExchangeConfigModel>
    {
    }
    public class DepositExchangeConfigModel
    {

        public long ID { get; set; }

        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }


        /// <summary>
        /// 兑换比例 (eg:1积分=5元)
        /// </summary>
        public decimal BonusExchange { get; set; }

        /// <summary>
        /// 兑换比例 积分值
        /// </summary>
        public int Bonus { get; set; }

        /// <summary>
        /// 兑换比例 金额值
        /// </summary>
        public int Amount { get; set; }


        /// <summary>
        /// 兑换规则说明
        /// </summary>
        public string BonusExchangeDes { get; set; }
        /// <summary>
        /// 生效开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 生效结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

    }

    #endregion
}
