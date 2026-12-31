using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Apply;
using Mc.Custom.Entity.QRNavigator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.XC
{
    /// <summary>
    /// 武进吾悦 二维码导航获取配置信息
    /// </summary>
    public class QRNavigatorRepo : CustomBaseRepository_Mongo<QRNavigatorConfig, long>
    {
        /// <summary>
        /// 获取商场扫码导航配置信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<QRNavigatorConfig> GetQRNavigatorConfigInfo(long mallID)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID));
        }



    }
}
