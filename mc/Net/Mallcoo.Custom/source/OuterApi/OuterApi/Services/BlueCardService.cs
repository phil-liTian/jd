using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using OuterApi.Models;
using OuterApi.Util;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace OuterApi.Services
{
    /// <summary>
    /// 蓝卡接口数据处理服务
    /// </summary>
    public partial class BlueCardService
    {
        /// <summary>
        /// 入场
        /// </summary>
        /// <typeparam name="T">MallcooRequestParkingModel</typeparam>
        /// <param name="requestContent"></param>
        /// <param name="ip"></param>
        /// <returns></returns>
        public async Task<BlueCardResponseParkingEnterModel> ParkingEnter(long mallID, string requestContent, string ip)
        {
            return await Parking<BlueCardRequestParkingEnterModel, BlueCardResponseParkingEnterModel, MallcooRequestParkingEnterModel, MallcooResponseParkingEnterModel>(mallID, Config.MallcooEnterUrl, requestContent, ip);
        }
        /// <summary>
        /// 出场
        /// </summary>
        /// <typeparam name="T">MallcooRequestParkingModel</typeparam>
        /// <param name="requestContent"></param>
        /// <param name="ip"></param>
        /// <returns></returns>
        public async Task<BlueCardResponseParkingExitModel> ParkingExit(long mallID, string requestContent, string ip)
        {
            return await Parking<BlueCardRequestParkingExitModel, BlueCardResponseParkingExitModel, MallcooRequestParkingExitModel, MallcooResponseParkingExitModel>(mallID, Config.MallcooExitUrl, requestContent, ip);
        }
        /// <summary>
        /// 转换蓝卡接口信息
        /// </summary>
        /// <typeparam name="T">IBlueCardRequestParkingModel, ILogModel</typeparam>
        /// <typeparam name="U">BlueCardResponseParkingModel, ILogModel, new()</typeparam>
        /// <typeparam name="W">MallcooRequestParkingModel, ILogModel, new()</typeparam>
        /// <typeparam name="X">MallcooResponseParkingModel, ILogModel</typeparam>
        /// <param name="requestContent"></param>
        /// <param name="ip"></param>
        /// <returns></returns>
        public async Task<U> Parking<T, U, W, X>(long mallID, string apiName, string requestContent, string ip)
            where T : BlueCardRequestParkingModel, IBlueCardRequestParkingModel, ILogModel
            where U : BlueCardResponseParkingModel, ILogModel, new()
            where W : MallcooRequestParkingModel, ILogModel, new()
            where X : MallcooResponseParkingModel, ILogModel
        {
            string logID = Guid.NewGuid().ToString("N");
            T model = JsonConvert.DeserializeObject<T>(requestContent);
            //记录蓝卡传入数据
            await Log.WriteLogAsync(requestContent, logID, model.GetLogTitle() + "请求IP: " + ip);
            U result = Activator.CreateInstance<U>(); ;
            try
            {
                var record_list = model.GetRecord_List();
                if (record_list != null && record_list.Count() > 0)
                {
                    foreach (var item in record_list)
                    {
                        if (string.IsNullOrEmpty(item.GetPlateNo()))
                        {
                            continue;
                        }
                        var mallcooRequestParkingModel = Activator.CreateInstance<W>();
                        mallcooRequestParkingModel.SetData(model.GetParkCode(), item.GetPlateNo(), ConvertTime(item.GetTime()), item.GetTradeID(), model.Header);
                        string requestContentString = JsonConvert.SerializeObject(mallcooRequestParkingModel);
                        //记录传入猫酷开放平台数据
                        await Log.WriteLogAsync(requestContentString, logID, mallcooRequestParkingModel.GetLogTitle(), false);

                        //同步调用
                        //调用Mallcoo开放平台
                        string responseContentString = await MallcooAPIClient.GetInstance.PostAsync(mallID, apiName, requestContentString);
                        var mallcooResponseModel = Activator.CreateInstance<X>();
                        //记录猫酷开放平台返回结果
                        await Log.WriteLogAsync(responseContentString, logID, mallcooResponseModel.GetLogTitle(), false);
                        mallcooResponseModel = JsonConvert.DeserializeObject<X>(responseContentString);

                        if (mallcooResponseModel.Code != 1)
                        {
                            result.status = "fail";
                            result.memo = mallcooResponseModel.Message;
                            //break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.status = "fail";
                result.memo = ex.Message;
            }
            //记录返回给蓝卡的结果
            await Log.WriteLogAsync(result, logID, Environment.NewLine, null, true);
            return result;
        }
        /// <summary>
        /// 将蓝卡的时间格式转换为猫酷的
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private string ConvertTime(string time)
        {
            if (!string.IsNullOrEmpty(time))
            {
                //time长度为13位时末尾补零
                if (time.Length == 13)
                {
                    time += "0";
                }
                return $"{time.Substring(0, 4)}-{time.Substring(4, 2)}-{time.Substring(6, 2)} {time.Substring(8, 2)}:{time.Substring(10, 2)}:{time.Substring(12, 2)}";
            }
            return "";
        }
    }
}