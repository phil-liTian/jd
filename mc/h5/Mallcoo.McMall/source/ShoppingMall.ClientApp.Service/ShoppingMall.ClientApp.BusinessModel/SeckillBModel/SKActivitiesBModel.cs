using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    public class SKActivitiesBModel
    {
        /// <summary>
        /// 是否显示首页秒杀
        /// </summary>
        public bool IsDisplayIndex { get; set; }
        public List<SKActivetyMv> Activities { get; set; }

        public SKActivitiesBModel(){
            Activities = new List<SKActivetyMv>();
        }
    }

    public class SKActivetyMv
    {
        /// <summary>
        /// 秒杀活动ID
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        ///秒杀活动名称
        /// </summary>
        public string Name { get; set; }
    }
}
