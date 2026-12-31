
using iTextSharp.text;
using iTextSharp.text.pdf;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Service;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.CardVoucher.PDFTaskService
{
    /// <summary>
    /// 创建PDF
    /// </summary>
    public class CreatePDFService
    {
        #region 初始化

        /// <summary>
        /// 生成PDF
        /// </summary>
        private static GeneratePDFService pdfSer = new GeneratePDFService();

        /// <summary>
        /// 二维码
        /// </summary>
        private static SmallTicketQrCodeService ticketSer = new SmallTicketQrCodeService();

        /// <summary>
        /// 投放点
        /// </summary>
        private static DeliveryPointService deliverySer = new DeliveryPointService();

        /// <summary>
        /// 小票二维码存储
        /// </summary>
        private static SmallTicketQrCodeInfoService ticketInfoSer = new SmallTicketQrCodeInfoService();

        /// <summary>
        /// 存储目录(相对路径)
        /// </summary>
        private static string SaveRelativePath = string.Empty;

        /// <summary>
        /// 每个pdf多少条数据
        /// </summary>
        private static int PDFNumber = 1000;

        #endregion 

        #region 启动

        /// <summary>
        /// 启动
        /// </summary>
        /// <returns></returns>
        public async Task Start()
        {
            try
            {
                await GeneratePDF().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                //Loger.GetInstance.LogError("【生成PDF】报错啦", ex);
            }
        }

        #region 异步

        /// <summary>
        /// 生成
        /// </summary>
        public void GeneratePDFStart()
        {
            while (true)
            {
                try
                {
                    CreatePDFStartAsync().Wait();
                    Thread.Sleep(Convert.ToInt32(ConfigHelper.GenerateCodePDFTime));
                }catch(Exception ex)
                {
                    System.Console.WriteLine("生成err"+ ex.Message);
                }
            }
        }
        /// <summary>
        /// 异步生成数据
        /// </summary>
        /// <returns></returns>
        private async Task CreatePDFStartAsync()
        {
            var list = await pdfSer.GetDownLoadList();
            if(list.Count>0)
            {
                var taskList = new List<Task>();
                foreach (var item in list)
                {
                    taskList.Add(InstallPDFData(item));
                }
                await Task.WhenAll(taskList);
            }
        }

        /// <summary>
        /// 组装数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private async Task InstallPDFData(GeneratePDF entity)
        {
            //查询二维码主表
            var ticketEntity = await ticketSer.GetByID(id: entity.SmallTicketQrCodeID);
            //查询生成二维码记录表ticketInfo
            var ticketInfoList = await ticketInfoSer.GetByTicketID(ticketID: entity.SmallTicketQrCodeID);
            //查询投放点表
            var dpointList = await deliverySer.GetListByStqcID(stqcID: entity.SmallTicketQrCodeID);
            if(entity.DeliveryPointID>0)//操作投放点下面的数据
            {
                var pdfList = ticketInfoList.FindAll(o => o.MallID == entity.MallID && o.SmallTicketQrCodeID == entity.SmallTicketQrCodeID && o.DeliveryPointID == entity.DeliveryPointID);
                switch (entity.Type)
                {
                    case Enum.DownLoadType.All:
                        await GetGroupData(pdfList, ticketEntity, dpointList, entity.ID);
                        break;
                    case Enum.DownLoadType.NotDownLoad:
                        var dlList = pdfList.FindAll(o => o.IsGeneratePDF == false).Take(entity.EndIndex).ToList();
                        await GetGroupData(dlList, ticketEntity, dpointList, entity.ID);
                        break;
                    case Enum.DownLoadType.SelSection:
                        var sectionList = pdfList.Skip((entity.StartIndex - 1)).Take((entity.EndIndex - entity.StartIndex + 1)).ToList();
                        await GetGroupData(sectionList, ticketEntity, dpointList, entity.ID);
                        break;
                }
            }
            else
            {
                //没选择投放点的数据只存在全部与未下载
                var pdfList = ticketInfoList.FindAll(o => o.MallID == entity.MallID && o.SmallTicketQrCodeID == entity.SmallTicketQrCodeID);
                switch (entity.Type)
                {
                    case Enum.DownLoadType.All:
                        await GetGroupData(pdfList, ticketEntity, dpointList, entity.ID);
                        break;
                    case Enum.DownLoadType.NotDownLoad:
                        var dlList = pdfList.FindAll(o => o.IsGeneratePDF == false).Take(entity.EndIndex).ToList();
                        await GetGroupData(dlList, ticketEntity, dpointList, entity.ID);
                        break;
                }
            }

        }

        #endregion 

        public void CreatePDFRun()
        {
            Thread t = new Thread(CreatePDFStart);
            t.Start();
        }

        #endregion

        private async void CreatePDFStart()
        {
            while (true)
            {
                await GeneratePDF().ConfigureAwait(false);
                Thread.Sleep(Convert.ToInt32(ConfigHelper.GenerateCodePDFTime));
            }
        }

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

        #region 生成PDF数据
        /// <summary>
        /// 生成PDF数据
        /// </summary>
        /// <returns></returns>
        private async Task GeneratePDF()
        {
            //获取需要下载PDF的数据
            var list = await pdfSer.GetDownLoadList();
            if (list != null && list.Count > 0)
            {
                var ticketIDList = list.Select(o => o.SmallTicketQrCodeID).ToList();
                //查询二维码主表
                var ticketList = await ticketSer.GetByIDList(idlist: ticketIDList);
                //查询生成二维码记录表ticketInfo
                var ticketInfoList = new List<SmallTicketQrCodeInfo>();
                //foreach(var tid in ticketIDList)
                //{
                //    ticketInfoList.AddRange(await ticketInfoSer.GetByTicketID(ticketID: tid));
                //}
                ticketInfoList= await ticketInfoSer.GetByTicketIDList(ticketIDList: ticketIDList);
                //查询投放点表
                var dpointList = await deliverySer.GetByTicketIDList(idlist: ticketIDList);
                foreach (var item in list)
                {
                    var ticketEntity = ticketList.Find(o => o.ID == item.SmallTicketQrCodeID);
                    if (item.DeliveryPointID > 0)//操作投放点下面的数据
                    {
                        var pdfList = ticketInfoList.FindAll(o => o.MallID == item.MallID && o.SmallTicketQrCodeID == item.SmallTicketQrCodeID && o.DeliveryPointID == item.DeliveryPointID);
                        switch (item.Type)
                        {
                            case Enum.DownLoadType.All:
                                await GetGroupData(pdfList, ticketEntity, dpointList, item.ID);
                                break;
                            case Enum.DownLoadType.NotDownLoad:
                                var dlList = pdfList.FindAll(o => o.IsGeneratePDF == false).Take(item.EndIndex).ToList();
                                await GetGroupData(dlList, ticketEntity, dpointList, item.ID);
                                break;
                            case Enum.DownLoadType.SelSection:
                                var sectionList = pdfList.Skip((item.StartIndex - 1)).Take((item.EndIndex - item.StartIndex + 1)).ToList();
                                await GetGroupData(sectionList, ticketEntity, dpointList, item.ID);
                                break;
                        }
                    }
                    else
                    {
                        //没选择投放点的数据只存在全部与未下载
                        var pdfList = ticketInfoList.FindAll(o => o.MallID == item.MallID && o.SmallTicketQrCodeID == item.SmallTicketQrCodeID);
                        switch (item.Type)
                        {
                            case Enum.DownLoadType.All:
                                await GetGroupData(pdfList, ticketEntity, dpointList, item.ID);
                                break;
                            case Enum.DownLoadType.NotDownLoad:
                                var dlList = pdfList.FindAll(o => o.IsGeneratePDF == false).Take(item.EndIndex).ToList();
                                await GetGroupData(dlList, ticketEntity, dpointList, item.ID);
                                break;
                        }
                    }
                }

            }
        }

        #endregion

        #region 组装数据
        /// <summary>
        /// 组装数据
        /// </summary>
        /// <param name="list"></param>
        /// <param name="entity"></param>
        /// <param name="dplist"></param>
        /// <param name="pdfID"></param>
        /// <returns></returns>
        private async Task GetGroupData(List<SmallTicketQrCodeInfo> list, SmallTicketQrCode entity, List<DeliveryPoint> dplist, long pdfID)
        {
            var groupList = list.GroupBy(o => o.DeliveryPointID);
            if (groupList.Count() > 0)
            {
                var derectoryName = DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next();

                foreach (IGrouping<long, SmallTicketQrCodeInfo> item in groupList)
                {
                    if (item.Count() > 0)
                    {
                        List<SmallTicketQrCodeInfo> reList = item.OrderBy(x=>x.GenerateIndex).ToList() ;
                        var dpRlist = dplist.FindAll(x => reList.Select(o => o.DeliveryPointID).ToList().Contains(x.ID));
                        GetPageIndex(list: reList, entity: entity, dplist: dpRlist, derectoryName: derectoryName);
                    }
                }

                var YaSuoFileName = entity.Name + "_" + DateTime.Now.ToString("yyyyMMddHHmmss");
                string TempPath = ConfigHelper.ExportPDFPath + derectoryName + "/";
                var fileName = YaSuoJieYa.OutYaSuoName(fileUrl: ConfigHelper.ExportPDFPath, filename: YaSuoFileName, directory: TempPath);

                var downLoadPath = ConfigHelper.ExportPDFSiteUrl + fileName;
                //临时文件地址
                var _directoryPath = ConfigHelper.ExportPDFPath + derectoryName;
                //删除生成的PDF文件
                if (System.IO.Directory.Exists(_directoryPath))
                {
                    Mc.CardVoucher.Entity.Util.DeleteFolder(_directoryPath);
                }

                //生成HTML成功
                await pdfSer.ModifyIsDownLoad(id: pdfID, downloadurl: downLoadPath);
                ////修改二维码是否已经下载过
                var idList = list.Select(o => o.ID).ToList();
                await ticketInfoSer.ModifyIsGeneratePDF(idList: idList);
            }
        }

        /// <summary>
        /// 判断页数
        /// </summary>
        /// <param name="list"></param>
        /// <param name="entity"></param>
        /// <param name="dplist"></param>
        /// <param name="derectoryName"></param>
        private void GetPageIndex(List<SmallTicketQrCodeInfo> list, SmallTicketQrCode entity, List<DeliveryPoint> dplist, string derectoryName)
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
        
        /// <summary>
        /// 获取PDF数据
        /// </summary>
        /// <param name="list"></param>
        /// <param name="entity"></param>
        /// <param name="dplist"></param>
        /// <returns></returns>
        private void GeneratePDFData(List<SmallTicketQrCodeInfo> list, SmallTicketQrCode entity, List<DeliveryPoint> dplist, string derectoryName)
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
                    if (!Directory.Exists((ConfigHelper.ExportPDFPath + derectoryName + "/")))
                    {
                        Directory.CreateDirectory((ConfigHelper.ExportPDFPath + derectoryName + "/"));
                    }
                    Document doc = new Document(new Rectangle(0, 0, 2480, 3508), 0, 0, 0, 0);

                    // PDF输出流对象
                    PdfWriter writer = PdfWriter.GetInstance(doc, ms);
                    writer.CloseStream = false;
                    doc.Open();
                    foreach (var item in infoListList)
                    {
                        if (item.Count > 0)
                        {
                            System.Drawing.Image bitmapImag;
                            CreateHTMLData(infoList: item, entity: entity, dplist: dplist, derectoryName: derectoryName, img: out bitmapImag);

                            if (bitmapImag != null)
                            {
                                iTextSharp.text.Image bitmap = iTextSharp.text.Image.GetInstance(bitmapImag, System.Drawing.Imaging.ImageFormat.Jpeg);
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
                    string pdfpath = ConfigHelper.ExportPDFPath + derectoryName + "/" + _fileName;

                    System.IO.File.WriteAllBytes(pdfpath, pdfFile);
                }
            }
        }

        #region 获取HTML数据创建图片

        /// <summary>
        /// 创建HTML数据
        /// </summary>
        /// <param name="infoList"></param>
        /// <param name="entity"></param>
        /// <param name="dplist"></param>
        /// <returns></returns>
        private void CreateHTMLData(List<SmallTicketQrCodeInfo> infoList, SmallTicketQrCode entity, List<DeliveryPoint> dplist, string derectoryName, out System.Drawing.Image img)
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
                    //二维码
                    var _qrcodeUrl = ConfigHelper.Site_Coupon + "Service/QrCode?qr=" + item.QrString + "&w=330&h=330";

                   // MemoryStream strem = Mc.Web.Util.QRCode.CreateQrStream(item.QrString, new System.Drawing.Point(330, 330),Gma.QrCodeNet.Encoding.ErrorCorrectionLevel.M);
                    
                   //var _qrcodeUrl = "'data:image/png;base64,"+ Convert.ToBase64String(strem.ToArray())+"'";

                    //var _qrcodeUrl = System.Drawing.Image.FromStream(stream: strem);
                    //File(strem.ToArray(), "image/png");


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

                        str += "<td class='bgImg'><div style='height: 165.2px; '></div><div class='qrdiv'><img src='" + _qrcodeUrl + "' class='qrImg' /></div><div style='height:59px;'></div><div class='desc'>" + entity.TemplateContent.DescList + "</div><div style='height:30px;'></div><div class='tips'>" + (dpName +"_"+ item.GenerateIndex) + "</div></td>";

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
                            str+= "<td class='bgImg'><div style='height: 118px; '></div><div class='logodiv'><img src='"+ logImageUrl + "' class='logImg' /></div><div style='height: 118px; '></div><div class='qrdiv'><img src='" + _qrcodeUrl + "' class='qrImg' /></div><div style='height: 106.2px; '></div><div class='desc'>" + entity.TemplateContent.DescList + "</div><div style='height: 160.4px; '></div><div class='tips'>" + (dpName + "_" + item.GenerateIndex) + "</div></td>";
                        }
                        else if (tempSel == 1)//选择第二个模板
                        {
                            str+= "<td class='bgImg' style='background-image:url(" + bgImageUrl + ");'><div style='height:354px;'></div><div class='qrdiv'><img src='" + _qrcodeUrl + "' class='qrImg' /></div><div style='height:330px;'></div><div class='tips'>" + (dpName + "_" + item.GenerateIndex) + "</div></td>";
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

                    if(!str.EndsWith("</tr>"))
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
                //return null;
            }
        }


        /// <summary>
        /// 创建HTML
        /// </summary>
        /// <param name="strHtml"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="tempSel"></param>
        /// <returns></returns>
        private void CreateHtml(string strHtml, int width, int height, int tempSel, string derectoryName, out System.Drawing.Image img)
        {
            #region 读取模版
            StringBuilder htmlText = new StringBuilder();
            try
            {
                var tempName = width + "X" + height + tempSel + ".html";

                using (StreamReader sr = new StreamReader(ConfigHelper.PDFTempPath + tempName)) //模板页路径
                {
                    String line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        htmlText.Append(line);
                    }
                    sr.Close();
                }
            }
            catch (Exception ex)
            {

            }
            #endregion

            #region 生成HTML
            htmlText.Replace("$htmlformat", strHtml);
            var filePath = ConfigHelper.PDFTempPath + width + "X" + height + "test.html";
            try
            {

                if (!File.Exists(filePath))
                {
                    File.Create(filePath);
                }
                using (StreamWriter sw = new StreamWriter(filePath, false, System.Text.Encoding.GetEncoding("UTF-8"))) //保存地址
                {
                    sw.WriteLine(htmlText);
                    sw.Flush();
                    sw.Close();

                }
            }
            catch (Exception ex)
            {

            }
            #endregion

            img = CreatePDF(htmlText, derectoryName);

            //return CreateImage(path: filePath);
        }

        #endregion

        #region HTMLRenderer生成PDF

        private System.Drawing.Image CreatePDF(StringBuilder str, string derectoryName)
        {
            var html2ImgStr = str.ToString();
            //Loger.GetInstance.LogInfo(html2ImgStr);
            var img = HtmlRenderer.HtmlRender.RenderToImage(html2ImgStr);

            //int radom = new Random().Next();
            //img.Save(ConfigHelper.ExportPDFPath + derectoryName + "/" + DateTime.Now.ToString("yyyyMMddHHmmss") + radom + "old" + ".jpg");

            return img;
        }


        #endregion

        #endregion

        #region  Sync

        public void Call_Queue_Invok()
        {
            try {
                Call_Queue().Wait();
            }
            catch
            {
                Console.WriteLine("关闭PDF生成错误");
            }
        }

        /// <summary>
        /// 正常退出时把任务变为排队中
        /// </summary>
        private async Task Call_Queue()
        {
            var list =await pdfSer.GetExportInList();
            if(list.Count>0)
            {
                var taskList = new List<Task>();
                foreach (var item in list)
                {
                    taskList.Add(CallFun(item));
                }
                await Task.WhenAll(taskList);
            }
        }

        private async Task CallFun(GeneratePDF entity)
        {
            await pdfSer.Call_Queue(entity.ID, status: Enum.ExportTaskStatus.Queue);
        }


        /// <summary>
        /// 调用数据
        /// </summary>
        public void Invok_Sync()
        {
            while (true)
            {
                try
                {
                    GeneratePDF_Sync();
                    Thread.Sleep(Convert.ToInt32(ConfigHelper.GenerateCodePDFTime));
                }
                catch (Exception ex)
                {
                    System.Console.WriteLine("生成err" + ex.Message);
                }
            }

        }

        /// <summary>
        /// 多线程调用
        /// </summary>
        private void GeneratePDF_Sync()
        {
            var list = pdfSer.GetDownLoadList_Sync();
            if(list!=null && list.Count>0)
            {
                foreach(var item in list)
                {
                    //把状态更改为导出中...
                    pdfSer.ModifyStatus_Sync(id: item.ID, status: Mc.CardVoucher.Enum.ExportTaskStatus.ExportIn);
                    System.Threading.Thread myThread = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(CallStart_Sync));
                    myThread.IsBackground = true;
                    myThread.Start(item);
                }
            }
        }

        private void CallStart_Sync(object entity)
        {
            var pdfEn = (GeneratePDF)entity;
            InstallPDFData_Sync(pdfEn);
        }

        /// <summary>
        /// 组装
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private void InstallPDFData_Sync(GeneratePDF entity)
        {
            var vnRandom = entity.UID+"-"+ entity.ID+"_" + new Random().Next();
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
                        case Enum.DownLoadType.All:
                            GetGroupData_Sync(pdfList, ticketEntity, dpointList, entity.ID, vnRandom);
                            break;
                        case Enum.DownLoadType.NotDownLoad:
                            var dlList = pdfList.FindAll(o => o.IsGeneratePDF == false).Take(entity.EndIndex).ToList();
                            GetGroupData_Sync(dlList, ticketEntity, dpointList, entity.ID, vnRandom);
                            break;
                        case Enum.DownLoadType.SelSection:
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
                        case Enum.DownLoadType.All:
                            GetGroupData_Sync(pdfList, ticketEntity, dpointList, entity.ID, vnRandom);
                            break;
                        case Enum.DownLoadType.NotDownLoad:
                            var dlList = pdfList.FindAll(o => o.IsGeneratePDF == false).Take(entity.EndIndex).ToList();
                            GetGroupData_Sync(dlList, ticketEntity, dpointList, entity.ID, vnRandom);
                            break;
                    }
                }
            }

        }

        /// <summary>
        /// 分组数据
        /// </summary>
        /// <param name="list"></param>
        /// <param name="entity"></param>
        /// <param name="dplist"></param>
        /// <param name="pdfID"></param>
        private void GetGroupData_Sync(List<SmallTicketQrCodeInfo> list, SmallTicketQrCode entity, List<DeliveryPoint> dplist, long pdfID,string vnRandom)
        {
            var groupList = list.GroupBy(o => o.DeliveryPointID);
            if (groupList.Count() > 0)
            {
                var derectoryName = vnRandom+"_"+ DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next();

                foreach (IGrouping<long, SmallTicketQrCodeInfo> item in groupList)
                {
                    if (item.Count() > 0)
                    {
                        List<SmallTicketQrCodeInfo> reList = item.OrderBy(x=>x.GenerateIndex).ToList(); ;
                        var dpRlist = dplist.FindAll(x => reList.Select(o => o.DeliveryPointID).ToList().Contains(x.ID));
                        GetPageIndex(list: reList, entity: entity, dplist: dpRlist, derectoryName: derectoryName);
                    }
                }

                var YaSuoFileName = vnRandom + "_" + entity.Name + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next();
                string TempPath = ConfigHelper.ExportPDFPath + derectoryName + "/";
                var fileName = YaSuoJieYa.OutYaSuoName(fileUrl: ConfigHelper.ExportPDFPath, filename: YaSuoFileName, directory: TempPath);

                var downLoadPath = ConfigHelper.ExportPDFSiteUrl + fileName;
                //临时文件地址
                var _directoryPath = ConfigHelper.ExportPDFPath + derectoryName;
                //删除生成的PDF文件
                try {
                    if (System.IO.Directory.Exists(_directoryPath))
                    {
                        Mc.CardVoucher.Entity.Util.DeleteFolder(_directoryPath);
                    }
                }catch(Exception ex) { }

                //生成HTML成功
                pdfSer.ModifyIsDownLoad_Sync(id: pdfID, downloadurl: downLoadPath);
                ////修改二维码是否已经下载过
                var idList = list.Select(o => o.ID).ToList();
                ticketInfoSer.ModifyIsGeneratePDF_Sync(idList: idList);
            }
        }

        #endregion 

    }
}
