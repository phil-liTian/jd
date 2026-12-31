using iText.IO.Image;
using iText.Layout.Renderer;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Mallcoo.Mall.Job.Service;
using Mallcoo.Mall.Task.Core;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System.Text;
using Rectangle = iTextSharp.text.Rectangle;
using PdfWriter = iTextSharp.text.pdf.PdfWriter;
using PdfSharpCore.Drawing;

namespace Mc.Mall.MP.Job
{
    public class GeneratePDFService : BackgroundService
    {
        #region 业务

        /// <summary>
        /// 二维码
        /// </summary>
        private SmallTicketQrCodeService ticketSer = new SmallTicketQrCodeService();
        /// <summary>
        /// 生成PDF
        /// </summary>
        private GeneratePDFInfoService pdfSer = new GeneratePDFInfoService();
        /// <summary>
        /// 小票二维码存储
        /// </summary>
        private SmallTicketQrCodeInfoService ticketInfoSer = new SmallTicketQrCodeInfoService();
        /// <summary>
        /// 投放点
        /// </summary>
        private DeliveryPointService deliverySer = new DeliveryPointService();


        /// <summary>
        /// 每个pdf多少条数据
        /// </summary>
        private static int PDFNumber = 500;
        #endregion


        private readonly ILogger<GeneratePDFService> _logger;

