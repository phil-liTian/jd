package com.jd.mallcoo.mp.mp.core.service;

import cn.hutool.core.io.FileUtil;
import com.google.zxing.qrcode.decoder.ErrorCorrectionLevel;
import com.itextpdf.io.image.ImageData;
import com.itextpdf.io.image.ImageDataFactory;
import com.itextpdf.kernel.geom.PageSize;
import com.itextpdf.kernel.pdf.PdfDocument;
import com.itextpdf.kernel.pdf.PdfWriter;
import com.itextpdf.layout.Document;
import com.itextpdf.layout.element.Image;
import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.common.util.ImageUtility;
import com.jd.mallcoo.mp.common.util.QRCodeUtil;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.DeliveryPointRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.GeneratePDFRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.SmallTicketQrCodeInfoRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.SmallTicketQrCodeRepository;
import com.jd.mallcoo.multimedia.upload.client.UploadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.DeliveryPoint;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCode;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCodeInfo;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.TemplateContent;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GeneratePDF;
import com.jd.mallcoo.mp.pojo.entity.mall.TemplateWH;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import javax.imageio.ImageIO;
import java.awt.Color;
import java.awt.Font;
import java.awt.FontFormatException;
import java.awt.FontMetrics;
import java.awt.Graphics2D;
import java.awt.RenderingHints;
import java.awt.image.BufferedImage;
import java.io.ByteArrayInputStream;
import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.IOException;
import java.io.InputStream;
import java.net.URL;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.Map;
import java.util.Random;
import java.util.regex.Pattern;
import java.util.stream.Collectors;
import java.util.zip.ZipEntry;
import java.util.zip.ZipOutputStream;

/**
 * 生成PDF服务
 * 对应 mc-mall-platform:
 *   com.jd.mallcoo.mall.core.mp.spmall.service.GeneratePdfService
 *   com.jd.mallcoo.mall.core.mp.spmall.service.PqrCodeGenerateService
 *   com.jd.mallcoo.mall.core.mp.spmall.service.QrCodeExportService.generatePdf
 * 原 C#: GeneratePDFController Task.Run 内逻辑
 */
@Service
@Slf4j
public class GeneratePDFInfoService {

    /** 每个PDF分页包含的小票二维码信息数量 */
    private static final int PDF_NUMBER = 500;
    /** A4 宽度（300dpi） */
    private static final int A4_WIDTH = 2480;
    /** A4 高度（300dpi） */
    private static final int A4_HEIGHT = 3508;
    /** 单元格水平间隔 */
    private static final double H_GAP = 35.4;
    /** 单元格垂直间隔 */
    private static final double V_GAP = 35.4;
    /** 间隔背景色 #eee */
    private static final Color GAP_COLOR = new Color(0xEE, 0xEE, 0xEE);
    /** 二维码宽 */
    private static final double QR_WIDTH = 331;
    /** 二维码高 */
    private static final double QR_HEIGHT = 331;
    /** 文本区域宽 */
    private static final int TEXT_WIDTH = 413;
    /** 文本区域高 */
    private static final int TEXT_HEIGHT = 177;
    /** 整数判断 */
    private static final Pattern INT_PATTERN = Pattern.compile("^[+-]?\\d*$");

    private static Font DESC_FONT = null;
    private static Font TIPS_FONT = null;

    @Autowired
    private GeneratePDFRepository generatePDFRepository;

    @Autowired
    private SmallTicketQrCodeRepository smallTicketQrCodeRepository;

    @Autowired
    private DeliveryPointRepository deliveryPointRepository;

    @Autowired
    private SmallTicketQrCodeInfoRepository smallTicketQrCodeInfoRepository;

    @Autowired
    private UploadUtil uploadUtil;

    @Value("${oss.upload.url:https://upload3-t.mallcoo.cn}")
    private String ossUploadUrl;

    @Value("${oss.url:http://oss/}")
    private String ossUrl;

    /**
     * 初始化字体（思源黑体）
     * 对齐老版 PqrCodeGenerateService.loadFontFromResources
     */
    @jakarta.annotation.PostConstruct
    public void initFont() {
        try {
            InputStream inputStream = getClass().getResourceAsStream("/font/SourceHanSansSC-Normal.otf");
            if (inputStream == null) {
                log.warn("字体文件未找到：/font/SourceHanSansSC-Normal.otf，使用默认字体");
                TIPS_FONT = new Font("Microsoft YaHei", Font.PLAIN, 28);
                DESC_FONT = new Font("Microsoft YaHei", Font.PLAIN, 40);
                return;
            }
            Font font = Font.createFont(Font.TRUETYPE_FONT, inputStream);
            java.awt.GraphicsEnvironment ge = java.awt.GraphicsEnvironment.getLocalGraphicsEnvironment();
            ge.registerFont(font);
            DESC_FONT = font.deriveFont(Font.PLAIN, 40);
            TIPS_FONT = font.deriveFont(Font.PLAIN, 28);
        } catch (IOException | FontFormatException e) {
            log.warn("字体加载失败，使用默认字体", e);
            TIPS_FONT = new Font("Microsoft YaHei", Font.PLAIN, 28);
            DESC_FONT = new Font("Microsoft YaHei", Font.PLAIN, 40);
        }
    }

