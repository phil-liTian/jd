using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 获取打印机信息
    /// </summary>
    public class GetPrinterModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }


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
        /// 可打印的打印单类型集合
        /// </summary>
        public List<string> PrintTypeDescList { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public string UpdateTime { get; set; }
    }
}
