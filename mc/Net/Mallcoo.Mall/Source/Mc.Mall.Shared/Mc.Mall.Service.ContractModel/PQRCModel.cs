using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    public class PQRCModel
    {
        /// <summary>
        ///消息类型
        /// </summary>
        public string cmsType { get; set; }

        /// <summary>
        /// 消息内容
        /// </summary>
        public dynamic content { get; set; }

    }

    #region Post

    public class PQRRequest : RequestModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///二维码ID
        /// </summary>
        public string PQRID { get; set; }

        /// <summary>
        ///OpenID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        ///UID
        /// </summary>
        public long? UID { get; set; }

        /// <summary>
        /// 是否是首次关注
        /// </summary>
        public bool IsFirstTime { get; set; }

    }

    public class PQRRequestV2 : RequestModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///二维码ID
        /// </summary>
        public string PQRID { get; set; }

        /// <summary>
        ///OpenID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        ///UID
        /// </summary>
        public long? UID { get; set; }

        /// <summary>
        /// 是否是首次关注
        /// </summary>
        public bool Subscribe { get; set; }

    }

    public class PQRResponse : ResponseModel<PQRCModel>
    {
       
    }
    #endregion


    #region 投放点-查看、编辑（猫管家）

    public class PQRSceneModel
    {
        /// <summary>
        /// 业务类型
        /// </summary>
        public string BusinessType { get; set; }

        /// <summary>
        /// 二维码使用场景（商场入口处；大厅；中庭等）
        /// </summary>
        public string SceneID { get; set; }

        /// <summary>
        /// 二维码使用场景（商场入口处；大厅；中庭等）
        /// </summary>
        public string Scene { get; set; }

        /// <summary>
        /// 投放点ID
        /// </summary>
        public long LocationID { get; set; }

        /// <summary>
        /// 投放点
        /// </summary>
        public string Location { get; set; }


        /// <summary>
        /// 回复内容（标题）
        /// </summary>
        public string ReplyTitle { get; set; }

        /// <summary>
        /// 回复内容（图片）
        /// </summary>
        public string ReplyPhoto { get; set; }

        /// <summary>
        /// 跳转url
        /// </summary>
        public string URL;

        /// <summary>
        /// 活动类型（现有业务）
        /// </summary>
        public ActivityType? ActivityType { get; set; }

        /// <summary>
        /// 活动ID（现有业务）
        /// </summary>
        public long? ActivityID { get; set; }

    }

    public class PQRModel
    {
        /// <summary>
        /// 业务类型
        /// </summary>
        public string BusinessType { get; set; }

        /// <summary>
        /// 二维码使用场景（商场入口处；大厅；中庭等）
        /// </summary>
        public string SceneID { get; set; }

        /// <summary>
        /// 二维码使用场景（商场入口处；大厅；中庭等）
        /// </summary>
        public string Scene { get; set; }

        /// <summary>
        /// 投放点ID
        /// </summary>
        public long LocationID { get; set; }

        /// <summary>
        /// 投放点
        /// </summary>
        public string Location { get; set; }


        /// <summary>
        /// 回复内容（标题）
        /// </summary>
        public string ReplyTitle { get; set; }

        /// <summary>
        /// 回复内容（图片）
        /// </summary>
        public string ReplyPhoto { get; set; }

        /// <summary>
        /// 跳转url
        /// </summary>
        public string URL;

    }

    public class PQRScanRequest : RequestModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 二维码地址（扫码后请求微信的地址）
        /// </summary>
        public string Url { get; set; }

    }


    public class PQRLocationRequest : RequestModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 二维码使用场景ID（商场入口处；大厅；中庭等）
        /// </summary>
        public string SceneID { get; set; }

        /// <summary>
        /// 投放点ID
        /// </summary>
        public long LocationID { get; set; }

        /// <summary>
        /// 投放点
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

    }


    #endregion



    #region 带参二维码
    /// <summary>
    /// 发送给用户的文本或图文内容DTO，作为业务接口返回类型
    /// </summary>
    public class WeixinContentResponse : ResponseModel<WeixinContentDTO>
    {
    }

    /// <summary>
    /// 通用微信内容Model
    /// </summary>
    public class WeixinContentDTO
    {
        /// <summary>
        /// Text|文本，News|图文
        /// </summary>
        public string MsgType { get; set; }
        /// <summary>
        /// 文本内容（MsgType=Text时使用此字段）
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 图文列表（MsgType=News时使用此字段）
        /// </summary>
        public List<WXArticle> ArticleList { get; set; }

        public WeixinContentDTO()
        {
            ArticleList = new List<WXArticle>();
        }

    }

    /// <summary>
    /// 与微信的Article一致
    /// </summary>
    public class WXArticle
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 摘要
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 图片地址
        /// </summary>
        public string PicUrl { get; set; }
        /// <summary>
        /// 跳转到url
        /// </summary>
        public string Url { get; set; }
    }
    #endregion


}