    /**
     * 获取要导出PDF的数据列表
     */
    public List<GeneratePDF> getDownLoadListSync() {
        return generatePDFRepository.getDownLoadList();
    }

    /**
     * 修改状态
     */
    public boolean modifyStatusSync(Long id, Integer status) {
        return generatePDFRepository.modifyStatus(id, status);
    }

    /**
     * 更改状态
     */
    public boolean modifyIsDownLoadSync(Long id, String downloadUrl, boolean isDownLoad,
                                        Integer status, String strErr) {
        return generatePDFRepository.modifyIsDownLoad(id, downloadUrl, isDownLoad, status, strErr);
    }

    /**
     * 生成PDF文件
     * 对齐老版 QrCodeExportService.generatePdf
     */
    public void generatePdf() {
        log.info("开始生成PDF任务");
        List<GeneratePDF> downLoadList = getDownLoadListSync();
        if (downLoadList == null || downLoadList.isEmpty()) {
            return;
        }

        File filesDir = new File(getSystemPath(), "files");
        if (!filesDir.exists()) {
            filesDir.mkdirs();
        }
        for (GeneratePDF generatePDF : downLoadList) {
            try {
                boolean isModify = modifyStatusSync(generatePDF.getId(), ExportExcelStatus.EXPORT_IN.getCode());
                if (isModify) {
                    installPDFData(generatePDF);
                }
            } catch (Exception e) {
                log.error("generatePdf: {}", e.getMessage(), e);
                modifyIsDownLoadSync(generatePDF.getId(), "", false,
                        ExportExcelStatus.FAILURE.getCode(), e.getMessage());
            }
        }
    }

    /**
     * 组装PDF数据
     * 对齐老版 GeneratePdfService.installPDFData
     */
    private void installPDFData(GeneratePDF entity) {
        log.info("Processing PDF generation for entity: {}", entity.getId());
        try {
            String vnRandom = entity.getUid() + "-" + entity.getId() + "-" + new Random().nextInt();
            // 查询二维码主表
            SmallTicketQrCode ticketEntity = smallTicketQrCodeRepository.getByID(entity.getSmallTicketQrCodeID());
            if (ticketEntity == null) {
                log.warn("SmallTicketQrCode not found: {}", entity.getSmallTicketQrCodeID());
                modifyIsDownLoadSync(entity.getId(), "", false,
                        ExportExcelStatus.FAILURE.getCode(), "小票二维码不存在");
                return;
            }
            // 查询生成二维码记录表
            List<SmallTicketQrCodeInfo> ticketInfoList = smallTicketQrCodeInfoRepository.getByTicketId(entity.getSmallTicketQrCodeID());
            // 查询投放点表
            List<DeliveryPoint> dpointList = deliveryPointRepository.getListByStqcId(entity.getSmallTicketQrCodeID());
            if (dpointList == null || dpointList.isEmpty()) {
                log.warn("DeliveryPoint not found for ticket: {}", entity.getSmallTicketQrCodeID());
                modifyIsDownLoadSync(entity.getId(), "", false,
                        ExportExcelStatus.FAILURE.getCode(), "投放点不存在");
                return;
            }

            if (entity.getDeliveryPointID() != null && entity.getDeliveryPointID() > 0) {
                // 操作指定投放点下面的数据
                List<SmallTicketQrCodeInfo> pdfList = ticketInfoList.stream()
                        .filter(x -> entity.getMallID().equals(x.getMallID())
                                && entity.getSmallTicketQrCodeID().equals(x.getSmallTicketQrCodeID())
                                && entity.getDeliveryPointID().equals(x.getDeliveryPointID()))
                        .collect(Collectors.toList());
                if (!pdfList.isEmpty()) {
                    pdfList = pdfList.stream()
                            .sorted(Comparator.comparing(SmallTicketQrCodeInfo::getGenerateIndex))
                            .collect(Collectors.toList());
                    switch (getDownloadType(entity.getType())) {
                        case All:
                            getGroupDataSync(pdfList, ticketEntity, dpointList, entity.getId(), vnRandom);
                            break;
                        case NotDownLoad:
                            List<SmallTicketQrCodeInfo> dlList = pdfList.stream()
                                    .filter(o -> !o.getIsGeneratePDF())
                                    .limit(entity.getEndIndex())
                                    .collect(Collectors.toList());
                            getGroupDataSync(dlList, ticketEntity, dpointList, entity.getId(), vnRandom);
                            break;
                        case SelSection:
                            List<SmallTicketQrCodeInfo> sectionList = pdfList.stream()
                                    .skip(entity.getStartIndex() - 1)
                                    .limit(entity.getEndIndex() - entity.getStartIndex() + 1)
                                    .collect(Collectors.toList());
                            getGroupDataSync(sectionList, ticketEntity, dpointList, entity.getId(), vnRandom);
                            break;
                        default:
                            break;
                    }
                }
            } else {
                // 没选择投放点的数据只存在全部与未下载
                List<SmallTicketQrCodeInfo> pdfList = ticketInfoList.stream()
                        .filter(o -> entity.getMallID().equals(o.getMallID())
                                && entity.getSmallTicketQrCodeID().equals(o.getSmallTicketQrCodeID()))
                        .collect(Collectors.toList());
                if (!pdfList.isEmpty()) {
                    switch (getDownloadType(entity.getType())) {
                        case All:
                            getGroupDataSync(pdfList, ticketEntity, dpointList, entity.getId(), vnRandom);
                            break;
                        case NotDownLoad:
                            List<SmallTicketQrCodeInfo> dlList = pdfList.stream()
                                    .filter(o -> !o.getIsGeneratePDF())
                                    .limit(entity.getEndIndex())
                                    .collect(Collectors.toList());
                            getGroupDataSync(dlList, ticketEntity, dpointList, entity.getId(), vnRandom);
                            break;
                        default:
                            break;
                    }
                }
            }
        } catch (Exception ex) {
            log.error("GeneratePDF Error: {}", ex.getMessage(), ex);
            modifyIsDownLoadSync(entity.getId(), "", false,
                    ExportExcelStatus.FAILURE.getCode(), ex.getMessage());
        }
    }

