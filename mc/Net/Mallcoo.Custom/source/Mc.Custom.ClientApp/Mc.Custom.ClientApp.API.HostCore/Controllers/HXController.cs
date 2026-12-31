using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.HX;
using Mc.MallCardHelper;
using Mc.MallCardHelper.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class HXController : BaseApiController
    {
        static HXService service => new HXService();

        /// <summary>
        /// 修改CRM密码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<bool>> ModifyPayPwd(ModifyPayPwdRequest request)
        {
            var res = await service.ModifyPayPwd(request, UID);
            return res;
        }

        /// <summary>
        /// 重置CRM密码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<bool>> ResetPayPwd(ModifyPayPwdRequest request)
        {
            var res = await service.ResetPayPwd(request);
            return res;
        }
         /// <summary>
         /// 会员卡升级
         /// </summary>
         /// <param name="request"></param>
         /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<bool>> VipUpgrade(VipUpgradeRequest request)
        {
            var res = await service.VipUpgrade(request, UID);
            return res;
        }

        /// <summary>
        /// 积分列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<BonusDetails>> GetBonusList(GetListRequest request)
        {
            var result = await service.GetList(request, 1);
            return result;
        }

        /// <summary>
        /// 消费列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<BonusDetails>> GetSaleList(GetListRequest request)
        {
            var result = await service.GetList(request, 2);
            return result;
        }

        /// <summary>
        /// 服务专员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetContactResponse> QueryContact(GetContactRequest request)
        {
            request.UID = UID;
            return await service.QueryContact(request);
        }

        /// <summary>
        /// 查询总积分
        /// </summary>
        /// <param name="request">type:0 - 积分；1 - 停车积分</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<double>> QueryBonus(QueryBonusRequest request)
        {
            request.UID = UID;
            return await service.QueryBonus(request);
        }

        /// <summary>
        /// 清零积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<QueryResetResponse> QueryReset(QueryBonusRequest request)
        {
            request.UID = UID;
            return await service.QueryReset(request);
        }

        /// <summary>
        /// 儿童卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<List<ChildrenCardModel>>> ChildrenCard(ChildrenCardRequest request)
        {
            request.UID = UID;
            return await service.ChildrenCard(request);
        }

        /// <summary>
        /// 梦卡列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<SavingCardResponse> QuerySavingsCard(SavingCardRequest request)
        {
            request.UID = UID;
            return await service.QuerySavingsCard(request);
        }

        /// <summary>
        /// 梦卡绑卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> BindSavingsCard(BindSavingsCardRequest request)
        {
            request.UID = UID;
            return await service.BindSavingsCard(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> VipUpgradeCheck(VipUpgradeCheckRequest request)
        {
            request.UID = UID;
            return await service.VipUpgradeCheck(request);
        }

        /// <summary>
        /// 保级查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<QueryEchelonModel>> QueryEchelon(QueryEchelonRequest request)
        {
            request.UID = UID;
            return await service.QueryEchelon(request);
        }

        /// <summary>
        /// 扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<PointResponseModel>> QRCode(PointRequest request)
        {
            request.UID = UID;
            return await service.QRCode(request);
        }

        /// <summary>
        /// 获取车牌号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetPlateNos(PlateNoRequest request)
        {
            request.UID = UID;
            return await service.GetPlateNos(request);
        }

        /// <summary>
        /// 绑定车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> BindPlateNo(PlateNoRequest request)
        {
            request.UID = UID;
            return await service.BindPlateNo(request);
        }

        /// <summary>
        /// 现金券-抽奖券列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetCard(GetCardRequest request)
        {
            request.UID = UID;
            return await service.GetCard(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetCashCard(CommonRequest request)
        {
            request.UID = UID;
            return await service.GetCashCard(request);
        }
    }
}
