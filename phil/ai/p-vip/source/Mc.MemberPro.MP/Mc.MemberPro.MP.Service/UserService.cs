using Mc.ClientUser.Service.ContractModel;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Service
{
    /// <summary>
    /// 用户service
    /// </summary>
    public class UserService
    {
        public UserService()
        {

        }

        /// <summary>
        /// 每次最大获取用户数量
        /// </summary>
        private const int GET_USER_MAX_COUNT = 500;

        #region 获取一批指定用户ID的用户信息
        /// <summary>
        /// 获取一批指定用户ID的用户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userIDs"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, UserBatchCModel>> GetUserBatchByIDs(long mallID, IEnumerable<long> userIDs)
        {
            if (userIDs == null || userIDs.Count() == 0)
            {
                return new Dictionary<string, UserBatchCModel>();
            }
            userIDs = userIDs.Distinct();

            Dictionary<string, UserBatchCModel> userDic = new Dictionary<string, UserBatchCModel>(userIDs.Count());

            //按照指定长度分割List集合
            List<IEnumerable<long>> userIDListMerge = SplitListByLength(userIDs);

            //分页查询用户信息
            Dictionary<string, UserBatchCModel> allUserDic = new Dictionary<string, UserBatchCModel>(userIDs.Count());
            foreach (var pageUserIDs in userIDListMerge)
            {
                Dictionary<string, UserBatchCModel> pageUserDic = await GetUserBatchByIDsPage(mallID, pageUserIDs);
                if (pageUserDic != null)
                {
                    allUserDic = allUserDic.Concat(pageUserDic).ToDictionary(x => x.Key, x => x.Value);
                }
            }

            return allUserDic;
        }

        /// <summary>
        /// 按照指定长度分割List集合
        /// </summary>
        /// <param name="userIDs"></param>
        /// <returns></returns>
        private List<IEnumerable<long>> SplitListByLength(IEnumerable<long> userIDs)
        {
            List<IEnumerable<long>> userIDListMerge = new List<IEnumerable<long>>();
            for (int i = 0; i < userIDs.Count(); i += GET_USER_MAX_COUNT)
            {
                userIDListMerge.Add(userIDs.Skip(i).Take(GET_USER_MAX_COUNT));
            }
            return userIDListMerge;
        }

        /// <summary>
        /// 获取一批指定用户ID的用户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userIDs"></param>
        /// <returns></returns>
        private async Task<Dictionary<string, UserBatchCModel>> GetUserBatchByIDsPage(long mallID, IEnumerable<long> userIDs)
        {
            var request = new GetUserBatchRequest()
            {
                GetList = new List<GetUserBatchModel>()
            };
            foreach (long userID in userIDs)
            {
                request.GetList.Add(new GetUserBatchModel()
                {
                    MallID = mallID,
                    ParaType = 1,
                    ParaValue = userID.ToString(),
                    RefID = userID.ToString()
                });
            }
            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(request);
            if (response.Data == null || response.Data.UserBatchDic == null)
            {
                return new Dictionary<string, UserBatchCModel>();
            }
            return response.Data.UserBatchDic;
        }
        #endregion

        #region 将指定的 手机号 或者 会员卡号 转换为UserID
        /// <summary>
        /// 将指定的 手机号 或者 会员卡号 转换为UserID
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <param name="cardNo"></param>
        /// <returns></returns>
        public async Task<long> GetUserIDByCardOrMobile(long mallID, long userID, string mobile, string cardNo)
        {
            if (userID > 0) { return userID; }
            if (string.IsNullOrWhiteSpace(mobile) && string.IsNullOrWhiteSpace(cardNo)) { return 0; }

            string refID = "m_c_1";
            GetUserBatchRequest request = GetUserIDByCardOrMobileRequest(mallID, mobile, cardNo, refID);

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(request);
            if (response.Data == null || response.Data.UserBatchDic == null
                || !response.Data.UserBatchDic.ContainsKey(refID) || response.Data.UserBatchDic[refID] == null)
            {
                return 999999999999;
            }

            return response.Data.UserBatchDic[refID].UserID;
        }

        /// <summary>
        /// 将指定的 手机号 或者 会员卡号 转换为UserID 获取查询入参
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <param name="cardNo"></param>
        /// <param name="refID"></param>
        /// <returns></returns>
        private GetUserBatchRequest GetUserIDByCardOrMobileRequest(long mallID, string mobile, string cardNo, string refID)
        {
            var request = new GetUserBatchRequest() { GetList = new List<GetUserBatchModel>() };
            GetUserBatchModel model = new GetUserBatchModel()
            {
                MallID = mallID,
                RefID = refID
            };
            request.GetList.Add(model);
            if (!string.IsNullOrWhiteSpace(mobile))
            {
                model.ParaType = 2;
                model.ParaValue = mobile;
            }
            else
            {
                model.ParaType = 3;
                model.ParaValue = cardNo;
            }

            return request;
        }
        #endregion

        #region 付费会员实体用户信息补充
        /// <summary>
        /// 付费会员实体用户信息补充
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="memberPlusList"></param>
        public async Task MemberPlusUserInfo(long mallID, List<MemberPlus> memberPlusList)
        {
            if (memberPlusList == null || memberPlusList.Count == 0) { return; }

            //获取对应的用户信息
            IEnumerable<long> userIDs = memberPlusList.Select(x => x.UserID);
            Dictionary<string, UserBatchCModel> userDic = await GetUserBatchByIDs(mallID, userIDs);
            if (userDic == null || userDic.Count == 0) { return; }

            foreach (MemberPlus item in memberPlusList)
            {
                if (!userDic.ContainsKey(item.UserID.ToString())) { continue; }

                UserBatchCModel userModel = userDic[item.UserID.ToString()];
                if (userModel == null) { continue; }

                item.Mobile = userModel.Mobile;
                item.CardNo = userModel.CardNo;
                item.NickName = userModel.NickName;
            }
        }
        #endregion


        #region 付费会员订单实体用户信息补充
        /// <summary>
        /// 付费会员实体用户信息补充
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="memberPlusList"></param>
        public async Task MemberPlusOrderUserInfo(long mallID, List<Order> orderList)
        {
            if (orderList == null || orderList.Count == 0) { return; }

            //获取对应的用户信息
            IEnumerable<long> userIDs = orderList.Select(x => x.UserID);
            Dictionary<string, UserBatchCModel> userDic = await GetUserBatchByIDs(mallID, userIDs);
            if (userDic == null || userDic.Count == 0) { return; }

            foreach (Order item in orderList)
            {
                if (!userDic.ContainsKey(item.UserID.ToString())) { continue; }

                UserBatchCModel userModel = userDic[item.UserID.ToString()];
                if (userModel == null) { continue; }

                item.Mobile = userModel.Mobile;
                item.CardNo = userModel.CardNo;
                item.NickName = userModel.NickName;
            }
        }
        #endregion

        #region 付费会员权益发放记录实体用户信息补充
        /// <summary>
        /// 付费会员实体用户信息补充
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="memberPlusList"></param>
        public async Task PrivilegeRecordUserInfo(long mallID, List<PrivilegeRecord> privilegeRecordList)
        {
            if (privilegeRecordList == null || privilegeRecordList.Count == 0) { return; }

            //获取对应的用户信息
            IEnumerable<long> userIDs = privilegeRecordList.Select(x => x.UserID);
            Dictionary<string, UserBatchCModel> userDic = await GetUserBatchByIDs(mallID, userIDs);
            if (userDic == null || userDic.Count == 0) { return; }

            foreach (PrivilegeRecord item in privilegeRecordList)
            {
                if (!userDic.ContainsKey(item.UserID.ToString())) { continue; }

                UserBatchCModel userModel = userDic[item.UserID.ToString()];
                if (userModel == null) { continue; }

                item.Mobile = userModel.Mobile;
                item.CardNo = userModel.CardNo;
                item.NickName = userModel.NickName;
            }
        }
        #endregion

        #region 付费会员权益发放记录实体用户信息补充
        /// <summary>
        /// 付费会员实体用户信息补充
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="memberPlusList"></param>
        public async Task RedeemCodeDetailUserInfo(long mallID, List<RedeemCodeDetail> codeDetail)
        {
            if (codeDetail == null || codeDetail.Count == 0) { return; }

            //获取对应的用户信息
            IEnumerable<long> userIDs = codeDetail.Select(x => x.UserID);
            Dictionary<string, UserBatchCModel> userDic = await GetUserBatchByIDs(mallID, userIDs);
            if (userDic == null || userDic.Count == 0) { return; }

            foreach (RedeemCodeDetail item in codeDetail)
            {
                if (!userDic.ContainsKey(item.UserID.ToString())) { continue; }

                UserBatchCModel userModel = userDic[item.UserID.ToString()];
                if (userModel == null) { continue; }

                item.Mobile = userModel.Mobile;
                item.CardNo = userModel.CardNo;
            }
        }
        #endregion
    }
}
