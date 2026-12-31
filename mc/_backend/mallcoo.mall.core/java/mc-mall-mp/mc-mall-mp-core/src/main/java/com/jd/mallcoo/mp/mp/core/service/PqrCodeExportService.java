package com.jd.mallcoo.mp.mp.core.service;

import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.google.zxing.qrcode.decoder.ErrorCorrectionLevel;
import com.jd.mallcoo.mp.common.client.opservice.OPServiceClient;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.GetWxQrListRequest;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.QrModel;
import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.common.util.ImageUtility;
import com.jd.mallcoo.mp.common.util.QRCodeUtil;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.ExportExcelRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.PqrCodeRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.PqrLocationRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.PqrSceneRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.multimedia.upload.client.UploadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.mp.pojo.entity.ExportExcel;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRCode;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRScene;
import com.jd.mallcoo.mp.pojo.entity.pqrcode.PQRLocation;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.BooleanUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Paths;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.Map;
import java.util.Optional;
import java.util.stream.Collectors;
import java.util.zip.ZipEntry;
import java.util.zip.ZipOutputStream;

/**
 * 带参二维码导出服务
 * 对应 mc-mall-platform: com.jd.mallcoo.mall.core.mp.spmall.service.QrCodeExportService
 * 原 C#: PQRCodeController.DownLoadPQRCodeV3 Task.Run 内逻辑
 */
@Service
@Slf4j
public class PqrCodeExportService {

    /** 带参二维码导出类型 */
    private static final int EXPORT_TYPE_PQR = 905;
    /** 微信二维码接口调用失败最大重试次数 */
    private static final int MAX_RETRY = 3;
    /** 重试间隔（毫秒） */
    private static final int RETRY_INTERVAL_MS = 500;
    /** OSS 上传目录 */
    private static final String OSS_CATEGORY = "PQRCode";

    @Autowired
    private ExportExcelRepository exportExcelRepository;

    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private PqrCodeRepository pqrCodeRepository;

    @Autowired
    private PqrLocationRepository pqrLocationRepository;

    @Autowired
    private PqrSceneRepository pqrSceneRepository;

    @Autowired
    private OPServiceClient opServiceClient;

    @Autowired
    private UploadUtil uploadUtil;

    @Value("${oss.upload.url:https://upload3-t.mallcoo.cn}")
    private String ossUploadUrl;

    @Value("${WxQrRequestCount:50}")
    private int wxQrRequestCount;

    private final ObjectMapper objectMapper = new ObjectMapper();

    /**
     * 执行带参二维码导出任务
     */
    public void executeExportTask() {
        log.info("开始带参二维码任务");
        List<ExportExcel> taskList = exportExcelRepository.getWaitPqrExportExcelList();
        if (CollectionUtils.isEmpty(taskList)) {
            return;
        }
        for (ExportExcel exportExcel : taskList) {
            exportExcelRepository.updateRunning(exportExcel);
            try {
                log.info("处理任务id：{}", exportExcel.getId());
                handling(exportExcel);
            } catch (Exception e) {
                log.error("处理带参二维码任务异常 id={} : {}", exportExcel.getId(), e.getMessage(), e);
            }
        }
    }

