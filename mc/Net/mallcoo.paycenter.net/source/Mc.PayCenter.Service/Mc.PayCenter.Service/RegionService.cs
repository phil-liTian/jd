using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Service
{
    [DependencyIoc(typeof(IRegionService))]
    public class RegionService: IRegionService
    {
        private readonly IRegionRepository _repository;


        public RegionService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _repository = ObjectFactory.GetInstance<IRegionRepository>(_services);
        }

        /// <summary>
        /// 查询父级邮编
        /// </summary>
        /// <param name="regionId"></param>
        /// <returns></returns>
        public async Task<int> GetParentRegionCode(int regionId)
        {
            return await _repository.GetParentRegionCode(regionId);
        }
    }
}
