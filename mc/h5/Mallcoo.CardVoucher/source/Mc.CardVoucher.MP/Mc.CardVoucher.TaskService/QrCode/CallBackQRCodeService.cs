using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService
{
    public class CallBackQRCodeService
    {
        /// <summary>
        /// 生成二维码
        /// </summary>
        private static CreateRCodeService createCodeSer = new CreateRCodeService();

        /// <summary>
        /// 详细
        /// </summary>
        private static SmallTicketQrCodeInfoService ticketInfoSer = new SmallTicketQrCodeInfoService();

        /// <summary>
        /// 投放点
        /// </summary>
        private static DeliveryPointService dpSer = new DeliveryPointService();
        
        #region 启动

        /// <summary>
        /// 启动
        /// </summary>
        /// <returns></returns>
        public void Invok()
        {
            GetQRCode().Wait();
        }

        #endregion

        /// <summary>
        /// 查询由于其他原因导致一直导出中的数据
        /// </summary>
        private async Task GetQRCode()
        {
            //查询导出中，并且未完成的数据(每次查询10条)
            var list = await createCodeSer.GetExportInList();
            if (list.Count > 0)
            {
                var taskList = new List<Task>();
                int index = 0;
                foreach (var item in list)
                {
                    taskList.Add(CallFun(item));
                    index++;
                }
                await Task.WhenAll(taskList);
            }
        }

        /// <summary>
        /// 调用方法
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private async Task CallFun(GenerateQRCode entity)
        {
            var pointEntity = await dpSer.GetListByID(id: entity.DeliveryPointID); //获取投放点信息
            if(pointEntity!=null)
            {
                //查询已经生成券的数量
                var crateCodeCount = await ticketInfoSer.GetByPointID(pointID: entity.DeliveryPointID);//已生成二维码的数量
                var sureDownL = pointEntity.StoreCount - Convert.ToInt32(crateCodeCount); //可生成数量
                if(sureDownL>0)
                {
                    var currentDTime = DateTime.Now.AddSeconds(-ConfigHelper.GenerateCodeRestartTime);
                    //(特殊关闭未生成完的数据数据)判断一段时间内是否有数据生成  如果没有则更新状态
                    var isTrue = await ticketInfoSer.GetCreateTimeByPointID(pointID: entity.DeliveryPointID, time: currentDTime);
                    if (isTrue)
                    {
                        //更改状态为排队中
                        //await createCodeSer.ModifyStatus(id: entity.ID, desc: "", status: Enum.ExportTaskStatus.Queue);
                        await createCodeSer.ModifyStatuByIDAIsCom(id: entity.ID, status: Enum.ExportTaskStatus.Queue);
                    }
                }
                else
                {
                    await createCodeSer.ModifyStatus(id: entity.ID, desc: "", status: Enum.ExportTaskStatus.ExportSuccess, isComplate: true);
                }
            }
            else
            {
                await createCodeSer.ModifyStatus(id: entity.ID, desc: "",status:Enum.ExportTaskStatus.ExportSuccess,isComplate:true);
            }
        }

    }
}