    /**
     * 下载类型枚举（对齐老版 PQRTDownloadTypeEnum）
     */
    private enum DownloadType {
        None, All, NotDownLoad, SelSection
    }

    private DownloadType getDownloadType(Integer type) {
        if (type == null) {
            return DownloadType.None;
        }
        switch (type) {
            case 1:
                return DownloadType.All;
            case 2:
                return DownloadType.NotDownLoad;
            case 3:
                return DownloadType.SelSection;
            default:
                return DownloadType.None;
        }
    }

    /**
     * 分组生成PDF并压缩上传
     * 对齐老版 GeneratePdfService.getGroupDataSync
     */
    private void getGroupDataSync(List<SmallTicketQrCodeInfo> list, SmallTicketQrCode entity,
                                  List<DeliveryPoint> dplist, long pdfID, String vnRandom) {
        try {
            Map<Long, List<SmallTicketQrCodeInfo>> groupList = list.stream()
                    .collect(Collectors.groupingBy(SmallTicketQrCodeInfo::getDeliveryPointID));

            if (groupList.isEmpty()) {
                return;
            }

            String directoryName = vnRandom + "-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + new Random().nextInt();

            for (Map.Entry<Long, List<SmallTicketQrCodeInfo>> item : groupList.entrySet()) {
                if (!item.getValue().isEmpty()) {
                    List<SmallTicketQrCodeInfo> reList = item.getValue().stream()
                            .sorted(Comparator.comparing(SmallTicketQrCodeInfo::getGenerateIndex))
                            .collect(Collectors.toList());
                    List<DeliveryPoint> dpRlist = dplist.stream()
                            .filter(x -> reList.stream()
                                    .map(SmallTicketQrCodeInfo::getDeliveryPointID)
                                    .collect(Collectors.toList())
                                    .contains(x.getId()))
                            .collect(Collectors.toList());
                    getPageIndex(reList, entity, dpRlist, directoryName);
                }
            }

            // 生成压缩文件名
            String yaSuoFileName = vnRandom + "-" + entity.getName() + "-"
                    + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + new Random().nextInt();
            Path tempPath = Paths.get(getExportPDFPath(directoryName));
            String yasuoFilePath = fileZip2(tempPath.toString(), getExportPDFPath(yaSuoFileName));

            // 上传到OSS
            String uploadPath = uploadFileToOss(yasuoFilePath, "public");
            if (StringUtils.isEmpty(uploadPath)) {
                generatePDFRepository.modifyIsDownLoad(pdfID, "", false,
                        ExportExcelStatus.FAILURE.getCode(),
                        "上传文件到服务器失败");
            } else {
                uploadPath = uploadPath.replace("http://oss/", ossUrl);
                generatePDFRepository.modifyIsDownLoad(pdfID, uploadPath, true,
                        ExportExcelStatus.EXPORT_SUCCESS.getCode(), "");
                List<String> idList = list.stream()
                        .map(SmallTicketQrCodeInfo::getId)
                        .collect(Collectors.toList());
                smallTicketQrCodeInfoRepository.modifyIsGeneratePdf(idList);
            }

            // 删除压缩文件
            if (Files.exists(Paths.get(yasuoFilePath))) {
                Files.delete(Paths.get(yasuoFilePath));
            }
            // 删除生成的PDF文件目录
            try {
                Path path = Paths.get(getExportPDFPath(directoryName));
                if (Files.exists(path)) {
                    FileUtil.del(path);
                }
            } catch (Exception ex) {
                log.error("Error deleting temporary files", ex);
            }
        } catch (Exception ex) {
            log.error("GetGroupData_Sync Error", ex);
            generatePDFRepository.modifyIsDownLoad(pdfID, "", false,
                    ExportExcelStatus.FAILURE.getCode(), ex.getMessage());
        }
    }

