using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ContractModel.DTO.V1.LifeCycle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Info
{
    public class CouponLifeService
    {
        #region GetInstance
        private static Lazy<CouponLifeService> _lazy = new Lazy<CouponLifeService>(() => { return new CouponLifeService(); });
        public static CouponLifeService GetInstance => _lazy.Value;
        private CouponLifeService() { }
        #endregion

        #region 获取券对应的生命周期列表
        /// <summary>
        /// 获取券对应的生命周期列表
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<MPResponse<List<GetLifeListByCouponModel>>> GetLifeListByCoupon(GetListByIDOrVCodeParam request)
        {
            MPResponse<List<GetLifeListByCouponModel>> response = new MPResponse<List<GetLifeListByCouponModel>>();

            var lifeResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetListByIDOrVCodeAsync(request);
            if (lifeResponse.Code != Coupon.API.ClientCode.APIClientCode.Success || lifeResponse.Data == null || lifeResponse.Data.GetListByIDOrVCodeList == null)
            {
                response.Code = (Mc.CardVoucher.Enum.Code)lifeResponse.Code;
                response.Message = lifeResponse.Message;
                return response;
            }

            #region 结果集处理
            response.Code = (Mc.CardVoucher.Enum.Code)lifeResponse.Code;
            response.Message = lifeResponse.Message;
            response.Data = new List<GetLifeListByCouponModel>();
            foreach (var life in lifeResponse.Data.GetListByIDOrVCodeList)
            {
                GetLifeListByCouponModel model = new GetLifeListByCouponModel()
                {
                    ChangeChannelDesc = ((CouponChangeChannelV2)life.ChangeChannel).Description(),
                    ChangePeople = life.ChangePeople,
                    ChangeTime = life.ChangeTime,
                    ChangeTypeDesc = life.ChangeType.Description(),
                    OperatMallID = life.OperatMallID,
                    OperatMallName = life.OperatMallName
                };

                #region 操作人类型描述
                if (life.OperationType == CouponCenter.Enum.OperationMethod.Mall)
                {
                    model.ChangePeopleTypeDesc = "项目";
                }
                else if (life.OperationType == CouponCenter.Enum.OperationMethod.Shop)
                {
                    model.ChangePeopleTypeDesc = life.ShopName;
                }
                #endregion

                response.Data.Add(model);
            }
            response.Data = response.Data.OrderBy(x => x.ChangeTime).ToList();
            #endregion

            return response;
        }
        #endregion
    }
}
