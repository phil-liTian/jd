using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 首页头部组件设置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class IndexHead : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 首页头部样式
        /// </summary>
        public HeadType HeadType { get; set; }

        /// <summary>
        /// 功能按钮
        /// </summary>
        public List<ButtonFunc> ButtonFuncList { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID;

        /// <summary>
        ///商场名字
        /// </summary>
        public string MallName;


        /// <summary>
        /// 状态
        /// </summary>		
        public Status Status;

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime;

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID;

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator;

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime;

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID;

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator;

        public IndexHead()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
        }
    }

    /// <summary>
    /// 功能按钮信息
    /// </summary>
    public class ButtonFunc
    {
        /// <summary>
        /// 按钮类型（功能按钮1|1，功能按钮2|2）
        /// </summary>
        public ButtonType ButtonType { get; set; }

        /// <summary>
        /// 功能类别（常用功能|1，自定义功能|2）
        /// </summary>
        public FuncType FuncType { get; set; }

        /// <summary>
        /// 操作类别（系统功能|1，自定义链接|2，扫码|3，地区选择|4）
        /// </summary>
        public OperationType OperationType { get; set; }

        /// <summary>
        /// Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 链接ID
        /// </summary>
        public long LinkID { get; set; }

        /// <summary>
        /// 链接地址
        /// </summary>
        public string Link { get; set; }
        
    }
}