    /**
     * 判断页数，分批生成
     * 对齐老版 GeneratePdfService.getPageIndex
     */
    private void getPageIndex(List<SmallTicketQrCodeInfo> list, SmallTicketQrCode entity,
                              List<DeliveryPoint> dplist, String directoryName) {
        if (list.size() > PDF_NUMBER) {
            List<List<SmallTicketQrCodeInfo>> qrcodeListlist = new ArrayList<>();
            int pageIndex = list.size() / PDF_NUMBER;
            int index = 0;
            if (list.size() % PDF_NUMBER > 0) {
                pageIndex++;
            }
            List<SmallTicketQrCodeInfo> returnList = new ArrayList<>();
            for (SmallTicketQrCodeInfo item : list) {
                if (index % PDF_NUMBER == 0) {
                    returnList = new ArrayList<>();
                }
                returnList.add(item);
                index++;
                if (index % PDF_NUMBER == 0) {
                    qrcodeListlist.add(returnList);
                } else if (index % PDF_NUMBER != 0 && index == list.size()) {
                    qrcodeListlist.add(returnList);
                }
            }

            for (List<SmallTicketQrCodeInfo> item : qrcodeListlist) {
                generatePDFData(item, entity, dplist, directoryName);
            }
        } else {
            generatePDFData(list, entity, dplist, directoryName);
        }
    }

    /**
     * 生成PDF数据
     * 对齐老版 GeneratePdfService.generatePDFData（iText 把整页 BufferedImage 写入PDF）
     */
    private void generatePDFData(List<SmallTicketQrCodeInfo> list, SmallTicketQrCode entity,
                                 List<DeliveryPoint> dplist, String directoryName) {
        if (list.isEmpty()) {
            return;
        }
        try {
            TemplateContent templateContent = entity.getTemplateContent();
            TemplateWH tempWH = templateContent.getTempWH();
            int tempWidth = tempWH.getWidth();
            int tempHeight = tempWH.getHeight();
            int pageSize = 0; // 每页数量
            if (tempWidth == 50 && tempHeight == 70) {
                pageSize = 16;
            } else if (tempWidth == 50 && tempHeight == 90) {
                pageSize = 12;
            } else if (tempWidth == 68 && tempHeight == 140) {
                pageSize = 6;
            }
            if (pageSize == 0) {
                pageSize = 16;
            }

            List<List<SmallTicketQrCodeInfo>> infoListList = new ArrayList<>();
            int pageIndex = list.size() / pageSize;
            int bb = list.size() % pageSize;
            if (bb > 0) {
                pageIndex += 1;
            }
            int index = 0;
            List<SmallTicketQrCodeInfo> groupList = new ArrayList<>();
            for (SmallTicketQrCodeInfo va : list) {
                if (index % pageSize == 0) {
                    groupList = new ArrayList<>();
                }
                index++;
                groupList.add(va);
                if (index % pageSize == 0) {
                    infoListList.add(groupList);
                } else if (index % pageSize > 0 && index == list.size()) {
                    infoListList.add(groupList);
                }
            }

            try (ByteArrayOutputStream ms = new ByteArrayOutputStream();
                 PdfWriter writer = new PdfWriter(ms);
                 PdfDocument pdf = new PdfDocument(writer);
                 Document doc = new Document(pdf, new PageSize(A4_WIDTH, A4_HEIGHT))) {
                doc.setMargins(0, 0, 0, 0);

                String directoryPath = getExportPDFPath(directoryName);
                File directoryPathFile = new File(directoryPath);
                if (!directoryPathFile.exists()) {
                    directoryPathFile.mkdirs();
                }

                for (List<SmallTicketQrCodeInfo> item : infoListList) {
                    if (!item.isEmpty()) {
                        BufferedImage imgArray = createHTMLData(item, entity, dplist);
                        if (imgArray != null) {
                            ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
                            ImageIO.write(imgArray, "png", byteArrayOutputStream);
                            ImageData imageData = ImageDataFactory.create(byteArrayOutputStream.toByteArray());
                            Image bitmap = new Image(imageData);
                            doc.add(bitmap);
                        }
                    }
                }

                doc.close();

                // 投放点名称以及投放点区间
                DeliveryPoint dpSelEn = dplist.stream()
                        .filter(o -> entity.getId().equals(o.getSmallTicketQrCodeID()))
                        .findFirst()
                        .orElse(null);
                int minIndex = 0;
                int maxIndex = 0;
                if (dpSelEn != null) {
                    List<SmallTicketQrCodeInfo> infoSelList = list.stream()
                            .filter(o -> dpSelEn.getId().equals(o.getDeliveryPointID()))
                            .sorted(Comparator.comparing(SmallTicketQrCodeInfo::getGenerateIndex))
                            .collect(Collectors.toList());
                    if (!infoSelList.isEmpty()) {
                        minIndex = infoSelList.get(0).getGenerateIndex();
                        maxIndex = infoSelList.get(infoSelList.size() - 1).getGenerateIndex();
                    }
                }

                byte[] pdfFile = ms.toByteArray();
                String dpName = (dpSelEn != null && dpSelEn.getThirdPartyName() != null) ? dpSelEn.getThirdPartyName() : "pdf";
                String fileName = dpName + "_(" + minIndex + "-" + maxIndex + ").pdf";
                Path pdfPath = Paths.get(getExportPDFPath(directoryName), fileName);
                Files.write(pdfPath, pdfFile);
            }
        } catch (Exception ex) {
            log.error("GeneratePDFData Error", ex);
            throw new RuntimeException("PDF生成失败：" + ex.getMessage(), ex);
        }
    }

