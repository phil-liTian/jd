using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    /// 生成发券二维码出参
    /// </summary>
    public class GenerateCouponQRModel
    {
        /// <summary>
        /// 冻结表ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 微信带参二维码唯一ID
        /// </summary>
        public string QrID { get; set; }

        /// <summary>
        /// 微信带参二维码内容
        /// </summary>
        public string QrString { get; set; }

        /// <summary>
        /// 长效二维码有效期
        /// </summary>
        public DateTime QrCodeValidity { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 选择的券记录
        /// </summary>
        public List<GenerateCouponQREntity> CouponRecordList { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public GenerateCouponQRModel()
        {
            CouponRecordList = new List<GenerateCouponQREntity>();
        }
    }
}
