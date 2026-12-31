using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CSJM
{
    public class ShopListRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        //
        // 摘要:
        //     /// 页数 ///
        public int PageIndex;
        //
        // 摘要:
        //     /// 页大小 ///
        public int PageSize;
        //
        // 摘要:
        //     /// 一级业态ID ///
        public int? CommercialTypeID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
    public class ShopListResponse : ResponseModel<List<ShopInfo>>
    {

    }
    public class ShopInfo
    {
        //
        // 摘要:
        //     /// Logo ///
        public string Logo { get; set; }
        //
        // 摘要:
        //     /// 商场ID ///
        public long MallID { get; set; }
        //
        // 摘要:
        //     /// 商场名称 ///
        public string MallName { get; set; }
        //
        // 摘要:
        //     /// 商户、品牌宣传图片(头图) ///
        public string Photo { get; set; }
        //
        // 摘要:
        //     /// 商户ID ///
        public long ShopID { get; set; }
        //
        // 摘要:
        //     /// 商户名称 ///
        public string ShopName { get; set; }
        //
        // 摘要:
        //     /// 标签 ///
        //public List<string> TagList { get; set; }
        //
        // 摘要:
        //     /// 评论列表 ///
        public List<Comment> CommentList { get; set; }

    }

    public class Comment
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public int UID { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 用户头像
        /// </summary>
        public string UserAvatar { get; set; }
        /// <summary>
        /// 评论类型
        /// </summary>
        public int CommentType { get; set; }
        /// <summary>
        /// 评论内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 评论图片
        /// </summary>
        public string Photo { get; set; }


    }


    


}
