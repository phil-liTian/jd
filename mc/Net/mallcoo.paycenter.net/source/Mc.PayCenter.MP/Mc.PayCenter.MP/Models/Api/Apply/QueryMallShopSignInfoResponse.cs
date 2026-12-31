using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 查询商户签约信息返回参数
    /// </summary>
    public class ChannelShopSignInfoResponse:ResponseModel<ChannelSignInfoModel>
    {

    }

    /// <summary>
    /// 渠道签约信息返回模板
    /// </summary>
    public class ChannelSignInfoModel
    {
        /// <summary>
        /// 签约信息
        /// </summary>
        public string SignInfo { get; set; }
        /// <summary>
        /// 进件渠道（已废弃）
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }
    }



    /// <summary>
    /// 京东白条签约信息模板
    /// </summary>
    public class JdAShopSignInfoModel
    {
        /// <summary>
        /// 白条签约密码		 
        /// </summary>
        public string Pwd { get; set; }

        /// <summary>
        /// 白条签约账号
        /// </summary>
        public string  Account { get; set; }

        /// <summary>
        /// 签约地址		 
        /// </summary>
        public string SignUrl { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string MerchantName { get; set; }

        /// <summary>
        /// 超级管理员姓名		 
        /// </summary>
        public string ContactName { get; set; }

        /// <summary>
        /// 经营者/法定代表人姓名
        /// </summary>
        public string LegalPerson { get; set; }
    }


    /// <summary>
    /// 京东合利宝签约信息模板
    /// </summary>
    public class JdAHeLiShopSignInfoModel
    {

        /// <summary>
        /// 商户名称
        /// </summary>
        public string MerchantName { get; set; }

        /// <summary>
        /// 超级管理员姓名		 
        /// </summary>
        public string ContactName { get; set; }

        /// <summary>
        /// 经营者/法定代表人姓名
        /// </summary>
        public string LegalPerson { get; set; }

        /// <summary>
        /// 合利宝签约地址
        /// </summary>
        public string ActionUrl { get; set; }
        /// <summary>
        /// 请求接口
        /// </summary>
        public string InterfaceName { get; set; }
        /// <summary>
        /// 渠道商编
        /// </summary>
        public string MerchantNo { get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 手机
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 请求流水号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 法人身份证号
        /// </summary>
        public string IDCard { get; set; }
        /// <summary>
        /// 回调地址
        /// </summary>
        public string CallBackUrl { get; set; }
        /// <summary>
        /// 数据体
        /// </summary>
        public string Body { get; set; }
        /// <summary>
        /// 签名数据
        /// </summary>
        public string Sign { get; set; }   
    }

    /// <summary>
    /// 微信签约模板
    /// </summary>
    public class WxShopSignInfoModel
    {

        /// <summary>
        /// 商户名称
        /// </summary>
        public string MerchantName { get; set; }

        /// <summary>
        /// 微信商户状态
        /// </summary>
        public MerchantState WxMerchantState { get; set; }

        /// <summary>
        /// 超级管理员姓名		 
        /// </summary>
        public string ContactName { get; set; }

        /// <summary>
        /// 主体类型
        /// </summary>
        public string OrganizationType { get; set; }
        /// <summary>
        /// 签约地址		 
        /// </summary>
        public string SignUrl { get; set; }
    }
}