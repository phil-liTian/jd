
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Parking
{
    public class GenPlateNoRepo : CustomBaseRepository_Mongo<GenPlateNo, string>
    {
        /// <summary>
        /// 获取到自增的值
        /// </summary>
        /// <param name="collection"></param>
        /// <param name="field"></param>
        /// <param name="value">增加值</param>
        /// <param name="def">起始值</param>
        /// <returns></returns>
        public async Task<string> GenRandomPlateNo(long mallid, long inc = 1,string prex="虚",bool needFirstChar =true)
        {
            var m = await base.FindOneAndUpdateAsync(x => x.MallID == mallid, u => u.Inc(x => x.IncrementID, inc));
            if (m == null)
            {
                m = new GenPlateNo { 
                    IncrementID = inc,
                    MallID= mallid,
                    Prex = prex,
                    FirstChar = 65
                };
                await base.InsertAsync(m);
            }
            else if (m.IncrementID >= 99999)
            {
                m.FirstChar += 1;
                if (m.FirstChar >= 91)
                {
                    m.FirstChar = 65;
                }
                m.IncrementID = 1;
                m = await base.FindOneAndUpdateAsync(x => x.MallID == mallid, 
                    u => u.Set(x => x.FirstChar, m.FirstChar).Set(x => x.IncrementID, m.IncrementID));
            }
            if(needFirstChar)
                return prex + (char)m.FirstChar + m.IncrementID.ToString().PadLeft(5, '0');
            return prex + m.IncrementID.ToString().PadLeft(5, '0');
        }
    }
}
