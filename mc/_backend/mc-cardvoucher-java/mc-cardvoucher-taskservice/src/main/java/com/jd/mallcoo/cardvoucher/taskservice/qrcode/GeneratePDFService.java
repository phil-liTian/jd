//package com.jd.mallcoo.cardvoucher.taskservice.qrcode;
//
//import com.itextpdf.text.Document;
//import com.itextpdf.text.Image;
//import com.itextpdf.text.Rectangle;
//import com.itextpdf.text.pdf.PdfWriter;
//import com.jd.mallcoo.cardvoucher.entity.DeliveryPoint;
//import com.jd.mallcoo.cardvoucher.entity.SmallTicketQrCode;
//import com.jd.mallcoo.cardvoucher.entity.SmallTicketQrCodeInfo;
//import com.jd.mallcoo.cardvoucher.enums.DownLoadType;
//import com.jd.mallcoo.cardvoucher.mp.service.DeliveryPointService;
//import com.jd.mallcoo.cardvoucher.mp.service.GeneratePDFService;
//import com.jd.mallcoo.cardvoucher.mp.service.SmallTicketQrCodeInfoService;
//import com.jd.mallcoo.cardvoucher.mp.service.SmallTicketQrCodeService;
//import com.jd.mallcoo.cardvoucher.taskservice.ConfigHelper;
//import com.jd.mallcoo.cardvoucher.taskservice.util.YaSuoJieYa;
//import com.jd.mallcoo.cardvoucher.taskservice.util.WebSnapshotsHelper;
//import com.jd.mallcoo.cardvoucher.taskservice.util.ExportExcelUtil;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Service;
//
//import javax.imageio.ImageIO;
//import java.awt.image.BufferedImage;
//import java.io.*;
//import java.time.LocalDateTime;
//import java.time.format.DateTimeFormatter;
//import java.util.*;
//import java.util.stream.Collectors;
//
///**
// * 生成PDF
// */
//@Service
//public class GeneratePDFService {
//
//    @Autowired
//    private GeneratePDFService pdfSer;
//
//    @Autowired
//    private SmallTicketQrCodeService ticketSer;
//
//    @Autowired
//    private DeliveryPointService deliverySer;
//
//    @Autowired
//    private SmallTicketQrCodeInfoService ticketInfoSer;
//
//    private static String saveRelativePath = "";
//    private static int pdfNumber = 1000;
//
//    /**
//     * 启动
//     */
//    public async Task start() {
//        await generatePDF();
//    }
//
//    /**
//     * 生成PDF数据
//     */
//    private async Task generatePDF() {
//        // 获取需要下载PDF的数据
//        var list = await pdfSer.getDownLoadList();
//        if (list != null && !list.isEmpty()) {
//            var ticketIdList = list.stream().map(o -> o.getSmallTicketQrCodeId()).collect(Collectors.toList());
//            // 查询二维码主表
//            var ticketList = await ticketSer.getByIdList(ticketIdList);
//            // 查询生成二维码记录表ticketInfo
//            var ticketInfoList = await ticketInfoSer.getByTicketIdList(ticketIdList);
//            // 查询投放点表
//            var dpointList = await deliverySer.getByTicketIdList(ticketIdList);
//
//            for (var item : list) {
//                var ticketEntity = ticketList.stream().filter(o -> o.getId() == item.getSmallTicketQrCodeId()).findFirst().orElse(null);
//                if (item.getDeliveryPointId() > 0) {
//                    // 操作投放点下面的数据
//                    var pdfList = ticketInfoList.stream()
//                        .filter(o -> o.getMallId() == item.getMallId() &&
//                               o.getSmallTicketQrCodeId() == item.getSmallTicketQrCodeId() &&
//                               o.getDeliveryPointId() == item.getDeliveryPointId())
//                        .collect(Collectors.toList());
//
//                    switch (item.getType()) {
//                        case ALL:
//                            await getGroupData(pdfList, ticketEntity, dpointList, item.getId());
//                            break;
//                        case NOT_DOWNLOAD:
//                            var dlList = pdfList.stream()
//                                .filter(o -> !o.isGeneratePdf())
//                                .limit(item.getEndIndex())
//                                .collect(Collectors.toList());
//                            await getGroupData(dlList, ticketEntity, dpointList, item.getId());
//                            break;
//                        case SEL_SECTION:
//                            var sectionList = pdfList.stream()
//                                .skip(item.getStartIndex() - 1)
//                                .limit(item.getEndIndex() - item.getStartIndex() + 1)
//                                .collect(Collectors.toList());
//                            await getGroupData(sectionList, ticketEntity, dpointList, item.getId());
//                            break;
//                    }
//                } else {
//                    // 没选择投放点的数据只存在全部与未下载
//                    var pdfList = ticketInfoList.stream()
//                        .filter(o -> o.getMallId() == item.getMallId() &&
//                               o.getSmallTicketQrCodeId() == item.getSmallTicketQrCodeId())
//                        .collect(Collectors.toList());
//
//                    switch (item.getType()) {
//                        case ALL:
//                            await getGroupData(pdfList, ticketEntity, dpointList, item.getId());
//                            break;
//                        case NOT_DOWNLOAD:
//                            var dlList = pdfList.stream()
//                                .filter(o -> !o.isGeneratePdf())
//                                .limit(item.getEndIndex())
//                                .collect(Collectors.toList());
//                            await getGroupData(dlList, ticketEntity, dpointList, item.getId());
//                            break;
//                    }
//                }
//            }
//        }
//    }
//
//    /**
//     * 单个投放点调用
//     */
//    private void getPageIndex(List<SmallTicketQrCodeInfo> list, SmallTicketQrCode entity, List<DeliveryPoint> dplist, String derectoryName) {
//        if (list.size() > pdfNumber) {
//            List<List<SmallTicketQrCodeInfo>> qrcodeListlist = new ArrayList<>();
//            int pageIndex = list.size() / pdfNumber;
//            int index = 0;
//            if ((list.size() % pdfNumber) > 0) {
//                pageIndex = pageIndex + 1;
//            }
//
//            // 获取分组数据
//            List<SmallTicketQrCodeInfo> returnList = new ArrayList<>();
//            for (var item : list) {
//                if (index % pdfNumber == 0) {
//                    returnList = new ArrayList<>();
//                }
//                returnList.add(item);
//                index++;
//                if (index % pdfNumber == 0) {
//                    qrcodeListlist.add(returnList);
//                } else if (index % pdfNumber != 0 && index == list.size()) {
//                    qrcodeListlist.add(returnList);
//                }
//            }
//
//            for (var item : qrcodeListlist) {
//                generatePDFData(item, entity, dplist, derectoryName);
//            }
//        } else {
//            generatePDFData(list, entity, dplist, derectoryName);
//        }
//    }
//
//    /**
//     * 获取PDF数据
//     */
//    private void generatePDFData(List<SmallTicketQrCodeInfo> list, SmallTicketQrCode entity, List<DeliveryPoint> dplist, String derectoryName) {
//        if (list.isEmpty()) {
//            return;
//        }
//
//        // 判断多少个为一页
//        int tempWidth = entity.getTemplateContent().getTempWH().getWidth();
//        int tempHeight = entity.getTemplateContent().getTempWH().getHeight();
//        int pageSize = 0;
//
//        if (tempWidth == 50 && tempHeight == 70) {
//            pageSize = 16;
//        } else if (tempWidth == 50 && tempHeight == 90) {
//            pageSize = 12;
//        } else if (tempWidth == 68 && tempHeight == 140) {
//            pageSize = 6;
//        }
//
//        List<List<SmallTicketQrCodeInfo>> infoListList = new ArrayList<>();
//        int pageIndex = list.size() / pageSize;
//        int bb = list.size() % pageSize;
//        if (bb > 0) {
//            pageIndex += 1;
//        }
//
//        int index = 0;
//        List<SmallTicketQrCodeInfo> groupList = new ArrayList<>();
//        for (var va : list) {
//            if (index % pageSize == 0) {
//                groupList = new ArrayList<>();
//            }
//            index++;
//            groupList.add(va);
//            if (index % pageSize == 0) {
//                infoListList.add(groupList);
//            } else if (index % pageSize > 0 && index == list.size()) {
//                infoListList.add(groupList);
//            }
//        }
//
//        try (ByteArrayOutputStream ms = new ByteArrayOutputStream()) {
//            File dir = new File(ConfigHelper.exportPdfPath + derectoryName + "/");
//            if (!dir.exists()) {
//                dir.mkdirs();
//            }
//
//            Document doc = new Document(new Rectangle(0, 0, 805, 1134), 0, 0, 0, 0);
//            PdfWriter writer = PdfWriter.getInstance(doc, ms);
//            writer.setCloseStream(false);
//            doc.open();
//
//            for (var item : infoListList) {
//                if (!item.isEmpty()) {
//                    java.awt.Image bitmapImag = null;
//                    Image img = createHTMLData(item, entity, dplist, derectoryName);
//
//                    if (bitmapImag != null) {
//                        Image bitmap = Image.getInstance(bitmapImag, null);
//                        doc.add(bitmap);
//                    }
//                }
//            }
//
//            doc.close();
//            byte[] pdfFile = ms.toByteArray();
//
//            var dpSelEn = dplist.stream().filter(o -> o.getSmallTicketQrCodeId() == entity.getId()).findFirst().orElse(null);
//            var infoSelList = list.stream()
//                .filter(o -> o.getDeliveryPointId() == dpSelEn.getId())
//                .sorted(Comparator.comparing(SmallTicketQrCodeInfo::getGenerateIndex))
//                .collect(Collectors.toList());
//
//            int minIndex = 0, maxIndex = 0;
//            if (!infoSelList.isEmpty()) {
//                minIndex = infoSelList.get(0).getGenerateIndex();
//                maxIndex = infoSelList.get(infoSelList.size() - 1).getGenerateIndex();
//            }
//
//            String fileName = dpSelEn.getThirdPartyName() + "_(" + minIndex + "-" + maxIndex + ").pdf";
//            String pdfPath = ConfigHelper.exportPdfPath + derectoryName + "/" + fileName;
//
//            try (FileOutputStream fos = new FileOutputStream(pdfPath)) {
//                fos.write(pdfFile);
//            }
//        } catch (Exception e) {
//            // 处理异常
//        }
//    }
//
//    /**
//     * 非单个调用
//     */
//    private async Task getGroupData(List<SmallTicketQrCodeInfo> list, SmallTicketQrCode entity, List<DeliveryPoint> dplist, long pdfId) {
//        var groupList = list.stream().collect(Collectors.groupingBy(SmallTicketQrCodeInfo::getDeliveryPointId));
//
//        if (!groupList.isEmpty()) {
//            String derectoryName = LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + new Random().nextInt();
//
//            for (var entry : groupList.entrySet()) {
//                var item = entry.getValue();
//                if (!item.isEmpty()) {
//                    List<SmallTicketQrCodeInfo> reList = new ArrayList<>(item);
//                    var dpRlist = dplist.stream()
//                        .filter(x -> reList.stream().map(SmallTicketQrCodeInfo::getDeliveryPointId).collect(Collectors.toList()).contains(x.getId()))
//                        .collect(Collectors.toList());
//                    getPageIndex(reList, entity, dpRlist, derectoryName);
//                }
//            }
//
//            String yaSuoFileName = entity.getName() + "_" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
//            String tempPath = ConfigHelper.exportPdfPath + derectoryName + "/";
//            var fileName = YaSuoJieYa.outYaSuoName(ConfigHelper.exportPdfPath, yaSuoFileName, tempPath);
//
//            String downLoadPath = ConfigHelper.exportPdfSiteUrl + fileName;
//            String directoryPath = ConfigHelper.exportPdfPath + derectoryName;
//
//            // 删除生成的PDF文件
//            File dir = new File(directoryPath);
//            if (dir.exists()) {
//                ExportExcelUtil.deleteFolder(directoryPath);
//            }
//
//            // 生成HTML成功
//            await pdfSer.modifyIsDownLoad(pdfId, downLoadPath);
//            var idList = list.stream().map(SmallTicketQrCodeInfo::getId).collect(Collectors.toList());
//            await ticketInfoSer.modifyIsGeneratePdf(idList);
//        }
//    }
//
//    /**
//     * 获取HTML数据创建图片
//     */
//    private Image createHTMLData(List<SmallTicketQrCodeInfo> infoList, SmallTicketQrCode entity, List<DeliveryPoint> dplist, String derectoryName) {
//        if (infoList.isEmpty()) {
//            return null;
//        }
//
//        int index = 0;
//        StringBuilder str = new StringBuilder();
//        int tempWidth = entity.getTemplateContent().getTempWH().getWidth();
//        int tempHeight = entity.getTemplateContent().getTempWH().getHeight();
//        int tempSel = isInt(entity.getTemplateContent().getTempSelected()) ?
//            Integer.parseInt(entity.getTemplateContent().getTempSelected()) : 0;
//        String bgImageUrl = "";
//        String logImageUrl = "";
//
//        // 获取背景图与logo图
//        if (tempWidth == 50 && tempHeight == 90) {
//            if (tempSel == 0) {
//                logImageUrl = getPhotoByUrl(entity.getTemplateContent().getImgList(), 480, 1, "WidthBase");
//            } else if (tempSel == 1) {
//                bgImageUrl = getPhotoByUrl(entity.getTemplateContent().getBackground(), 480, 1, "WidthBase");
//            }
//        } else if (tempWidth == 68 && tempHeight == 140) {
//            if (tempSel == 0) {
//                bgImageUrl = getPhotoByUrl(entity.getTemplateContent().getBackground(), 480, 1, "WidthBase");
//            }
//        }
//
//        for (var item : infoList) {
//            String dpName = "";
//            var dpEntity = dplist.stream().filter(o -> o.getId() == item.getDeliveryPointId()).findFirst().orElse(null);
//            if (dpEntity != null) {
//                dpName = dpEntity.getThirdPartyName().length() > 5 ?
//                    dpEntity.getThirdPartyName().substring(0, 5) : dpEntity.getThirdPartyName();
//            }
//
//            String qrcodeUrl = ConfigHelper.siteCoupon + "Service/QrCode?qr=" + item.getQrString() + "&w=115&h=115";
//
//            // 模板处理逻辑（简化版）
//            if (tempWidth == 50 && tempHeight == 70) {
//                // 50x70模板处理
//                if (index % 4 == 0) {
//                    str.append("\u003ctr\u003e");
//                }
//                str.append("\u003ctd class='td1'\u003e...\u003c/td\u003e");
//                index++;
//                if (index % 4 == 0) {
//                    str.append("\u003c/tr\u003e");
//                }
//            }
//            // 其他模板类似处理...
//        }
//
//        // 读取模板并替换
//        String htmlText = readTemplate(tempWidth + "X" + tempHeight + tempSel + ".html");
//        htmlText = htmlText.replace("$htmlformat", str.toString());
//
//        // 生成图片（简化处理）
//        return createImageFromHtml(htmlText);
//    }
//
//    private String readTemplate(String templateName) {
//        StringBuilder htmlText = new StringBuilder();
//        try (BufferedReader sr = new BufferedReader(new FileReader(ConfigHelper.pdfTempPath + templateName))) {
//            String line;
//            while ((line = sr.readLine()) != null) {
//                htmlText.append(line);
//            }
//        } catch (Exception ex) {
//            // 处理异常
//        }
//        return htmlText.toString();
//    }
//
//    private Image createImageFromHtml(String html) {
//        // 简化实现，实际应使用HTML渲染库
//        try {
//            BufferedImage image = WebSnapshotsHelper.getWebSiteThumbnail(html, 0, 0, 0, 0);
//            if (image != null) {
//                return Image.getInstance(image, null);
//            }
//        } catch (Exception e) {
//            // 处理异常
//        }
//        return null;
//    }
//
//    private boolean isInt(String value) {
//        return value != null && value.matches("^[+-]?\\d*$");
//    }
//
//    private String getPhotoByUrl(String url, int width, int height, String resizeType) {
//        // 简化实现
//        return url;
//    }
//}
