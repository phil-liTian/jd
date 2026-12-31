using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取落地页交易曲线图数据
    /// </summary>
    public class GetCurveDataRequest
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 私定码唯一标识
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 搜索时间类型
        /// </summary>
        public CurveDateType DataType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GetCurveDataRequest()
        {
            DataType = CurveDateType.OneMouth;
        }
    }
}