    /**
     * 处理带参二维码导出
     * 逻辑对齐 mc-mall-platform QrCodeExportService.handling
     */
    private void handling(ExportExcel exportExcel) {
        if (exportExcel.getExportType() == null || exportExcel.getExportType() != EXPORT_TYPE_PQR) {
            return;
        }
        if (StringUtils.isEmpty(exportExcel.getFilterExp())) {
            return;
        }

        try {
            // 解析 FilterExp，对齐老版 PqrExportModel（mallID/sceneID/width/locationIds/addLogo）
            Map<String, Object> pqrExportModel = objectMapper.readValue(exportExcel.getFilterExp(),
                    new TypeReference<Map<String, Object>>() {});
            long mallID = ((Number) pqrExportModel.get("mallID")).longValue();
            String sceneID = (String) pqrExportModel.get("sceneID");
            int width = ((Number) pqrExportModel.get("width")).intValue();
            boolean addLogo = BooleanUtils.isTrue(Boolean.TRUE.equals(pqrExportModel.get("addLogo")));
            String locationIdsStr = (String) pqrExportModel.get("locationIds");

            List<PQRLocation> locations = pqrLocationRepository.getList(mallID, sceneID);
            PQRScene scene = pqrSceneRepository.getById(sceneID);

            log.info("scene:{}", scene);
            log.info("pqrExportModel:{}", pqrExportModel);

            // 图片存储目录：pqrcode/{uid}_{mallID}
            Long uuid = exportExcel.getUid();
            String tempDir = String.format("pqrcode/%s_%s", uuid, mallID);
            String directoryPath = createDirectory(tempDir);

            Mall mallInfo = mallRepository.getMallInfo(mallID);

            List<Long> locationIdList = Arrays.stream(locationIdsStr.split(","))
                    .map(String::trim)
                    .filter(s -> !s.isEmpty())
                    .map(Long::valueOf)
                    .collect(Collectors.toCollection(ArrayList::new));
            log.info("locationIdList:{}", locationIdList);

            List<PQRCode> pqrCodeList = pqrCodeRepository.getListByMallId(mallID, locationIdList);
            log.info("pqrCodeList:{}", pqrCodeList);

            // 处理已存在二维码记录的投放点，生成对应二维码图片
            if (!CollectionUtils.isEmpty(pqrCodeList)) {
                List<PQRCode> codeList = pqrCodeList.stream()
                        .filter(x -> locationIdList.contains(x.getLocationID()))
                        .collect(Collectors.toList());
                log.info("codeList:{}", codeList);
                if (!CollectionUtils.isEmpty(codeList)) {
                    for (PQRCode pqrCode : codeList) {
                        Optional<PQRLocation> pqrLocationOptional = locations.stream()
                                .filter(x -> x.getId().equals(pqrCode.getLocationID()))
                                .findFirst();
                        if (pqrLocationOptional.isEmpty()) {
                            continue;
                        }
                        PQRLocation pqrLocation = pqrLocationOptional.get();
                        String removeSpecialCharacter = removeSpecialCharacter(pqrLocation.getLocation());

                        String codePhotoPath = String.format("%s/%s_%s.png", directoryPath, scene.getScene(), removeSpecialCharacter);

                        log.info("mallInfo:{}", mallInfo);
                        generateQrImage(pqrCode.getUrl(), codePhotoPath, width, addLogo, mallInfo);
                        locationIdList.remove(pqrCode.getLocationID());
                    }

                    // 补全宽高为 0 的记录
                    for (PQRCode code : codeList) {
                        if (code.getWidth() == null || code.getWidth() == 0
                                || code.getHeight() == null || code.getHeight() == 0) {
                            code.setWidth(width);
                            code.setHeight(width);
                            pqrCodeRepository.update(code.getId(), code);
                        }
                    }
                }
            }

            // 对剩余未生成二维码的投放点，仅当 OpenModeType == Message(0) 时申请微信二维码
            // 每页独立 3 次重试，对齐 C# DownLoadPQRCodeV3
            if (!CollectionUtils.isEmpty(locationIdList) && scene.getOpenModeType() != null
                    && scene.getOpenModeType() == 0) {
                int pageSize = wxQrRequestCount;
                int totalPageNum = (locationIdList.size() - 1) / pageSize + 1;
                // 批次号：对齐 C# BatchNumber = createTime.Ticks（整批共用）
                // .NET Ticks = (epochMillis + 62135596800000L) * 10000L
                long batchNumberTicks = (System.currentTimeMillis() + 62135596800000L) * 10000L;
                for (int j = 0; j < totalPageNum; j++) {
                    int num = pageSize;
                    if (j == totalPageNum - 1) {
                        num = locationIdList.size() - pageSize * (totalPageNum - 1);
                    }

                    GetWxQrListRequest wxQrRequest = new GetWxQrListRequest();
                    wxQrRequest.setMallId(mallID);
                    wxQrRequest.setIsTemp(Boolean.FALSE);
                    wxQrRequest.setNum(num);
                    wxQrRequest.setQbt(30);

                    // 每页最多重试 3 次，500ms 间隔
                    ResultVO<List<QrModel>> res = null;
                    boolean success = false;
                    for (int tryNum = 0; tryNum < MAX_RETRY; tryNum++) {
                        res = opServiceClient.getWxQrList(wxQrRequest);
                        if (res != null && res.code == 1 && res.data != null) {
                            success = true;
                            break;
                        }
                        if (tryNum < MAX_RETRY - 1) {
                            Thread.sleep(RETRY_INTERVAL_MS);
                        }
                    }
                    if (!success) {
                        Update update = new Update()
                                .set("ExportExcelStatus", ExportExcelStatus.FAILURE.getCode())
                                .set("Desc", "二维码生成失败");
                        exportExcelRepository.findOneAndUpdate(exportExcel.getId(), update);
                        return;
                    }

                    int i = 0;
                    // 计算起始/结束索引，提取子列表
                    int startIndex = pageSize * j;
                    int endIndex = Math.min(startIndex + num, locationIdList.size());
                    List<Long> subLocationIdList = new ArrayList<>();
                    if (startIndex < locationIdList.size()) {
                        subLocationIdList = new ArrayList<>(locationIdList.subList(startIndex, endIndex));
                    }

                    for (QrModel datum : res.data) {
                        if (i >= subLocationIdList.size()) {
                            log.warn("返回二维码数量超过投放点数量，跳过多余记录");
                            break;
                        }
                        PQRCode pqrCode = new PQRCode();
                        pqrCode.setMallID(mallID);
                        pqrCode.setMallName(mallInfo != null ? mallInfo.getName() : null);
                        pqrCode.setSceneID(sceneID);
                        pqrCode.setPqrid(datum.getQrId());
                        pqrCode.setUrl(datum.getQrString());
                        pqrCode.setWidth(width);
                        pqrCode.setHeight(width);
                        pqrCode.setBatchNumber(batchNumberTicks);
                        Long subLocationId = subLocationIdList.get(i);
                        Optional<PQRLocation> pqrLocation = locations.stream()
                                .filter(x -> x.getId().equals(subLocationId))
                                .findFirst();
                        if (pqrLocation.isPresent()) {
                            pqrCode.setLocation(pqrLocation.get().getLocation());
                            pqrCode.setVersion(pqrLocation.get().getVersion());
                        }
                        pqrCode.setLocationID(subLocationIdList.get(i));

                        pqrCodeRepository.insert(pqrCode);
                        log.info("pqrCode:{}", pqrCode);

                        String location = removeSpecialCharacter(pqrCode.getLocation());
                        String codePhotoPath = String.format("%s/%s_%s.png", directoryPath, scene.getScene(), location);
                        log.info("mallInfo:{}", mallInfo);
                        generateQrImage(pqrCode.getUrl(), codePhotoPath, width, addLogo, mallInfo);
                        i++;
                    }
                }
            }

            // 压缩文件
            log.info("开始压缩");
            String zipFileName;
            try {
                zipFileName = zipDirectory(directoryPath);
            } catch (IOException e) {
                String itemDesc = String.format("二维码压缩失败,%s", e.getMessage());
                exportExcelRepository.findOneAndUpdate(exportExcel.getId(),
                        new Update().set("Desc", itemDesc)
                                .set("ExportExcelStatus", ExportExcelStatus.FAILURE.getCode()));
                return;
            }

            // 上传到云端
            log.info("开始上传");
            String downloadUrl = uploadFileToOss(zipFileName, OSS_CATEGORY);
            // 删除压缩包
            File zipFile = new File(zipFileName);
            if (zipFile.exists()) {
                zipFile.delete();
            }
            // 删除图片目录
            deleteDirectory(new File(directoryPath));

            // 更新下载连接
            log.info("更新下载连接:{}", downloadUrl);
            if (StringUtils.isEmpty(downloadUrl)) {
                exportExcelRepository.findOneAndUpdate(exportExcel.getId(),
                        new Update().set("Desc", "文件上传OSS失败")
                                .set("ExportExcelStatus", ExportExcelStatus.FAILURE.getCode()));
            } else {
                exportExcelRepository.findOneAndUpdate(exportExcel.getId(),
                        new Update().set("ExportExcelStatus", ExportExcelStatus.EXPORT_SUCCESS.getCode())
                                .set("DownloadUrl", downloadUrl));
            }

        } catch (Exception e) {
            log.error("二维码下载失败{}", e.getMessage(), e);
            String itemDesc = "二维码下载失败，" + e.getMessage();
            Update update = new Update()
                    .set("ExportExcelStatus", ExportExcelStatus.FAILURE.getCode())
                    .set("Desc", itemDesc);
            exportExcelRepository.findOneAndUpdate(exportExcel.getId(), update);
        }
    }

