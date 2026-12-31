using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    public interface IRegionService
    {
        /// <summary>
        /// 查询父区域ID
        /// </summary>
        /// <param name="regionId"></param>
        /// <returns></returns>
        Task<int> GetParentRegionCode(int regionId);
    }
}
