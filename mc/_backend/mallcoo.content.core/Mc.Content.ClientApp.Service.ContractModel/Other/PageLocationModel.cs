using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service.ContractModel
{
    public class PageLocationModel
    {
        /// <summary>
        /// id
        /// </summary>
        [JsonProperty( "id")]
        public long ID { get; set; }

        /// <summary>
        /// 页面名称
        /// </summary>
        [JsonProperty( "pn")]
        public string PageName { get; set; }

        /// <summary>
        /// 跳转地址
        /// </summary>
        [JsonProperty( "url")]
        public string Url { get; set; }

    }


    public class PageLocationListRes
    {
        /// <summary>
        /// 是否开启
        /// </summary>
        public bool Enable;
        public List<PageLocationModel> List;
    }




    public class PageLocationRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long Mid { get; set; }

        public long ID { get; set; }
    }




    public class PageLocationResponse : ResponseModel<PageLocationModel>
    {

    }



    public class PageLocationListResponse : ResponseModel<PageLocationListRes>
    {
    }
}
