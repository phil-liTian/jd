using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class CinemaModel
    {
        /// <summary>
        /// sid|商户ID
        /// </summary>
        public long sid { get; set; }
        /// <summary>
        /// sn|名称
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// logo
        /// </summary>
        public string logo { get; set; }
        /// <summary>
        /// 店铺大图
        /// </summary>
        public string photo { get; set; }
        /// <summary>
        /// bid|街区
        /// </summary>
        public string bid { get; set; }
        /// <summary>
        /// bn|街区名称
        /// </summary>
        public string bn { get; set; }
        /// <summary>
        /// fid|楼层id
        /// </summary>
        public int fid { get; set; }
        /// <summary>
        /// fn|楼层名称
        /// </summary>
        public string fn { get; set; }
        /// <summary>
        /// dn|门牌号
        /// </summary>
        public string dn { get; set; }
        /// <summary>
        /// ct|影院类型(访问自己接口|0, 访问webView|1, 第三方接口|2)
        /// </summary>
        public int ct { get; set; }
        /// <summary>
        /// url|电影院h5链接
        /// </summary>
        public string url { get; set; }
        /// <summary>
        /// desc|简介
        /// </summary>
        public string desc { get; set; }
        /// <summary>
        /// tel|电话
        /// </summary>
        public string tel { get; set; }

    }

    public class ShopRequest : RequestModel
    {
        public long mid { get; set; }
    }

    public class CinemaListResponse : ResponseModel<List<CinemaModel>>
    {

    }
}
