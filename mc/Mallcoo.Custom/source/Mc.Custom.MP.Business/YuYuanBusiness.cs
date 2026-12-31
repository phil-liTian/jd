using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YuYuan;
using Mc.Custom.MP.Repository.YuYuan;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class YuYuanBusiness : BaseBusiness
    {
        private XiaoDianDeviceRepository xiaoDianDeviceRepository => RepositoryContainer.Resolve<XiaoDianDeviceRepository>();

        private MLong_CustomRepostory<XiaoDianMember> xiaoDianMemberRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<XiaoDianMember>>();
        /// <summary>
        /// 获取小电设备列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="deviceId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<XiaoDianDevice>, long>> GetDeviceList(long mallid,long? shopid, string shopname,string deviceId, int pageIndex, int pageSize)
        {
            return await xiaoDianDeviceRepository.GetDeviceList(mallid, shopid, shopname, deviceId, pageIndex, pageSize);
        }
        /// <summary>
        /// 更新或者添加设备
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UpdateDevice(XiaoDianDevice model)
        {
            var device = await xiaoDianDeviceRepository.GetAsync(x => !x.IsDel && x.MallID == model.MallID&& x.DeviceId == model.DeviceId);
            if (device == null)
            {
                return new Tuple<bool, string>(false, "设备不存在");
            }
            var result=await xiaoDianDeviceRepository.UpdateDeviceAsync(device.ID, Builders<XiaoDianDevice>.Update.Set(x => x.ShopId, model.ShopId).Set(x => x.ShopName, model.ShopName).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, CurrentUser.UserName).Set(x => x.UpdatorID, CurrentUser.UserId));
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 删除设备
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> DeleteDevice(long mallid,long id) {
            if (mallid<=0&&id<=0) {
                return new Tuple<bool, string>(false,"参数错误");
            }
            var device = await xiaoDianDeviceRepository.GetAsync(x => !x.IsDel && x.MallID == mallid && x.ID == id);
            if (device==null) {
                return new Tuple<bool, string>(false, "设备不存在");
            }
            await xiaoDianDeviceRepository.UpdateDeviceAsync(id, Builders<XiaoDianDevice>.Update.Set(x => x.IsDel, true).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, CurrentUser.UserName).Set(x => x.UpdatorID, CurrentUser.UserId));
            return new Tuple<bool, string>(true,"");
        }
        /// <summary>
        /// 批量添加数据
        /// </summary>
        /// <returns></returns>
        public async Task BatchDevice(List<XiaoDianDevice> devices) {

            await xiaoDianDeviceRepository.InsertBatchAsync(devices);
        }
        /// <summary>
        /// 获取列表不分页
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="shopid"></param>
        /// <param name="shopname"></param>
        /// <param name="deviceId"></param>
        /// <returns></returns>
        public async Task<List<XiaoDianDevice>> GetList(long mallid, long? shopid, string shopname, string deviceId)
        {
            var filter = Builders<XiaoDianDevice>.Filter.Where(x => !x.IsDel && x.MallID == mallid);
            if (shopid.HasValue)
            {
                filter = Builders<XiaoDianDevice>.Filter.And(filter, Builders<XiaoDianDevice>.Filter.Where(x => x.ShopId == shopid));
            }
            if (!string.IsNullOrEmpty(shopname))
            {
                filter = Builders<XiaoDianDevice>.Filter.And(filter, Builders<XiaoDianDevice>.Filter.Where(x => x.ShopName == shopname));
            }
            if (!string.IsNullOrEmpty(deviceId))
            {
                filter = Builders<XiaoDianDevice>.Filter.And(filter, Builders<XiaoDianDevice>.Filter.Where(x => x.DeviceId == deviceId));
            }
            var sort = Builders<XiaoDianDevice>.Sort.Descending(x => x.UpdateTime);
            return await xiaoDianDeviceRepository.GetListAsync(filter:filter,sort:sort);
        }
        /// <summary>
        ///获取小电会员列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<XiaoDianMember>, long>> GetXiaoDianMemberList(long mallid, long? shopid, string shopname, string deviceId, int pageIndex, int pageSize)
        {
            var filter = Builders<XiaoDianMember>.Filter.Where(x => !x.IsDel && x.MallID == mallid);
            if (shopid.HasValue)
            {
                filter = Builders<XiaoDianMember>.Filter.And(filter, Builders<XiaoDianMember>.Filter.Where(x => x.ShopId == shopid));
            }
            if (!string.IsNullOrEmpty(shopname))
            {
                filter = Builders<XiaoDianMember>.Filter.And(filter, Builders<XiaoDianMember>.Filter.Where(x => x.ShopName == shopname));
            }
            if (!string.IsNullOrEmpty(deviceId))
            {
                filter = Builders<XiaoDianMember>.Filter.And(filter, Builders<XiaoDianMember>.Filter.Where(x => x.DeviceId == deviceId));
            }
            var sort = Builders<XiaoDianMember>.Sort.Descending(x => x.UpdateTime);
            return await xiaoDianMemberRepository.TupleList(filter, sort, pageIndex, pageSize);
        }
        /// <summary>
        /// 批量刷新商户
        /// </summary>
        /// <returns></returns>
        public void BatchRefreshShop(long mallid) 
        {
            Task.Run(async () =>
            {
                List<long> shopIds = xiaoDianDeviceRepository.GetShopIds(mallid);
                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetBatchShopsAsync(new Mall.Service.ContractModel.GetBatchShopsRequest()
                {
                    GetBatchShopsReqModel = new List<Mall.Service.ContractModel.GetBatchShopsReqModel>() {
                    new Mall.Service.ContractModel.GetBatchShopsReqModel(){
                       MallID=mallid,
                       shopIds=shopIds
                    }
                }
                });
                if (shopRes.Code == 1 && shopRes != null)
                {
                    if (shopRes.Data.GetBatchShopsResModelList != null)
                    {
                        var mallShop = shopRes.Data.GetBatchShopsResModelList.Find(x => x.MallID == mallid);
                        foreach (var item in mallShop.ShopList)
                        {
                            await xiaoDianDeviceRepository.UpdateManyAsync(x => x.MallID == mallid && x.ShopId == item.ShopID, Builders<XiaoDianDevice>.Update.Set(x => x.ShopName, item.Name).Set(x => x.MallName, mallShop.MallName));
                        }
                    }
                }
            });
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="ids"></param>
        public async Task<Tuple<bool, string>> BatchDeleteDevice(long mallid, List<long> ids, int threads = 5)
        {
            int i = 0;
            List<Task<Tuple<bool, string>>> tasks = new List<Task<Tuple<bool, string>>>();
            List<object> results = new List<object>();
            int errorCount = 0;
            foreach (var id in ids)
            {
                i++;
                tasks.Add(DeleteDevice(mallid, id));
                if (tasks.Count == threads || i == ids.Count)
                {
                    await Task.WhenAll(tasks);
                    foreach (var task in tasks)
                    {
                        results.Add(task.Result.Item2);
                        if (!task.Result.Item1)
                        {
                            errorCount++;
                        }
                    }
                    tasks.Clear();
                }
            }
            return new Tuple<bool, string>(errorCount <=0, errorCount>0?"部分删除成功":"");

        }
    }
}
