using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.CacheEntity
{
    /// <summary>
    /// 发票配置
    /// </summary>
    public class InvoiceConfig_CE
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 开票业务
        /// </summary>
        public int BusinessType { get; set; }

        /// <summary>
        /// 开票平台
        /// </summary>
        public int Platform { get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Secret { get; set; }

        /// <summary>
        /// 盐值
        /// </summary>
        public string SaltValue { get; set; }

        /// <summary>
        /// 开发者AppKey
        /// </summary>
        public string DevAppKey { get; set; }

        /// <summary>
        /// 开发者AppSecret
        /// </summary>
        public string DevAppSecret { get; set; }

        /// <summary>
        /// 销方纳税人名称
        /// </summary>
        public string SalesTaxName { get; set; }

        /// <summary>
        /// 销方纳税人识别号
        /// </summary>
        public string SalesTaxNo { get; set; }

        /// <summary>
        /// 最大开票金额（元）
        /// </summary>
        public double MaxInvoiceAmount { get; set; }

        #region 开票企业信息
        /// <summary>
        /// 联系人/开票人
        /// </summary>
        public string LinkMan { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string LinkMobile { get; set; }

        /// <summary>
        /// 企业经营地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 银行账号
        /// </summary>
        public string BankNo { get; set; }

        /// <summary>
        /// 设备编号(税空盒子专用)
        /// </summary>
        public string DeviceNo { get; set; }

        /// <summary>
        /// 开票人姓名
        /// </summary>
        public string KprName { get; set; }

        /// <summary>
        /// 收款人姓名
        /// </summary>
        public string SkrName { get; set; }

        /// <summary>
        /// 复核人姓名
        /// </summary>
        public string FhrName { get; set; }
        #endregion

        #region 限制开票时间 2019-05-13
        /// <summary>
        /// 是否开启开票时间限制
        /// </summary>
        public bool IsTimeLimited { get; set; }
        /// <summary>
        /// 类型 1：仅开具交易时间{}天内的订单发票
        /// 2：仅开具上月{}号之后的订单发票
        /// </summary>
        public int? TimeLimitedType { get; set; }
        /// <summary>
        /// 具体值
        /// </summary>
        public int? TimeLimitedValue { get; set; }
        #endregion

        /// <summary>
        /// 税控
        /// </summary>
        public int TaxControlType { get; set; }

        /// <summary>
        /// 税控URL
        /// </summary>
        public string TaxControlUrl { get; set; }

        /// <summary>
        /// 开票备注
        /// </summary>
        public string InvoiceDesc { get; set; }

        /// <summary>
        /// 业务编号
        /// </summary>
        public string Busnumber { get; set; }
        /// <summary>
        /// 设备类型
        /// </summary>
        public string InvoiceDeviceType { get; set; }
        /// <summary>
        /// 发票种类编码
        /// </summary>
        public string InvoiceTypeCode { get; set; }
        /// <summary>
        /// 是否使用优惠政策
        /// </summary>
        public string PreferentialMark { get; set; }
        /// <summary>
        /// 税控盘编号
        /// </summary>
        public string TaxDiskNo { get; set; }
        /// <summary>
        /// 开票点编码
        /// </summary>
        public string InvoiceTerminalCode { get; set; }

        /// <summary>
        /// 是否开启备注
        /// </summary>
        public bool OpenRemark { get; set; } = false;
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 税收分类编码版本号
        /// </summary>
        public string TaxVersion { get; set; }
        /// <summary>
        /// 组织机构编码
        /// </summary>
        public string OrgCode { get; set; }

        /// <summary>
        /// 发票类型
        /// </summary>
        public List<int> InvoicingTypes { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="businessType"></param>
        /// <param name="busnumber"></param>
        /// <returns></returns>
        public static string GetKey(long mallID, int businessType, string busnumber = "")
        {
            return string.Format("{0}{1}{2}{3}", Util.Prefix_InvoiceConfig, mallID, businessType, busnumber);
        }
    }
}
