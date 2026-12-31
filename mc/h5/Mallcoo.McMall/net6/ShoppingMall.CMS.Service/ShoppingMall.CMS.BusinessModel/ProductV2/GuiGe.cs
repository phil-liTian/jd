using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class GuiGe
    {
        public string select { get; set; } 

        public long selectID { get; set; }

        public List<GuiGeItem> option { get; set; }

        public GuiGe()
        {
            this.option = new List<GuiGeItem>();
        }
    }

    public class GuiGeItem
    {
        public long id { get; set; }

        public string name { get; set; }

        public string img { get; set; }
    }


    public class GuiGeData
    {
        public string option1 { get; set; }

        public long option1ID { get; set; }

        public string option2 { get; set; }

        public long option2ID { get; set; }

        public string option3 { get; set; }

        public long option3ID { get; set; }

        public string code { get; set; }

        public decimal? marketPrice { get; set; }

        public decimal? costPrice { get; set; }

        public decimal? sumPrice { get; set; }

        public decimal? price { get; set; }

        public decimal? point { get; set; }

        public int? stock { get; set; }

        /// <summary>
        /// 是否为默认的规格
        /// </summary>
        public bool isDefault { get; set; }

        /// <summary>
        /// 是否销售
        /// </summary>
        public bool isSale { get; set; }

        #region 猫酷券相关
        
        /// <summary>
        /// 规格关联券信息
        /// </summary>
        public List<GuigeCouponData> guigeCouponDatas { get; set; }

        /// <summary>
        /// 过期自动退
        /// </summary>
        public bool expireAutoRefund { get; set; }

        /// <summary>
        /// 随意退
        /// </summary>
        public bool anyRefund { get; set; }

        #endregion

        public GuiGeData()
        {
            guigeCouponDatas = new List<GuigeCouponData>();
        }

        public string GetOption()
        {
            var a = new List<string>() { option1, option2, option3 };
            a.RemoveAll(r => r == "" || r == null);
            return string.Join(",", a);
        }

        public string GetOptionIds()
        {
            var a = new List<string>();

            if (string.IsNullOrEmpty(option1) == false)
            {
                a.Add(option1ID.ToString());
            }

            if (string.IsNullOrEmpty(option2) == false)
            {
                a.Add(option2ID.ToString());
            }

            if (string.IsNullOrEmpty(option3) == false)
            {
                a.Add(option3ID.ToString());
            }


            return string.Join(",", a);
        }
    }

    public class GuigeCouponData
    {
        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券种类名称
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 券种类
        /// </summary>
        public Mc.CouponCenter.Enum.CardVoucherType Type { get; set; } 
        
        /// <summary>
        /// 券编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券库存
        /// </summary>
        public long StoreOverCount { get; set; }

        /// <summary>
        /// 发放方
        /// </summary>
        public string Provide { get; set; }

        /// <summary>
        /// 发放方商户列表
        /// </summary>
        public string ProvideShopList { get; set; }

        /// <summary>
        /// 是否支持口令核销
        /// </summary>
        public bool IsSupportPassword { get; set; }

        /// <summary>
        /// 是否为第三方券
        /// </summary>
        public bool IsThirdVCode { get; set; }

        /// <summary>
        /// 有效期描述
        /// </summary>
        public string YXQ { get; set; }
        
    }
}
