using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    public class SmallTicketQrCodeService
    {
        /// <summary>
        /// 二维码-异步仓储
        /// </summary>
        private SmallTicketQrCodeRepositoryAsync stqcRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<SmallTicketQrCodeRepositoryAsync>();
            }
        }

        private SmallTicketQrCodeRepository_Sync stqcRep_Sync
        {
            get
            {
                return RepositoryContainer.Resolve<SmallTicketQrCodeRepository_Sync>();
            }
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task<bool> Insert(SmallTicketQrCode entity,long id,string name)
        {
            return stqcRepAsync.Insert(entity: entity, id:id, name:name);
        }

        /// <summary>
        /// 修改(暂时只能修改回复内容)
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task<bool> Modify(SmallTicketQrCode entity,long uid,string uName)
        {
            return stqcRepAsync.Modify(entity: entity, uid: uid, uName: uName);
        }

        /// <summary>
        /// 修改投放ID
        /// </summary>
        /// <param name="id"></param>
        /// <param name="putID"></param>
        /// <returns></returns>
        public async Task<bool> ModifyPutID(long id, long putID)
        {
            return await stqcRepAsync.ModifyPutID(id: id, putID: putID);
        }

        /// <summary>
        /// 设置模版
        /// </summary>
        /// <returns></returns>
        public async Task<bool> ModifyTempContent(long id, TemplateContent tempEntity)
        {
            return await stqcRepAsync.ModifyTempContent(id: id, tempEntity: tempEntity);
        }


        #region 删除
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isDel">是否物理删除(true:物理删除；false:逻辑删除)</param>
        /// <returns></returns>
        public async Task<bool> DelTicket(long id,bool isDel=true)
        {
            if (isDel)
            {
                return await stqcRepAsync.DelTicket(id: id);
            }
            else
            {
                return await stqcRepAsync.UpdateStatus(id: id);
            }
        }
        #endregion

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<SmallTicketQrCode> GetByID(long id)
        {
            return stqcRepAsync.GetByID(id: id);
        }

        /// <summary>
        /// 根据IDList查询
        /// </summary>
        /// <param name="idlist"></param>
        /// <returns></returns>
        public async Task<List<Mc.CardVoucher.Entity.SmallTicketQrCode>> GetByIDList(List<long> idlist)
        {
            return await stqcRepAsync.GetByIDList(idlist: idlist);
        }

        /// <summary>
        /// List查询
        /// </summary>
        /// <param name="stqCode">二维码实体</param>
        /// <param name="idList">id集合</param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public Task<Tuple<List<SmallTicketQrCode>, long>> GetList(SmallTicketQrCode stqCode, List<long> idList, int skip = 0, int limit = 10)
        {
            return stqcRepAsync.GetList(stqCode: stqCode, idList: idList, skip: skip, limit: limit);
        }

        #region 同步

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public SmallTicketQrCode GetByID_Sync(long id)
        {
            return stqcRep_Sync.Get(id: id);
        }

        #endregion 

    }
}
