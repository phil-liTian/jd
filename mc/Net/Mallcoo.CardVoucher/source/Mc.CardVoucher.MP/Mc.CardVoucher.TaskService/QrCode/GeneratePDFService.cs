using Gma.QrCodeNet.Encoding;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Service;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 生成PDF
    /// </summary>
    public class GeneratePDFService
    {
        #region 初始化

        /// <summary>
        /// 生成PDF
        /// </summary>
        private static Mc.CardVoucher.MP.Service.GeneratePDFService pdfSer = new Mc.CardVoucher.MP.Service.GeneratePDFService();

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
            await GeneratePDF().ConfigureAwait(false);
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
                var ticketInfoList = await ticketInfoSer.GetByTicketIDList(ticketIDList: ticketIDList);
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
                                //await GeneratePDFData(pdfList, ticketEntity, dpointList,item.ID);
                                //await GetPageIndex(pdfList, ticketEntity, dpointList, item.ID);
                                await GetGroupData(pdfList, ticketEntity, dpointList, item.ID);
                                break;
                            case Enum.DownLoadType.NotDownLoad:
                                var dlList = pdfList.FindAll(o => o.IsGeneratePDF == false).Take(item.EndIndex).ToList();
                                //await GeneratePDFData(dlList, ticketEntity, dpointList,item.ID);
                                //await GetPageIndex(pdfList, ticketEntity, dpointList, item.ID);
                                await GetGroupData(dlList, ticketEntity, dpointList, item.ID);
                                break;
                            case Enum.DownLoadType.SelSection:
                                var sectionList = pdfList.Skip((item.StartIndex - 1)).Take((item.EndIndex - item.StartIndex + 1)).ToList();
                                //await GeneratePDFData(sectionList, ticketEntity, dpointList,item.ID);
                                //await GetPageIndex(pdfList, ticketEntity, dpointList, item.ID);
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
                                //await GeneratePDFData(pdfList, ticketEntity, dpointList,item.ID);
                                //await GetPageIndex(pdfList, ticketEntity, dpointList, item.ID);
                                await GetGroupData(pdfList, ticketEntity, dpointList, item.ID);
                                break;
                            case Enum.DownLoadType.NotDownLoad:
                                var dlList = pdfList.FindAll(o => o.IsGeneratePDF == false).Take(item.EndIndex).ToList();
                                //await GeneratePDFData(dlList, ticketEntity, dpointList,item.ID);
                                //await GetPageIndex(pdfList, ticketEntity, dpointList, item.ID);
                                await GetGroupData(dlList, ticketEntity, dpointList, item.ID);
                                break;
                        }
                    }
                }
            }
        }

        #region 单个投放点调用

        /// <summary>
        /// 单个投放点调用
        /// </summary>
        /// <param name="list"></param>
        /// <param name="entity"></param>
        /// <param name="dplist"></param>
        /// <param name="pdfID"></param>
        /// <returns></returns>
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

                //var groupList1 = list.GroupBy(o => o.DeliveryPointID);
                using (MemoryStream ms = new MemoryStream())
                {
                    if (!Directory.Exists((ConfigHelper.ExportPDFPath + derectoryName + "/")))
                    {
                        Directory.CreateDirectory((ConfigHelper.ExportPDFPath + derectoryName + "/"));
                    }
                    Document doc = new Document(new Rectangle(0, 0, 805, 1134), 0, 0, 0, 0);

                    // PDF输出流对象
                    PdfWriter writer = PdfWriter.GetInstance(doc, ms);
                    writer.CloseStream = false;
                    doc.Open();
                    foreach (var item in infoListList)
                    {
                        if (item.Count > 0)
                        {
                            System.Drawing.Image bitmapImag;
                            var img = CreateHTMLData(infoList: item, entity: entity, dplist: dplist, derectoryName: derectoryName, img: out bitmapImag);
                            if (img != null)
                            {
                                //img.Save(ConfigHelper.ExportPDFPath+ derectoryName)
                                //doc.Add(img);

                            }
                            if (bitmapImag != null)
                            {
                                //int radom = new Random().Next();
                                //bitmapImag.Save(ConfigHelper.ExportPDFPath + derectoryName + "/" + DateTime.Now.ToString("yyyyMMddHHmmss") + radom + ".jpg", ImageFormat.Jpeg);
                                //System.Drawing.Bitmap bitmap = (System.Drawing.Bitmap)bitmapImag;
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

        #endregion

        #region 非单个调用
        /// <summary>
        /// 调用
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
                        List<SmallTicketQrCodeInfo> reList = item.ToList(); ;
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

        #endregion 

        #region 获取HTML数据创建图片

        /// <summary>
        /// 创建HTML数据
        /// </summary>
        /// <param name="infoList"></param>
        /// <param name="entity"></param>
        /// <param name="dplist"></param>
        /// <returns></returns>
        private Image CreateHTMLData(List<SmallTicketQrCodeInfo> infoList, SmallTicketQrCode entity, List<DeliveryPoint> dplist, string derectoryName, out System.Drawing.Image img)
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
                        logImageUrl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(entity.TemplateContent.ImgList, 480, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                    }
                    else if (tempSel == 1)
                    {
                        bgImageUrl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(entity.TemplateContent.Background, 480, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                    }
                }
                else if (tempWidth == 68 && tempHeight == 140)
                {
                    if (tempSel == 0)
                    {
                        bgImageUrl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(entity.TemplateContent.Background, 480, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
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
                    var _qrcodeUrl = ConfigHelper.Site_Coupon + "Service/QrCode?qr=" + item.QrString + "&w=115&h=115";
                    #region 50*70
                    if (tempWidth == 50 && tempHeight == 70)
                    {
                        if (_index % 4 == 0)
                        {
                            str += "<tr>";
                        }

                        str += "<td class='td1'><div style = 'height:14mm;' ></div ><div class='div1'><img src = '" + _qrcodeUrl + "' class='qrcode' /></div><div style = 'height:5mm;' ></div ><div class='desc'>" + entity.TemplateContent.DescList + "</div><div style = 'height:3mm;' ></div ><div class='tips'>" + (dpName + item.GenerateIndex) + "</div></td><td class='tdline'><div class='topLine'></div></td>";
                        _index++;
                        if (_index % 4 == 0)
                        {
                            str += "</tr><tr><td><div class='line'></div></td><td></td><td></td><td></td><td></td><td></td><td></td><td><div class='line'></div></td></tr>";
                        }
                    }
                    #endregion
                    #region 50*90
                    else if (tempWidth == 50 && tempHeight == 90)
                    {
                        if (_index % 4 == 0)
                        {
                            str += "<tr>";
                        }
                        #region 判断选择的模板
                        if (tempSel == 0)//选择第一个模板
                        {
                            str += "<td class='bgImg'><div style = 'height:10mm;' ></div ><div class='logodiv'><img src ='" + logImageUrl + "' class='logImg' /></div><div style = 'height:10mm;' ></div ><div class='qrdiv'><img src ='" + _qrcodeUrl + "' class='qrImg' /></div><div style = 'height:9mm;' ></div ><div class='desc'>" + entity.TemplateContent.DescList + "</div><div style = 'height:3mm;' ></div><div class='tips'>" + (dpName + item.GenerateIndex) + "</div></td><td class='grawLine'></td>";
                        }
                        else if (tempSel == 1)//选择第二个模板
                        {
                            str += "<td class='bgImg' style='background-image:url(" + bgImageUrl + ");'><div style = 'height:30mm;' ></div ><div class='qrdiv'><img src = '" + _qrcodeUrl + "' class='qrImg' /></div><div style='height: 27mm; '></div><div class='tips'>" + (dpName + item.GenerateIndex) + "</div></td><td class='grawLine'></td>";
                        }
                        #endregion

                        _index++;
                        if (_index % 4 == 0)
                        {
                            str += "</tr>";
                        }

                    }
                    #endregion
                    #region 68*140
                    else if (tempWidth == 68 && tempHeight == 140)
                    {
                        if (_index % 3 == 0)
                        {
                            str += "<tr>";
                        }
                        if (tempSel == 0)//选择第一个模板
                        {
                            str += "<td class='bgImg' style='background-image:url(" + bgImageUrl + "); '><div style='height: 36.6mm; '></div><div class='qrdiv'><img src='" + _qrcodeUrl + "' class='qrImg' /></div><div style='height: 70.4mm; '></div><div class='tips'>" + (dpName + item.GenerateIndex) + "</div></td><td class='grawLine'></td>";

                            _index++;
                            if (_index % 3 == 0)
                            {
                                str += "</tr>";
                            }
                        }
                    }
                    #endregion

                }
                #region 缺失标签
                if (tempWidth == 50 && tempHeight == 70)
                {
                    if (!str.EndsWith("</tr>"))
                    {
                        str += "</tr><tr><td><div class='line'></div></td><td></td><td></td><td></td><td></td><td></td><td></td><td><div class='line'></div></td></tr>";
                    }
                }
                else if (tempWidth == 50 && tempHeight == 90)
                {
                    #region 添加缺失的td
                    int addTdForIndex = 0;
                    if (infoList.Count < 4)
                    {
                        addTdForIndex = infoList.Count;
                    }
                    //if (tempSel == 0)//如果样式使用不一样则需分别判断
                    //{
                    if (addTdForIndex != 0)
                    {
                        for (var j = 0; j < addTdForIndex; j++)
                        {
                            str += "<td class='bgImg'></td>";
                        }
                        if (!str.EndsWith("</tr>"))
                        {
                            str += "</tr>";
                        }
                    }
                    else
                    {
                        if (!str.EndsWith("</tr>"))
                        {
                            str += "</tr>";
                        }
                    }
                    //} else if (tempSel == 1)
                    //{
                    //    str += "</tr>";
                    //}
                    #endregion
                }
                else if (tempWidth == 68 && tempHeight == 140)
                {
                    #region 添加缺失的td
                    int addTdForIndex = 0;
                    if (infoList.Count < 3)
                    {
                        addTdForIndex = infoList.Count;
                    }
                    if (addTdForIndex != 0)
                    {
                        for (var j = 0; j < addTdForIndex; j++)
                        {
                            str += "<td class='bgImg'></td>";
                        }
                        if (!str.EndsWith("</tr>"))
                        {
                            str += "</tr>";
                        }
                    }
                    else
                    {
                        if (!str.EndsWith("</tr>"))
                        {
                            str += "</tr>";
                        }
                    }
                    #endregion
                }
                #endregion

                //str为html数据
                return CreateHtml(strHtml: str, width: tempWidth, height: tempHeight, tempSel: tempSel, derectoryName: derectoryName, img: out img);
            }
            else
            {
                img = null;
                return null;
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
        private Image CreateHtml(string strHtml, int width, int height, int tempSel, string derectoryName, out System.Drawing.Image img)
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

            //img= CreateImageTest(path: filePath, derectoryName: derectoryName);
            img = CreatePDF(htmlText, derectoryName);

            return CreateImage(path: filePath);
        }

        /// <summary>
        /// 创建图片
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        private Image CreateImage(string path)
        {
            System.Drawing.Bitmap bitmap = WebSnapshotsHelper.GetWebSiteThumbnail(path, 0, 0, 0, 0);
            iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(bitmap, System.Drawing.Imaging.ImageFormat.Jpeg);
            img.ScalePercent(100); //图片放缩
            return img;
        }

        /// <summary>
        /// 测试返回图片
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        private System.Drawing.Image CreateImageTest(string path, string derectoryName)
        {
            System.Drawing.Bitmap bitmap = WebSnapshotsHelper.GetWebSiteThumbnail(path, 0, 0, 0, 0);
            System.Drawing.Image img1 = bitmap;
            int radom = new Random().Next();
            img1.Save(ConfigHelper.ExportPDFPath + derectoryName + "/" + DateTime.Now.ToString("yyyyMMddHHmmss") + radom + ".jpg", ImageFormat.Jpeg);
            return img1;
        }

        #endregion


        #region HTMLRenderer生成PDF

        private System.Drawing.Image CreatePDF(StringBuilder str, string derectoryName)
        {
            //var temp=Encoding.Default.GetBytes(str.ToString());
            //temp = Encoding.Convert(Encoding.GetEncoding("gb2312"), Encoding.GetEncoding("utf-8"), temp);

            //var tex = Encoding.Default.GetString(temp);
            //var pdf = TheArtOfDev.HtmlRenderer.PdfSharp.PdfGenerator.GeneratePdf(html: tex, pageSize: PdfSharp.PageSize.A4, margin: 1);
            //var filePath = "D:/Project/Mallcoo.CardVoucher/source/PDFExport/a.pdf";
            //pdf.Save(filePath);

            //var temp = Encoding.UTF8.GetBytes(str.ToString());
            //var text = Encoding.GetEncoding("utf-8").GetString(temp);
            var html2ImgStr = str.ToString();
            var img = HtmlRenderer.HtmlRender.RenderToImage(html2ImgStr);

            int radom = new Random().Next();
            img.Save(ConfigHelper.ExportPDFPath + derectoryName + "/" + DateTime.Now.ToString("yyyyMMddHHmmss") + radom + "old" + ".jpg", ImageFormat.Jpeg);

            return img;
        }

        #endregion 

    }
}
