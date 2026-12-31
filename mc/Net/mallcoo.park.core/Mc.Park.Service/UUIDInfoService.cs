using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Entity;
using Mc.Park.Service.ContractModel;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public class UUIDInfoService : BasicParkService
    {
        /// <summary>
        /// UUID更新对应订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AddUuidInfoResponse> AddUuidInfo(AddUuidInfoRequest request)
        {
            AddUuidInfoResponse result = new AddUuidInfoResponse();

            try
            {
                if (string.IsNullOrEmpty(request.UUID))
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "UUID为空";
                    return result;
                }
                var uuidInfo = await _uuidInfoRepo.GetAsync(x => x.UUID.Equals(request.UUID));
                if (request.UID <= 0)
                {
                    if (uuidInfo == null)
                    {
                        uuidInfo = new UuidInfo();
                        uuidInfo.UUID = request.UUID;
                        // await _uuidInfoRepo.InsertAsync(uuidInfo);
                        await _uuidInfoRepo.FindOneAndUpdateAsync(x => x.UUID == request.UUID, uuidInfo, true, writeConcern: WriteConcern.Acknowledged);
                    }
                }
                else
                {
                    if (uuidInfo == null || string.IsNullOrWhiteSpace(request.UUID))
                    {
                        return result;
                    }
                    // 添加UUID更新任务
                    await uUIDUpdateTaskRepo.InsertAsync(new UUIDUpdateTask()
                    {
                        UUID = request.UUID,
                        MallID = request.MallID,
                        UID = request.UID,
                        UUIDInfoID = uuidInfo.ID
                    });
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }
            return result;
                }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUUidInfoResponse> GetUuidInfo(GetUUidInfoRequest request)
        {
            GetUUidInfoResponse res = new GetUUidInfoResponse();
            res.Data = new UuidInfoResult();

            try
            {
                var result = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetLightUIDAsync(new GetLightUIDRequest()
                {
                    AppType = (Mc.Mall.Enum.DataSource)(request.AppType),
                    MallID = request.MallID,
                    APPUUID = request.APPUUID
                });
                if (result.Code == 1 && result.Data != null)
                {
                    res.Data.LightUID = result.Data.LightUID;
                }
            }
            catch (Exception ex)
            {
            }

            return res;
        }
    }
}
