using Mc.Custom.Entity.MallCard;
using Mc.Custom.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class MallCardBusiness
    {
        private static MallCardGradeChangeBlackListRepository mallCardGradeChangeBlackListRepository = MongoDB.Repository.RepositoryContainer.Resolve<MallCardGradeChangeBlackListRepository>();

        #region 吾悦 吾邻卡黑名单
        public async static Task<MallCardGradeChangeBlackList> GetMallCardGradeChangeBlackListItemAsync(long mallId, long id)
        {
            return await mallCardGradeChangeBlackListRepository.GetAsync(o => o.MallID == mallId && o.ID == id);
        }
        public async static Task<MallCardGradeChangeBlackList> GetMallCardGradeChangeBlackListItemAsync(long mallId, string mobile)
        {
            return await mallCardGradeChangeBlackListRepository.GetAsync(o => o.MallID == mallId && o.Mobile == mobile);
        }
        public async static Task<Tuple<long, List<MallCardGradeChangeBlackList>>> GetMallCardGradeChangeBlackListAsync(long mallId, long uid = 0, string mobile = "", int pageIndex = 1, int pageSize = 10)
        {
            return await mallCardGradeChangeBlackListRepository.GetListAsync(mallId, uid, mobile, pageIndex, pageSize);
        }
        public async static Task DeleteMallCardGradeChangeBlackListItemAsync(long mallId, long id)
        {
            await mallCardGradeChangeBlackListRepository.DeleteOneAsync(o => o.MallID == mallId && o.ID == id);
        }
        public async static Task SaveMallCardGradeChangeBlackListItemAsync(MallCardGradeChangeBlackList entity)
        {
            if (entity.ID == 0)
            {
                if (await mallCardGradeChangeBlackListRepository.CountAsync(o => o.MallID == entity.MallID && o.Mobile == entity.Mobile) > 0)
                {
                    throw new ArgumentException("此记录已存在");
                }
                await mallCardGradeChangeBlackListRepository.InsertAsync(entity);
            }
            else
            {
                await mallCardGradeChangeBlackListRepository.UpdateOneAsync(o => o.ID == entity.ID, entity);
            }
        }
        #endregion

        #region 用户中心客户端
        public static async Task<List<ClientUser.Service.ContractModel.MemberCardConfigModel>> GetMallCardTypes(long mallId)
        {
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallId
            });
            if (res.Code == 1)
            {
                return res.Data;
            }
            return null;
        }
        #endregion
    }
}
