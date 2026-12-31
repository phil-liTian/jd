using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 生成二维码
    /// </summary>
    public class GenerateQRCodeService
    {
        #region 初始化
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

        /// <summary>
        /// 小票二维码存储
        /// </summary>
        private static SmallTicketQrCodeInfoService ticketInfo = new SmallTicketQrCodeInfoService();

        /// <summary>
        /// 调取微信接口每次数量
        /// </summary>
        private static int pageNumber = 100;

        /// <summary>
        /// 允许错误出现次数
        /// </summary>
        private static int admitErrCount = 3;

        #endregion 

        #region 启动

        /// <summary>
        /// 启动
        /// </summary>
        /// <returns></returns>
        public void Invok()
        {
            //GenerateQRCode().Wait();
            GenerateQRCode_Sync();
        }

        #endregion

        #region 异步

        /// <summary>
        /// 生成二维码
        /// </summary>
        /// <returns></returns>
        private async Task GenerateQRCode()
        {
            //var taskList = new List<Task>();
            //for (var i =0 ; i < 10; i++)
            //{
            //    taskList[i] = CallWX1();
            //}
            //await Task.WhenAll(taskList);

            //查询一条
            //var list = await createCodeSer.GetList();
            //if (list.Count > 0)
            //{
            //    //var taskList = new List<Task>();
            //    int index = 0;
            //    foreach (var item in list)
            //    {
            //        await CallWX(item);
            //        //taskList.Add(CallWX(item));
            //        index++;
            //    }
            //    //Task.WaitAll(taskList.ToArray());
            //    //Task.WhenAll(taskList);
            //}

            //查询最早排队的数据
            var entity = await createCodeSer.GetTheEarliest();
            if (entity != null && entity.ID > 0)
            {
               await CallWX(entity);
            }

        }

        /// <summary>
        /// 线程调用方法
        /// </summary>
        /// <param name="list"></param>
        private async void CallStart(object list)
        {
            var parameterList = (GenerateQRCode)list;
            await CallWX(parameterList).ConfigureAwait(false);
        }

        /// <summary>
        /// 调用微信接口
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private async Task CallWX(GenerateQRCode entity)
        {
            //修改执行状态
            await createCodeSer.ModifyStatus(id: entity.ID, status: Enum.ExportTaskStatus.ExportIn, desc: "");

            var sureDownL = 0;//可生成数量 
            var pointEntity = await dpSer.GetListByID(id: entity.DeliveryPointID); //获取投放点信息
            if (pointEntity != null)
            {
                var crateCodeCount = await ticketInfoSer.GetByPointID(pointID: entity.DeliveryPointID);//已生成二维码的数量
                var dtime = (entity.EndTime - DateTime.Now);
                int expireSeconds = dtime.Days * 24 * 60 * 60 + dtime.Hours * 60 * 60 + dtime.Minutes * 60 + dtime.Seconds;
                sureDownL = pointEntity.StoreCount - Convert.ToInt32(crateCodeCount); //可生成数量
                bool isSuccess = true;//是否全部生成成功
                if (expireSeconds <= 0)
                {
                    await createCodeSer.ModifyState(id: entity.ID, desc: "二维码有效时间已经过期",status: Enum.ExportTaskStatus.ExportIn, isComplate: true);
                    return;
                }
                
                #region 新的写法

                if(sureDownL>0)
                {    
                    int pageIndex = Convert.ToInt32(crateCodeCount);//已生成二维码的数量
                    int forIn = sureDownL / pageNumber;//取整数 分多少批次
                    int forYu = sureDownL % pageNumber;//取余数 
                    if (forYu > 0)
                        forIn = forIn + 1;
                    List<int> invokeList = new List<int>();
                    for (int i = 0; i < forIn; i++)
                    {
                        int dlcount = pageNumber;
                        if (i == (forIn - 1))
                        {
                            dlcount = sureDownL;
                        }
                        else
                        {
                            sureDownL = sureDownL - pageNumber;
                        }
                        invokeList.Add(dlcount);//每次调用数量
                    }

                    List<Mc.OPService.ContractModel.WxQrRequest> opList = new List<OPService.ContractModel.WxQrRequest>();

                    foreach (var index in invokeList)
                    {
                        var request2 = new Mc.OPService.ContractModel.WxQrRequest
                        {
                            MallID = pointEntity.MallID,
                            isTemp = true,
                            num = index,
                            ExpireSeconds = expireSeconds,
                            qbt = OPService.Enum.QrBusinessType.CardVoucher_SmallTicket
                        };
                        opList.Add(request2);
                    }
                    await Algorithm(opList: opList, entity: entity, pointEntity: pointEntity, pageIndex:pageIndex,downLoadCount:sureDownL);
                }
                else
                {
                    await createCodeSer.ModifyStatus(id: entity.ID, status: Enum.ExportTaskStatus.ExportSuccess, desc: "", isComplate: true);
                }

                #endregion

                #region 老的写法

                //if (sureDownL > 0)
                //{
                //    int currentIndex = 0;//当前已生成的数量      
                //    int pageIndex = Convert.ToInt32(crateCodeCount);
                //    int forIn = sureDownL / pageNumber;//取整数
                //    int forYu = sureDownL % pageNumber;//取余数
                //    if (forYu > 0)
                //        forIn = forIn + 1;
                //    for (int i = 0; i < forIn; i++)
                //    {
                //        int dlcount = pageNumber;
                //        if (i == (forIn - 1))
                //        {
                //            dlcount = sureDownL;
                //        }
                //        else
                //        {
                //            sureDownL = sureDownL - pageNumber;
                //        }

                //        var request = new Mc.OPService.ContractModel.WxQrRequest
                //        {
                //            MallID = pointEntity.MallID,
                //            isTemp = true,
                //            num = dlcount,
                //            ExpireSeconds = expireSeconds,
                //            qbt = OPService.Enum.QrBusinessType.CardVoucher_SmallTicket
                //        };
                //        try
                //        {
                //            var res = OPService.Client.APIClient.GetInstance.GetWxQrList(request, 30000);
                //            if (res == null || res.Code != OPService.Code.CodeEnum.Success || res.Data == null)
                //            {
                //                //二维码生成失败
                //                await createCodeSer.ModifyState(id: entity.ID, desc: ("异常:" + res.Message), isComplate: true);
                //                //await createCodeSer.ModifyStatus(id: entity.ID, status: Enum.ExportTaskStatus.ExportSuccess, desc: "", isComplate: true);
                //                isSuccess = false;
                //                //等待or继续or（跳出）？？？？？？？？？？？？
                //                return;
                //            }
                //            foreach (var child in res.Data)
                //            {
                //                pageIndex++; currentIndex++;
                //                var smallTicketInfo = new SmallTicketQrCodeInfo
                //                {
                //                    SmallTicketQrCodeID = pointEntity.SmallTicketQrCodeID,
                //                    DeliveryPointID = pointEntity.ID,
                //                    IsGeneratePDF = false,
                //                    GenerateIndex = pageIndex,
                //                    PutInChannelID = entity.PutInCouponManageID,
                //                    MallID = pointEntity.MallID,
                //                    QrID = child.QrID,
                //                    QrString = child.QrString
                //                };
                //                await ticketInfo.Add(entity: smallTicketInfo);
                //            }
                //        }
                //        catch (Exception ex)
                //        {

                //        }
                //    }
                //    if (isSuccess && sureDownL == currentIndex)
                //    {
                //        //await createCodeSer.ModifyState(id: entity.ID, desc: "");
                //        await createCodeSer.ModifyStatus(id: entity.ID, status: Enum.ExportTaskStatus.ExportSuccess, desc: "", isComplate: true);
                //    }
                //}
                //else
                //{
                //    //await createCodeSer.ModifyState(id: entity.ID, desc: "");
                //    await createCodeSer.ModifyStatus(id: entity.ID, status: Enum.ExportTaskStatus.ExportSuccess, desc: "", isComplate: true);
                //}
                #endregion
            }
            else
            {
                await createCodeSer.ModifyStatus(id: entity.ID, status: Enum.ExportTaskStatus.ExportSuccess, desc: "", isComplate: true);
            }
        }
        
        /// <summary>
        /// 把整个list分开 5个一组
        /// </summary>
        /// <param name="opList"></param>
        /// <param name="entity"></param>
        /// <param name="pointEntity"></param>
        /// <returns></returns>
        private async Task CallWX_Single(List<Mc.OPService.ContractModel.WxQrRequest> opList, GenerateQRCode entity, DeliveryPoint pointEntity)
        {
            List<List<Mc.OPService.ContractModel.WxQrRequest>> list = new List<List<OPService.ContractModel.WxQrRequest>>();
            List<Mc.OPService.ContractModel.WxQrRequest> itemList = new List<OPService.ContractModel.WxQrRequest>();
            int index = 0;
            foreach (var item in opList)
            {
                if(index%5==0)
                {
                    itemList = new List<OPService.ContractModel.WxQrRequest>();
                }

                if (index != 0 && index % 5 == 0)
                {
                    list.Add(itemList);
                }

                itemList.Add(item);

                index++;

                if (index ==opList.Count && (index-1) % 5!=0)
                {
                    list.Add(itemList);
                }
            }
        }

        /// <summary>
        /// 每5条数据异步调用微信
        /// </summary>
        /// <param name="opList"></param>
        /// <returns></returns>
        private async Task CallWX_Async(List<Mc.OPService.ContractModel.WxQrRequest> opList, GenerateQRCode entity, DeliveryPoint pointEntity)
        {
            List<Task> taskList = new List<Task>();
            foreach (var request in opList)
            {
                taskList.Add(CallWX_Async_Single(request:request,entity:entity,pointEntity:pointEntity));
            }
            await Task.WhenAll(taskList);
        }

        private async Task CallWX_Async_Single(Mc.OPService.ContractModel.WxQrRequest request, GenerateQRCode entity, DeliveryPoint pointEntity)
        {
            bool isSuccess1 = true;
            var res = await OPService.Client.APIClient.GetInstance.GetWxQrListAsync(request, 30000);
            if (res == null || res.Code != OPService.Code.CodeEnum.Success || res.Data == null)
            {
                //二维码生成失败
                await createCodeSer.ModifyState(id: entity.ID, desc: ("异常:" + res.Message), isComplate: true);
                isSuccess1 = false;
                //等待or继续or（跳出）？？？？？？？？？？？？
                return;
            }
            foreach (var child in res.Data)
            {
                //pageIndex++; currentIndex++;
                var smallTicketInfo = new SmallTicketQrCodeInfo
                {
                    SmallTicketQrCodeID = pointEntity.SmallTicketQrCodeID,
                    DeliveryPointID = pointEntity.ID,
                    IsGeneratePDF = false,
                    //GenerateIndex = pageIndex,
                    PutInChannelID = entity.PutInCouponManageID,
                    MallID = pointEntity.MallID,
                    QrID = child.QrID,
                    QrString = child.QrString
                };
                await ticketInfo.Add(entity: smallTicketInfo);
            }
        }

        /// <summary>
        /// 调用微信接口
        /// </summary>
        /// <returns></returns>
        private async Task Algorithm(List<Mc.OPService.ContractModel.WxQrRequest> opList, GenerateQRCode entity,DeliveryPoint pointEntity,int pageIndex,int downLoadCount)
        {
            bool isSuccess = true; int currentIndex = 0;//当前已生成的数量
            foreach (var request in opList)
            {
                try
                {
                    var res = OPService.Client.APIClient.GetInstance.GetWxQrList(request, 30000);
                    if (res == null || res.Code != OPService.Code.CodeEnum.Success || res.Data == null)
                    {
                        //二维码生成失败
                        await createCodeSer.ModifyState(id: entity.ID, desc: ("异常:" + res.Message), isComplate: true);
                        isSuccess = false;
                        //等待or继续or（跳出）？？？？？？？？？？？？
                        return;
                    }
                    foreach (var child in res.Data)
                    {
                        pageIndex++; currentIndex++;
                         var smallTicketInfo = new SmallTicketQrCodeInfo
                        {
                            SmallTicketQrCodeID = pointEntity.SmallTicketQrCodeID,
                            DeliveryPointID = pointEntity.ID,
                            IsGeneratePDF = false,
                            GenerateIndex = pageIndex,
                            PutInChannelID = entity.PutInCouponManageID,
                            MallID = pointEntity.MallID,
                            QrID = child.QrID,
                            QrString = child.QrString
                        };
                        await ticketInfo.Add(entity: smallTicketInfo);
                    }
                }
                catch (Exception ex)
                {

                }
            }
            if (isSuccess && downLoadCount == currentIndex)
            {
                //await createCodeSer.ModifyState(id: entity.ID, desc: "");
                await createCodeSer.ModifyStatus(id: entity.ID, status: Enum.ExportTaskStatus.ExportSuccess, desc: "", isComplate: true);
            }
        }


        /// <summary>
        /// 调用微信获取二维码(未用)
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private async Task CallWX1()
        {
            var list = await createCodeSer.GetList();
            var pointIDList = list.Select(o => o.DeliveryPointID).ToList();
            var ticketInfoList = await ticketInfoSer.GetByPointIDList(pointIDList: pointIDList);
            var pointList = await dpSer.GetListByIDList(idList: pointIDList);//获取投放点信息
            foreach (var item in list)
            {
                //获取该投放点已生成二维码的数量
                var crateCodeCount = 0; //已生成二维码的数量
                var plist = ticketInfoList.FindAll(o => o.DeliveryPointID == item.DeliveryPointID);
                crateCodeCount = plist == null ? 0 : plist.Count;
                var pointEntity = pointList.Find(o => o.ID == item.DeliveryPointID);
                if (pointEntity != null)
                {
                    var dtime = (item.EndTime - DateTime.Now);
                    int expireSeconds = dtime.Days * 24 * 60 * 60 + dtime.Hours * 60 * 60 + dtime.Minutes * 60 + dtime.Seconds;
                    var sureDownL = pointEntity.StoreCount - crateCodeCount;//可生成数量
                    bool isSuccess = true;//是否全部生成成功

                    if (expireSeconds <= 0)
                    {
                        await createCodeSer.ModifyState(id: item.ID, desc: "二维码有效时间已经过期", isComplate: true);

                        break;
                    }

                    if (sureDownL > 0)
                    {
                        int pageIndex = crateCodeCount;
                        int forIn = sureDownL / pageNumber;//取整数
                        int forYu = sureDownL % pageNumber;//取余数
                        if (forYu > 0)
                            forIn = forIn + 1;
                        for (int i = 0; i < forIn; i++)
                        {
                            int dlcount = pageNumber;
                            if (i == (forIn - 1))
                            {
                                dlcount = sureDownL;
                            }
                            else
                            {
                                sureDownL = sureDownL - pageNumber;
                            }

                            var request = new Mc.OPService.ContractModel.WxQrRequest
                            {
                                MallID = pointEntity.MallID,
                                isTemp = true,
                                num = dlcount,
                                ExpireSeconds = expireSeconds,
                                qbt = OPService.Enum.QrBusinessType.CardVoucher_SmallTicket
                            };
                            try
                            {
                                var res = OPService.Client.APIClient.GetInstance.GetWxQrList(request, 10000);
                                if (res == null || res.Code != OPService.Code.CodeEnum.Success || res.Data == null)
                                {
                                    await createCodeSer.ModifyState(id: item.ID, desc: res.Message, isComplate: true);
                                    isSuccess = false;
                                    //continue;
                                    break;
                                    //二维码生成失败
                                }
                                foreach (var child in res.Data)
                                {
                                    pageIndex++;
                                    var smallTicketInfo = new SmallTicketQrCodeInfo
                                    {
                                        SmallTicketQrCodeID = pointEntity.SmallTicketQrCodeID,
                                        DeliveryPointID = pointEntity.ID,
                                        IsGeneratePDF = false,
                                        GenerateIndex = pageIndex,
                                        PutInChannelID = item.PutInCouponManageID,
                                        MallID = pointEntity.MallID,
                                        QrID = child.QrID,
                                        QrString = child.QrString
                                    };
                                    await ticketInfo.Add(entity: smallTicketInfo);
                                }
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                    }
                    if (isSuccess)
                    {
                        await createCodeSer.ModifyState(id: item.ID, desc: "", status: Enum.ExportTaskStatus.ExportSuccess, isComplate: true);
                    }
                }
                else
                {
                    await createCodeSer.ModifyState(id: item.ID, desc: "",status: Enum.ExportTaskStatus.ExportSuccess,isComplate:true);
                }

            }
        }

        #endregion

        #region 同步
        /// <summary>
        /// 多线程调用生成二维码方法
        /// </summary>
        private void GenerateQRCode_Sync()
        {
            var list = createCodeSer.GetList_sync();
            if (list != null && list.Count > 0)
            {
                //List<System.Threading.Thread> threadList = new List<System.Threading.Thread>();
                foreach (var item in list)
                {
                    //把状态更改为导出中...
                    bool isModify = createCodeSer.ModifyStatusQu_Sync(id: item.ID, status: Enum.ExportTaskStatus.ExportIn);
                    if (isModify)
                    {
                        System.Threading.Thread myThread = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(CallStart_Sync));
                        myThread.IsBackground = true;
                        myThread.Start(item);
                        //threadList.Add(myThread);
                    }
                }

                //foreach (var thread in threadList)
                //{
                //    while (thread.IsAlive)
                //    {
                //        System.Threading.Thread.Sleep(5000);
                //    }
                //}
            }
        }

        /// <summary>
        /// 线程调用方法
        /// </summary>
        /// <param name="list"></param>
        private void CallStart_Sync(object list)
        {
            var parameterList = (GenerateQRCode)list;
            CallWX_Sync(parameterList);
        }

        /// <summary>
        /// 调用微信接口
        /// </summary>
        /// <param name="entity"></param>
        private void CallWX_Sync(GenerateQRCode entity)
        {
            var sureDownL = 0;//可生成数量 
            var pointEntity = dpSer.GetByID_Sync(id: entity.DeliveryPointID); //获取投放点信息
            if (pointEntity != null)
            {
                var crateCodeCount = ticketInfoSer.GetByPointID_Sync(pointID: entity.DeliveryPointID);//已生成二维码的数量
                var dtime = (entity.EndTime - DateTime.Now);
                int expireSeconds = dtime.Days * 24 * 60 * 60 + dtime.Hours * 60 * 60 + dtime.Minutes * 60 + dtime.Seconds;
                sureDownL = pointEntity.StoreCount - Convert.ToInt32(crateCodeCount); //可生成数量
                bool isSuccess = true;//是否全部生成成功
                if (expireSeconds <= 0)
                {
                    createCodeSer.ModifyState_Sync(id: entity.ID, desc: "二维码有效时间已经过期", isComplate: true);
                    return;
                }
                if (sureDownL > 0)
                {
                    int currentIndex = 0;//当前已生成的数量      
                    int pageIndex = Convert.ToInt32(crateCodeCount);
                    int forIn = sureDownL / pageNumber;//取整数
                    int forYu = sureDownL % pageNumber;//取余数
                    if (forYu > 0)
                        forIn = forIn + 1;
                    for (int i = 0; i < forIn; i++)
                    {
                        int dlcount = pageNumber;
                        if (i == (forIn - 1))
                        {
                            dlcount = sureDownL;
                        }
                        else
                        {
                            sureDownL = sureDownL - pageNumber;
                        }

                        var request = new Mc.OPService.ContractModel.WxQrRequest
                        {
                            MallID = pointEntity.MallID,
                            isTemp = true,
                            num = dlcount,
                            ExpireSeconds = expireSeconds,
                            qbt = OPService.Enum.QrBusinessType.CardVoucher_SmallTicket
                        };
                        try
                        {
                            var res = OPService.Client.APIClient.GetInstance.GetWxQrList(request, 40000);
                            if (res == null || res.Code != OPService.Code.CodeEnum.Success || res.Data == null)
                            {
                                //二维码生成失败
                                //createCodeSer.ModifyState_Sync(id: entity.ID, desc: ("错误:" + res.Message), isComplate: true);
                               var isSure= createCodeSer.ModifyStateErr_Sync(id: entity.ID, desc: ("错误:" + res.Message), errCount: admitErrCount,differCount:(forIn-i));
                                if (isSure)
                                {
                                    return;
                                }
                                isSuccess = false;
                            }
                            if (res != null && res.Data != null && res.Data.Count > 0)
                            {
                                foreach (var child in res.Data)
                                {
                                    pageIndex++; currentIndex++;
                                    var smallTicketInfo = new SmallTicketQrCodeInfo
                                    {
                                        SmallTicketQrCodeID = pointEntity.SmallTicketQrCodeID,
                                        DeliveryPointID = pointEntity.ID,
                                        IsGeneratePDF = false,
                                        GenerateIndex = pageIndex,
                                        PutInChannelID = entity.PutInCouponManageID,
                                        MallID = pointEntity.MallID,
                                        QrID = child.QrID,
                                        QrString = child.QrString
                                    };
                                    ticketInfo.Add_Sync(entity: smallTicketInfo);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            isSuccess = false;
                            //createCodeSer.ModifyState_Sync(id: entity.ID, desc: ("异常:" + ex.Message), isComplate: true);
                            var isSure = createCodeSer.ModifyStateErr_Sync(id: entity.ID, desc: ("异常" + ex.Message), errCount: admitErrCount, differCount: (forIn - i));
                            if(isSure)
                            {
                                return;
                            }
                        }
                    }
                    if (isSuccess && sureDownL == currentIndex)
                    {
                        createCodeSer.ModifyStatus_Sync(id: entity.ID, desc: "", status: Enum.ExportTaskStatus.ExportSuccess, isComplate: true);
                    }
                }
                else
                {
                    //createCodeSer.ModifyState_Sync(id: entity.ID, desc: "");
                    createCodeSer.ModifyStatus_Sync(id: entity.ID, desc: "", status: Enum.ExportTaskStatus.ExportSuccess, isComplate: true);
                }
            }
            else
            {
                //createCodeSer.ModifyState_Sync(id: entity.ID, desc: "");
                createCodeSer.ModifyStatus_Sync(id: entity.ID, desc: "", status: Enum.ExportTaskStatus.ExportSuccess, isComplate: true);
            }
        }

        #endregion
        
    }

    public class ObjectClass
    {
        public Mc.OPService.ContractModel.WxQrRequest RequestList { get; set; }

        public GenerateQRCode Entity { get; set; }

        public DeliveryPoint PointEntity { get; set; }

        public int PageIndex { get; set; }

    }

}
