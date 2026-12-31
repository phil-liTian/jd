using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Face
{
    public class MQFaceBinduserFaceRequest : RequestModel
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
        public int VendorID { get; set; }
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
        public int BaseVendorID { get; set; }
    }
}
