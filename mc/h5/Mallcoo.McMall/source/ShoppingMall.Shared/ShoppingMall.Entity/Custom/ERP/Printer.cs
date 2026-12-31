using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{
    /// <summary>
    /// 打印机
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Printer : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }


        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 打印机名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 打印机描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 设备接口类型
        /// </summary>
        public PrinterTypeEnum PrinterType { get; set; }

        /// <summary>
        /// 设备端口名称
        /// </summary>
        public string PrinterTypeName { get; set; }

        /// <summary>
        /// 可打印的打印单类型集合
        /// </summary>
        public List<PrintTypeEnum> printTypeList { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public Printer()
        {
            CreateTime = DateTime.Now;
            UpdateTime=DateTime.Now;
            Status = Status.Normal;
            PrinterType = PrinterTypeEnum.USB;
            PrinterTypeName = PrinterType.GetDescription();
        }

    }
}
