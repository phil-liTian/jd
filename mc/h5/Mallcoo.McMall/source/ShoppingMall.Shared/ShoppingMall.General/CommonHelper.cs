using Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.CMS.BusinessModel;
using System.Net;

namespace ShoppingMall.General
{
    /// <summary>
    /// 通用的帮助类
    /// </summary>
    public class CommonHelper
    {
        #region 身份证号结构验证
        /// <summary>
        /// 身份证结构验证
        /// </summary>
        /// <param name="iDCard"></param>
        /// <returns></returns>
        public static bool CheckIDCard(string iDCard)
        {
            if (iDCard.Length == 18)
            {
                bool check = CheckIDCard18(iDCard);
                return check;
            }
            else if (iDCard.Length == 15)
            {
                bool check = CheckIDCard15(iDCard);
                return check;
            }
            else
            {
                return false;
            }
        }
        private static bool CheckIDCard18(string Id)
        {
            long n = 0;
            if (long.TryParse(Id.Remove(17), out n) == false || n < Math.Pow(10, 16) || long.TryParse(Id.Replace('x', '0').Replace('X', '0'), out n) == false)
            {
                return false;//数字验证
            }
            string address = "11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91";
            if (address.IndexOf(Id.Remove(2)) == -1)
            {
                return false;//省份验证
            }
            string birth = Id.Substring(6, 8).Insert(6, "-").Insert(4, "-");
            DateTime time = new DateTime();
            if (DateTime.TryParse(birth, out time) == false)
            {
                return false;//生日验证
            }
            string[] arrVarifyCode = ("1,0,x,9,8,7,6,5,4,3,2").Split(',');
            string[] Wi = ("7,9,10,5,8,4,2,1,6,3,7,9,10,5,8,4,2").Split(',');
            char[] Ai = Id.Remove(17).ToCharArray();
            int sum = 0;
            for (int i = 0; i < 17; i++)
            {
                sum += int.Parse(Wi[i]) * int.Parse(Ai[i].ToString());
            }
            int y = -1;
            Math.DivRem(sum, 11, out y);
            if (arrVarifyCode[y] != Id.Substring(17, 1).ToLower())
            {
                return false;//校验码验证
            }
            return true;//符合GB11643-1999标准
        }
        private static bool CheckIDCard15(string Id)
        {
            long n = 0;
            if (long.TryParse(Id, out n) == false || n < Math.Pow(10, 14))
            {
                return false;//数字验证
            }
            string address = "11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91";
            if (address.IndexOf(Id.Remove(2)) == -1)
            {
                return false;//省份验证
            }
            string birth = Id.Substring(6, 6).Insert(4, "-").Insert(2, "-");
            DateTime time = new DateTime();
            if (DateTime.TryParse(birth, out time) == false)
            {
                return false;//生日验证
            }
            return true;//符合15位身份证标准
        }

        #endregion

        /// <summary>
        /// 获取本地服务器信息
        /// </summary>
        /// <returns></returns>
        public static Tuple<string, string> GetLocalServerInfo()
        {
            string hostName = Dns.GetHostName();   //获取本机名
            IPHostEntry localhost = Dns.GetHostEntry(hostName);   //获取IPv6地址
            IPAddress localaddr = localhost.AddressList[1];

            return new Tuple<string, string>(hostName, localaddr.ToString());
        }

        #region 获取用户信息

        /// <summary>
        /// 根据用户ID，商场ID获取用户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static User GetUserByID(long mallID, long uid)
        {
            var getBatchUserRequest = new Mc.ClientUser.Service.ContractModel.GetUserBatchRequest()
            {
                GetList = new List<Mc.ClientUser.Service.ContractModel.GetUserBatchModel>()
            };
            getBatchUserRequest.GetList.Add(new Mc.ClientUser.Service.ContractModel.GetUserBatchModel() { MallID = mallID, ParaType = 1, ParaValue = uid.ToString(), RefID = uid.ToString() });

            var getBatchUserResponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatch(getBatchUserRequest);
            if (getBatchUserResponse.Code != (int)CodeEnum.Success || getBatchUserResponse.Data == null || getBatchUserResponse.Data.UserBatchDic == null)
            {
                return null;
            }

            var userModel = getBatchUserResponse.Data.UserBatchDic.Values.FirstOrDefault();
            return new User() { ID = userModel.UserID, Mobile = userModel.Mobile, NickName = userModel.NickName, Name = userModel.NickName };
        }

        /// <summary>
        /// 根据商场IDs,用户ID集合，批量获取用户信息集合
        /// </summary>
        /// <param name="mallIDs"></param>
        /// <param name="userIDs"></param>
        /// <returns></returns>
        public static List<User> GetByIDs(List<long> mallIDs, List<long> userIDs)
        {
            #region 获取用户列表

            var getBatchUserRequest = new Mc.ClientUser.Service.ContractModel.GetBatchUserRequest()
            {
                MallIDList = mallIDs,
                UserIDList = userIDs
            };
            var getBatchUserResponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBatchUser(getBatchUserRequest);
            if (getBatchUserResponse.Code != (int)CodeEnum.Success || getBatchUserResponse.Data == null)
            {
                return null;
            }

            #endregion

            #region 获取用户基本信息 - 昵称，名称

            var GetBatchUserInfoRequest = new Mc.ClientUser.Service.ContractModel.GetBatchUserInfoRequest()
            {
                UserIDList = userIDs
            };
            var getBatchUserInfoResponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBatchUserInfo(GetBatchUserInfoRequest);
            if (getBatchUserInfoResponse.Code != (int)CodeEnum.Success || getBatchUserInfoResponse.Data == null)
            {
                return null;
            }

            var userInfosDic = getBatchUserInfoResponse.Data.ToDictionary(x => x.UID);

            #endregion

            #region 拼接结果集
            List<User> data = new List<User>();

            getBatchUserResponse.Data.ForEach(A =>
            {
                data.Add(new User() { ID = A.ID, Mobile = A.Mobile, NickName = userInfosDic[A.ID].UserName, Name = userInfosDic[A.ID].UserName });
            });
            #endregion

            return data;
        }
        #endregion
    }
}
