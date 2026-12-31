using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BFC
{
    /// <summary>
    /// BFC定制 黑卡 会员权益
    /// </summary>
    public class BlackCardRights:LBaseMPEntity
    {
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
    /// <summary>
    /// 会员标签配置对应权益
    /// </summary>
    public class BlackCardTagRights : LBaseMPEntity
    {
        /// <summary>
        /// 会员标签ID
        /// </summary>
        public long TagID { get; set; }
        /// <summary>
        /// 微信客服
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 标签显示标题
        /// </summary>
        public string TagTitle { get; set; }

        /// <summary>
        /// 标签图标
        /// </summary>
        public string Icon { get; set; } = "";

        /// <summary>
        /// 权益配置说明
        /// </summary>
        public string Describe { get; set; } = "";

        /// <summary>
        /// 用户咨询电话
        /// </summary>
        public int TelType { get; set; } = 2;
        /// <summary>
        /// 固话代码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 固话号码
        /// </summary>
        public string CodeNumber { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// 权益内容描述
        /// </summary>
        public string RightsDes { get; set; }

        /// <summary>
        /// 权益列表
        /// </summary>
        public List<long> RightsID { get; set; }


        public List<ClassifyRightsModel> ClassifyRights { get; set; }
    }

    public class ClassifyRightsModel
    {

        /// <summary>
        /// 权益列表
        /// </summary>
        public List<long> RightsID { get; set; }
        
        /// <summary>
        /// 分类标题
        /// </summary>
        public string Title { get; set; }
    }



}