    /**
     * 根据模板尺寸生成整页图片
     * 对齐老版 GeneratePdfService.createHTMLData + PqrCodeGenerateService
     */
    private BufferedImage createHTMLData(List<SmallTicketQrCodeInfo> infoList, SmallTicketQrCode entity,
                                         List<DeliveryPoint> dplist) {
        if (infoList.isEmpty()) {
            return null;
        }
        try {
            TemplateContent templateContent = entity.getTemplateContent();
            TemplateWH tempWH = templateContent.getTempWH();
            int tempWidth = tempWH.getWidth();
            int tempHeight = tempWH.getHeight();
            int tempSel = isInt(templateContent.getTempSelected()) ? Integer.parseInt(templateContent.getTempSelected()) : 0;

            // 获取背景图与logo图
            BufferedImage bgImage = null;
            BufferedImage logImage = null;
            if (tempWidth == 50 && tempHeight == 90) {
                if (tempSel == 0) {
                    String logImageUrl = ImageUtility.getPhotoByUrl(templateContent.getImgList(), 350, 1,
                            ImageUtility.PhotoResizeTypeEnum.WidthBase, ImageUtility.WatermarkTypeEnum.Transversely, 0);
                    logImage = getImageFromUrl(logImageUrl);
                } else if (tempSel == 1) {
                    String bgImageUrl = ImageUtility.getPhotoByUrl(templateContent.getBackground(), 600, 1,
                            ImageUtility.PhotoResizeTypeEnum.WidthBase, ImageUtility.WatermarkTypeEnum.Transversely, 0);
                    bgImage = getImageFromUrl(bgImageUrl);
                }
            } else if (tempWidth == 68 && tempHeight == 140) {
                String bgImageUrl = ImageUtility.getPhotoByUrl(templateContent.getBackground(), 800, 1,
                        ImageUtility.PhotoResizeTypeEnum.WidthBase, ImageUtility.WatermarkTypeEnum.Transversely, 0);
                bgImage = getImageFromUrl(bgImageUrl);
            }

            if (tempWidth == 50 && tempHeight == 70) {
                return generate50X70(infoList, dplist, entity);
            } else if (tempWidth == 50 && tempHeight == 90) {
                if (tempSel == 0) {
                    return generate50X901(infoList, dplist, entity, logImage);
                } else if (tempSel == 1) {
                    return generate50X902(infoList, dplist, bgImage);
                }
            } else if (tempWidth == 68 && tempHeight == 140) {
                return generate68X140(infoList, dplist, bgImage);
            }
        } catch (Exception ex) {
            log.error("CreateHTMLData Error", ex);
            throw new RuntimeException("生成PDF页面图片失败：" + ex.getMessage(), ex);
        }
        return null;
    }

    /**
     * 50x70 模板：4列，每格590x826
     * 对齐老版 PqrCodeGenerateService.generate50X70
     */
    private BufferedImage generate50X70(List<SmallTicketQrCodeInfo> infoList, List<DeliveryPoint> dplist,
                                        SmallTicketQrCode smallTicketQrCode) {
        BufferedImage image = new BufferedImage(A4_WIDTH, A4_HEIGHT, BufferedImage.TYPE_INT_RGB);
        Graphics2D g2d = image.createGraphics();
        try {
            g2d.setColor(GAP_COLOR);
            g2d.fillRect(0, 0, A4_WIDTH, A4_HEIGHT);

            int col = Math.min(infoList.size(), 4);
            int row = infoList.size() / 4 + (infoList.size() % 4 > 0 ? 1 : 0);
            Map<Long, List<DeliveryPoint>> collect = dplist.stream()
                    .collect(Collectors.groupingBy(DeliveryPoint::getId));

            int rectWidth = 590;
            int rectHeight = 826;
            int index = 0;
            for (int i = 0; i < row; i++) {
                for (int j = 0; j < col; j++) {
                    if (index >= infoList.size()) {
                        break;
                    }
                    SmallTicketQrCodeInfo info = infoList.get(index);
                    BufferedImage bufferedImage = createQrImage(info.getQrString());
                    List<DeliveryPoint> deliveryPoints = collect.get(info.getDeliveryPointID());
                    String dpName = getDpName(deliveryPoints);

                    int x = (int) (j * (rectWidth + H_GAP));
                    int y = (int) (i * (rectHeight + V_GAP));

                    g2d.setColor(Color.WHITE);
                    g2d.fillRect(x, y, rectWidth, rectHeight);
                    g2d.setColor(Color.BLACK);

                    double qrSize = QR_WIDTH;
                    int qrX = (int) (x + (rectWidth - qrSize) / 2);
                    int qrY = y + 165;
                    g2d.drawImage(bufferedImage, qrX, qrY, (int) qrSize, (int) qrSize, null);

                    int gapAfterQr = 59;
                    int textAreaWidth = TEXT_WIDTH;
                    int textAreaHeight = TEXT_HEIGHT;
                    int textAreaX = x + (rectWidth - textAreaWidth) / 2;
                    int textAreaY = qrY + (int) qrSize + gapAfterQr;

                    g2d.setColor(Color.BLACK);
                    g2d.setFont(DESC_FONT);
                    String desc = smallTicketQrCode.getTemplateContent().getDescList();
                    drawCenteredWrappedText(g2d, desc, x, rectWidth, textAreaY);

                    int gapBeforeTip = 30;
                    g2d.setColor(Color.BLACK);
                    g2d.setFont(TIPS_FONT);
                    String tip = dpName + "_" + info.getGenerateIndex();
                    int tipWidth = g2d.getFontMetrics().stringWidth(tip);
                    int tipY = qrY + (int) qrSize + gapAfterQr + textAreaHeight + gapBeforeTip;
                    g2d.drawString(tip, x + (rectWidth - tipWidth) / 2, tipY + g2d.getFontMetrics().getAscent());

                    index++;
                }
            }
        } finally {
            g2d.dispose();
        }
        return image;
    }

