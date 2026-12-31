using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{

    public class UploadImgGetWxMediaIdResponse : ResponseModel<UploadImgGetWxMediaIdModel>
    {

    }

    public class UploadImgGetWxMediaIdModel
    {
        /// <summary>
        /// 媒体文件标识 Id
        /// </summary>
        public string MediaId { get; set; }
    }
}