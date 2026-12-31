using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel
{

    public class WeChatResponse<TData> : ResponseModel<IEnumerable<TData>> where TData : BaseResponseModel
    {

    }
    public class BaseResponseModel
    {
        public DateTime Date { get; set; }

    }
    public class AppListResponse : WeChatResponse<AppListItemModel>
    {

    }
    public class AppListItemModel : BaseResponseModel
    {
        public long MallID { get; set; }
        public string MallName { get; set; }
        public long FollowCount { get; set; }
        public long CancelCount { get; set; }
        public long ReadCount { get; set; }
        public long WxCount { get; set; }
        public long NetFollowCount { get; set; }
        public long CardOpenCount { get; set; }
        public long DisPathCount { get; set; }

        public long TotalDisPathCount { get; set; }

        public long HeadLineCount { get; set; }

        public long AvgCount { get; set; }

    }

    public class UserListResponse : WeChatResponse<UserListItemModel>
    {

    }
    public class UserListItemModel : BaseResponseModel
    {
        public long MallID { get; set; }
        public string MallName { get; set; }
        /// <summary>
        /// 关注用户数
        /// </summary>
        public long FollowCount { get; set; }
        /// <summary>
        /// 取消关注用户数
        /// </summary>
        public long CancelCount { get; set; }
        /// <summary>
        /// 图文页阅读次数
        /// </summary>
        public long ReadCount { get; set; }
        /// <summary>
        /// 激活用户数
        /// </summary>
        public long InstallCount { get; set; }
        /// <summary>
        /// 注册用户数
        /// </summary>
        public long RegisterCount { get; set; }
        /// <summary>
        /// 粉丝数
        /// </summary>
        public long WXCount { get; set; }
        /// <summary>
        /// 注册率
        /// </summary>
        public double RegRate { get; set; }

        public DateTime Date { get; set; }

        public long CardCount { get; set; }

        public long CardOpenCount { get; set; }

        public long CardBindCount { get; set; }

        public long NetFollowCount { get; set; }
        public double CardRate { get; set; }
    }

    public class ArticleListResponse : WeChatResponse<ArticleListItemModel>
    {

    }
    public class ArticleListItemModel : BaseResponseModel
    {
        public long MallID { get; set; }
        public string MallName { get; set; }
        public long ReadUser { get; set; }
        public long ReadCount { get; set; }
        public long OriUser { get; set; }

        public long OriCount { get; set; }

        public long ShareUser { get; set; }

        public long ShareCount { get; set; }
        public long CollectUser { get; set; }

        public long CollectCount { get; set; }
        public DateTime Date { get; set; }


    }

    public class WeChatSourceChanneListResponse : WeChatResponse<WeChatSourceChannelListItemModel>
    {

    }
    public class WeChatSourceChannelListItemModel : BaseResponseModel
    {
        public long MallID { get; set; }
        public string MallName { get; set; }
        public long Count { get; set; }

        public SourceType Type { get; set; }

        public long DateType { get; set; }
        public DateTime Date { get; set; }



        public long DirectAttention { get; set; }
        public long QRCode { get; set; }
        public long AroundShake { get; set; }
        public long OneClickInternet { get; set; }

        public long SharingAttention { get; set; }

        public long CashBonus { get; set; }
        public long AccumulatePoints { get; set; }
    }
    public class DownloadListResponse : PageResponseModel<DownloadListItemModel>
    {

    }
    public class DownloadListItemModel
    {
        public long ID { get; set; }
        public string Title { get; set; }
        public string FileName { get; set; }
        public string CreateTime { get; set; }
        public string Creator { get; set; }
        public string FileCreateTime { get; set; }
        public string Status { get; set; }
    }

    public enum SourceType
    {
        [Description("直接关注公众号")]
        DirectAttention = 0,
        [Description("固定带参二维码")]
        QRCode = 1,
        [Description("周边摇一摇")]
        AroundShake = 5,
        [Description("一键上网")]
        OneClickInternet = 3,
        [Description("分享关注")]
        SharingAttention = 4,
        [Description("现金红包")]
        CashBonus = 6,
        [Description("扫码积分")]
        AccumulatePoints = 2,

    }
}
