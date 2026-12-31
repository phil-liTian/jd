using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model
{
    /// <summary>
    /// 积分变更事件
    /// </summary>
    public class MQBindUserFace
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// FaceID(厂商对该人脸的唯一编号)
        /// </summary>
        public string FaceID { get; set; }
        /// <summary>
        /// 人脸图片
        /// </summary>
        public string FaceImg { get; set; }
        /// <summary>
        /// 供应商编号
        /// </summary>
        public FaceVendorType? VendorID { get; set; }
        /// <summary>
        /// 类型（1:绑定|2:解绑）
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户信息
        /// </summary>
        public string UserInfo { get; set; }
        /// <summary>
        /// 处理结果 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 基准FaceID
        /// </summary>
        public string BaseFaceID { get; set; }
        /// <summary>
        /// 基准厂商ID
        /// </summary>
        public FaceVendorType BaseVendorID { get; set; }
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
