using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.GHHL;
using Mc.Custom.ClientApp.Repository.Mall;
using Mc.Custom.ClientApp.Service.ContractModel.HL;
using Mc.Custom.Entity.GHHL;
using Mc.Custom.Entity.Point;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class CustomOAService:BaseBusiness
    {

        #region 港汇恒隆 绿宝地锁

        static FloorLockLiftRecordRepo floorLockRecordRepo => RepositoryContainer.Resolve<FloorLockLiftRecordRepo>();

        /// <summary>
        /// 管理员 获取地锁列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<FloorLockListModelResponse> AdminGetFloorLockList(GetMemberProfileRequest request)
        {
            var result = new FloorLockListModelResponse();
            if (request == null)
            {
                result.Code = (int)CodeEnum.ParamsError;
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetFloorLockList",
                Args = new List<string> { request.MallID.ToString() }
            })).ConfigureAwait(false);

            if (member.Code != (int)CodeEnum.Success)
                return new FloorLockListModelResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<List<FloorLockListModel>>(member.Data);
            List<FloorLockListModel> data = new List<FloorLockListModel>();
            if (bindResObj.Count > 0)
            {
                Dictionary<string, Tuple<string, int>> parkingSpotConfig = new Dictionary<string, Tuple<string, int>>
                {
                    //上海恒隆
                    {"C152", new Tuple<string, int>("VIP 1 (B2-C152)", 20)},
                    {"01", new Tuple<string, int>("VIP 2 (B2-C151)", 19)},
                    {"02", new Tuple<string, int>("VIP 3 (B2-C150)", 18)},
                    {"03", new Tuple<string, int>("VIP 5 (B2-C149)", 17)},
                    {"04", new Tuple<string, int>("VIP 6 (B2-C148)", 16)},
                    {"05", new Tuple<string, int>("VIP 7 (B2-C147)", 15)},
                    {"06", new Tuple<string, int>("VIP 8 (B2-C146)", 14)},
                    {"C145", new Tuple<string, int>("VIP 9 (B2-C145)", 13)},
                    {"C144", new Tuple<string, int>("VIP 10 (B2-C144)", 12)},
                    {"C136", new Tuple<string, int>("VIP A (B2-C136)", 11)},
                    {"C135", new Tuple<string, int>("VIP B (B2-C135)", 10)},
                    {"C134", new Tuple<string, int>("VIP C (B2-C134)", 9)},
                    {"C133", new Tuple<string, int>("VIP D (B2-C133)", 8)},
                    {"C130", new Tuple<string, int>("VIP E (B2-C130)", 7)},
                    {"C129", new Tuple<string, int>("VIP F (B2-C129)", 6)},
                    {"C128", new Tuple<string, int>("VIP G (B2-C128)", 5)},
                    {"C127", new Tuple<string, int>("VIP H (B2-C127)", 4)},
                    //无锡恒隆
                    {"B2-A027", new Tuple<string, int>("VIP 1 (B2-A027)", 18)},
                    {"B2-A028", new Tuple<string, int>("VIP 2 (B2-A028)", 17)},
                    {"B2-A029", new Tuple<string, int>("VIP 3 (B2-A029)", 16)},
                    {"B2-A030", new Tuple<string, int>("VIP 4 (B2-A030)", 15)},
                    {"B2-A031", new Tuple<string, int>("VIP 5 (B2-A031)", 12)},
                    {"B2-A032", new Tuple<string, int>("VIP 6 (B2-A032)", 11)},
                    {"B2-A033", new Tuple<string, int>("VIP 7 (B2-A033)", 10)},
                    {"B2-A034", new Tuple<string, int>("VIP 8 (B2-A034)", 9)},
                    {"B2-A035", new Tuple<string, int>("VIP 9 (B2-A035)", 8)},
                    {"B2-A036", new Tuple<string, int>("VIP 10 (B2-A036)", 7)},
                    {"B2-A037", new Tuple<string, int>("VIP 11 (B2-A037)", 6)},
                    {"B2-A038", new Tuple<string, int>("VIP 12 (B2-A038)", 5)},
                    {"B2-A039", new Tuple<string, int>("VIP 15 (B2-A039)", 4)},
                    {"B2-A040", new Tuple<string, int>("VIP 16 (B2-A040)", 3)},
                    {"B2-A041", new Tuple<string, int>("VIP 17 (B2-A041)", 2)},
                    {"B2-A042", new Tuple<string, int>("VIP 18 (B2-A042)", 1)}
                };

                foreach (var c in bindResObj)
                {
                    Tuple<string, int> parkItem;
                    if (parkingSpotConfig.TryGetValue(c.name, out parkItem))
                    {
                        c.name = parkItem.Item1;
                        c.rank = parkItem.Item2;
                    }
                    else
                    {
                        c.name = c.name;
                    }

                    #region 车位名称转换
                    //switch (c.name)
                    //{
                    //    case "C152":
                    //        c.name = "VIP 1 (B2-C152) ";
                    //        c.rank = 20;
                    //        break;
                    //    case "01":
                    //        c.name = "VIP 2 (B2-C151) ";
                    //        c.rank = 19;
                    //        break;
                    //    case "02":
                    //        c.name = "VIP 3 (B2-C150) ";
                    //        c.rank = 18;
                    //        break;
                    //    case "03":
                    //        c.name = "VIP 5 (B2-C149) ";
                    //        c.rank = 17;
                    //        break;
                    //    case "04":
                    //        c.name = "VIP 6 (B2-C148) ";
                    //        c.rank = 16;
                    //        break;
                    //    case "05":
                    //        c.name = "VIP 7 (B2-C147) ";
                    //        c.rank = 15;
                    //        break;
                    //    case "06":
                    //        c.name = "VIP 8 (B2-C146) ";
                    //        c.rank = 14;
                    //        break;
                    //    case "C145":
                    //        c.name = "VIP 9 (B2-C145) ";
                    //        c.rank = 13;
                    //        break;
                    //    case "C144":
                    //        c.name = "VIP 10 (B2-C144) ";
                    //        c.rank = 12;
                    //        break;
                    //    case "C136":
                    //        c.name = "VIP A (B2-C136) ";
                    //        c.rank = 11;
                    //        break;
                    //    case "C135":
                    //        c.name = "VIP B (B2-C135) ";
                    //        c.rank = 10;
                    //        break;
                    //    case "C134":
                    //        c.name = "VIP C (B2-C134) ";
                    //        c.rank = 9;
                    //        break;
                    //    case "C133":
                    //        c.name = "VIP D (B2-C133) ";
                    //        c.rank = 8;
                    //        break;
                    //    case "C130":
                    //        c.name = "VIP E (B2-C130) ";
                    //        c.rank = 7;
                    //        break;
                    //    case "C129":
                    //        c.name = "VIP F (B2-C129) ";
                    //        c.rank = 6;
                    //        break;
                    //    case "C128":
                    //        c.name = "VIP G (B2-C128) ";
                    //        c.rank = 5;
                    //        break;
                    //    case "C127":
                    //        c.name = "VIP H (B2-C127) ";
                    //        c.rank = 4;
                    //        break;
                    //    default:
                    //        c.name = c.name;
                    //        break;
                    //}
                    #endregion

                    if (c.upDownState == 0 && (c.csbState == 0 || c.csbState == 3 || c.csbState == 2) && c.onlineState == 1)
                    {
                        data.Add(c);
                    }
                }
            }
            if (data.Count <= 0)
            {
                return new FloorLockListModelResponse { Code = 0, Message = "当前无可用地锁停车位" };
            }
            data.Sort((a, b) => b.rank.CompareTo(a.rank));
            return new FloorLockListModelResponse { Code = 1, Data = data, Message = member.Message };

        }

        /// <summary>
        /// 管理员 确认降锁 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AdminConfirmFloorLockUpdownState(GetFloorLockListRequest request)
        {
            var result = new ResponseModel();

            if (request == null)
            {
                result.Code = (int)CodeEnum.ParamsError;
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "SetFloorLockUpdownState",
                Args = new List<string> { request.LockMac, "1" }
            })).ConfigureAwait(false);

            var record = new FloorLockLiftRecord
            {
                MallID = request.MallID,
                UID = 666,
                //CarNo = request.CarNo,//管理员无车牌降锁
                LockName = request.LockName,
                LockMac = request.LockMac
            };

            if (member.Code != (int)CodeEnum.Success)
            {
                var msg = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message;
                record.State = 2;
                record.Message = msg;
                await floorLockRecordRepo.InsertAsync(record);

                return new ResponseModel { Code = (int)CodeEnum.Error, Message = msg };
            }

            //降锁成功，记录入表
            record.State = 1;
            await floorLockRecordRepo.InsertAsync(record);

            return new ResponseModel { Code = 1, Message = "降锁成功" };

        }
        /// <summary>
        /// 降锁记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<FloorLockLiftRecordResponse> AdminGetFloorLockLiftRecord(GetFloorLockListRequest request)
        {
            var result = new FloorLockLiftRecordResponse();

            var record = await floorLockRecordRepo.GetFloorLockLiftRecordAsync(request.MallID, 666);

            if (record == null && record.Count <= 0)
            {
                result.Code = 0;
                result.Message = "暂无数据";
                return result;
            }
            var recordData = Mc.Util.ModelConverter.ConvertObject<List<FloorLockLiftRecord>, List<FloorLockLiftRecordModel>>(record);
            result.Data = recordData;
            return result;

        }
        #endregion

    }
}