    /**
     * 生成二维码图片
     * 对齐老版 QrCodeService.saveFile / saveFileV2
     */
    private void generateQrImage(String url, String filePath, int width, boolean addLogo, Mall mallInfo) throws IOException {
        String logo = (mallInfo != null) ? mallInfo.getLogo() : null;
        byte[] imageBytes;
        if (BooleanUtils.isFalse(addLogo) || StringUtils.isEmpty(logo)) {
            // 生成不带图片的二维码
            imageBytes = QRCodeUtil.generateQRCode(url, width, width, ErrorCorrectionLevel.M);
        } else {
            // 下载用 logo URL：对齐 C# ImageUtility.GetPhotoByUrl(mall.Logo)
            // width=0 走非缩放分支，拼出 {photoResizePath}{folder}/{name}_{watermarkCode=0}{ext}
            String logoDownloadUrl = ImageUtility.getPhotoByUrl(logo);
            // 生成带图片的二维码
            imageBytes = QRCodeUtil.generateQRCodeWithLogo(url, width, width, logoDownloadUrl, ErrorCorrectionLevel.M);
        }
        File file = new File(filePath);
        File parent = file.getParentFile();
        if (parent != null && !parent.exists()) {
            parent.mkdirs();
        }
        Files.write(Paths.get(filePath), imageBytes);
    }

