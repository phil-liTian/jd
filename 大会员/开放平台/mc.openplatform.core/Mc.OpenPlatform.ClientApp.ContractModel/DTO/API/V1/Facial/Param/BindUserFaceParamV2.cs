using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Facial.Param
{
    /// <summary>
    /// BindUserFaceParam
    /// </summary>
    public class BindUserFaceParamV2
    {
        //
        // 摘要:
        //     类型（1:绑定|2:解绑）
        public int Type { get; set; }
        //
        // 摘要:
        //     FaceID(厂商对该人脸的唯一编号)
        public string FaceID { get; set; }
        //
        // 摘要:
        //     人脸图片
        public string FaceImg { get; set; }
        //
        // 摘要:
        //     供应商编号
        public int? VendorID { get; set; }
        //
        // 摘要:
        //     用户手机号
        public string Mobile { get; set; }
        //
        // 摘要:
        //     用户信息
        public string UserInfo { get; set; }
    }
}
