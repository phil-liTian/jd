package com.jd.mallcoo.cardvoucher.taskservice.export;


import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.donation.DonationPageListModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.donation.DonationPageListView;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.Info.DonationState;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.mp.service.info.CouponDonationService;
import com.jd.mallcoo.cardvoucher.taskservice.core.AuthCommon;
import com.jd.mallcoo.cardvoucher.taskservice.util.ConfigHelper;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.apache.poi.ss.usermodel.*;
import org.apache.poi.xssf.usermodel.XSSFWorkbook;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.io.FileOutputStream;
import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.UUID;

/**
 * 券转增导出Service
 */
@Service
public class CouponDonationExportService implements IExportService {

    private static final Logger logger = LoggerFactory.getLogger(CouponDonationExportService.class);

    private static final DateTimeFormatter DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
    private static final DateTimeFormatter FILE_NAME_FORMATTER = DateTimeFormatter.ofPattern("yyyyMMddHHmmss");

    private String tempPath;
    private String saveRelativePath;
    private String saveAbsolutePath;
    private String yaSuoFileName;

    private final ObjectMapper objectMapper = new ObjectMapper();

    @Autowired
    private ExportCore exportCore;
    @Autowired
    private CouponDonationService couponDonationService;
    @Autowired
    private ConfigHelper configHelper;

    @Autowired
    private AuthCommon authCommon;


    /**
     * 导出
     */
    @Override
    public void export(UserExportTask item) {
        if (item.getExportTaskType() != ExportTaskType.CouponDonationList.getCode()) {
            return;
        }

        // 判断查询条件是否存在
        if (item.getQueryString() == null || item.getQueryString().isEmpty()) {
            item.setDesc("未检测到查询条件");
            exportCore.failure(item);
            return;
        }

        // 检查此任务是否已经执行过
        if (exportCore.checkExportIn(item.getId())) {
            return;
        }

        // 把当前任务状态改为导出中
        exportCore.exportIn(item);

        doExport(item);
    }

    private void doExport(UserExportTask item) {
        LocalDateTime dt = LocalDateTime.now();
        saveAbsolutePath = System.getProperty("user.dir") + "/";
        tempPath = saveRelativePath = "CouponExport/" + dt.getYear() + "/" + dt.getMonthValue() + "/" + dt.getDayOfMonth() + "/" + item.getUid() + "/CouponDonationList/";

        // 压缩文件名称
        yaSuoFileName = UUID.randomUUID().toString().replace("-", "");
        // 获取存储目录的相对路径
        saveRelativePath += "Release/" + yaSuoFileName + "/";
        // 获取存储目录的绝对路径
        saveAbsolutePath += saveRelativePath;
        // 获取导出文件临时存放路径
        tempPath = System.getProperty("user.dir") + "/" + tempPath + yaSuoFileName + "/";

        try {
            // 取得查询条件
            DonationPageListView donationParam = objectMapper.readValue(item.getQueryString(), DonationPageListView.class);

            // 导出数量
            long count = couponDonationService.getPageListTotalCount(donationParam);

            // 判断是否存在数据
            if (count == 0) {
                item.setDesc("当前查询条件下无任何数据");
                exportCore.failure(item);
                return;
            }

            // 记录导出总数量
            exportCore.recordDataCount(item.getId(), count);
            Long maxCount = Long.valueOf(configHelper.getMaxExportCount());
            // 判断数据是否超过上限
            if (count > maxCount) {
                item.setDesc("当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!");
                exportCore.failure(item);
                return;
            }

            // 是否展示券码
            boolean vcodeShow = donationParam.getVCode() == null || donationParam.getVCode().isEmpty();

            int singleCount = Integer.valueOf(configHelper.getSingleQueryCount()).intValue();
            // 取得获取数据的次数
            int pageSize = (int) Math.ceil((double) count / (double) singleCount);

            // 获取CMS用户
            CMSUserDTO cmsUser = authCommon.getCmsUserById(item.getUid());

            exportDonationData(item, donationParam, vcodeShow, pageSize, cmsUser);

        } catch (Exception e) {
            item.setDesc("生成失败，异常原因：【" + e.toString() + "】");
            exportCore.failure(item);
        }
    }

    private void exportDonationData(UserExportTask item,
                                    DonationPageListView donationParam,
                                    boolean vcodeShow,
                                    int pageSize,
                                    CMSUserDTO cmsUser) {
        Integer queryCount = Integer.valueOf(configHelper.getSingleQueryCount());
        try {
            // 循环获取并生成Excel
            for (int i = 0; i < pageSize; i++) {
                // 获得券投放渠道数据列表
                donationParam.setPageIndex(i + 1);
                donationParam.setPageSize(queryCount);

                List<DonationPageListModel> donationList = couponDonationService.getPageList(donationParam, cmsUser, 2);

                // 判断是否存在第三方券记录
                if (donationList == null || donationList.isEmpty()) {
                    if (donationParam.getPageIndex() == 1) {
                        item.setDesc("当前查询条件下无任何数据");
                        exportCore.failure(item);
                    }
                    break;
                }

                // Excel文件名称
                String fileName = "券转赠记录列表 " + LocalDateTime.now().format(FILE_NAME_FORMATTER) + "-[" + i + "].xlsx";
                // 生成Excel
                donationToExcel(donationList, vcodeShow, tempPath, fileName);
            }

            // 将压缩文件上传到阿里云OSS
            String fileKey = configHelper.getUploadBaseKey() + "/CouponDonationList/" + item.getUid();
            exportCore.uploadFile(fileKey, tempPath, saveAbsolutePath, "券转赠记录列表", item);

        } catch (Exception e) {
            logger.error("导出券转赠数据失败", e);
            item.setDesc("生成失败，异常原因：【" + e.toString() + "】");
            exportCore.failure(item);
        }
    }

