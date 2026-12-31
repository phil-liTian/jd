using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 获取二维码
    /// </summary>
    public class CreateRCodeService
    {
        /// <summary>
        /// 异步
        /// </summary>
        private CreateRCodeRepository createQCode
        {
            get
            {
                return RepositoryContainer.Resolve<CreateRCodeRepository>();
            }
        }

        /// <summary>
        /// 同步
        /// </summary>
        private CreateRCodeRepository_Sync createQCode_sync
        {
            get
            {
                return RepositoryContainer.Resolve<CreateRCodeRepository_Sync>();
            }
        }

        /// <summary>
        /// 判断是否已经启动生成
        /// </summary>
        /// <param name="ticketCodeID">小票二维码</param>
        /// <param name="deliverPointID">投放点ID</param>
        /// <returns></returns>
        public async Task<bool> SearchByTimeSlot(long ticketCodeID, long deliverPointID)
        {
            return await createQCode.SearchByTimeSlot(ticketCodeID: ticketCodeID, deliverPointID: deliverPointID);
        }
        /// <summary>
        /// 修改生成状态
        /// </summary>
        /// <param name="ticketCodeID"></param>
        /// <param name="deliverPointID"></param>
        /// <returns></returns>
        public async Task<bool> ContinueGenerate(long ticketCodeID, long deliverPointID)
        {
            return await createQCode.ContinueGenerate(ticketCodeID: ticketCodeID, deliverPointID: deliverPointID);
        }

        /// <summary>
        /// 根据TicketID查询
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public async Task<List<GenerateQRCode>> GetByTicketID(long ticketID)
        {
            return await createQCode.GetByTicketID(ticketID: ticketID);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task QRCodeInsert(GenerateQRCode entity)
        {
            await createQCode.InsertAsync(entity: entity);
        }


        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> ModifyState(long id, string desc, Enum.ExportTaskStatus status=Enum.ExportTaskStatus.ExportIn, bool isComplate = true)
        {
            return await createQCode.ModifyState(id: id, desc: desc,status:status, isComplate: isComplate);
        }

        /// <summary>
        /// 修改执行状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="desc"></param>
        /// <param name="isComplate"></param>
        /// <returns></returns>
        public async Task ModifyStatus(long id, Enum.ExportTaskStatus status, string desc, bool isComplate = false)
        {
            await createQCode.ModifyStatus(id: id, status: status, desc: desc, isComplate: isComplate);
        }
        /// <summary>
        /// 把未完成的数据并且状态为生成中的更改为排队中
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task ModifyStatuByIDAIsCom(long id, Enum.ExportTaskStatus status)
        {
            await createQCode.ModifyStatuByIDAIsCom(id: id, status: status);
        }

        /// <summary>
        /// 修改状态<同步>
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool ModifyState_Sync(long id, string desc, bool isComplate = true)
        {
            return createQCode_sync.ModifyState_Sync(id: id, desc: desc, isComplate: isComplate);
        }

        /// <summary>
        /// 记录错误次数
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        /// <param name="errCount"></param>
        /// <returns></returns>
        public bool ModifyStateErr_Sync(long id, string desc, int errCount, int differCount)
        {
            return createQCode_sync.ModifyStateErr_Sync(id: id, desc: desc, errCount: errCount,differCount:differCount);
        }

        /// <summary>
        ///  修改执行状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        /// <param name="status"></param>
        public bool ModifyStatus_Sync(long id, string desc, Enum.ExportTaskStatus status, bool isComplate = false)
        {
           return createQCode_sync.ModifyStatus_Sync(id: id, desc: desc, status: status,isComplate:isComplate);
        }

        /// <summary>
        /// 把排队中更改为导出中
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status">更改状态</param>
        /// <returns></returns>
        public bool ModifyStatusQu_Sync(long id, Enum.ExportTaskStatus status)
        {
            return createQCode_sync.ModifyStatusQu_Sync(id: id, status: status);
        }

        /// <summary>
        /// 查询导出中的数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<GenerateQRCode>> GetExportInList()
        {
            return await createQCode.GetExportInList();
        }

        /// <summary>
        /// 查询生存码的数据(异步)
        /// </summary>
        /// <returns></returns>
        public async Task<List<GenerateQRCode>> GetList()
        {
            return await createQCode.GetList();
        }

        /// <summary>
        /// 查询最早的排队中的数据
        /// </summary>
        /// <returns></returns>
        public async Task<GenerateQRCode> GetTheEarliest()
        {
            return await createQCode.GetTheEarliest();
        }

        /// <summary>
        ///  查找最早排队的数据(同步)
        /// </summary>
        /// <returns></returns>
        public GenerateQRCode GetTheEarliest_Sync()
        {
            return createQCode_sync.GetTheEarliest();
        }

        /// <summary>
        /// 查询生存码的数据(同步)
        /// </summary>
        /// <returns></returns>
        public List<GenerateQRCode> GetList_sync()
        {
            return createQCode_sync.GetList_sync();
        }

    }
}
