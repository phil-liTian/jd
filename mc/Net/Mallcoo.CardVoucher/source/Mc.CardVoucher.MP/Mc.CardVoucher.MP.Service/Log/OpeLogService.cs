using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository.Log;
using MongoDB.Bson;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 日志查询
    /// </summary>
    public class OpeLogService
    {
        ///// <summary>
        ///// 日志查询
        ///// </summary>
        //private OperatingLogRepositoryAsync opeRepAsync
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>();
        //    }
        //}

        private OperatingBsonLogRepositoryAsync opeLogRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<OperatingBsonLogRepositoryAsync>();
            }
        }

    

        public List<BsonDocument> GetList(out long count , out List<OperatingLog> opelist ,string jsonfind = "", string jsonfield = "", string jsonsort = "", int skip = 0, int limit = 0, int page = 1, int pageSize = 10, int type = 0, int exportType = 0)
        {
         
            return opeLogRepAsync.GetData(jsonfind, jsonfield, jsonsort, skip, limit, page > 1 ? page - 1 : 0, pageSize, out count, out opelist, type == 1 ? true : false, exportType == 1 ? false : true);
        }


        public List<BsonDocument> GetBsonByID(string jsonfind)
        {

            return opeLogRepAsync.GetBsonData(jsonfind);
        }

    }
}
