using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    /// <summary>
    /// 带参二维码-场景
    /// </summary>
    public class PQRCodeRepo : MallSPBaseRepository_Mongo<PQRCode, string>
    {
        /// <summary>
        /// 获取带参二维码
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PQRCode> GetByPQRID(long mallId, string pqrId)
        {
            var model = await GetAsync(o=>o.MallID==mallId && o.PQRID==pqrId);

            return model;
        }



        
    }
}
