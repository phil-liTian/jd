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
    /// 武进吾悦 二维码导航获取记录信息
    /// </summary>
    public class QRNavigatorBizInfoRepo : CustomBaseRepository_Mongo<QRNavigatorBizInfo, long>
    {
        /// <summary>
        /// 二维码导航获取记录信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<QRNavigatorBizInfo>> GetQRNavigatorBizInfo(long mallID,long uid)
        {
            return await base.GetListAsync(Filter.Where(x => x.MallID == mallID && x.UID == uid));
        }



    }
}
