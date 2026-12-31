using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.BFC
{
    public class BFCTagRightsRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// Uid
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
    //用户标签信息
    public class BFCUserTagResponse : ResponseModel<BFCUserTagModel>
    {

    }

    public class BFCUserTagModel
    {
        //
        // 摘要:
        //     会员标签ID
        public long TagID { get; set; }
        //
        // 摘要:
        //     显示标签名称
        public string TagTitle { get; set; }

        /// <summary>
        /// 标签图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string TelNum { get; set; }

        /// <summary>
        /// 客服图片
        /// </summary>
        public string Photo { get; set; }

    }

    /// <summary>
    /// 标签权益列表
    /// </summary>
    public class BFCTagRightsResponse : ResponseModel<BFCTagRightsModel> 
    { 
    
    }
    public class BFCTagRightsModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        //
        // 摘要:
        //     会员标签ID
        public long TagID { get; set; }
        //
        // 摘要:
        //     显示标签名称
        public string TagTitle { get; set; }
        /// <summary>
        /// 权益内容描述
        /// </summary>
        public string RightsDes { get; set; }
        /// <summary>
        /// 手机号码
        /// </summary>
        public string TelNum { get; set; }

        /// <summary>
        /// 客服
        /// </summary>
        public string TelPhoto { get; set; }

        //
        // 摘要:
        //     
        public List<TagRightsModel> TagRightsList { get; set; }

        public List<BFCClassifyRightsModel> ClassifyRights { get; set; }


    }

    public class BFCClassifyRightsModel
    {

        /// <summary>
        /// 权益列表
        /// </summary>
        public List<TagRightsModel> TagRightsList { get; set; }

        /// <summary>
        /// 分类标题
        /// </summary>
        public string Title { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class TagRightsModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 英文内容
        /// </summary>
        public string Content_EN { get; set; }
    }

}
