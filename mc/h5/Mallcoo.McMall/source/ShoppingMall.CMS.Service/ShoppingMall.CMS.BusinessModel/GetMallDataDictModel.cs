using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 获取数据字典分页数据
    /// </summary>
    public class GetMallDataDictModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 字典类型
        /// </summary>
        public MallDataDictType DictType { get; set; }

        private string _DictTypeDesc;

        /// <summary>
        /// 字典类型描述
        /// </summary>
        public string DictTypeDesc
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_DictTypeDesc))
                {
                    return this._DictTypeDesc;
                }
                return DictType.GetDescription();
            }
            set
            {
                _DictTypeDesc = value;
            }
        }


        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }


        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        private string _StatusDesc;

        /// <summary>
        /// 状态描述
        /// </summary>
        public string StatusDesc
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_StatusDesc))
                {
                    return this._StatusDesc;
                }
                return Status.GetDescription();
            }
            set
            {
                _StatusDesc = value;
            }
        }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
