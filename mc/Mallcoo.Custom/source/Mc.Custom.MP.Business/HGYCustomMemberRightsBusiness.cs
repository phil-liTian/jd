using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.HGY;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class HGYCustomMemberRightsBusiness: BaseBusiness
    {
        private MLong_CustomRepostory<HGYCustomMemberRights> mongoLongRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<HGYCustomMemberRights>>();


        /// <summary>
        /// 花果园购物中心会员权益列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public  async Task<List<HGYCustomMemberRights>> GetList(long mallid)
        {
            return await mongoLongRepostory.GetListAsync(e => e.MallID == mallid && e.Status != Mall.Enum.Status.Deleted,null,x=>x.Rank, MongoDB.Repository.SortType.Ascending); ;
        }

        /// <summary>
        /// 根据id获取会员权益
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Tuple<HGYCustomMemberRights, List<KV<string, long>>>> GetCustomMemberRightsById(long id,long mallid)
        {
            List<KV<string, long>> cardType = null;
            HGYCustomMemberRights result;
            MemberCardConfigResponse memberCardConfigResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest()
            {
                MallID = mallid
            });
            if (memberCardConfigResponse.Code == 1 && memberCardConfigResponse.Data != null)
            {
                cardType = memberCardConfigResponse.Data.Select(x => new KV<string,long> { key= x.Title, value= x.ID }).ToList();
            }
            if (id == 0)
            {
                result = new HGYCustomMemberRights();
            }
            else
            {
                result = await mongoLongRepostory.GetAsync(e => e.ID == id && e.Status != Mall.Enum.Status.Deleted);
            }
            Tuple<HGYCustomMemberRights, List<KV<string, long>>> tuple = new Tuple<HGYCustomMemberRights, List<KV<string, long>>>(result, cardType);
            return tuple;
        }

        public async Task<Tuple<bool, string>> UpdateStatus(long id, int status)
        {
            var photo = await mongoLongRepostory.GetAsync(e => e.ID == id && e.Status != Mall.Enum.Status.Deleted);
            if (photo == null)
            {
                return new Tuple<bool, string>(false, "修改的信息已不存在");
            }
            photo.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                photo.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                photo.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                photo.Status = Mall.Enum.Status.Deleted;
            }
            try
            {
                await SaveDB(photo);
                return new Tuple<bool, string>(true, string.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }


        /// <summary>
        /// 保存花果园购物中心会员卡权益
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public  async Task<Tuple<long, string>> SaveDB(HGYCustomMemberRights entity)
        {
            if (entity.ID > 0)
            {
                await mongoLongRepostory.UpdateOneAsync(e => e.ID == entity.ID, entity);
            }
            else
            {
                await mongoLongRepostory.InsertAsync(entity);
            }
            return new Tuple<long, string>(entity.ID, string.Empty);
        }
    }
}