    /**
     * 生成转增记录表Excel
     */
    private void donationToExcel(List<DonationPageListModel> donationList, boolean vcodeShow,
                                 String filePath, String fileName) {
        try {
            // 确保目录存在
            Path path = Paths.get(filePath);
            if (!Files.exists(path)) {
                Files.createDirectories(path);
            }

            // 创建Excel工作簿
            Workbook workbook = new XSSFWorkbook();
            Sheet sheet = workbook.createSheet("券转赠记录列表");

            // 创建标题行
            Row headerRow = sheet.createRow(0);
            String[] headers = {
                    "券类型", "券模板编号", "券名称", "券码",
                    "发券时间", "券发放方类型", "发放方", "发放业务",
                    "发放业务一级渠道ID", "发放业务二级渠道ID", "发放业务三级渠道ID", "发放业务四级渠道ID",
                    "赠与人手机号", "赠与人UID", "赠与发起时间",
                    "受赠人手机号", "受赠人UID", "受赠领取时间", "转赠状态"
            };

            // 设置标题样式
            CellStyle headerStyle = workbook.createCellStyle();
            Font headerFont = workbook.createFont();
            headerFont.setBold(true);
            headerStyle.setFont(headerFont);

            for (int i = 0; i < headers.length; i++) {
                Cell cell = headerRow.createCell(i);
                cell.setCellValue(headers[i]);
                cell.setCellStyle(headerStyle);
                sheet.setColumnWidth(i, 20 * 256); // 设置列宽
            }

            // 填充数据行
            int rowNum = 1;
            for (DonationPageListModel item : donationList) {
                Row row = sheet.createRow(rowNum++);

                row.createCell(0).setCellValue(CommonEnum.getEnum(item.getType(), CardVoucherType.class).getDesc());
                row.createCell(1).setCellValue(nullToEmpty(item.getCvrNo()));
                row.createCell(2).setCellValue(nullToEmpty(item.getCviName()));
                row.createCell(3).setCellValue(CouponBusiness.formatMpVCode(item.getVCode(),
                        CommonEnum.getEnum(item.getUseState(), UseCouponState.class), vcodeShow));
                row.createCell(4).setCellValue(formatTime(item.getIssueTime()));
                row.createCell(5).setCellValue(nullToEmpty(item.getSendNodeTypeDesc()));
                row.createCell(6).setCellValue(nullToEmpty(item.getSendNodeName()));
                row.createCell(7).setCellValue(nullToEmpty(item.getSendBusinessDesc()));
                row.createCell(8).setCellValue(nullToEmpty(item.getThirdPartyChannelID1()));
                row.createCell(9).setCellValue(nullToEmpty(item.getThirdPartyChannelID2()));
                row.createCell(10).setCellValue(nullToEmpty(item.getThirdPartyChannelID3()));
                row.createCell(11).setCellValue(nullToEmpty(item.getThirdPartyChannelID4()));
                row.createCell(12).setCellValue(nullToEmpty(item.getBestowMobile()));
                row.createCell(13).setCellValue(item.getBestowUserID() != null ? item.getBestowUserID() : 0);
                row.createCell(14).setCellValue(formatTime(item.getCreateTime()));
                row.createCell(15).setCellValue(nullToEmpty(item.getAcceptMobile()));
                row.createCell(16).setCellValue(item.getAcceptUserID() != null ? item.getAcceptUserID() : 0);
                row.createCell(17).setCellValue(formatTime(item.getAcceptTime()));
                row.createCell(18).setCellValue(CommonEnum.getEnum(item.getDonationState(), DonationState.class).getDesc());
            }

            // 写入文件
            String fullPath = filePath + fileName;
            try (FileOutputStream fileOut = new FileOutputStream(fullPath)) {
                workbook.write(fileOut);
            }

            workbook.close();
            logger.info("Excel文件生成成功: {}", fullPath);

        } catch (IOException e) {
            logger.error("生成Excel文件失败", e);
            throw new RuntimeException("生成Excel文件失败: " + e.getMessage(), e);
        }
    }

    private String formatTime(LocalDateTime time) {
        return time != null ? time.format(DATE_FORMATTER) : "";
    }

    private static String nullToEmpty(String value) {
        return value != null ? value : "";
    }
}