    /**
     * 50x90 模板（带logo）：4列，每格590x1062
     * 对齐老版 PqrCodeGenerateService.generate50X901
     */
    private BufferedImage generate50X901(List<SmallTicketQrCodeInfo> infoList, List<DeliveryPoint> dplist,
                                         SmallTicketQrCode smallTicketQrCode, BufferedImage logoImage) {
        int rectWith = 590;
        int rectHeight = 1062;
        int topSpace = 118;

        BufferedImage image = new BufferedImage(A4_WIDTH, A4_HEIGHT, BufferedImage.TYPE_INT_RGB);
        Graphics2D g2d = image.createGraphics();
        try {
            g2d.setRenderingHint(RenderingHints.KEY_ANTIALIASING, RenderingHints.VALUE_ANTIALIAS_ON);
            g2d.setColor(GAP_COLOR);
            g2d.fillRect(0, 0, A4_WIDTH, A4_HEIGHT);

            int col = Math.min(infoList.size(), 4);
            int row = infoList.size() / 4 + (infoList.size() % 4 > 0 ? 1 : 0);
            Map<Long, List<DeliveryPoint>> collect = dplist.stream()
                    .collect(Collectors.groupingBy(DeliveryPoint::getId));

            int index = 0;
            for (int i = 0; i < row; i++) {
                for (int j = 0; j < col; j++) {
                    if (index >= infoList.size()) {
                        break;
                    }
                    SmallTicketQrCodeInfo info = infoList.get(index);
                    BufferedImage bufferedImage = createQrImage(info.getQrString());
                    List<DeliveryPoint> deliveryPoints = collect.get(info.getDeliveryPointID());
                    String dpName = getDpName(deliveryPoints);

                    int x = (int) (j * (rectWith + H_GAP));
                    int y = (int) (i * (rectHeight + V_GAP));

                    g2d.setColor(Color.WHITE);
                    g2d.fillRect(x, y, rectWith, rectHeight);

                    double currentY = y + topSpace;
                    double logoX = x + (rectWith - QR_WIDTH) / 2;
                    if (logoImage != null) {
                        g2d.drawImage(logoImage, (int) logoX, (int) currentY, (int) QR_WIDTH, (int) topSpace, null);
                    }
                    currentY += topSpace + topSpace;

                    double qrX = x + (rectWith - QR_WIDTH) / 2;
                    g2d.setColor(Color.GRAY);
                    g2d.drawImage(bufferedImage, (int) qrX, (int) currentY, (int) QR_WIDTH, (int) QR_HEIGHT, null);
                    currentY += QR_HEIGHT + 106.2;

                    g2d.setColor(Color.BLACK);
                    g2d.setFont(DESC_FONT);
                    String descText = smallTicketQrCode.getTemplateContent().getDescList();
                    drawCenteredWrappedText(g2d, descText, x, rectWith, (int) currentY);
                    currentY += 30 + 160.4;

                    g2d.setColor(Color.BLACK);
                    g2d.setFont(TIPS_FONT);
                    String tipsText = dpName + "_" + info.getGenerateIndex();
                    FontMetrics tipsMetrics = g2d.getFontMetrics(TIPS_FONT);
                    int tipsWidth = tipsMetrics.stringWidth(tipsText);
                    g2d.drawString(tipsText, x + (rectWith - tipsWidth) / 2, (int) currentY + tipsMetrics.getAscent());

                    index++;
                }
            }
        } finally {
            g2d.dispose();
        }
        return image;
    }

