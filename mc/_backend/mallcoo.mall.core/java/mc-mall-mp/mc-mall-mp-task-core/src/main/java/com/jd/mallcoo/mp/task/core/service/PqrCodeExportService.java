package com.jd.mallcoo.mp.task.core.service;

import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.multimedia.upload.client.UploadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import com.jd.mallcoo.mp.common.client.opservice.OPServiceClient;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.GetWxQrListRequest;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.QrModel;
import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.common.util.ImageUtility;
import com.jd.mallcoo.mp.common.util.QRCodeUtil;
import com.jd.mallcoo.mp.pojo.entity.ExportExcel;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRCode;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRScene;
import com.jd.mallcoo.mp.pojo.entity.pqrcode.PQRLocation;
import com.jd.mallcoo.mp.task.core.repository.mongo.ExportExcelRepository;
import com.jd.mallcoo.mp.task.core.repository.mongo.PqrCodeRepository;
import com.jd.mallcoo.mp.task.core.repository.mongo.PqrLocationRepository;
import com.jd.mallcoo.mp.task.core.repository.mongo.PqrSceneRepository;
import com.jd.mallcoo.mp.task.core.repository.mongo.SharedMallRepository;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.BooleanUtils;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.awt.Point;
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
 * 带参二维码导出 Service
 * 对应 mc-mall-platform: QrCodeExportService.handling (ExportType=905)
 * 对应 C#: PQRCodeController.DownLoadPQRCodeV3 Task.Run 内逻辑
 */
@Service
public class PqrCodeExportService {

    private static final Logger logger = LoggerFactory.getLogger(PqrCodeExportService.class);

    private static final int EXPORT_TYPE_PQR = 905;
    private static final int MAX_RETRY = 3;
    private static final int RETRY_INTERVAL_MS = 500;

    @Value("${oss.upload.url:https://upload3-t.mallcoo.cn}")
    private String ossUploadUrl;

    @Value("${WxQrRequestCount:50}")
    private int wxQrRequestCount;

    @Value("${pqrcode.export.dir:pqrcode}")
    private String exportBaseDir;

    @Autowired
    private ExportExcelRepository exportExcelRepository;
    @Autowired
    private PqrSceneRepository pqrSceneRepository;
    @Autowired
    private PqrLocationRepository pqrLocationRepository;
    @Autowired
    private PqrCodeRepository pqrCodeRepository;
    @Autowired
    private SharedMallRepository mallRepository;
    @Autowired
    private OPServiceClient opServiceClient;
    @Autowired
    private UploadUtil uploadUtil;

    private final ObjectMapper objectMapper = new ObjectMapper();

    /**
     * 查询并执行待处理的导出任务
     */
    public void executeExportTask() {
        logger.info("开始处理带参二维码导出任务");
        List<ExportExcel> taskList = exportExcelRepository.getList(EXPORT_TYPE_PQR, 1, 100);
        if (CollectionUtils.isEmpty(taskList)) {
            return;
        }
        for (ExportExcel exportExcel : taskList) {
            // CAS：QUEUE -> EXPORT_IN，防止并发重复处理
            boolean acquired = exportExcelRepository.checkExportIn(exportExcel.getId());
            if (!acquired) {
                continue;
            }
            try {
                logger.info("处理导出任务 id={}", exportExcel.getId());
                handling(exportExcel);
            } catch (Exception e) {
                logger.error("导出任务处理失败 id={}", exportExcel.getId(), e);
                updateFailure(exportExcel.getId(), "二维码下载失败，" + e.getMessage());
            }
        }
    }