    /**
     * 创建图片存储目录
     * 对齐老版 FileService.createDirectory
     */
    private String createDirectory(String tempDir) {
        String path = System.getProperty("user.dir") + "/" + tempDir;
        File file = new File(path);
        if (!file.exists()) {
            file.mkdirs();
        }
        return path;
    }

    /**
     * 压缩目录为同名 zip
     * 对齐老版 FileService.fileZip
     */
    private String zipDirectory(String sourceDir) throws IOException {
        String zipPath = sourceDir + ".zip";
        try (ZipOutputStream zos = new ZipOutputStream(new FileOutputStream(zipPath))) {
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
        deleteDirectory(new File(sourceDir));
        return zipPath;
    }

    /**
     * 上传文件到 OSS
     * 对齐老版 FileService.uploadFileToOss
     */
    private String uploadFileToOss(String filePath, String uploadFolder) {
        return uploadUtil.uploadFile(ossUploadUrl, uploadFolder, filePath, AuthTypeEnum.SECRET).getFullPath();
    }

    /**
     * 删除目录及其内容
     */
    private void deleteDirectory(File file) {
        if (file == null || !file.exists()) {
            return;
        }
        if (file.isDirectory()) {
            File[] children = file.listFiles();
            if (children != null) {
                for (File child : children) {
                    deleteDirectory(child);
                }
            }
        }
        file.delete();
    }

    /**
     * 移除文件名特殊字符
     * 对齐老版 removeSpecialCharacter
     */
    private String removeSpecialCharacter(String str) {
        if (StringUtils.isEmpty(str)) {
            return str;
        }
        return str.replace("\n", "").replace("\r", "").replace("\\", "")
                .replace("/", "").replace(":", "").replace("*", "")
                .replace("?", "").replace("<", "").replace(">", "")
                .replace("|", "").replace("\"", "").trim();
    }
}