    /**
     * 50x90 模板（带背景）：4列，每格590x1062
     * 对齐老版 PqrCodeGenerateService.generate50X902
     */
    private BufferedImage generate50X902(List<SmallTicketQrCodeInfo> infoList, List<DeliveryPoint> dplist,
                                         BufferedImage background) {
        int rectWith = 590;
        int rectHeight = 1062;
        BufferedImage image = new BufferedImage(A4_WIDTH, A4_HEIGHT, BufferedImage.TYPE_INT_RGB);
        Graphics2D g2d = image.createGraphics();
        try {
            g2d.setRenderingHint(RenderingHints.KEY_ANTIALIASING, RenderingHints.VALUE_ANTIALIAS_ON);
            g2d.setColor(GAP_COLOR);
            g2d.fillRect(0, 0, A4_WIDTH, A4_HEIGHT);

            int col = Math.min(infoList.size(), 4);
            int row = infoList.size() / 4 + (infoList.size() % 4 > 0 ? 1 : 0);
            Map<Long, List<DeliveryPoint>> collect = dplist.stream()
                    .collect(Collectors.groupingBy(DeliveryPoint::getId));

            int index = 0;
            for (int i = 0; i < row; i++) {
                for (int j = 0; j < col; j++) {
                    if (index >= infoList.size()) {
                        break;
                    }
                    SmallTicketQrCodeInfo info = infoList.get(index);
                    BufferedImage bufferedImage = createQrImage(info.getQrString());
                    List<DeliveryPoint> deliveryPoints = collect.get(info.getDeliveryPointID());
                    String dpName = getDpName(deliveryPoints);

                    int x = (int) (j * (rectWith + H_GAP));
                    int y = (int) (i * (rectHeight + V_GAP));

                    if (background != null) {
                        g2d.drawImage(background, x, y, rectWith, rectHeight, null);
                    } else {
                        g2d.setColor(Color.WHITE);
                        g2d.fillRect(x, y, rectWith, rectHeight);
                    }

                    double currentY = y + 354;
                    double qrX = x + (rectWith - QR_WIDTH) / 2;
                    g2d.setColor(Color.GRAY);
                    g2d.drawImage(bufferedImage, (int) qrX, (int) currentY, (int) QR_WIDTH, (int) QR_HEIGHT, null);
                    currentY += QR_HEIGHT + 330;

                    g2d.setColor(Color.BLACK);
                    g2d.setFont(TIPS_FONT);
                    String tipsText = dpName + "_" + info.getGenerateIndex();
                    FontMetrics tipsMetrics = g2d.getFontMetrics(TIPS_FONT);
                    int tipsWidth = tipsMetrics.stringWidth(tipsText);
                    g2d.drawString(tipsText, x + (rectWith - tipsWidth) / 2, (int) currentY + tipsMetrics.getAscent());

                    index++;
                }
            }
        } finally {
            g2d.dispose();
        }
        return image;
    }

    /**
     * 68x140 模板：3列，每格802.4x1652
     * 对齐老版 PqrCodeGenerateService.generate68X140
     */
    private BufferedImage generate68X140(List<SmallTicketQrCodeInfo> infoList, List<DeliveryPoint> dplist,
                                         BufferedImage bgImageUrl) {
        double rectWidth = 802.4;
        int rectHeight = 1652;
        double topSpace = 431.88;
        double bottomSpace = 830.72;

        BufferedImage image = new BufferedImage(A4_WIDTH, A4_HEIGHT, BufferedImage.TYPE_INT_RGB);
        Graphics2D g2d = image.createGraphics();
        try {
            g2d.setRenderingHint(RenderingHints.KEY_ANTIALIASING, RenderingHints.VALUE_ANTIALIAS_ON);
            g2d.setColor(GAP_COLOR);
            g2d.fillRect(0, 0, A4_WIDTH, A4_HEIGHT);

            int col = Math.min(infoList.size(), 3);
            int row = infoList.size() / 3 + (infoList.size() % 3 > 0 ? 1 : 0);
            Map<Long, List<DeliveryPoint>> collect = dplist.stream()
                    .collect(Collectors.groupingBy(DeliveryPoint::getId));

            int index = 0;
            for (int i = 0; i < row; i++) {
                for (int j = 0; j < col; j++) {
                    if (index >= infoList.size()) {
                        break;
                    }
                    SmallTicketQrCodeInfo info = infoList.get(index);
                    BufferedImage bufferedImage = createQrImage(info.getQrString());
                    List<DeliveryPoint> deliveryPoints = collect.get(info.getDeliveryPointID());
                    String dpName = getDpName(deliveryPoints);

                    int x = (int) (j * (rectWidth + H_GAP));
                    int y = (int) (i * (rectHeight + V_GAP));

                    if (bgImageUrl != null) {
                        g2d.drawImage(bgImageUrl, x, y, (int) rectWidth, rectHeight, null);
                    } else {
                        g2d.setColor(Color.WHITE);
                        g2d.fillRect(x, y, (int) rectWidth, rectHeight);
                    }

                    double qrSize = 331;
                    double qrX = x + (rectWidth - qrSize) / 2;
                    double qrY = y + topSpace;
                    g2d.setColor(Color.GRAY);
                    g2d.drawImage(bufferedImage, (int) qrX, (int) qrY, (int) qrSize, (int) qrSize, null);

                    double bottomSpaceY = qrY + qrSize + bottomSpace;
                    g2d.setColor(Color.BLACK);
                    g2d.setFont(TIPS_FONT);
                    String text = dpName + "_" + info.getGenerateIndex();
                    FontMetrics metrics = g2d.getFontMetrics(TIPS_FONT);
                    int textWidth = metrics.stringWidth(text);
                    g2d.drawString(text, (int) (x + (rectWidth - textWidth) / 2),
                            (int) (bottomSpaceY + metrics.getHeight()));
                    index++;
                }
            }
        } finally {
            g2d.dispose();
        }
        return image;
    }

    /**
     * 生成二维码图片
     * 对齐老版 PqrCodeGenerateService.createQrBase64 -> QrCodeService.createQrCodeImg
     */
    private BufferedImage createQrImage(String qrString) {
        try {
            byte[] bytes = QRCodeUtil.generateQRCode(qrString, 330, 330, ErrorCorrectionLevel.H);
            return ImageIO.read(new ByteArrayInputStream(bytes));
        } catch (Exception e) {
            log.error("生成二维码失败", e);
            throw new RuntimeException("生成二维码失败：" + e.getMessage(), e);
        }
    }

