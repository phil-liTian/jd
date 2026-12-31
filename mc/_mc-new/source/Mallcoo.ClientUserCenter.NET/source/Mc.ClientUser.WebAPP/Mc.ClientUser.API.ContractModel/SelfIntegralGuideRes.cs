using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    /// <summary>
    /// 积分指南全局设置
    /// </summary>
    public class SelfIntegralGuideRes
    {
        /// <summary>
        /// 积分指南内容
        /// </summary>
        public string BonusGuide { get; set; }
        /// <summary>
        /// 拍照积分
        /// </summary>
        public bool IsPhotoBonus { get; set; }
        /// <summary>
        /// 扫码积分
        /// </summary>
        public bool IsScanBonus { get; set; }
        /// <summary>
        /// 自助积分页提示文案
        /// </summary>
        public string ConsumeDesc { get; set; }
        /// <summary>
        ///   xx 天可兑现积分
        /// </summary>
        public int ConsumeDay { get; set; }

        /// <summary>
        /// 引导文案
        /// </summary>
        public string GuideCopy { get; set; }
        /// <summary>
        /// 用户上传时是否填写资料
        /// </summary>
        public bool IsUserInfo { get; set; }
        /// <summary>
        /// 是否上传多张图片
        /// </summary>
        public bool IsManyPhoto { get; set; }
        /// <summary>
        /// 是否支持自动审核
        /// </summary>
        public bool IsAutoReceiptDiscern { get; set; }
        /// <summary>
        /// 是否支持小票识别
        /// </summary>
        public bool IsOpenInvoiceDiscern { get; set; }
    }
}
