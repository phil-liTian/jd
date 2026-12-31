using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 厂商：汉王   
    /// 新奥购物中心（10196）
    /// </summary>
    public class HWParkSerivce : CommonParkServiceV3
    {
        public HWParkSerivce(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
    }
}
 