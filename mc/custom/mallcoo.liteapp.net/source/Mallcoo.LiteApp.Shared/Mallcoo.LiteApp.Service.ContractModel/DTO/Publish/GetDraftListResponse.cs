using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class GetDraftListResponse
    {
        public List<GetDraftListEntity> List { get; set; }
    }

    public class GetDraftListEntity
    {
        /// <summary>
        /// 被添加为模版的时间
        /// </summary>
        public long create_time { get; set; }

        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 模版版本号，开发者自定义字段
        /// </summary>
        public string user_version { get; set; }

        /// <summary>
        /// 模版描述 开发者自定义字段
        /// </summary>
        public string user_desc { get; set; }

        /// <summary>
        /// 模版id
        /// </summary>
        public string draft_id { get; set; }

        /// <summary>
        /// 原小程序的appid
        /// </summary>
        public string source_miniprogram_appid { get; set; }

        /// <summary>
        /// 小程序名称
        /// </summary>
        public string source_miniprogram { get; set; }

        /// <summary>
        /// 开发者
        /// </summary>
        public string developer { get; set; }
    }
}
