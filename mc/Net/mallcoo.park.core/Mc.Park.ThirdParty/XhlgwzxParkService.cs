using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    [Obsolete]
    public class XhlgwzxParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 商场ID 测试|10055  正式|10011
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public XhlgwzxParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 车辆停放位置
        /// <summary>
        /// 车辆停放位置查询接口
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 4)
        {
            string err = string.Empty;
            string pn = System.Web.HttpUtility.UrlEncode(plateNo, Encoding.GetEncoding("UTF-8")).ToUpper();
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();
            //pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
            string time = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
            string token = string.Format("/webapi/service/pms/getCarLocListplateNo={0}&pageNo={1}&pageSize={2}&appkey={3}&time={4}{5}", pn, pageIndex, pageSize, ParkEncryptKey, time, Token);
            string MD5 = EncryptHelper.StrToMd5All(token);
            
            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                {
                    pn,
                    pageIndex.ToString(),
                    pageSize.ToString(),
                    ParkEncryptKey,
                    time,
                    MD5
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["errorCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"]["list"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new List<CarLocInfo>();
                            foreach (var pls in array)
                            {
                                res.Data.Add(new CarLocInfo()
                                {
                                    
                                    PlateNo = (string)pls["plateNo"],
                                    ParkID = (int)pls["parkId"],
                                    ParkName = (string)pls["parkName"],
                                    SpaceNo = ((string)pls["spaceNo"]).Replace(string.Concat((string)pls["floorName"], "#"), ""),//停车位编号
                                    FloorName = (string)pls["floorName"],//楼层名称
                                    CarImage = (string)pls["carImage"],//车辆图片
                                    EntryTime = (string)pls["inTime"],//进场时间
                                    ParkingMinutes = (string)pls["parkTime"],//已停放时长
                                });
                            }
                        }
                    }
                    else
                    {
                        err = (string)contentJO["errorMessage"];
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }

            return res;
        }
        #endregion
    }
}
