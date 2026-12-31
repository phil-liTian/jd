using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    /// <summary>
    /// 路由信息列表 返回Model
    /// </summary>
    public class TrackInfoOrderOpenModel
    {
        /// <summary>
        /// 记录时间
        /// </summary>
        public long trackMsgTime { get; set; }

        /// <summary>
        /// 路由内容
        /// </summary>
        public string trackContent { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string trackOperator { get; set; }
    }
}
