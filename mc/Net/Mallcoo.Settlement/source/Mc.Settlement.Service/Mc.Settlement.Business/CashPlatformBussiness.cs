using Mc.Settlement.Entity;
using Mc.Settlement.Enum;
using Mc.Settlement.Repository.Implements;
using Mc.Settlement.Repository.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Settlement.Business
{
    public class CashPlatformBussiness
    {
        private CashPlatformRepository _cashPlatformRepository;
        public CashPlatformBussiness(CashPlatformRepository cashPlatformRepository)
        {
            _cashPlatformRepository = cashPlatformRepository;
        }

        /// <summary>
        /// 获取资金平台列表
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<List<CashPlatform>> GetList(Status status = Status.Normal,List<long> Ids=null)
        {
            if (Ids == null || Ids.Count == 0)
            {
                return await _cashPlatformRepository.GetListAsync(o => o.Status == status);
                 
            }
            else {
                return await _cashPlatformRepository.GetListAsync(o => o.Status == status && Ids.Contains(o.ID));
            }
        }
        /// <summary>
        /// 获取单个实体
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<CashPlatform> GetInfo(long id) {
            return await _cashPlatformRepository.GetAsync(id);
        }
    }
}
