using System;
using System.Collections.Generic;

namespace Mc.ClientUser.Service.Client;

/// <summary>
/// [获取应用详细信息接口]返回结果
/// </summary>
public class GetSecretInfoAppByAppIdModel
{
    /// <summary>
    /// 开发者ID
    /// </summary>
    public long DevID { get; set; }

    /// <summary>
    /// 开发者名称
    /// </summary>
    public string DIName { get; set; }

    /// <summary>
    /// 应用ID
    /// </summary>
    public string APPID { get; set; }

    /// <summary>
    /// 是否基础应用类型
    /// </summary>
    public bool IsBaseType { get; set; }

    /// <summary>
    /// 应用类型ID
    /// </summary>
    public long AppTypeID { get; set; }

    /// <summary>
    /// 应用名称
    /// </summary>
    public string WAName { get; set; }

    /// <summary>
    /// 应用Logo
    /// </summary>
    public string Logo { get; set; }

    /// <summary>
    /// 应用简介
    /// </summary>
    public string Desc { get; set; }

    /// <summary>
    /// 商场ID
    /// </summary>
    public long MallID { get; set; }

    /// <summary>
    /// 商场名称
    /// </summary>
    public string MallName { get; set; }

    /// <summary>
    /// 集团ID
    /// </summary>
    public long MallGroupID { get; set; }

    /// <summary>
    /// 集团名称
    /// </summary>
    public string MallGroupName { get; set; }

    /// <summary>
    /// 商场权限
    /// </summary>
    public List<long> MallIDList { get; set; }

    /// <summary>
    /// 应用所属类型
    /// </summary>
    public int? OrgType { get; set; }

    /// <summary>
    /// 是否永久有效
    /// </summary>
    public bool IsPerpetual { get; set; }

    /// <summary>
    /// 应用有效开始时间[IsPerpetual等于false时有效]
    /// </summary>
    public DateTime BeginTime { get; set; }

    /// <summary>
    /// 应用有效结束时间[IsPerpetual等于false时有效]
    /// </summary>
    public DateTime EndTime { get; set; }

    /// <summary>
    /// 应用密钥集合
    /// </summary>
    public List<APPKey_App> KeyList { get; set; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public GetSecretInfoAppByAppIdModel()
    {
        KeyList = new List<APPKey_App>();
        MallIDList = new List<long>();
    }
    
    /// <summary>
    /// 应用密钥实体[应用后台分页查询接口专用]
    /// </summary>
    public class APPKey_App
    {
        /// <summary>
        /// 私钥
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// 应用ID集合
        /// </summary>
        public List<string> AppIDList { get; set; }

        /// <summary>
        /// 公钥
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// 是否为临时有效
        /// </summary>
        public bool IsTemporary { get; set; }

        /// <summary>
        /// 失效时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 废除人ID
        /// </summary>
        public long AnnulID { get; set; }

        /// <summary>
        /// 废除人
        /// </summary>
        public string AnnulName { get; set; }

        /// <summary>
        /// 废除时间
        /// </summary>
        public DateTime AnnulTime { get; set; }
    }
}