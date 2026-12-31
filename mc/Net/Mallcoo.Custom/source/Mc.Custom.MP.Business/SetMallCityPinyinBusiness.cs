using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XC;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class SetMallCityPinyinBusiness : BaseBusiness
    {
        private MLong_CustomRepostory<CustomMallPinYin> mallPinYinRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<CustomMallPinYin>>();

        public async Task<Tuple<bool, string>> SaveBatch(List<CustomMallPinYin> customMallPinYins)
        {
            var ids = customMallPinYins.Select(k => k.ID).ToList();
            List<CustomMallPinYin> datas = await mallPinYinRepostory.GetListAsync(x => ids.Contains( x.ID));
            string msg = string.Empty;
            for (int i = 0; i < customMallPinYins.Count; i++)
            {
                try
                {
                    var item = datas.FirstOrDefault(x => x.ID == customMallPinYins[i].ID);
                    item.PinYin = customMallPinYins[i].PinYin;
                    item.Latitude = customMallPinYins[i].Latitude;
                    item.Longitude = customMallPinYins[i].Longitude;
                    item.Status = customMallPinYins[i].Status;
                    item.SearchMall = customMallPinYins[i].SearchMall;
                    item.Address = customMallPinYins[i].Address;
                    item.IsJumpApplet = customMallPinYins[i].IsJumpApplet;
                    item.WXAppAppId = customMallPinYins[i].WXAppAppId;
                    item.WXAppPath = customMallPinYins[i].WXAppPath;
                    item.WXAppExtraData = customMallPinYins[i].WXAppExtraData;
                    item = DefaultVal<CustomMallPinYin>(item);
                    await mallPinYinRepostory.UpdateOneAsync(x => x.ID == item.ID, item);

                }
                catch (Exception ex)
                {
                    msg += $"Mallid:{customMallPinYins[i].MallID}保存失败";
                }
            }
            if (string.IsNullOrEmpty(msg))
            {
                return new Tuple<bool, string>(true, msg);
            }
            return new Tuple<bool, string>(false, msg);
        }

        public async Task<Tuple<bool, string>> BatchChangeStatus(List<long> ids, int status)
        {
            try
            {
                await mallPinYinRepostory.UpdateManyAsync(x => ids.Contains(x.ID), Builders<CustomMallPinYin>.Update.Set(e => e.Status, status));
                return new Tuple<bool, string>(true, string.Empty);
            }catch(Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }

        public async Task<Tuple<bool, string>> Load(long? groupId, long? mallid)
        {
            Tuple<bool, string> tuple = null;
            Mall.Service.ContractModel.GetGroupMallRequest getGroupMallRequest = new Mall.Service.ContractModel.GetGroupMallRequest();
            if (groupId.HasValue)
            {
                getGroupMallRequest.GroupID = groupId.Value;
            }
            if (mallid.HasValue)
            {
                getGroupMallRequest.MallID = mallid.Value;
            }
            var groupMallList = await Mc.Mall.Client.APIClient.GetInstance.GetGroupMallList(getGroupMallRequest);
            if (groupMallList.Code == 1 && groupMallList.Data != null)
            {
                var list = groupMallList.Data.List;
                if (list.Count > 0)
                {
                    var groupid = list.FirstOrDefault().GroupID;
                    List<CustomMallPinYin> mallList = await mallPinYinRepostory.GetListAsync(x => x.groupId == groupid);
                    if (list.Count > 0)
                    {
                        List<CustomMallPinYin> result = list.Select(x =>
                       {
                           var entity = mallList.FirstOrDefault(k => x.MallID == k.MallID);
                           CustomMallPinYin item = new CustomMallPinYin()
                           {
                               groupId = x.GroupID,
                               GroupName = x.GroupName,
                               MallID = x.MallID,
                               MallName = x.MallName,
                               SubgroupId = x.SubGroupID,
                               SubgroupName = x.SubGroupName,
                               Latitude = x.Location.latitude,
                               Longitude = x.Location.longitude,
                               MallCityName = x.City,
                               Status = (entity?.Status).HasValue ? (entity?.Status).Value : 3,
                               PinYin = string.IsNullOrEmpty(x.City) ? "" : (NPinyin.Pinyin.GetPinyin(x.City)[0] + "").ToUpper(),
                               CityID = x.CityID,
                               Address = x.Address,
                               ID = (entity?.ID).HasValue ? (entity?.ID).Value : 0,
                               SearchMall = entity?.SearchMall,
                               IsJumpApplet = entity?.IsJumpApplet,
                               WXAppAppId = entity?.WXAppAppId,
                               WXAppPath = entity?.WXAppPath,
                               WXAppExtraData = entity?.WXAppExtraData
                           };
                           item = DefaultVal<CustomMallPinYin>(item);
                           return item;
                       }).ToList();
                        try
                        {
                            if(result.Count(x => x.ID == 0) > 0)
                            {
                                await mallPinYinRepostory.InsertBatchAsync(result.Where(x => x.ID == 0).ToList());
                            }
                            if (result.Where(x => x.ID > 0).Count() > 0)
                            {
                                result.Where(x => x.ID > 0).ToList().ForEach(x =>
                                {
                                    mallPinYinRepostory.UpdateOneAsync(k => k.ID == x.ID, x);
                                });
                            }
                            tuple = new Tuple<bool, string>(true, string.Empty);
                        }
                        catch (Exception ex)
                        {
                            tuple= new Tuple<bool, string>(false, ex.Message);
                        }
                    }
                    else
                    {
                        tuple= new Tuple<bool, string>(false, "未找到需要同步的商场数据");
                    }
                }
                else
                {
                    tuple = new Tuple<bool, string>(false, "未根据您输入的集团ID或商场ID获取到商场列表");
                }
            }
            else
            {
                tuple = new Tuple<bool, string>(false, groupMallList.Message);
            }
            return tuple;
        }

        public async Task<Tuple<List<CustomMallPinYin>, long>> LoadGroupMall(long? groupId, long? mallid, string MallName, int status, int pageIndex = 1, int pageSize = 10)
        {

            List<FilterDefinition<CustomMallPinYin>> filterList = new List<FilterDefinition<CustomMallPinYin>>();
            filterList.Add(MLong_CustomRepostory<CustomMallPinYin>.Filter.Where(x => x.IsDel == false));
            if (groupId.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<CustomMallPinYin>.Filter.Where(x => x.groupId == groupId));
            }
            if (mallid.HasValue)
            {
                filterList.Add(MLong_CustomRepostory<CustomMallPinYin>.Filter.Where(x => x.MallID == mallid));
            }
            if (status>0)
            {
                filterList.Add(MLong_CustomRepostory<CustomMallPinYin>.Filter.Where(x => x.Status == status));
            }
            if (!string.IsNullOrEmpty(MallName))
            {
                filterList.Add(MLong_CustomRepostory<CustomMallPinYin>.Filter.Where(x => x.MallName.Contains(MallName)));
            }

            FilterDefinition<CustomMallPinYin> filter = MLong_CustomRepostory<CustomMallPinYin>.Filter.And(filterList);

            return await mallPinYinRepostory.TupleList(filter, MLong_CustomRepostory<CustomMallPinYin>.Sort.Descending(x => x.MallID), pageIndex, pageSize);
        }


        public async Task<Mall.Service.ContractModel.AllGroupMallModel> LoadMallsAndGroup()
        {
            return await Mc.Mall.Client.APIClient.GetInstance.GetAllGroupMallListAsync(new Mall.Service.ContractModel.AllGroupMallRequest());
        }
    }
}