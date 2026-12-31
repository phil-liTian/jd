using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 打印机保存
    /// </summary>
    public class SavePrinterRequest
    {

        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }


        /// <summary>
        /// 产线ID
        /// </summary>
        public long PrintProgramID { get; set; }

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
        /// 可打印的打印单类型集合
        /// </summary>
        public List<PrintTypeEnum> PrintTypeList { get; set; }
    }
}
