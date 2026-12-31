using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 商场Face实体
    /// </summary>
    public class MallFaceCModel
    {
        public long UserID { get; set; }
    }

    public class GetUserIDByFaceResponse : ResponseModel<MallFaceCModel>
    {

    }

    public class GetUserIDByFaceRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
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
    }

    public class BindUserFaceByMobileResponse : ResponseModel<MallFaceCModel>
    {

    }

    public class BindUserFaceByMobileRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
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
        /// 人脸识别的而外信息
        /// </summary>
        //public Extend Extend { get; set; }
    }
    /// <summary>
    /// 人脸识别的而外信息
    /// </summary>
    public class Extend
    {
        /// <summary>
        /// 年龄
        /// </summary>
        public int Age { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public int Gender { get; set; }
    }

    public class GetMallFaceDModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 基准FaceID
        /// </summary>

        public string BaseFaceID { get; set; }
        /// <summary>
        /// 基准厂商ID
        /// </summary>
        public FaceVendorType BaseVendorID { get; set; }
    }

    public class GetMallFaceRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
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
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 年龄
        /// </summary>
        public int? Age { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public GenderType? Gender { get; set; }
    }

    public class GetUserIDByFaceIDRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// FaceID(厂商对该人脸的唯一编号)
        /// </summary>
        public string FaceID { get; set; }
        /// <summary>
        /// 供应商编号
        /// </summary>
        public FaceVendorType VendorID { get; set; }
    }

    public class GetUserIDByFaceIDResponse : ResponseModel<MallFaceCModel>
    {

    }

    /// <summary>
    /// 基准人脸
    /// </summary>
    public class MallBaseFaceModel
    {
        /// <summary>
        ///// 商场id
        ///// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户UID[为0表示未绑定猫酷用户]
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 商场基准FaceID
        /// </summary>
        public string BaseFaceID { get; set; }
    }
    /// <summary>
    /// 人脸厂商
    /// </summary>
    public class MallFaceModel
    {
        /// <summary>
        ///// 商场id
        ///// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场基准FaceID
        /// </summary>
        public string BaseFaceID { get; set; }
        /// <summary>
        /// 厂商ID
        /// </summary>
        public FaceVendorType VendorID { get; set; }
        /// <summary>
        /// FaceID
        /// </summary>
        public string FaceID { get; set; }
        /// <summary>
        /// Face图片
        /// </summary>
        public string FaceImg { get; set; }
        /// <summary>
        /// 年龄
        /// </summary>
        public int? Age { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public GenderType? Gender { get; set; }
    }
    /// <summary>
    /// 获取人脸实体
    /// </summary>
    public class GetMallBaseFaceCModel
    {
        /// <summary>
        /// 是否有绑定人脸
        /// </summary>
        public bool IsBindingFace { get; set; }
        /// <summary>
        /// 基准人脸信息
        /// </summary>
        public MallBaseFaceModel MallBaseFace { get; set; }
        /// <summary>
        /// 人脸厂商信息
        /// </summary>
        public List<MallFaceModel> MallFaceList { get; set; }
    }

    public class GetMallFaceByUserIDRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }

    public class GetMallFaceByUserIDResponse : ResponseModel<GetMallBaseFaceCModel>
    {

    }
}