    /**
     * 执行单个导出任务
     * 逻辑对齐 C# DownLoadPQRCodeV3 Task.Run 内 + mc-mall-platform QrCodeExportService.handling
     */
    private void handling(ExportExcel exportExcel) throws Exception {
        if (StringUtils.isEmpty(exportExcel.getFilterExp())) {
            updateFailure(exportExcel.getId(), "FilterExp 为空");
            return;
        }

        Map<String, Object> filter = objectMapper.readValue(exportExcel.getFilterExp(),
                new TypeReference<Map<String, Object>>() {});
        long mallID = ((Number) filter.get("mallID")).longValue();
        String sceneID = (String) filter.get("sceneID");
        int width = ((Number) filter.get("width")).intValue();
        boolean addLogo = Boolean.TRUE.equals(filter.get("addLogo"));
        String locationIdsStr = (String) filter.get("locationIds");

        List<Long> locationIdList = Arrays.stream(locationIdsStr.split(","))
                .map(Long::valueOf)
                .collect(Collectors.toList());

        PQRScene scene = pqrSceneRepository.get(sceneID);
        List<PQRLocation> locations = pqrLocationRepository.getList(mallID, sceneID);
        Mall mall = mallRepository.get(mallID);

        // 工作目录：{exportBaseDir}/{uid}_{mallID}
        String dirPath = String.format("%s/%s_%s", exportBaseDir, exportExcel.getUid(), mallID);
        Files.createDirectories(Paths.get(dirPath));

        // 处理已有二维码记录的投放点
        List<PQRCode> existingCodes = pqrCodeRepository.getListByMallIdAndLocationIds(mallID, locationIdList);
        if (!CollectionUtils.isEmpty(existingCodes)) {
            List<PQRCode> matchedCodes = existingCodes.stream()
                    .filter(c -> locationIdList.contains(c.getLocationID()))
                    .collect(Collectors.toList());

            for (PQRCode code : matchedCodes) {
                Optional<PQRLocation> locOpt = locations.stream()
                        .filter(l -> l.getId().equals(code.getLocationID()))
                        .findFirst();
                if (locOpt.isEmpty()) {
                    continue;
                }
                String locName = removeSpecialCharacter(locOpt.get().getLocation());
                String photoPath = String.format("%s/%s_%s.png", dirPath, scene.getScene(), locName);
                generateQrImage(code.getUrl(), photoPath, width, addLogo, mall);
                locationIdList.remove(code.getLocationID());
            }

            // 补全宽高为0的记录
            for (PQRCode code : matchedCodes) {
                if (code.getWidth() == null || code.getWidth() == 0) {
                    code.setWidth(width);
                    code.setHeight(width);
                    pqrCodeRepository.update(code.getId(), code);
                }
            }
        }

        // 对剩余未有二维码的投放点，仅 OpenModeType == Message(0) 时申请新二维码
        // 对齐 C#: if (locationIdList.Count > 0 && scene.OpenModeType == OpenModeType.Message)
        // 每页独立 3 次重试，对齐 C# DownLoadPQRCodeV3（tryNum 在 for 循环内声明）
        if (!CollectionUtils.isEmpty(locationIdList) && scene.getOpenModeType() != null
                && scene.getOpenModeType() == 0) {
            int totalPageNum = (locationIdList.size() - 1) / wxQrRequestCount + 1;
            for (int j = 0; j < totalPageNum; j++) {
                int num = (j == totalPageNum - 1)
                        ? locationIdList.size() - wxQrRequestCount * (totalPageNum - 1)
                        : wxQrRequestCount;
                int tryNum = 0;

                GetWxQrListRequest qrRequest = new GetWxQrListRequest();
                qrRequest.setMallId(mallID);
                qrRequest.setIsTemp(false);
                qrRequest.setNum(num);
                qrRequest.setQbt(30);
                ResultVO<List<QrModel>> res = opServiceClient.getWxQrList(qrRequest);
                if (res == null || res.code != 1 || res.data == null) {
                    // 本页累计三次失败跳出，500ms 间隔，对齐 C#
                    if (tryNum == MAX_RETRY) {
                        updateFailure(exportExcel.getId(), "二维码生成失败");
                        return;
                    }
                    tryNum++;
                    j--; // 重试当前批次
                    Thread.sleep(RETRY_INTERVAL_MS);
                    continue;
                }

                // 批次号：对齐 C# BatchNumber = createTime.Ticks（每页循环外取一次，整批共用）
                // .NET Ticks = (epochMillis + 62135596800000L) * 10000L
                long batchNumberTicks = (System.currentTimeMillis() + 62135596800000L) * 10000L;
                int startIndex = wxQrRequestCount * j;
                List<Long> subLocationIdList = locationIdList.subList(
                        startIndex, Math.min(startIndex + num, locationIdList.size()));

                for (int i = 0; i < res.data.size(); i++) {
                    QrModel qrModel = res.data.get(i);
                    Long subLocId = subLocationIdList.get(i);

                    Optional<PQRLocation> locOpt = locations.stream()
                            .filter(l -> l.getId().equals(subLocId))
                            .findFirst();

                    PQRCode code = new PQRCode();
                    code.setMallID(mallID);
                    code.setMallName(mall != null ? mall.getName() : null);
                    code.setSceneID(sceneID);
                    code.setPqrid(qrModel.getQrId());
                    code.setUrl(qrModel.getQrString());
                    code.setWidth(width);
                    code.setHeight(width);
                    code.setBatchNumber(batchNumberTicks);
                    code.setLocationID(subLocId);
                    if (locOpt.isPresent()) {
                        code.setLocation(locOpt.get().getLocation());
                        code.setVersion(locOpt.get().getVersion());
                    }
                    pqrCodeRepository.insert(code);

                    String locName = removeSpecialCharacter(code.getLocation());
                    String photoPath = String.format("%s/%s_%s.png", dirPath, scene.getScene(), locName);
                    generateQrImage(qrModel.getQrString(), photoPath, width, addLogo, mall);
                }
            }
        }

        // 压缩
        String zipPath = String.format("%s/%s%d.zip", exportBaseDir, scene.getScene(), width);
        try {
            zipDirectory(dirPath, zipPath);
        } catch (Exception e) {
            updateFailure(exportExcel.getId(), "二维码压缩失败，" + e.getMessage());
            return;
        }

        // 上传 OSS
        String uploadUrl = uploadToOss(zipPath, "PQRCode");
        deleteFile(zipPath);

        if (StringUtils.isEmpty(uploadUrl)) {
            updateFailure(exportExcel.getId(), "文件上传OSS失败");
        } else {
            Update update = new Update()
                    .set("ExportExcelStatus", ExportExcelStatus.EXPORT_SUCCESS.getCode())
                    .set("DownloadUrl", uploadUrl);
            exportExcelRepository.findOneAndUpdate(exportExcel.getId(), update);
        }
    }

