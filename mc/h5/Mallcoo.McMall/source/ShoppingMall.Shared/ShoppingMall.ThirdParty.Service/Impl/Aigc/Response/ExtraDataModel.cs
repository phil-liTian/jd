using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Aigc.Response
{
    /// <summary>
    /// 接口业务数据
    /// </summary>
    public class ExtraDataModel
    {
        /// <summary>
        /// 类型 1 定制单小卡片
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 业务数据
        /// </summary>
        public object Data { get; set; }

        public ExtraDataModel() { }
        public ExtraDataModel(int type, object data)
        {
            Type = type;
            Data = data;
        }
    }
}
