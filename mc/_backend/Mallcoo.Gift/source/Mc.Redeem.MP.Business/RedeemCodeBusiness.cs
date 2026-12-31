using Mc.Redeem.Entity;
using Mc.Redeem.Enum;
using Mc.Redeem.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Redeem.MP.Business
{
    public class RedeemCodeBusiness
    {
        private static RedeemCodeRepo RedeemCodeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RedeemCodeRepo>();
            }
        }

        private static RedeemCodeConfigRepo RedeemCodeConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RedeemCodeConfigRepo>();
            }
        }

        /// <summary>
        /// 查列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="title"></param>
        /// <param name="provider"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<List<RedeemCode>> GetList(long mallID, string title, string provider, ExportCodeStatus? exportCodeStatus, int pageIndex, int pageSize)
        {
           return await RedeemCodeRepo.GetList(mallID, title, provider, exportCodeStatus, pageIndex, pageSize);
        }

        /// <summary>
        /// 查数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="title"></param>
        /// <param name="provider"></param>
        /// <returns></returns>
        public static async Task<long> GetListCount(long mallID, string title, string provider, ExportCodeStatus? exportCodeStatus)
        {
            return await RedeemCodeRepo.GetListCount(mallID, title, provider, exportCodeStatus);
        }

        /// <summary>
        /// 根据ID 查询兑换码信息
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public static async  Task<RedeemCode> GetRedeemCodeDetail(long ID)
        {
            return await RedeemCodeRepo.GetRedeemCodeDetail(ID);
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task Update(RedeemCode model)
        {
            await RedeemCodeRepo.UpdateRedeemCode(model);
        }


        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task Add(RedeemCode model)
        {
            await RedeemCodeRepo.InsertAsync(model);
        }

        public static async Task UpdateRedeemCodeExportStatus(long iD, ExportCodeStatus exportCodeStatus)
        {
            await RedeemCodeRepo.UpdateRedeemCodeExportStatus(iD, exportCodeStatus);
        }

        /// <summary>
        /// 获取兑换码配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<RedeemConfig> GetRedeemCodeConfig(long mallID)
        {
            return await RedeemCodeConfigRepo.GetRedeemCodeConfig(mallID);
        }
        /// <summary>
        /// 保存或者修改全局配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool,string>> UpdateOrInsertConfig(RedeemConfig config)
        {
            try
            {
                if (config.ID > 0)
                { //编辑
                    var update = Builders<RedeemConfig>.Update.Set(x => x.UpdateTime, config.UpdateTime).Set(x => x.Updator, config.Updator).Set(x => x.UpdatorID, config.UpdatorID).Set(x => x.Photo, config.Photo).Set(x => x.ExchangeNotes, config.ExchangeNotes);
                    var result = await RedeemCodeConfigRepo.UpdateConfig(config.ID, update);
                    if (result)
                    {
                        return new Tuple<bool, string>(true, "");
                    }
                    else
                    {
                        return new Tuple<bool, string>(false, "编辑失败");
                    }

                }
                await RedeemCodeConfigRepo.InsertAsync(config);
                return new Tuple<bool, string>(true, "");
            }
            catch (Exception ex)
            {

                return new Tuple<bool, string>(false, $"操作失败：{ex?.Message??""}");
            }
           
        }
    }
}
