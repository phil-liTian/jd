using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.YDYun;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    public class ADConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 轮播图模块编码
        /// </summary>
        public string Code { get; set; }
    }

    public class ADConfigResponse : ResponseModel<List<ADConfigModel>>
    {

    }

    public class ADConfigModel
    {

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 模块Code
        /// </summary>
        public string FuncCode { get; set; }

        /// <summary>
        /// 模块名称
        /// </summary>
        public string FuncName { get; set; }

        /// <summary>
        /// 图片链接
        /// </summary>
        public string ImageUrl { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        public string JumpUrl { get; set; }
        /// <summary>
        /// 系统功能组件-功能名
        /// </summary>
        public string JumpUrlTitle { get; set; }
        /// <summary>
        /// 系统功能组件-res
        /// </summary>
        public string JumpUrlRes { get; set; }
        /// <summary>
        /// 小程序ID
        /// </summary>
        public string WeAppAppId { get; set; }
        /// <summary>
        /// 小程序path
        /// </summary>
        public string WeAppPath { get; set; }
        /// <summary>
        /// 小程序extraData
        /// </summary>
        public string WeAppExtraData { get; set; }

    }



}
