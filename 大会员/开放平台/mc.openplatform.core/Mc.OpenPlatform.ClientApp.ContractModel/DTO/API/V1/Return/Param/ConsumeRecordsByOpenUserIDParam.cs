using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Return.Param
{
    public class ConsumeRecordsByOpenUserIDParam
    {
        /// <summary>
        /// 用户在当前【开发者账号+项目（集团）】下的唯一标识(相当于用户ID)
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 消费开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 消费结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 分页记录ID（现在只支持”下一页“分页形式，第一页传0，获取下一页时传入该值）
        /// </summary>
        public int PagingID { get; set; }

        /// <summary>
        /// 每页数量（可填1-100，不填默认10）
        /// </summary>
        public int PageSize { get; set; }

        

    }
}
