using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmitMapper;
using Mc.Content.ClientApp.Repository.CM;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity.CM;
using Mc.Content.Enum.Common;

namespace Mc.Content.ClientApp.Service.CM
{
    public class CMServiceItemService
    {
        private CMServiceItemRepo cmServiceItemRepo = new CMServiceItemRepo();

        /// <summary>
        /// 获取服务事项详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMServiceItemDetialResponse> GetCMServiceItemDetial(CMServiceItemDetialRequest request)
        {
            var result = new CMServiceItemDetialResponse();
            var res = await cmServiceItemRepo.GetCMServiceItemDetial(request.ID);
            var cmServiceItemModel = new CMServiceItemDetialModel();
            try
            {
                cmServiceItemModel = ObjectMapperManager.DefaultInstance.GetMapper<CMServiceItem, CMServiceItemDetialModel>().Map(res);
            }
            catch (Exception e)
            {
            }
            result.Data = cmServiceItemModel;

            return result;
        }


        /// <summary>
        /// 获取服务事项列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMServiceItemResponse> GetCMServiceItemList(CMServiceItemRequest request)
        {
            var result = new CMServiceItemResponse();
            var res = await cmServiceItemRepo.GetCMServiceItemList(request.CMServiceID, request.MallID);
            var cmServiceItemModel = new List<CMServiceItemModel>();
            try
            {
                cmServiceItemModel = ObjectMapperManager.DefaultInstance.GetMapper<List<CMServiceItem>, List<CMServiceItemModel>>().Map(res);
            }
            catch (Exception e) {
            }
            result.Data = cmServiceItemModel;

            return result;
        }

        /// <summary>
        /// 服务事项中客户消费信息列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<ItemConsume>> GetItemConsumeList(ItemConsumeRequest request)
        {
            var res = await cmServiceItemRepo.GetItemConsumeList(request.UserID, request.MallID);
            return res;
        }

        /// <summary>
        /// 添加服务记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddCMServiceItem(AddCMServiceItemRequest request)
        {
            var result = new ResponseModel();
            var cmServiceItem = new CMServiceItem()
            {
                ServiceID = request.ServiceID,
                UserID = request.UserID,
                ItemType = request.ItemType,
                ItemConsume = request.ItemConsume,
                ItemPark = request.ItemPark,
                MallID = request.MallID,
                Remark = request.Remark,
                Status = Status.Normal,
                IsDelete = false,
                CreatorID = request.CreatorID,
                Creator = request.Creator,
                CreateTime = DateTime.Now,
            };

            var res = await cmServiceItemRepo.InsertCMServiceItemAsync(cmServiceItem);
            if (res)
            {
                result.Code = 1;
            }
            else
            {
                result.Code = 0;
                result.Message = "新增服务事项失败";
            }
            return result;

        }

        /// <summary>
        /// 修改服务事项
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ModifyCMServiceItem(AddCMServiceItemRequest request)
        {
            var result = new ResponseModel();
            var cmServiceItem = new CMServiceItem() {
                ID = request.ID,
                ServiceID = request.ServiceID,
                ItemType = request.ItemType,
                ItemConsume = request.ItemConsume,
                ItemPark = request.ItemPark,
                Remark = request.Remark,
                UpdatorID = request.UpdatorID,
                Updator = request.Updator,
                UpdateTime =DateTime.Now,

            };
            var res = await cmServiceItemRepo.ModifyCMServiceItem(cmServiceItem);
            if (res)
            {
                result.Code = 1;
            }
            else
            {
                result.Code = 0;
                result.Message = "修改服务事项失败";
            }
            return result;

        }

        /// <summary>
        /// 删除服务事项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> DeleteCMServiceItem(DeleteCMServiceItemRequest request)
        {
            var result = new ResponseModel();
            var res = await cmServiceItemRepo.DeleteCMServiceItem(request.ID, request.UpdatorID, request.Updator);
            if (res)
            {
                result.Code = 1;
            }
            else
            {
                result.Code = 0;
                result.Message = "删除服务事项失败";
            }
            return result;

        }
    }
}
