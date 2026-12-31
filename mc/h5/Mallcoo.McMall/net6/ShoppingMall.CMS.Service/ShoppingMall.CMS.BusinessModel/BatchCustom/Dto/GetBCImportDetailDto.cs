using ShoppingMall.Enum.BatchCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Dto
{
    /// <summary>
    /// 批量定制导入明细
    /// </summary>
    public class GetBCImportDetailDto
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 酒体
        /// </summary>
        public string WineBody { get; set; }
        
        /// <summary>
        /// 风味
        /// </summary>
        public string Relish { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 定制酒标ID
        /// </summary>
        public long WineLabelID { get; set; }
        /// <summary>
        /// 定制酒标
        /// </summary>
        public string WineLabel { get; set; }

        /// <summary>
        /// 酒标背景ID
        /// </summary>
        public long WineLabelBackID { get; set; }
        /// <summary>
        /// 酒标背景
        /// </summary>
        public string WineLabelBack { get; set; }

        /// <summary>
        /// 私定人名称
        /// </summary>
        public string WishTitle { get; set; }

        /// <summary>
        /// 寄语内容
        /// </summary>
        public string WishContent { get; set; }


        /// <summary>
        /// 私定人名称合成图
        /// </summary>
        public string WishTitleImg { get; set; }

        /// <summary>
        /// 寄语内容合成图
        /// </summary>
        public string WishContentImg { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 所属省id
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市ID
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区ID
        /// </summary>
        public int DistrictID { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        /// <summary>
        /// 导入状态
        /// </summary>
        public BCImportStatus ImportStatus { get; set; }

        /// <summary>
        /// 导入状态
        /// </summary>
        public string ImportStatusDesc { get; set; }

        /// <summary>
        /// 记录唯一码
        /// </summary>
        public string UniqueCode { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string BatchNo { get; set; }

        /// <summary>
        /// 生成定制单批次号
        /// </summary>
        public string CreateBatchNo { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
    }
}
