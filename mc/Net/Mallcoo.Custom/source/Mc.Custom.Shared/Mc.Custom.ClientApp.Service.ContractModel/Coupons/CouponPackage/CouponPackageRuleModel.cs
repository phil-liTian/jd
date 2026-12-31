using Mc.Coupon.API.ClientCode;
using Mc.Custom.Enum.Coupons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponPackage
{
    public class CouponPackageRuleModel
    {
        /// <summary>
        /// 礼包ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 礼包名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 当前券包是否可以购买 1:可购买 2：已售罄
        /// </summary>
        public PackageRuleStatus RuleStatus { get; set; }
        public string RuleStatusName => RuleStatus.GetDesc();

        /// <summary>
        /// 价格
        /// </summary>
        public string Price { get; set; }

        /// <summary>
        /// 套餐包
        /// </summary>
        public List<PackageModel> Packages { get; set; }
    }

    public class PackageModel
    {
        /// <summary>
        /// 礼包ID
        /// </summary>
        public string PackageID { get; set; }

        /// <summary>
        /// 礼包名称
        /// </summary>
        public string PackageName { get; set; }

        /// <summary>
        /// 个数(从指定可选券中选择的券的个数)
        /// </summary>
        public int Num { get; set; }

        /// <summary>
        /// 可选券
        /// </summary>
        public List<CPPutInCouponModel> PutInCoupons { get; set; }

        /// <summary>
        /// 券选择种类（默认全部选择） 1：单选券 2：多选券 3：全选券
        /// </summary>
        public NumType NumType { get; set; } = NumType.All;

        /// <summary>
        /// 券选择种类 名称
        /// </summary>
        public string NumTypeName => NumType.GetDesc();

        /// <summary>
        /// 当前券包是否可以购买
        /// </summary>
        public bool CanBuy { get; set; }
    }

    public class CPPutInCouponModel
    {
        /// <summary>
        /// 券规则ID
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public string VoucherTypeName { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public int VoucherType { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string VorcherName { get; set; }

        /// <summary>
        /// 当前剩余量
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 券领取状态 1:未领完 2：已领完
        /// </summary> 
        public TakeStatus CouponStatus { get; set; }

        /// <summary>
        /// 券领取状态
        /// </summary>
        public string CouponStatusName => CouponStatus.GetDesc();

        /// <summary>
        /// 券发放数量
        /// </summary>
        public int CountPerTimes { get; set; } = 1;

        /// <summary>
        /// 是否选中(默认false)
        /// </summary>
        public bool IsSelected { get; set; } = false;

    }
}
