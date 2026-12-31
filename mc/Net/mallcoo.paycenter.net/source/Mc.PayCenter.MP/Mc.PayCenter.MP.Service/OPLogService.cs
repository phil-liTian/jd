using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace Mc.PayCenter.Service
{
    public class OPLogService
    {
        private OPLogRepoAsync _repository = new OPLogRepoAsync();
        private static OPLogService _instance = new OPLogService();

        public static OPLogService Instance
        {
            get { return _instance; }
        }

        private OPLogService()
        { }

        public async Task Add(OPLog entity)
        {
            await _repository.Add(entity);
        }

        public Task<Tuple<List<OPLog>, long>> GetList(LogType type, TableName tablename, int skip = 0, int limit = 10)
        {
            return _repository.GetList(type, tablename, skip: skip, limit: limit);
        }

        public  Task<OPLog> GetByID(string id)
        {
            return   _repository.GetAsync(id);
        }
    }
}
