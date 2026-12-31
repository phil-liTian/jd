using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Activity;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class ActivityService
    {
        private CommonService commonService => new CommonService();
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> UpdatePasswordBSYK(long mallId, string newPassword, string oldPassword, long uid)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>();

            var mallCardReq = new MallCardGetRequest() { MallID = mallId, UserID = uid };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var user = await Task.Factory.StartNew(() => MallCardOutSideHelper.QueryUser(mallId, QueryType.Mobile, mallCardRes.Data.Mobile)).ConfigureAwait(false);
            if (user.m != 1)
            {
                res.Code = 0;
                res.Message = user._e;
                return res;
            }

            if (user.d.Password != oldPassword)
            {
                res.Code = 0;
                res.Message = "原密码错误";
                return res;
            }

            var setting = new { NewPassword = newPassword };
            var updateResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.UpdateUser(mallId, user.d, JsonConvert.SerializeObject(setting), UpdateAction.SetPassword)).ConfigureAwait(false);
            if (updateResult.m != 1)
            {
                res.Code = 0;
                res.Message = user._e;
                return res;
            }
            res.Data = true;
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> UpdatePasswordBSYKByVCode(long mallId, string mobile, string newPassword, string vCode)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>();

            //验证验证码
            var verify = await commonService.VerifyVCode(new ContractModel.CheckCodeRequest { Code = vCode, MallID = mallId, Mobile = mobile, SMSType = ClientUser.Enum.SMSType.GogetPwd });
            if (verify.Code != 1)
            {
                res.Code = 0;
                res.Message = verify.Message;
                return res;
            }

            //获取用户
            var user = await Task.Factory.StartNew(() => MallCardOutSideHelper.QueryUser(mallId, QueryType.Mobile, mobile)).ConfigureAwait(false);
            if (user.m != 1)
            {
                res.Code = 0;
                res.Message = user._e;
                return res;
            }

            //修改密码
            var setting = new { NewPassword = newPassword };
            var updateResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.UpdateUser(mallId, user.d, JsonConvert.SerializeObject(setting), UpdateAction.SetPassword));
            if (updateResult.m != 1)
            {
                res.Code = 0;
                res.Message = updateResult._e;
                return res;
            }
            res.Data = true;
            return res;
        }

        #region 齐百大
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.MallCardHelper.Entity.BonusDetails>> GetList(GetList request, int type = 1)
        {
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.QueryBonusList(request.MallID, QueryType.Mobile, request.Mobile, request.PageIndex, request.Date, request.Date, request.PageSize, 0, type == 1 ? BonusListType.Bonus : BonusListType.Sale)).ConfigureAwait(false);
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.MallCardHelper.Entity.BonusDetails>();
            res.Data = result.d;
            res.Code = result.m;
            res.Message = result._e;
            return res;
        }

        #endregion

        public static async Task<Promotion.Service.ContractModel.Activity.GetOrderByOrderNoResponse> GetActivityDetailByOrderNo(long mallId, string orderNo)
        {
            var orderRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetOrderByOrderNoAsync(new Promotion.Service.ContractModel.Activity.GetOrderByOrderNoRequest()
            {
                OrderNo = orderNo,
            });
            return orderRes;
        }
    }
}
