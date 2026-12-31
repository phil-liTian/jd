using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity.LiveInfo.Response
{
    /// <summary>
    /// 创建直播间响应
    /// </summary>
    public class CreateLiveRoomResponse:BaseResponse
    {
        /// <summary>
        /// 房间id
        /// </summary>
        public int RoomId { get; set; }
 
    }
}
