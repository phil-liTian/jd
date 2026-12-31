using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Logs;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;
using Newtonsoft.Json;

namespace Mc.PayCenter.Service
{
    [DependencyIoc(typeof(IHttpLogService))]
    public class HttpLogService : IHttpLogService
    {
        readonly IHttpLogRepository _repository;
        readonly Log _log;

        public HttpLogService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _repository = ObjectFactory.GetInstance<IHttpLogRepository>(_services);
            _log = new Log("HttpLogService");
        }

        public async Task<bool> AddCreateLog(string uniqueNo, HttpType httpType, Object request, Object response)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(request);
                ArgumentNullException.ThrowIfNull(response);
                var log = CreateLog(uniqueNo, httpType,JsonConvert.SerializeObject(request), JsonConvert.SerializeObject(response));
                return await _repository.InsertAsync(log);
            }
            catch (Exception ex) 
            {
                _log.Error("[HttpLogService#AddCreateLog] has Exception uniqueNo:{0} msg:{1}", uniqueNo, ex.Message, ex);
                return false;
            }
        }

        private HttpLog CreateLog(string uniqueNo, HttpType httpType, string request, string response)
        {
            return new HttpLog
            {
                UniqueNo = uniqueNo,
                HttpType = httpType,
                LogTime = DateTime.Now,
                RequestString = request,
                ResponseString = response,
                Remark = httpType.Description(),
            };
        }
    }
}
