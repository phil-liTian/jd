using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// 直播间错误码
    /// </summary>
    [Description("直播间错误码")]
    public enum LiveInfoErrCode
    {
        [Description("系统错误")]
        SysError = -1,

        [Description("未创建直播间")]
        UnCreated = 1,

        [Description("商品id不存在")]
        GoodsIdNotExists = 1003,

        [Description("入参格式不符合规范")]
        ParamNonstandard = 47001,

        [Description("入参错误")]
        ParamInvalid = 200002,

        [Description("禁止创建/更新商品 或 禁止编辑&更新房间")]
        Forbidden = 300001,

        [Description("名称长度不符合规则")]
        NameLengthNonstandard = 300002,

        [Description("图片上传失败（如：mediaID过期）")]
        ImageUploadFailed = 300006,

        [Description("此房间号不存在")]
        RommNotExists = 300022,
        [Description("房间状态 拦截（当前房间状态不允许此操作）")]
        RoomStatusIntercept = 300023,

        [Description("商品不存在")]
        GoodsNotExists = 300024,

        [Description("商品审核未通过")]
        GoodsNotPass = 300025,

        [Description("房间商品数量已经满额")]
        GoodsMax = 300026,

        [Description("导入商品失败")]
        ImportGoodsFailed = 300027,


        [Description("房间名称违规")]
        RoomNameInvalid = 300028,

        [Description("主播昵称违规")]
        AnchorNameInvalid = 300029,


        [Description("主播微信号不合法")]
        AnchorWechatInvalid = 300030,

        [Description("直播间封面图不合规")]
        CoverInvalid = 300031,

        [Description("直播间分享图违规")]
        ShareInvalid = 300032,

        [Description("添加商品超过直播间上限")]
        GoodsGtLimit = 300033,

        [Description("主播微信昵称长度不符合要求")]
        AnchorNameLengthNonstandard = 300034,

        [Description("主播微信号不存在")]
        AnchorWechatNotExists = 300035,

        [Description("主播微信号未实名认证")]
        AnchorWechatUnRealName = 300036,

        [Description("直播间列表为空")]
        RoomEmpty = 9410000,

        [Description("获取房间失败")]
        GetRoomFailed = 9410001,

        [Description("获取商品失败")]
        GetGoodsFailed = 9410002,
        [Description("获取回放失败")]
        GetReplayFailed = 9410003,



    }
}
