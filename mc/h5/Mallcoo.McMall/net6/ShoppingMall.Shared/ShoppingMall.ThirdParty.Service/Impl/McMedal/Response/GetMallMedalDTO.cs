using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McMedal.Response
{
    /// <summary>
    /// 获取商场勋章 出参 不分页
    /// </summary>
    public class GetMallMedalDTO
    {
        /// <summary>
        /// Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 勋章名称
        /// </summary>
        public string Name { get; set; }
    }
}
