using ShoppingMall.CMS.BusinessModel.ExcelModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 批量下单导入记录 导出
    /// </summary>
    public class BatchOrderImportExcelModel : ExcelModelBase
    {
        /// <summary>
        /// 导入批次号
        /// </summary>
        [ExcelCol("导入批次")]
        public string BatchNo { get; set; }

        /// <summary>
        /// 酒体
        /// </summary>
        [ExcelCol("酒体")]
        public string WineBody { get; set; }

        /// <summary>
        /// 风味
        /// </summary>
        [ExcelCol("风味")]
        public string Relish { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        [ExcelCol("数量（瓶）")]
        public int Quantity { get; set; }

        /// <summary>
        /// 定制酒标
        /// </summary>
        [ExcelCol("酒标名称")]
        public string WineLabel { get; set; }

        /// <summary>
        /// 酒标背景
        /// </summary>
        [ExcelCol("酒标背景名称")]
        public string WineLabelBack { get; set; }

        /// <summary>
        /// 私定人名称
        /// </summary>
        [ExcelCol("私定人名称")]
        public string WishTitle { get; set; }

        /// <summary>
        /// 寄语内容
        /// </summary>
        [ExcelCol("寄语")]
        public string WishContent { get; set; }


        /// <summary>
        /// 收货人
        /// </summary>
        [ExcelCol("收货人")]
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        [ExcelCol("收货人电话")]
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        [ExcelCol("收货地址")]
        public string ReceiveAddress { get; set; }
        /// <summary>
        /// 导入状态
        /// </summary>
        [ExcelCol("导入状态")]
        public string ImportStatusDesc { get; set; }

        /// <summary>
        /// 生成定制单批次
        /// </summary>
        [ExcelCol("生成定制单批次")]
        public string CreateBatchNo { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [ExcelCol("生成时间")]
        public string CreateTime { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [ExcelCol("生成人")]
        public string Creator { get; set; }


        /// <summary>
        /// 预览链接
        /// </summary>
        [ExcelCol("预览链接")]
        public string LinkUrl { get; set; }
    }
}
