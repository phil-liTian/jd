using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Response.Product
{
    /// <summary>
    /// 获取商品基础信息接口 回参DTO
    /// </summary>
    public class GetPrdBaseInfoResponse : RMIS_BasePageResponseModel
    {
        public List<GetPrdBaseInfo_Model> ReturnObject { get; set; }

        public GetPrdBaseInfoResponse()
        {
            this.ReturnObject = new List<GetPrdBaseInfo_Model>();
        }
    }

    public class GetPrdBaseInfo_Model
    {
        /// <summary>
        /// 商品编码
        /// </summary>
        public string c_gcode { get; set; }

        /// <summary>
        /// 条码
        /// </summary>
        public string c_barcode { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string c_name { get; set; }

        /// <summary>
        /// 规格
        /// </summary>
        public string c_model { get; set; }

        /// <summary>
        /// 基本单位
        /// </summary>
        public string c_basic_unit { get; set; }

        /// <summary>
        /// 图片guid
        /// </summary>
        public string c_picture { get; set; }

        /// <summary>
        /// 零售价格
        /// </summary>
        public string c_price { get; set; }

        /// <summary>
        /// 状态：1、初始信息 2、试销期 3、正常流转 4、暂停进货 5、作废 =〉tb_syscfg[商品状态]
        /// </summary>
        public string c_status { get; set; }

        /// <summary>
        /// 销售状态：正常销售、暂停销售
        /// </summary>
        public string c_sale_status { get; set; }

        /// <summary>
        /// 品牌
        /// </summary>
        public string c_brand { get; set; }

        /// <summary>
        /// 商品类型
        /// </summary>
        public string c_type { get; set; }

        /// <summary>
        /// 协商后此字段代替货号
        /// </summary>
        public decimal c_depth { get; set; }

        /// <summary>
        /// 税率，例：13。默认单位为“%”
        /// </summary>
        public string c_tax_rate { get; set; }

        /// <summary>
        /// 税务编号，例：107022306
        /// </summary>
        public string c_gds_tax_code { get; set; }

        #region 猫酷返回字段

        public bool isImported { get; set; }

        #endregion


    }
}
