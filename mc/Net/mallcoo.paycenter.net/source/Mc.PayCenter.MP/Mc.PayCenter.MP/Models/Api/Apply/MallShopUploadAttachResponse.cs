using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 上传附件返回参数
    /// </summary>
    public class MallShopUploadAttachResponse : ResponseModel<MallShopUploadAttachModel>
    {

    }


    public class MallShopUploadAttachModel
    {
        /// <summary>
        /// 文件标识 Id
        /// </summary>
        public string Id { get; set; }
    }
}