using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 商户进件记录仓储
    /// </summary>
    public interface IShopApplyRecordRepository : IMongoRepository<ShopApplyRecord, string>
    {
        /// <summary>
        /// 获取进件记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ShopApplyRecord> GetApplyRecordById(string id);
        /// <summary>
        /// 进件成功处理
        /// </summary>
        /// <param name="id"></param>
        /// <param name="channelMchId"></param>
        /// <returns></returns>
        Task<bool> SuccessDoSetApplyRecord(string id, string channelMchId);
        /// <summary>
        /// 获取进件记录
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        Task<List<ShopApplyRecord>> GetShopApplyRecordByMchId(long mchId);

        /// <summary>
        /// 获取商户进件记录列表
        /// </summary>
        /// <param name="mchIds"></param>
        /// <returns></returns>
        Task<List<ShopApplyRecord>> QueryListByMchIds(List<long> mchIds);


        /// <summary>
        /// 更新渠道进件记录
        /// </summary>
        /// <param name="record"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        Task<bool> InsertOrUpdateChannelApplyRecord(ShopApplyRecord record, bool isUpsert = true);

        /// <summary>
        /// 更新商户信息
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        Task<bool> SetMerchantInfo(ShopApplyRecord record);
        /// <summary>
        /// 设置冗余的渠道商户号和渠道商编
        /// </summary>
        /// <param name="id"></param>
        /// <param name="channelMchId"></param>
        /// <returns></returns>
        Task<bool> SetMchIdAndMchNum(string id, string channelMchId, string channelMchNum);

        /// <summary>
        /// 根据进件渠道和账号类型获取进件记录
        /// </summary>
        /// <param name="applyChannel"></param>
        /// <param name="accountType"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<List<ShopApplyRecord>> GetRecordByChannelAndType(ApplyChannelType applyChannel, MerchantAccountType accountType, long mallId = 0);
        /// <summary>
        /// 获取进件记录列表
        /// </summary>
        /// <param name="applyChannel"></param>
        /// <param name="accountType"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<List<ShopApplyRecord>> GetApplyRecordList(ApplyChannelType applyChannel, long mallId = 0, string name="",MerchantAccountType accountType = MerchantAccountType.None);
    }
}
