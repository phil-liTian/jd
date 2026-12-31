using Mc.PayCenter.Entity.ContactConfig;
using Mc.PayCenter.Repository;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 联系人
    /// </summary>
    public class ContactService
    {
        /// <summary>
        /// 联系人仓储
        /// </summary>
        private ContactRepository contactRep = new ContactRepository();

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Insert_Async(Contact entity)
        {
            return await contactRep.Insert_Async(entity: entity);
        }

        /// <summary>
        /// 查询这个手机号是否已经存在
        /// </summary>
        /// <param name="id"></param>
        /// <param name="phone"></param>
        /// <returns></returns>
        public async Task<bool> IsExists(long id, string phone)
        {
            return await contactRep.IsExists(id: id, phone: phone);
        }

        /// <summary>
        /// 修改数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Modify_Async(Contact entity)
        {
            return await contactRep.Modify_Async(entity: entity);
        }

        /// <summary>
        /// 查询记录
        /// </summary>
        /// <param name="phone">手机号码</param>
        /// <param name="mallIDList">当前用户所管理的商场</param>
        /// <param name="mallid">商场</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<Contact>, long>> GetList_Async(string phone, List<long> mallIDList, long mallid, int pageIndex = 1, int pageSize = 10)
        {
            return await contactRep.GetList_Async(phone: phone, mallIDList: mallIDList, mallid: mallid, pageIndex: pageIndex, pageSize: pageSize);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Contact> GetByID_Async(long id)
        {
            return await contactRep.GetAsync(id: id);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DelByID(long id)
        {
            return (await contactRep.FindOneAndDeleteAsync(x => x.ID == id)) != null;
        }

    }
}
