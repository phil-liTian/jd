using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.Park.ThirdParty
{
    public class DLHLParkService : SubinParkServiceV2
    {
        //大连恒隆 mallid=10204（正式），mallid=10205（测试）  厂商：速宾
        /// <param name="isProduct"></param>
        #region 构造函数
        public DLHLParkService(long mid, bool isProduct = false, long pid = 0)
              : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 找车
        /// <summary>
        /// 找车
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 4)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();

            try
            {
                //pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                {
                    plateNo,
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    XmlDocument docRoot = new XmlDocument();
                    docRoot.XmlResolver = null;
                    docRoot.LoadXml(result.Data.Response);
                    JObject contentJO = JObject.Parse(docRoot.InnerText);
                    if (contentJO["ResCode"] != null && (byte)contentJO["ResCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["Data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            //totalCount = (int)contentJO["totalNum"];
                            res.Data = new List<CarLocInfo>();
                            foreach (var pls in array)
                            {
                                res.Data.Add(new CarLocInfo()
                                {
                                    ParkID = (int)pls["ParkId"],
                                    ParkName = (string)pls["ParkName"],
                                    FloorName = (string)pls["ParkName"],//楼层名称
                                    AreaName = (string)pls["Aera"],//区域
                                    SpaceNo = (string)pls["SpaceNo"],//停车位编号
                                    PlateNo = (string)pls["PlateNo"],//车牌号
                                    CarImage = (string)pls["ImagePath"],//车辆图片
                                    EntryTime = (string)pls["EntryTime"],//进场时间
                                    ParkingMinutes = (DateTime.Now - DateTime.Parse((string)pls["EntryTime"])).TotalMinutes.ToString("0."),//已停放时长
                                });
                            }
                        }
                    }
                    else
                    {
                        err = (string)contentJO["ResMsg"];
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

        #region 获取空余车位数
        /// <summary>
        /// 获取空余车位数
        /// </summary>
        /// <param name="floorId">楼层ID ( >0: 查询指定楼层的空余车位数0：查询所有楼层的空余车位数(分组)-1：不使用楼层作为条件来分组显示；)</param>
        /// <param name="areaId">分区ID ( >0：查询指定区域的空余车位数0：查询所有区域的空余车位数(分组)-1：不使用区域作为条件来分组显示；)</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<FreeSpaceNumInfo>>> GetFreeSpaceNum(string parkId = "-1", int floorId = -1, int areaId = -1)
        {
            string err = string.Empty; ;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<FreeSpaceNumInfo>> res = new ResponseModel<List<FreeSpaceNumInfo>>();

            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string> { }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    XmlDocument docRoot = new XmlDocument();
                    docRoot.XmlResolver = null;
                    docRoot.LoadXml(result.Data.Response);
                    JObject contentJO = JObject.Parse(docRoot.InnerText);
                    if (contentJO["ResCode"] != null && (byte)contentJO["ResCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["Data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new List<FreeSpaceNumInfo>();
                            for (int i = 0; i < array.Count; i++)
                            {
                                res.Data.Add(new FreeSpaceNumInfo()
                                {
                                    ParkCode = (string)array[i]["ParkId"],
                                    ParkName = (string)array[i]["ParkName"],
                                    FreeSpaceNum = (int)array[i]["FreeSpaceNum"]//剩余车位数
                                });
                            }
                        }
                    }
                    else
                    {
                        err = (string)contentJO["ResMsg"];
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
