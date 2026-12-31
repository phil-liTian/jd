using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.Entity;
using Mc.AppStore.Entity.Developer;
using Mc.AppStore.MP.Repository;

namespace Mc.AppStore.MP.Business
{
    public class BasicConfigBusiness
    {
        private static readonly BasicConfigRepository BasicConfigRepository = MongoDB.Repository.RepositoryContainer.Resolve<BasicConfigRepository>();

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public static async Task Add(BasicConfig config)
        {
            await BasicConfigRepository.Add(config);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public static async Task Update(BasicConfig config)
        {
            await BasicConfigRepository.Update(config);
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<BasicConfig> Get(string id)
        {
           return await BasicConfigRepository.Get(id);
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<BasicConfig> GetFirst()
        {
            var list = await BasicConfigRepository.GetList();
            if (list == null && list.Count <= 0)
            {
                return new BasicConfig(); 
            }
            return list.FirstOrDefault();
        }
















    }
}
