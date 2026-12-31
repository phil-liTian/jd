using Mallcoo.Mall.Job.Service;
using Mallcoo.Mall.Task.Core;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.OPService.Enum;


namespace Mc.Mall.MP.Job
{
    /// <summary>
    /// 生成二维码
    /// </summary>
    public class GenerateQRCodeService: BackgroundService
    {
        #region 初始化
        /// <summary>
        /// 生成二维码
        /// </summary>
        private static Mallcoo.Mall.Job.Service.GenerateQRCodeService createCodeSer = new Mallcoo.Mall.Job.Service.GenerateQRCodeService();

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


        private readonly ILogger<GenerateQRCodeService> _logger;

        public GenerateQRCodeService(ILogger<GenerateQRCodeService> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("GenerateQRCodeService running at: {time}", DateTimeOffset.Now);
                try
                {
                    GenerateQRCode_Sync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "GenerateQRCodeService Error");
                }
                await Task.Delay((int)ConfigHelper.GenerateCodePDFTime, stoppingToken);
            }
        }

        #region 同步
        /// <summary>
        /// 多线程调用生成二维码方法
        /// </summary>
        private void GenerateQRCode_Sync()
        {
            var list = createCodeSer.GetList_sync();
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    //把状态更改为导出中...
                    bool isModify = createCodeSer.ModifyStatusQu_Sync(id: item.ID, status: ExportExcelStatus.ExportIn);
                    if (isModify)
                    {
                        System.Threading.Thread myThread = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(CallStart_Sync));
                        myThread.IsBackground = true;
                        myThread.Start(item);
                    }
                }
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
                            qbt = QrBusinessType.CardVoucher_SmallTicket
                        };
                        try
                        {
                            var res = Mc.OPService.Client.APIClient.GetInstance.GetWxQrList(request, 40000);
                            if (res == null || res.Code != Mc.OPService.Code.CodeEnum.Success || res.Data == null)
                            {
                                var isSure = createCodeSer.ModifyStateErr_Sync(id: entity.ID, desc: ("错误:" + res.Message), errCount: admitErrCount, differCount: (forIn - i));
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
                            _logger.LogError("CallWX_Sync", ex);
                            isSuccess = false;
                            var isSure = createCodeSer.ModifyStateErr_Sync(id: entity.ID, desc: ("异常" + ex.Message), errCount: admitErrCount, differCount: (forIn - i));
                            if (isSure)
                            {
                                return;
                            }
                        }
                    }
                    if (isSuccess && sureDownL == currentIndex)
                    {
                        createCodeSer.ModifyStatus_Sync(id: entity.ID, desc: "", status: ExportExcelStatus.ExportSuccess, isComplate: true);
                    }
                }
                else
                {
                    createCodeSer.ModifyStatus_Sync(id: entity.ID, desc: "", status: ExportExcelStatus.ExportSuccess, isComplate: true);
                }
            }
            else
            {
                createCodeSer.ModifyStatus_Sync(id: entity.ID, desc: "", status: ExportExcelStatus.ExportSuccess, isComplate: true);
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
