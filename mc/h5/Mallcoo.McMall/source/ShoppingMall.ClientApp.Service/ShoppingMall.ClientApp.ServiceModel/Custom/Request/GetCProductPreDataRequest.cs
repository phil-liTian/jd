using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取商品预览数据
    /// </summary>
    public class GetCProductPreDataRequest: RequestModel
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>

        public long ProductID { get; set; }

        /// <summary>
        /// 选择属性1 属性值Id
        /// </summary>
        public long Property1ValueID { get; set; }

        // /// <summary>
        /// 选择属性2 属性值Id
        /// </summary>
        public long Property2ValueID { get; set; }

        /// <summary>
        /// 属性值ID
        /// </summary>
        public string PropertyValueIds
        {
            get => $"{Property1ValueID},{Property2ValueID}";
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Contains(","))
                {
                    Property1ValueID = long.Parse(value.Split(',')[0]);
                    Property2ValueID = long.Parse(value.Split(',')[1]);
                }
            }
        }

        /// <summary>
        /// 酒标Id
        /// </summary>
        public long WineLabelId { get; set; }

        /// <summary>
        /// 酒标背景Id
        /// </summary>
        public long WineLabelBackId { get; set; }

        /// <summary>
        /// 寄语配置Id
        /// </summary>
        public long WineWishId { get; set; }

        /// <summary>
        /// 是否是自用提货
        /// </summary>
        public bool SelfBuy { get; set; }

        /// <summary>
        /// 主题Id
        /// </summary>
        public long TitleConfigID { get; set; }

        public bool CheckParam() {
            var checkList = new List<long>
            {
                this.WineLabelBackId,this.WineLabelId,this.ProductID,this.ActID,
                this.Property2ValueID,this.Property2ValueID,this.MallID
            };
            return checkList.IndexOf(0L) >= 0;
        }

        /// <summary>
        /// 是否是修改 修改不做校验
        /// </summary>
        public bool IsEdit { get; set; }

    }
}