    private void generateQrImage(String url, String filePath, int width, boolean addLogo, Mall mall)
            throws Exception {
        byte[] imageBytes;
        String logo = mall != null ? mall.getLogo() : null;
        if (addLogo && !StringUtils.isEmpty(logo)) {
            // 下载用 logo URL：对齐 C# ImageUtility.GetPhotoByUrl(mall.Logo)
            String logoDownloadUrl = ImageUtility.getPhotoByUrl(logo);
            logger.info("logoDownloadUrl:{}", logoDownloadUrl);
            imageBytes = QRCodeUtil.generateQRCodeWithLogo(url, width, width, logoDownloadUrl,
                    com.google.zxing.qrcode.decoder.ErrorCorrectionLevel.M);
        } else {
            imageBytes = QRCodeUtil.generateQRCode(url, width, width,
                    com.google.zxing.qrcode.decoder.ErrorCorrectionLevel.M);
        }
        Files.write(Paths.get(filePath), imageBytes);
    }

    private void zipDirectory(String sourceDir, String zipFilePath) throws IOException {
        try (ZipOutputStream zos = new ZipOutputStream(new FileOutputStream(zipFilePath))) {
            Files.walk(Paths.get(sourceDir)).forEach(path -> {
                if (Files.isDirectory(path)) return;
                String entryName = Paths.get(sourceDir).relativize(path).toString();
                try {
                    zos.putNextEntry(new ZipEntry(entryName));
                    Files.copy(path, zos);
                    zos.closeEntry();
                } catch (IOException e) {
                    logger.error("压缩文件失败 file={}", path, e);
                }
            });
        }
    }

    /**
     * 上传到 OSS，返回下载地址；失败返回 null
     */
    private String uploadToOss(String filePath, String category) {
        FileRes fileRes = uploadUtil.uploadFile(ossUploadUrl, category, filePath, AuthTypeEnum.SECRET);
        if (fileRes != null && StringUtils.isEmpty(fileRes.getErr())) {
            return fileRes.getFullPath();
        }
        logger.error("OSS 上传失败, filePath={}, err={}", filePath,
                fileRes != null ? fileRes.getErr() : "null");
        return null;
    }

    private void deleteFile(String filePath) {
        try {
            Files.deleteIfExists(Paths.get(filePath));
        } catch (IOException e) {
            logger.warn("删除临时文件失败 path={}", filePath, e);
        }
    }

    private void updateFailure(Long id, String desc) {
        Update update = new Update()
                .set("ExportExcelStatus", ExportExcelStatus.FAILURE.getCode())
                .set("Desc", desc);
        exportExcelRepository.findOneAndUpdate(id, update);
    }

    private String removeSpecialCharacter(String str) {
        if (StringUtils.isEmpty(str)) return str;
        return str.replace("\n", "").replace("\r", "").replace("\\", "")
                .replace("/", "").replace(":", "").replace("*", "")
                .replace("?", "").replace("<", "").replace(">", "")
                .replace("|", "").replace("\"", "").trim();
    }
}
