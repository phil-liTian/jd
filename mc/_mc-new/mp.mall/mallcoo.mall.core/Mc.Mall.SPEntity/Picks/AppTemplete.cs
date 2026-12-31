using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    [BsonIgnoreExtraElements]
    public class AppTemplete : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 所属商场（45：为猫酷模板，通用；其它值，是商场特有）
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 所属商场（45：为猫酷模板，通用；其它值，是商场特有）
        /// </summary>
        public List<long> MallIDList { get; set; }


        /// <summary>
        /// 模板编号
        /// </summary>
        public string TemplateID { get; set; }

        /// <summary>
        /// 模板指定class，用于模板样式控制，如temp1
        /// </summary>
        public string TmplClass{ get; set; }

        /// <summary>
        /// 模板名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 模板缩略图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 模板Html源码
        /// </summary>
        public string HtmlCode { get; set; }

        /// <summary>
        /// 行配置，配置了可编辑项及相关约束
        /// </summary>
        public Row RowConfig { get; set; }

        /// <summary>
        /// 模板分类列表，一个模板可以有多种分类，比如可以是三图又可以是动态模板
        /// </summary>
        public List<TemplateType> TypeList { get; set; }

        /// <summary>
        /// 行组件的列表类型
        /// </summary>
        public RowListType RowListType { get; set; }

        /// <summary>
        ///排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }


        /// <summary>
        /// 构造函数
        /// </summary>
        public AppTemplete()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            //MallID = 45;
            MallIDList = new List<long>();
        }
    }
}