    /**
     * 绘制居中自动换行文本
     * 对齐老版 PqrCodeGenerateService.centerAlignedWrap
     */
    private void drawCenteredWrappedText(Graphics2D g2d, String text, int x, int rectWidth, int startY) {
        if (text == null || text.isEmpty()) {
            return;
        }
        FontMetrics metrics = g2d.getFontMetrics();
        if (metrics.stringWidth(text) <= TEXT_WIDTH) {
            int descWidth = metrics.stringWidth(text);
            g2d.drawString(text, x + (rectWidth - descWidth) / 2, startY + metrics.getAscent());
            return;
        }
        List<String> descLines = centerAlignedWrap(text, g2d);
        int descLineHeight = metrics.getHeight();
        int totalTextHeight = descLines.size() * descLineHeight;
        if (totalTextHeight > TEXT_HEIGHT) {
            int maxLines = 30 / descLineHeight;
            while (descLines.size() > maxLines) {
                descLines.remove(descLines.size() - 1);
            }
        }
        int textStartY = startY + metrics.getAscent();
        for (int z = 0; z < descLines.size(); z++) {
            String line = descLines.get(z);
            int lineWidth = metrics.stringWidth(line);
            g2d.drawString(line, x + (rectWidth - lineWidth) / 2, textStartY + z * descLineHeight);
        }
    }

    /**
     * 居中自动换行
     */
    private List<String> centerAlignedWrap(String text, Graphics2D g2d) {
        if (text == null || text.isEmpty()) {
            return new ArrayList<>();
        }
        FontMetrics metrics = g2d.getFontMetrics();
        List<String> lines = new ArrayList<>();
        if (metrics.stringWidth(text) <= TEXT_WIDTH) {
            lines.add(text);
            return lines;
        }
        int startIndex = 0;
        while (startIndex < text.length()) {
            int endIndex = startIndex;
            int lastGoodEndIndex = startIndex;
            while (endIndex < text.length()) {
                int nextEndIndex = endIndex + 1;
                if (metrics.stringWidth(text.substring(startIndex, nextEndIndex)) <= TEXT_WIDTH) {
                    endIndex = nextEndIndex;
                    lastGoodEndIndex = endIndex;
                } else {
                    break;
                }
            }
            if (lastGoodEndIndex == startIndex && startIndex < text.length()) {
                lastGoodEndIndex = startIndex + 1;
            }
            String line = text.substring(startIndex, lastGoodEndIndex);
            lines.add(line);
            startIndex = lastGoodEndIndex;
        }
        return lines;
    }

    /**
     * 获取投放点名称（截断5位）
     */
    private String getDpName(List<DeliveryPoint> deliveryPoints) {
        if (deliveryPoints == null || deliveryPoints.isEmpty() || deliveryPoints.get(0).getThirdPartyName() == null) {
            return "";
        }
        String name = deliveryPoints.get(0).getThirdPartyName();
        return name.length() > 5 ? name.substring(0, 5) : name;
    }

    /**
     * 从URL下载图片
     * 对齐老版 ImageService.getImageFromUrl
     */
    private BufferedImage getImageFromUrl(String url) {
        if (StringUtils.isEmpty(url)) {
            return null;
        }
        try (InputStream is = new URL(url).openStream()) {
            return ImageIO.read(is);
        } catch (Exception e) {
            log.error("下载图片失败 url={}", url, e);
            return null;
        }
    }

    private boolean isInt(String tempSelected) {
        return tempSelected != null && INT_PATTERN.matcher(tempSelected).matches();
    }

    private String getSystemPath() {
        return System.getProperty("user.dir");
    }

    /**
     * PDF导出目录
     * 对齐老版 GeneratePdfService.getExportPDFPath
     */
    private String getExportPDFPath(String directoryName) {
        return getSystemPath() + "/files/" + directoryName;
    }

    /**
     * 压缩目录到指定zip
     * 对齐老版 FileService.fileZip2
     */
    private String fileZip2(String sourceDir, String zipPathNoExt) throws IOException {
        String zipPath = zipPathNoExt + ".zip";
        try (ZipOutputStream zos = new ZipOutputStream(Files.newOutputStream(Paths.get(zipPath)))) {
            File dir = new File(sourceDir);
            File[] files = dir.listFiles();
            if (files != null) {
                for (File f : files) {
                    if (f.isDirectory()) {
                        continue;
                    }
                    zos.putNextEntry(new ZipEntry(f.getName()));
                    Files.copy(f.toPath(), zos);
                    zos.closeEntry();
                }
            }
        }
        // 删除源目录
        FileUtil.del(new File(sourceDir));
        return zipPath;
    }

    /**
     * 上传文件到OSS
     * 对齐老版 FileService.uploadFileToOss
     */
    private String uploadFileToOss(String filePath, String uploadFolder) {
        return uploadUtil.uploadFile(ossUploadUrl, uploadFolder, filePath, AuthTypeEnum.SECRET).getFullPath();
    }
}
