using Mc.Gift.Entity;
using Mc.Gift.MP.Repository;
using Mc.Gift.MP.WebSite.Areas.Gift.Models;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Business
{
    public class MallGiftConfigBusiness
    {
        private static MallGiftConfigRepo MallGiftConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallGiftConfigRepo>();
            }
        }

        /// <summary>
        /// 获取礼品配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallGiftConfig> GetMallGiftConfig(long mallID)
        {
            return await MallGiftConfigRepo.GetMallGiftConfig(mallID);
        }

        /// <summary>
        /// 新增礼品配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task Add(MallGiftConfig model)
        {
            await MallGiftConfigRepo.AddMallGiftConfig(model);
        }

        /// <summary>
        /// 编辑礼品配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task Update(MallGiftConfig model)
        {
            await MallGiftConfigRepo.EditMallGiftConfig(model.ID,model);
        }
    }
}
