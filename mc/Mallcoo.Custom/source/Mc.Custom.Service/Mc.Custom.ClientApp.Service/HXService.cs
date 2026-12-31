using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.HX;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.Util;
using Newtonsoft.Json.Linq;
using EmitMapper;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Repository.Mall;
using MongoDB.Repository;
using Mc.Custom.ClientApp.Repository;
using Mallcoo.Core.Util;
using Newtonsoft.Json;

namespace Mc.Custom.ClientApp.Service
{
    public class HXService
    {
        private static CommonService commonService => new CommonService();
        private SequenceRepo sequenceRepo => RepositoryContainer.Resolve<SequenceRepo>();

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> ModifyPayPwd(ModifyPayPwdRequest request, long uid)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>();

            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = uid };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var para = new { CardNo = mallCardRes.Data.CardNo, OldPassword = request.OldPwd, NewPassword = request.NewPwd };
            var ret = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "ModifyPayPwd", new List<string> { para.ToJson() })).ConfigureAwait(false);
            if (ret.m != 1)
            {
                res.Code = 0;
                res.Message = ret._e;
                return res;
            }
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> ResetPayPwd(ModifyPayPwdRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>();

            //验证验证码
            var verify = await commonService.VerifyVCode(new ContractModel.CheckCodeRequest { Code = request.VCode, MallID = request.MallID, Mobile = request.Mobile, SMSType = ClientUser.Enum.SMSType.GogetPwd });
            if (verify.Code != 1)
            {
                res.Code = 0;
                res.Message = verify.Message;
                return res;
            }

            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, Mobile = request.Mobile };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var para = new { CardNo = mallCardRes.Data.CardNo, NewPassword = request.NewPwd };
            var ret = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "ResetPayPwd", new List<string> { para.ToJson() })).ConfigureAwait(false);
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> VipUpgrade(VipUpgradeRequest request, long uid)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>() { Data = true };
            //验证身份证
            if (!MatchData.IsValidIDNum(request.IDNum))
            {
                res.Code = 0;
                res.Message = "请输入正确的身份证号";
                return res;
            }

            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = uid };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            if (!string.IsNullOrWhiteSpace(mallCardRes.Data.CardNo))
            {
                UserPostRequestV2 reqPUser = new UserPostRequestV2()
                {
                    UserPostCModel = new UserPostCModel()
                    {
                        ID = uid,
                        MallID = request.MallID,
                        BusinessSourceID = request.BusinessSourceID,
                        BusinessSourceData = request.BusinessSourceData
                    },
                    UserInfo = request.ToJson()
                };
                //修改会员信息
                var edit = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(reqPUser);
                if (edit.Code != 1)
                {
                    res.Code = edit.Code;
                    res.Message = edit.Message;
                    return res;
                }
            }


            var para = new { CardNo = mallCardRes.Data.CardNo, IdCard = request.IDNum };
            var ret = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "VipUpgrade", new List<string> { para.ToJson() })).ConfigureAwait(false);
            if (ret.m != 1)
            {
                res.Data = false;
                res.Message = ret._e;
                return res;
            }

            return res;
        }


        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.MallCardHelper.Entity.BonusDetails>> GetList(GetListRequest request, int type = 1)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.MallCardHelper.Entity.BonusDetails>();

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.QueryBonusList(request.MallID, QueryType.Mobile, request.Mobile, request.PageIndex, request.Date, request.Date, request.PageSize, 0, type == 1 ? BonusListType.Bonus : BonusListType.Sale)).ConfigureAwait(false);

            res.Data = result.d;
            res.Code = result.m;
            res.Message = result._e;
            return res;
        }

        public async Task<GetContactResponse> QueryContact(GetContactRequest request)
        {
            var res = new GetContactResponse();
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var para = new { CardNo = mallCardRes.Data.CardNo };
            var ret = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "GetServiceContact", new List<string> { para.ToJson() })).ConfigureAwait(false);
            if (ret.m != 1 && request._debug != 1)
            {
                res.Code = 0;
                res.Message = ret._e;
                return res;
            }

            if (request._debug == 1)
            {
                ret.d = new { Name = "Tom", Telephone = "010-3334333" }.ToJson();
            }

            res.Data = ret.d.ToObject<GetContactModel>();
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<double>> QueryBonus(QueryBonusRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<double>();
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }
            //mallCardRes.Data.CardNo = "107748327";
            var para = new { CardNo = mallCardRes.Data.CardNo, Type = request.Type };
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "QueryBonus", new List<string> { para.ToJson() })).ConfigureAwait(false);
            if (result.m != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }

            res.Data = double.Parse(result.d);
            return res;
        }

        public async Task<QueryResetResponse> QueryReset(QueryBonusRequest request)
        {
            var res = new QueryResetResponse();
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }
            //mallCardRes.Data.CardNo = "107748327";
            var para = new { CardNo = mallCardRes.Data.CardNo };
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "QueryReset", new List<string> { para.ToJson() })).ConfigureAwait(false);
            if (result.m != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }
            var model = JsonConvert.DeserializeObject<List<QueryResetModel>>(result.d);
            res.Data = model;
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<List<ChildrenCardModel>>> ChildrenCard(ChildrenCardRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<List<ChildrenCardModel>>();
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var list = new List<ChildrenCardModel>();

            var para = new { CardNo = mallCardRes.Data.CardNo };
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "QueryChildrenCard", new List<string> { para.ToJson() })).ConfigureAwait(false);
            if (result.m != 1 && request._debug != 1)
            {
                if (result._e.Contains("无儿童卡"))
                {
                    res.Code = 1;
                    res.Data = list;
                    return res;
                }
                res.Code = 0;
                res.Message = result._e;
                return res;
            }


            if (request._debug == 1)
            {
                result.d = new List<dynamic> { new { CardFaceNo = "123456", EndDate = "2017-08-03", VipName = "张大大" }, new { CardFaceNo = "1233456", EndDate = "2017-08-06", VipName = "张大大1" } }.ToJson();
            }
            var array = result.d.ToObject<JArray>();

            var configRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest {
                MallID = request.MallID
            });
            var config = configRes.Data ?? new List<MemberCardConfigModel>();
            for (int i = 0; i < array.Count; i++)
            {
                var type = array[i].Value<string>("CardTypeCode");
                var card = config.FirstOrDefault(m => m.Code == type);

                list.Add(new ChildrenCardModel
                {
                    CardFaceNo = array[i].Value<string>("CardFaceNo"),
                    EndDate = array[i].Value<string>("EndDate"),
                    Photo = card?.Photo ?? mallCardRes.Data.CardPhoto,
                    VipName = array[i].Value<string>("VipName")
                });
            }

            res.Data = list;
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> BindSavingsCard(BindSavingsCardRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel();
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var para = new { CardNo = mallCardRes.Data.CardNo, ChargeCardNo = request.ChargeCardNo, BindingCode = request.BindingCode };
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "BindSavingsCard", new List<string> { para.ToJson() })).ConfigureAwait(false);
            if (result.m != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }

            return res;
        }

        public async Task<SavingCardResponse> QuerySavingsCard(SavingCardRequest request)
        {
            var res = new SavingCardResponse();
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var para = new { CardNo = mallCardRes.Data.CardNo };
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "QuerySavingsCard", new List<string> { para.ToJson() })).ConfigureAwait(false);
            if (result.m != 1 && request._debug != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }

            if (request._debug == 1)
            {
                result.d = new List<dynamic> { new { CardTypeCode = "1", CardFaceNo = "12334444", CardStatus = "01", ParValue = "2000", UseTotal = "1800", VipCardNo = "12345566", EndDate = "2015.12.12" }, new { CardTypeCode = "1", CardFaceNo = "43333", CardStatus = "02", ParValue = "2500", UseTotal = "2000", VipCardNo = "3333", EndDate = "2015.12.25" } }.ToJson();
            }

            res.Data = result.d.ToObject<List<SavingCardModel>>();
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> VipUpgradeCheck(VipUpgradeCheckRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>();
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var para = new { CardNo = mallCardRes.Data.CardNo };
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "VipUpgradeCheck", new List<string> { para.ToJson() })).ConfigureAwait(false);
            if (result.m != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }
            if (result.d == "1")
                res.Data = true;

            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<QueryEchelonModel>> QueryEchelon(QueryEchelonRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<QueryEchelonModel>();
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var para = new { CardNo = mallCardRes.Data.CardNo };
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "QueryEchelon", new List<string> { para.ToJson() })).ConfigureAwait(false);
            if (result.m != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }


            var date = DateTime.Now;
            int year = date.Month <= 6 ? date.Year : date.Year + 1;
            int month = request.MallID <= 10291 ? 6 : 9;//10290改为10291

            var jarray = result.d.ToObject<JArray>();

            if (jarray != null && jarray.Count > 0)
                res.Data = new QueryEchelonModel { CardGrade = mallCardRes.Data.CardTitle, Message = jarray[0].Value<double>("BjceTotal") == 0 ? "恭喜您已保级成功。" : string.Concat("您在", year, "年", month, "月30日前还需消费", jarray[0].Value<double>("BjceTotal"), "元即可继续尊享原有会员权益。") };
            else
            {
                res.Code = 0;
                res.Message = "未查询到相关信息";
            }

            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<PointResponseModel>> QRCode(PointRequest request)
        {
            //检查会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = true };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code == 1)
            {
                if (string.IsNullOrWhiteSpace(mallCardRes.Data.CardNo))
                    return new Service.ContractModel.ResponseModel<PointResponseModel> { Code = 0, Message = "会员卡号为空" };
            }
            else if (mallCardRes.Code == 403)
            {
                return new Service.ContractModel.ResponseModel<PointResponseModel> { Code = 403, Message = "您未开通会员卡" };
            }

            var next = await sequenceRepo.Next(request.MallID, "QrSerialNo");

            //解密数据
            var decData = Mc.Web.Util.EncryptHelper.DesDecrypt(request.FN, "maoku!@#");
            var data = decData.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            //小票日期
            var date = new DateTime(int.Parse(data[2].Substring(0, 4)), int.Parse(data[2].Substring(4, 2)), int.Parse(data[2].Substring(6, 2)), int.Parse(data[2].Substring(8, 2)), int.Parse(data[2].Substring(10, 2)), int.Parse(data[2].Substring(12, 2)));

            //流水号商场标识
            var qrMallID = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "QrMallID" });
            if (qrMallID.Code != 1)
            {
                return new Service.ContractModel.ResponseModel<PointResponseModel> { Code = qrMallID.Code, Message = "流水号商场标识未设置" };
            }

            //序列号
            var sn = data[2].Substring(0, 8) + qrMallID.Data.ConfigValue + string.Format("{0:d4}", next).Substring(0, 4);

            var ret0 = await Task.Run(() => MallCardOutSideHelper.QRCodeBonus(request.MallID, new MallCardHelper.Entity.QRInfo { ShopCode = data[0], Amount = double.Parse(data[1]), TranslateTime = date, PosNo = data[4].Trim(new char[] { '\u0003' }), SerialNo = sn }, QueryType.CardNo, mallCardRes.Data.RefID));
            if (ret0.m == 1)
                return new Service.ContractModel.ResponseModel<PointResponseModel> { Data = new PointResponseModel { Bonus = ret0.d.Bonus, CurrentBonus = ret0.d.CurrentBonus } };

            return new Service.ContractModel.ResponseModel<PointResponseModel> { Code = 0, Message = ret0._e };
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetPlateNos(PlateNoRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>();
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }
            //从商场扩展配置获取key
            var Args = new List<string> { mallCardRes.Data.RefID};
            var ConfigKeyResponse = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "TJHXBindPlateNoKey" });
            if (ConfigKeyResponse.Code == 1)
            {
                Args.Add(ConfigKeyResponse.Data.ConfigValue);
            }
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "GetCarNo", Args)).ConfigureAwait(false);
            if (result.m != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }

            res.Data = result.d;
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> BindPlateNo(PlateNoRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel() { Code = 1 };
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            //车牌是否被绑定
            var bindCheck = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetCarCardInfo",
                Args = new List<string> { request.PlateNo }
            })).ConfigureAwait(false);

            if (bindCheck.Code != 1)
            {
                res.Code = 0;
                res.Message = bindCheck.Message;
                return res;
            }

            if (bindCheck.Data == "1")
            {
                res.Code = 0;
                res.Message = "车牌号已被绑定";
                return res;
            }

            //从商场扩展配置获取key
            var Args = new List<string> { mallCardRes.Data.RefID, request.PlateNo };
            var ConfigKeyResponse = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "TJHXBindPlateNoKey" });
            if (ConfigKeyResponse.Code == 1)
            {
                Args.Add(ConfigKeyResponse.Data.ConfigValue);
            }
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "BindCarNo", Args)).ConfigureAwait(false);
            if (result.m != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }
            else
            {
                if (result.d != "1")
                {
                    res.Code = 0;
                    res.Message = "绑定失败";
                    return res;
                }
            }


            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetCard(GetCardRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>() { Code = 1 };
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "QueryCouponBatch", new List<string> { mallCardRes.Data.RefID, request.Type })).ConfigureAwait(false);
            if (result.m != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }

            res.Data = result.d;
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetCashCard(CommonRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>() { Code = 1 };
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "QueryCouponBatch", new List<string> { mallCardRes.Data.RefID, "0" })).ConfigureAwait(false);
            if (result.m != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }

            res.Data = result.d;
            return res;
        }
    }
}
