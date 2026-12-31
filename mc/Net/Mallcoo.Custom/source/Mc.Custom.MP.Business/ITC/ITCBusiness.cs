using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ITC;
using Mc.Custom.Enum.ITC;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.ITC
{
    public class ITCBusiness : BaseBusiness
    {
        private MLong_CustomRepostory<ITCUserInfo> itcUserInfoRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ITCUserInfo>>();

        /// <summary>
        /// 获取开卡字段
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ClientUser.Service.ContractModel.MallCardSettingCModel> GetMallCardSetting(long mallId)
        {
            var mcsRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(new ClientUser.Service.ContractModel.MallCardSettingGetRequest() { MallID = mallId });
            if (mcsRes.Code != 1)
            {
                return new ClientUser.Service.ContractModel.MallCardSettingCModel();
            }
            else
            {
                return mcsRes.Data;
            }
        }
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="uid"></param>
        /// <param name="cardno"></param>
        /// <param name="mobile"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<ITCUserInfo>, long>> GetUserList(long mallid, long uid, string cardno, string mobile, Enum.ITC.AuditStatus? status, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Builders<ITCUserInfo>.Filter.Where(x => x.MallID == mallid);
            if (uid > 0)
            {
                filter = Builders<ITCUserInfo>.Filter.And(filter, Builders<ITCUserInfo>.Filter.Where(x => x.UID == uid));
            }
            if (!string.IsNullOrEmpty(cardno))
            {
                filter = Builders<ITCUserInfo>.Filter.And(filter, Builders<ITCUserInfo>.Filter.Where(x => x.CardNo == cardno));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Builders<ITCUserInfo>.Filter.And(filter, Builders<ITCUserInfo>.Filter.Where(x => x.Mobile == mobile));
            }
            if (status.HasValue)
            {
                filter = Builders<ITCUserInfo>.Filter.And(filter, Builders<ITCUserInfo>.Filter.Where(x => x.Status == status.Value));
            }
            var res = await itcUserInfoRepository.TupleList(filter, sort: Builders<ITCUserInfo>.Sort.Descending(x => x.CreateTime), pageIndex: pageIndex, pageSize: pageSize);
            return res;
        }

        /// <summary>
        /// 获取详情
        /// </summary>
        public async Task<ITCUserInfo> GetUser(long mallid, long id)
        {
            var res = await itcUserInfoRepository.GetAsync(x => x.ID == id && x.MallID == mallid);
            if (res != null)
            {
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = mallid,
                    UserID = res.UID
                });
                if (cardRes.Code == 1)
                {
                    res.MemberCardConfigID = cardRes.Data.CardTypeID.Value;
                }
                return res;
            }
            return new ITCUserInfo();
        }
        /// <summary>
        /// 获取会员卡配置
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<List<ClientUser.Service.ContractModel.MemberCardConfigModel>> GetMemberCardConfig(long mallid)
        {

            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest() { MallID = mallid });
            if (cardRes.Code == 1)
            {
                return cardRes.Data;
            }
            return new List<ClientUser.Service.ContractModel.MemberCardConfigModel>();
        }
        /// <summary>
        /// 获取值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        private static string GetModelValue(string FieldName, object obj)
        {
            try
            {
                if (obj == null)
                {
                    return "";
                }
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value)) return null;
                return Value;
            }
            catch
            {
                return "";
            }
        }
        /// <summary>
        /// 审核
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool,string>> AuditMember(Enum.ITC.AuditStatus status, long mallid, long id, long memberCardConfigID)
        {
            var userCard = await GetUser(mallid, id);
            if (userCard == null)
            {
                return new Tuple<bool, string>(false,"未查询到审核信息");
            }
            if (status== Enum.ITC.AuditStatus.NotAudit) {
                return new Tuple<bool, string>(false, "参数错误");
            }
            if (status== Enum.ITC.AuditStatus.AuditYes)
            {

                var userInfo =await MergeUserInfo(mallid, userCard);

                if (userInfo.Count > 0) //更新会员信息
                {
                    //有卡 更新 卡等级，更新用户资料
                    var userRequest = new ClientUser.Service.ContractModel.UserPostRequestV2()
                    {
                        UserInfo = Newtonsoft.Json.JsonConvert.SerializeObject(userInfo),
                        UserPostCModel = new ClientUser.Service.ContractModel.UserPostCModel()
                        {
                            MallID = mallid,
                            ID = userCard.UID,
                        }
                    };
                    var postUserRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(userRequest);
                    if (postUserRes.Code != 1)
                    {
                        return new Tuple<bool, string>(false, postUserRes.Message);
                    }
                }
                if (userCard.MemberCardConfigID != memberCardConfigID && memberCardConfigID > 0)
                {
                    var updateCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new Mc.ClientUser.Service.ContractModel.UpdateMallCardRequest()
                    {
                        MallID = mallid,
                        UID = userCard.UID,
                        UpdateDic = new Dictionary<string, string>() { { "MemberCardConfigID", memberCardConfigID.ToString() } }
                    });

                    if (updateCardRes.Code != 1)
                    {
                        return new Tuple<bool, string>(false, updateCardRes.Message);
                    }
                }
            }
            await itcUserInfoRepository.FindOneAndUpdateAsync(x => x.ID == id & x.MallID == mallid, Builders<ITCUserInfo>.Update.Set(x => x.Status, status).Set(x=>x.UpdateTime,DateTime.Now).Set(x=>x.UpdatorID,CurrentUser.UserId).Set(x => x.Updator, CurrentUser.UserName));
            return new Tuple<bool, string>(true, "");
        }

        public static async Task<Dictionary<string, string>> MergeUserInfo(long mallID, ITCUserInfo userinfo)
        {
            if (userinfo == null)
            {
                return new Dictionary<string, string>();
            }
            Dictionary<string, string> userinfoDic = new Dictionary<string, string>();
            #region  获取配置
            var mallCardSetting = new ClientUser.Service.ContractModel.MallCardSettingCModel();
            var mcsRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(new ClientUser.Service.ContractModel.MallCardSettingGetRequest() { MallID = mallID });
            if (mcsRes.Code == 1)
            {
                mallCardSetting = mcsRes.Data;
            }
            List<MallCardFieldsSettingCModel> mallcardfieldssettinglist = new List<MallCardFieldsSettingCModel>();
            if (mallCardSetting.RequiredFieldsList != null && mallCardSetting.RequiredFieldsList.Count > 0)
            {
                mallcardfieldssettinglist.AddRange(mallCardSetting.RequiredFieldsList);
            }
            if (mallCardSetting.ProfileFieldsList != null && mallCardSetting.ProfileFieldsList.Count > 0)
            {
                mallcardfieldssettinglist.AddRange(mallCardSetting.ProfileFieldsList);
            }
            #endregion
            foreach (var item in mallcardfieldssettinglist)
            {
                bool isCredentials = false;
                if (item.Type != MallCardFieldsType.Password)
                {
                    if (item.Type == MallCardFieldsType.Credentials)
                    {
                        isCredentials = true;
                    }
                    if (userinfo != null)
                    {
                        var value = "";
                        if (item.OpenMallCardField == OpenMallCardField.UserName)
                        {
                            userinfoDic.Add("UserName", userinfo.UserName);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.IDNum)
                        {
                            userinfoDic.Add("IDNum", userinfo.IDNum);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Address)
                        {
                            userinfoDic.Add("Address", userinfo.Address);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Business)
                        {
                            userinfoDic.Add("Business", userinfo.Business);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Email)
                        {
                            userinfoDic.Add("Email", userinfo.Email);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Wechat)
                        {
                            userinfoDic.Add("Wechat", userinfo.Wechat);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Reference)
                        {
                            userinfoDic.Add("Reference", userinfo.Reference);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.InviteCode)
                        {
                            userinfoDic.Add("InviteCode", userinfo.InviteCode);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.ThirdCardNo)
                        {
                            userinfoDic.Add("ThirdCardNo", userinfo.ThirdCardNo);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.CarNO)
                        {
                            userinfoDic.Add("CarNO", userinfo.CarNO);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Gender)
                        {
                            userinfoDic.Add("Gender", userinfo.Gender.ToString());
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Education)
                        {
                            userinfoDic.Add("Education", userinfo.Education.ToString());
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Marital)
                        {
                            userinfoDic.Add("Marital", userinfo.Marital.ToString());
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.HasChildren)
                        {
                            userinfoDic.Add("HasChildren", userinfo.HasChildren.ToString());
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Income)
                        {
                            userinfoDic.Add("Income", userinfo.Income.ToString());
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Conveyance)
                        {
                            userinfoDic.Add("Conveyance", userinfo.Conveyance.ToString());
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.IsPostal)
                        {
                            userinfoDic.Add("IsPostal", userinfo.IsPostal.ToString());
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Birthday)
                        {
                            userinfoDic.Add("Birthday", userinfo.Birthday.ToString());
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.ChildrenCount)
                        {
                            userinfoDic.Add("ChildrenCount", userinfo.ChildrenCount.ToString());
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Age)
                        {
                            value = userinfo.Age.ToString();
                            if (userinfo.Birthday.HasValue)
                            {
                                //生日填写过的以生日为准计算年龄
                                var nowNum = 0;
                                var birNum = 0;
                                if (int.TryParse(DateTime.Now.ToString("yyyyMMdd"), out nowNum) &&
                                    int.TryParse(userinfo.Birthday.Value.ToString("yyyyMMdd"), out birNum))
                                {
                                    value = ((nowNum - birNum) / 10000).ToString();
                                }
                            }
                            userinfoDic.Add("Age", value);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Hobby)
                        {
                            if (userinfo.HobbyList==null) {
                                userinfo.HobbyList = new List<Enum.ITC.Hobby>();
                            }
                            userinfoDic.Add("Hobby", string.Join(",", userinfo.HobbyList));
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.FocusInfo)
                        {
                            if (userinfo.FocusInfoList == null)
                            {
                                userinfo.FocusInfoList = new List<Enum.ITC.FocusInfo>();
                            }
                            userinfoDic.Add("FocusInfoList", string.Join(",", userinfo.FocusInfoList));
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.AcceptInfoType)
                        {
                            if (userinfo.AcceptInfoTypeList == null)
                            {
                                userinfo.AcceptInfoTypeList = new List<Enum.ITC.AcceptInfoType>();
                            }
                            userinfoDic.Add("AcceptInfoTypeList", string.Join(",", userinfo.AcceptInfoTypeList));
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.ShoppingInterest)
                        {
                            if (userinfo.ShoppingInterestList == null)
                            {
                                userinfo.ShoppingInterestList = new List<Enum.ITC.ShoppingInterest>();
                            }
                            userinfoDic.Add("ShoppingInterestList", string.Join(",", userinfo.ShoppingInterestList));
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.ActiveInterest)
                        {
                            if (userinfo.ActiveInterestList == null)
                            {
                                userinfo.ActiveInterestList = new List<Enum.ITC.ActiveInterest>();
                            }
                            userinfoDic.Add("ActiveInterestList", string.Join(",", userinfo.ActiveInterestList));
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Province)
                        {
                            userinfoDic.Add("ProvincialAreas", userinfo.ProvincialAreas);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Credentials)
                        {
                            userinfoDic.Add("Credentials", userinfo.Credentials);
                            //userinfoDic.Add("CredentialsType",userinfo.CredentialsType.ToString());
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.ChildrenBirthday1)
                        {
                            value = userinfo.ChildrenBirthday1.HasValue ? userinfo.ChildrenBirthday1.Value.ToLocalTime().ToString("yyyy-MM-dd") : "";
                            userinfoDic.Add("ChildrenBirthday1", value);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.ChildrenBirthday2)
                        {
                            value = userinfo.ChildrenBirthday2.HasValue ? userinfo.ChildrenBirthday2.Value.ToLocalTime().ToString("yyyy-MM-dd") : "";
                            userinfoDic.Add("ChildrenBirthday2", value);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.ChildrenBirthday3)
                        {
                            value = userinfo.ChildrenBirthday3.HasValue ? userinfo.ChildrenBirthday3.Value.ToLocalTime().ToString("yyyy-MM-dd") : "";
                            userinfoDic.Add("ChildrenBirthday3", value);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark1)
                        {
                            userinfoDic.Add("Remark1", userinfo.Remark1);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark2)
                        {
                            userinfoDic.Add("Remark2", userinfo.Remark2);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark3)
                        {
                            userinfoDic.Add("Remark3", userinfo.Remark3);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark4)
                        {
                            userinfoDic.Add("Remark4", userinfo.Remark4);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark5)
                        {
                            userinfoDic.Add("Remark5", userinfo.Remark5);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark6)
                        {
                            userinfoDic.Add("Remark6", userinfo.Remark6);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark7)
                        {
                            userinfoDic.Add("Remark7", userinfo.Remark7);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark8)
                        {
                            userinfoDic.Add("Remark8", userinfo.Remark8);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark9)
                        {
                            userinfoDic.Add("Remark9", userinfo.Remark9);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark10)
                        {
                            userinfoDic.Add("Remark10", userinfo.Remark10);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark11)
                        {
                            userinfoDic.Add("Remark11", userinfo.Remark11);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark12)
                        {
                            userinfoDic.Add("Remark12", userinfo.Remark12);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark13)
                        {
                            userinfoDic.Add("Remark13", userinfo.Remark13);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark14)
                        {
                            userinfoDic.Add("Remark14", userinfo.Remark14);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark15)
                        {
                            userinfoDic.Add("Remark15", userinfo.Remark15);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark16)
                        {
                            userinfoDic.Add("Remark16", userinfo.Remark16);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark17)
                        {
                            userinfoDic.Add("Remark17", userinfo.Remark17);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark18)
                        {
                            userinfoDic.Add("Remark18", userinfo.Remark18);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark19)
                        {
                            userinfoDic.Add("Remark19", userinfo.Remark19);
                        }
                        else if (item.OpenMallCardField == OpenMallCardField.Remark20)
                        {
                            userinfoDic.Add("Remark20", userinfo.Remark20);
                        }
                        if (item.Type == MallCardFieldsType.ProCityArea)
                        {
                            userinfoDic.Add("Remark20", userinfo.Remark20);
                        }
                        if (isCredentials) {

                            userinfoDic.Add("CredentialsType", userinfo.CredentialsType.ToString());
                        }
                    }
                }
            }
            return userinfoDic;
        }
    }
}