        public GeneratePDFService(ILogger<GeneratePDFService> logger)
        {
            _logger = logger;

        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("GeneratePDFService running at: {time}", DateTimeOffset.Now);
                try
                {
                    GeneratePDF_Sync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "GeneratePDFService Error");
                }
                await Task.Delay((int)ConfigHelper.GenerateCodePDFTime, stoppingToken);
            }
        }
        #region 同步方法
        /// <summary>
        /// 多线程调用生成二维码方法
        /// </summary>
        private void GeneratePDF_Sync()
        {
            var list = pdfSer.GetDownLoadList_Sync();
            if (list != null && list.Count > 0)
            {
                if (!Directory.Exists(ConfigHelper.ExportPDFPath))
                {
                    Directory.CreateDirectory(ConfigHelper.ExportPDFPath);
                }
                foreach (var item in list)
                {
                    //把状态更改为导出中...
                    var isModify = pdfSer.ModifyStatus_Sync(id: item.ID, status: ExportExcelStatus.ExportIn);
                    if (isModify)
                    {
                        Task.Run(() => CallStart_Sync(item));
                    }
                }
            }
        }

        /// <summary>
        /// 线程调用方法
        /// </summary>
        /// <param name="list"></param>
        private void CallStart_Sync(object entity)
        {
            var pdfEn = (GeneratePDF)entity;
            InstallPDFData_Sync(pdfEn);
        }


        #region 组装数据
        /// <summary>
        /// 组装
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private void InstallPDFData_Sync(GeneratePDF entity)
        {
            var vnRandom = entity.UID + "-" + entity.ID + "_" + new Random().Next();
            //查询二维码主表
            var ticketEntity = ticketSer.GetByID_Sync(id: entity.SmallTicketQrCodeID);
            //查询生成二维码记录表ticketInfo
            var ticketInfoList = ticketInfoSer.GetByTicketID_Sync(ticketID: entity.SmallTicketQrCodeID);
            //查询投放点表
            var dpointList = deliverySer.GetListByStqcID_Sync(stqcID: entity.SmallTicketQrCodeID);
            if (entity.DeliveryPointID > 0)//操作投放点下面的数据
            {
                var pdfList = ticketInfoList.FindAll(o => o.MallID == entity.MallID && o.SmallTicketQrCodeID == entity.SmallTicketQrCodeID && o.DeliveryPointID == entity.DeliveryPointID);
                if (pdfList.Count > 0)
                {
                    pdfList = pdfList.OrderBy(x => x.GenerateIndex).ToList();
                    switch (entity.Type)
                    {
                        case PQRTDownloadType.All:
                            GetGroupData_Sync(pdfList, ticketEntity, dpointList, entity.ID, vnRandom);
                            break;
                        case PQRTDownloadType.NotDownLoad:
                            var dlList = pdfList.FindAll(o => o.IsGeneratePDF == false).Take(entity.EndIndex).ToList();
                            GetGroupData_Sync(dlList, ticketEntity, dpointList, entity.ID, vnRandom);
                            break;
                        case PQRTDownloadType.SelSection:
                            var sectionList = pdfList.Skip((entity.StartIndex - 1)).Take((entity.EndIndex - entity.StartIndex + 1)).ToList();
                            GetGroupData_Sync(sectionList, ticketEntity, dpointList, entity.ID, vnRandom);
                            break;
                    }
                }
            }
            else
            {
                //没选择投放点的数据只存在全部与未下载
                var pdfList = ticketInfoList.FindAll(o => o.MallID == entity.MallID && o.SmallTicketQrCodeID == entity.SmallTicketQrCodeID);
                if (pdfList.Count > 0)
                {
                    pdfList = pdfList.OrderBy(x => x.GenerateIndex).ToList();
                    switch (entity.Type)
                    {
                        case PQRTDownloadType.All:
                            GetGroupData_Sync(pdfList, ticketEntity, dpointList, entity.ID, vnRandom);
                            break;
                        case PQRTDownloadType.NotDownLoad:
                            var dlList = pdfList.FindAll(o => o.IsGeneratePDF == false).Take(entity.EndIndex).ToList();
                            GetGroupData_Sync(dlList, ticketEntity, dpointList, entity.ID, vnRandom);
                            break;
                    }
                }
            }
        }
        #endregion


        #region 分组数据
        /// <summary>
        /// 分组数据
        /// </summary>
        /// <param name="list"></param>
        /// <param name="entity"></param>
        /// <param name="dplist"></param>
        /// <param name="pdfID"></param>
        private void GetGroupData_Sync(List<SmallTicketQrCodeInfo> list, SmallTicketQrCode entity, List<DeliveryPoint> dplist, long pdfID, string vnRandom)
        {
            try
            {
                var groupList = list.GroupBy(o => o.DeliveryPointID);
                if (groupList.Count() > 0)
                {
                    var derectoryName = vnRandom + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next();

                    foreach (IGrouping<long, SmallTicketQrCodeInfo> item in groupList)
                    {
                        if (item.Count() > 0)
                        {
                            List<SmallTicketQrCodeInfo> reList = item.OrderBy(x => x.GenerateIndex).ToList(); ;
                            var dpRlist = dplist.FindAll(x => reList.Select(o => o.DeliveryPointID).ToList().Contains(x.ID));
                            GetPageIndex(list: reList, entity: entity, dplist: dpRlist, derectoryName: derectoryName);
                        }
                    }

                    var YaSuoFileName = vnRandom + "_" + entity.Name + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next();
                    string TempPath =Path.Combine(ConfigHelper.ExportPDFPath , derectoryName) ;
                    var fileName = YaSuoJieYa.OutYaSuoName(fileUrl: ConfigHelper.ExportPDFPath, filename: YaSuoFileName, directory: TempPath);
                    var yaSuoFilePath =Path.Combine(ConfigHelper.ExportPDFPath, fileName);

                    #region 上传指定目录
                    var ossKey = "PDFFile";
                    var ossFileName = fileName;
                    var uploadUrl = ConfigHelper.Site_Upload3;
                    if (!uploadUrl.EndsWith("/"))
                    {
                        uploadUrl = uploadUrl + "/";
                    }
                    var uploadResult = MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "public", yaSuoFilePath, MultiMedia.Upload.Client.Core.Enum.AuthType.Secret);
                    if (string.IsNullOrEmpty(uploadResult.Item1))
                    {
                        //生成HTML成功
                        pdfSer.ModifyIsDownLoad_Sync(id: pdfID, downloadurl: uploadResult.Item2);
                        ////修改二维码是否已经下载过
                        var idList = list.Select(o => o.ID).ToList();
                        ticketInfoSer.ModifyIsGeneratePDF_Sync(idList: idList);
                    }
                    else
                    {
                        //上传文件失败
                        pdfSer.ModifyIsDownLoad_Sync(id: pdfID, downloadurl: "", isDownLoad: false, status: ExportExcelStatus.Failure, strErr: "上传文件到服务器失败("+ uploadResult.Item1 + ")");
                    }
                    if (System.IO.File.Exists(yaSuoFilePath))
                    {
                        System.IO.File.Delete(yaSuoFilePath);
                    }
                    #endregion


                    //临时文件地址
                    var _directoryPath = Path.Combine( ConfigHelper.ExportPDFPath ,derectoryName);
                    //删除生成的PDF文件
                    try
                    {
                        if (System.IO.Directory.Exists(_directoryPath))
                        {
                            Util.DeleteFolder(_directoryPath);
                        }
                    }
                    catch (Exception ex) { }

                }
            }
            catch (Exception ex)
            {
                _logger.LogError("GetGroupData_Sync Error", ex);
                //上传文件失败
                pdfSer.ModifyIsDownLoad_Sync(id: pdfID, downloadurl: "", isDownLoad: false, status: ExportExcelStatus.Failure, strErr: ex.Message);
            }
        }
        #endregion

        #region 判断页数
        /// <summary>
        /// 判断页数
        /// </summary>
        /// <param name="list"></param>
        /// <param name="entity"></param>
        /// <param name="dplist"></param>
        /// <param name="derectoryName"></param>
        private void GetPageIndex(List<SmallTicketQrCodeInfo> list, SmallTicketQrCode entity, List<DeliveryPoint> dplist, string derectoryName)
        {
            try
            {
                if (list.Count > PDFNumber)
                {
                    var qrcodeListlist = new List<List<SmallTicketQrCodeInfo>>();
                    int _pageIndex = (list.Count) / PDFNumber;//判断分几个pdf
                    int _index = 0;
                    if (((list.Count) % PDFNumber) > 0)
                    {
                        _pageIndex = _pageIndex + 1;
                    }
                    #region 获取分组数据
                    var returnList = new List<SmallTicketQrCodeInfo>();
                    foreach (var item in list)
                    {
                        if (_index % PDFNumber == 0)
                        {
                            returnList = new List<SmallTicketQrCodeInfo>();
                        }
                        returnList.Add(item);
                        _index++;
                        if (_index % PDFNumber == 0)
                        {
                            qrcodeListlist.Add(returnList);
                        }
                        else if (_index % PDFNumber != 0 && _index == list.Count)
                        {
                            qrcodeListlist.Add(returnList);
                        }
                    }
                    #endregion

                    foreach (var item in qrcodeListlist)
                    {
                        GeneratePDFData(list: item, entity: entity, dplist: dplist, derectoryName: derectoryName);
                    }
                }
                else
                {
                    GeneratePDFData(list: list, entity: entity, dplist: dplist, derectoryName: derectoryName);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetPageIndex Error");
                throw;
            }
        }
        #endregion

        #region 获取PDF数据
        /// <summary>
        /// 获取PDF数据
        /// </summary>
        /// <param name="list"></param>
        /// <param name="entity"></param>
        /// <param name="dplist"></param>
        /// <returns></returns>
        private void GeneratePDFData(List<SmallTicketQrCodeInfo> list, SmallTicketQrCode entity, List<DeliveryPoint> dplist, string derectoryName)
        {
            try
            {
                if (list.Count > 0)
                {
                    //判断多少个为一页
                    var tempWidth = entity.TemplateContent.TempWH.Width;
                    var tempHeight = entity.TemplateContent.TempWH.Height;
                    int pageIndex = 0;
                    int pageSize = 0;
                    if (tempWidth == 50 && tempHeight == 70)
                    {
                        pageSize = 16;
                    }
                    else if (tempWidth == 50 && tempHeight == 90)
                    {
                        pageSize = 12;
                    }
                    else if (tempWidth == 68 && tempHeight == 140)
                    {
                        pageSize = 6;
                    }
                    var infoListList = new List<List<SmallTicketQrCodeInfo>>();

                    pageIndex = (list.Count) / pageSize;
                    int bb = (list.Count) % pageSize;
                    if (bb > 0)
                        pageIndex += 1;
                    int index = 0;
                    var groupList = new List<SmallTicketQrCodeInfo>();
                    foreach (var va in list)
                    {
                        if (index % pageSize == 0)
                        {
                            groupList = new List<SmallTicketQrCodeInfo>();
                        }
                        index++;
                        groupList.Add(va);
                        if (index % pageSize == 0)
                        {
                            infoListList.Add(groupList);
                        }
                        else if (index % pageSize > 0 && index == list.Count)
                        {
                            infoListList.Add(groupList);
                        }
                    }

                    using (MemoryStream ms = new MemoryStream())
                    {
                        if (!Directory.Exists(Path.Combine(ConfigHelper.ExportPDFPath, derectoryName)))
                        {
                            Directory.CreateDirectory(Path.Combine(ConfigHelper.ExportPDFPath, derectoryName));
                        }
                        Document doc = new Document(new Rectangle(0, 0, 2480, 3508), 0, 0, 0, 0);
                        PdfWriter writer = PdfWriter.GetInstance(doc, ms);
                        writer.CloseStream = false;
                        doc.Open();
                        foreach (var item in infoListList)
                        {
                            if (item.Count > 0)
                            {
                                byte[] imgArray;
                                CreateHTMLData(infoList: item, entity: entity, dplist: dplist, derectoryName: derectoryName, img: out imgArray);

                                if (imgArray != null)
                                {
                                    iTextSharp.text.Image bitmap = iTextSharp.text.Jpeg.GetInstance(imgArray);
                                    doc.Add(bitmap);                                   
                                }
                            }
                        }
                        doc.Close(); //关闭
                        byte[] pdfFile = ms.ToArray();
                        //投放点名称以及投放点区间
                        var dpSelEn = dplist.Find(o => o.SmallTicketQrCodeID == entity.ID);
                        var infoSelList = list.FindAll(o => o.DeliveryPointID == dpSelEn.ID).OrderBy(o => o.GenerateIndex);
                        int _minIndex = 0; int _maxIndex = 0;
                        if (infoSelList.Count() > 0)
                        {
                            _minIndex = infoSelList.ElementAt(0).GenerateIndex;
                            _maxIndex = infoSelList.ElementAt((infoSelList.Count() - 1)).GenerateIndex;
                        }

                        var _fileName = dpSelEn.ThirdPartyName + "_(" + _minIndex + "-" + _maxIndex + ").pdf";
                        string pdfpath =Path.Combine(ConfigHelper.ExportPDFPath ,derectoryName , _fileName);
                        System.IO.File.WriteAllBytes(pdfpath, pdfFile);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GeneratePDFData Error");
                throw;
            }
        }

        #endregion

        #region 创建HTML数据
        /// <summary>
        /// 创建HTML数据
        /// </summary>
        /// <param name="infoList"></param>
        /// <param name="entity"></param>
        /// <param name="dplist"></param>
        /// <returns></returns>
        private void CreateHTMLData(List<SmallTicketQrCodeInfo> infoList, SmallTicketQrCode entity, List<DeliveryPoint> dplist, string derectoryName, out byte[] img)
        {
            try
            {
                if (infoList.Count > 0)
                {
                    int _index = 0;
                    var str = "";
                    int tempWidth = entity.TemplateContent.TempWH.Width;
                    int tempHeight = entity.TemplateContent.TempWH.Height;
                    //选择的模板
                    int tempSel = IsInt(entity.TemplateContent.TempSelected) ? Int32.Parse(entity.TemplateContent.TempSelected) : 0;
                    var bgImageUrl = "";//背景图
                    var logImageUrl = "";//logo图
                    #region 获取背景图与logo图
                    if (tempWidth == 50 && tempHeight == 90)
                    {
                        //获取图片
                        if (tempSel == 0)
                        {
                            var url = Mc.Web.Util.ImageUtility.GetPhotoByUrl(entity.TemplateContent.ImgList, 350, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                            logImageUrl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(entity.TemplateContent.ImgList, 350, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                        }
                        else if (tempSel == 1)
                        {
                            bgImageUrl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(entity.TemplateContent.Background, 600, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                        }
                    }
                    else if (tempWidth == 68 && tempHeight == 140)
                    {
                        if (tempSel == 0)
                        {
                            bgImageUrl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(entity.TemplateContent.Background, 800, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                        }
                    }
                    #endregion
                    foreach (var item in infoList)
                    {
                        var dpName = "";//投放点名称
                        var dpEntity = dplist.Find(o => o.ID == item.DeliveryPointID);
                        if (dpEntity != null)
                        {
                            dpName = dpEntity.ThirdPartyName.Length > 5 ? dpEntity.ThirdPartyName.Substring(0, 5) : dpEntity.ThirdPartyName;
                        }
                        var imageBase64 = QrCodeGenerator.CreateQrBase64(item.QrString);

                        var _qrcodeUrl = "data:image/png;base64," + imageBase64;
  


                        #region 50*70
                        if (tempWidth == 50 && tempHeight == 70)
                        {
                            if (_index == 0)
                            {
                                str += "<tr>";
                            }
                            else
                            {
                                if (_index % 4 == 0)
                                {
                                    str += "<tr><td colspan='8' class='trcolorline trheight'></td></tr><tr>";
                                }
                            }

                            str += "<td class='bgImg'><div style='height: 165.2px; '></div><div class='qrdiv'><img src='" + _qrcodeUrl + "' class='qrImg' /></div><div style='height:59px;'></div><div class='desc'>" + entity.TemplateContent.DescList + "</div><div style='height:30px;'></div><div class='tips'>" + (dpName + "_" + item.GenerateIndex) + "</div></td>";

                            _index++;
                            if (_index % 4 == 0)
                            {
                                str += "<td class='trcolorline'></td></tr>";
                            }
                            else
                            {
                                if (_index < 4 && _index == infoList.Count)
                                {

                                }
                                else
                                {
                                    if (_index != infoList.Count)
                                    {
                                        str += "<td class='grawLine'></td>";
                                    }
                                }
                            }
                        }
                        #endregion
                        #region 50*90
                        else if (tempWidth == 50 && tempHeight == 90)
                        {
                            if (_index == 0)
                            {
                                str += "<tr>";
                            }
                            else
                            {
                                if (_index % 4 == 0)
                                {
                                    str += "<tr><td colspan='8' class='trcolorline trheight'></td></tr><tr>";
                                }
                            }
                            #region 判断选择的模板
                            if (tempSel == 0)//选择第一个模板
                            {
                                str += "<td class='bgImg'><div style='height: 118px; '></div><div class='logodiv'><img src='" + logImageUrl + "' class='logImg' /></div><div style='height: 118px; '></div><div class='qrdiv'><img src='" + _qrcodeUrl + "' class='qrImg' /></div><div style='height: 106.2px; '></div><div class='desc'>" + entity.TemplateContent.DescList + "</div><div style='height: 160.4px; '></div><div class='tips'>" + (dpName + "_" + item.GenerateIndex) + "</div></td>";
                            }
                            else if (tempSel == 1)//选择第二个模板
                            {
                                str += "<td class='bgImg' style='background-image:url(" + bgImageUrl + ");'><div style='height:354px;'></div><div class='qrdiv'><img src='" + _qrcodeUrl + "' class='qrImg' /></div><div style='height:330px;'></div><div class='tips'>" + (dpName + "_" + item.GenerateIndex) + "</div></td>";
                            }
                            #endregion

                            _index++;
                            if (_index % 4 == 0)
                            {
                                str += "<td  class='trcolorline'></td></tr>";
                            }
                            else
                            {
                                if (_index < 4 && _index == infoList.Count)
                                {

                                }
                                else
                                {
                                    if (_index != infoList.Count)
                                    {
                                        str += "<td class='grawLine'></td>";
                                    }
                                }
                            }

                        }
                        #endregion
                        #region 68*140
                        else if (tempWidth == 68 && tempHeight == 140)
                        {
                            if (_index == 0)
                            {
                                str += "<tr>";
                            }
                            else
                            {
                                if (_index % 3 == 0)
                                {
                                    str += "<tr><td colspan='6' class='trcolorline trheight'></td></tr><tr>";
                                }
                            }

                            if (tempSel == 0)//选择第一个模板
                            {
                                str += "<td class='bgImg' style='background-image:url(" + bgImageUrl + ");'><div style='height:431.88px;'></div><div class='qrdiv'><img src='" + _qrcodeUrl + "' class='qrImg' /></div><div style='height:830.72px;'></div><div class='tips'>" + (dpName + "_" + item.GenerateIndex) + "</div></td>";

                                _index++;
                                if (_index % 3 == 0)
                                {
                                    str += "<td class='trcolorline'></td></tr>";
                                }
                                else
                                {
                                    if (_index < 3 && _index == infoList.Count)
                                    {

                                    }
                                    else
                                    {
                                        if (_index != infoList.Count)
                                        {
                                            str += "<td class='grawLine'></td>";
                                        }
                                    }
                                }
                            }
                        }
                        #endregion

                    }
                    #region 缺失标签
                    if (tempWidth == 50 && tempHeight == 70)
                    {
                        #region 缺失td
                        if (!str.EndsWith("</tr>"))
                        {
                            str += "<td class='trcolorline'></td></tr>";
                        }
                        if (_index < 4)
                        {
                            str += "<tr><td colspan='" + (_index * 2) + "' class='trcolorline'></td></tr>";
                        }
                        else
                        {
                            str += "<tr><td colspan='8' class='trcolorline'></td></tr>";
                        }
                        #endregion
                    }
                    else if (tempWidth == 50 && tempHeight == 90)
                    {
                        #region 添加缺失的td

                        if (!str.EndsWith("</tr>"))
                        {
                            str += "<td class='trcolorline'></td></tr>";
                        }
                        if (_index < 4)
                        {
                            str += "<tr><td colspan='" + (_index * 2) + "' class='trcolorline'></td></tr>";
                        }
                        else
                        {
                            str += "<tr><td colspan='8' class='trcolorline'></td></tr>";
                        }

                        #endregion
                    }
                    else if (tempWidth == 68 && tempHeight == 140)
                    {
                        #region 添加缺失的td

                        if (!str.EndsWith("</tr>"))
                        {
                            str += "<td class='trcolorline'></td></tr>";
                        }
                        if (_index < 3)
                        {
                            str += "<tr><td colspan='" + (_index * 2) + "' class='trcolorline'></td></tr>";
                        }
                        else
                        {
                            str += "<tr><td colspan='6' class='trcolorline'></td></tr>";
                        }

                        #endregion
                    }
                    #endregion

                    //str为html数据
                    CreateHtml(strHtml: str, width: tempWidth, height: tempHeight, tempSel: tempSel, derectoryName: derectoryName, img: out img);
                }
                else
                {
                    img = null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateHTMLData Error");
                throw;
            }
        }

        #endregion

        #region 创建HTML
        // <summary>
        /// 创建HTML
        /// </summary>
        /// <param name="strHtml"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="tempSel"></param>
        /// <returns></returns>
        private void CreateHtml(string strHtml, int width, int height, int tempSel, string derectoryName, out byte[] img)
        {
            try
            {
                #region 读取模版
                StringBuilder htmlText = new StringBuilder();
                try
                {
                    var tempName = width + "X" + height + tempSel + ".html";
                    var tempHtmlUrl = ConfigHelper.PDFTempPath;
                    if (ConfigHelper.EnvironmentType != 10)
                    {
                        tempHtmlUrl =Path.Combine(AppDomain.CurrentDomain.BaseDirectory ,"QRCodeTemp");
                    }

                    using (StreamReader sr = new StreamReader(Path.Combine(tempHtmlUrl ,tempName))) //模板页路径
                    {
                        String line;
                        while ((line = sr.ReadLine()) != null)
                        {
                            htmlText.Append(line);
                        }
                        sr.Close();
                    }

                    #endregion

                    #region 生成HTML
                    htmlText.Replace("$htmlformat", strHtml);
                    var filePath = tempHtmlUrl + width + "X" + height + "test.html";
                    string directoryPath = Path.GetDirectoryName(filePath);
                    // 检查目录是否存在，如果不存在则创建它
                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }

                    using (FileStream fs = File.Create(filePath))
                    {

                        byte[] info = new UTF8Encoding(true).GetBytes(htmlText.ToString());
                        fs.Write(info, 0, info.Length);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError("CreateHtml Error", ex);
                }
                #endregion
                img = HtmlToPicHelper.ConverPic(htmlText.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateHtml Error1");
                throw;
            }
        }
        #endregion


        #region 判断是否Int类型

        /// <summary>
        /// 判断是否Int类型
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool IsInt(string value)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(value, @"^[+-]?\d*$");
        }

        #endregion

        #endregion


    }
}
