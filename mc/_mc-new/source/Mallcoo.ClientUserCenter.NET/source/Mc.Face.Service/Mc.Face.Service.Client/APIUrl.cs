using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Face.Service.Client
{
    internal class APIUrl
    {
        /// <summary>
        /// 通过人脸获取用户信息
        /// </summary>
        /// <returns></returns>
        internal const string GetUserIDByFace = "MallFace/GetUserIDByFace";
        /// <summary>
        /// 根据手机号绑定人脸与用户关系
        /// </summary>
        /// <returns></returns>
        internal const string BindUserFaceByMobile = "MallFace/BindUserFaceByMobile";
        /// <summary>
        /// 通过人脸ID(FaceID)获取用户信息
        /// </summary>
        /// <returns></returns>
        internal const string GetUserIDByFaceID = "MallFace/GetUserIDByFaceID";
        /// <summary>
        /// 通过UserID获取商场人脸信息
        /// </summary>
        /// <returns></returns>
        internal const string GetMallFaceByUserID = "MallFace/GetMallFaceByUserID";
    }
}
