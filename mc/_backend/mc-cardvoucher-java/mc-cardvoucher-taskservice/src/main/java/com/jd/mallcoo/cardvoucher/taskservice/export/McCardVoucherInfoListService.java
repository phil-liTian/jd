package com.jd.mallcoo.cardvoucher.taskservice.export;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.UseDetailExportParam;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.VerificationType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.common.utils.ExcelHelper;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.mp.business.DataTableBusiness;
import com.jd.mallcoo.cardvoucher.mp.service.info.CouponDbSwitchService;
import com.jd.mallcoo.cardvoucher.taskservice.email.SendEmailService;
import com.jd.mallcoo.cardvoucher.taskservice.email.request.SendEmailRequest;
import com.jd.mallcoo.cardvoucher.taskservice.util.ConfigHelper;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.Map;
import java.util.UUID;

/**
 * 猫管家核销明细导出
 */
@Service
public class McCardVoucherInfoListService implements IExportService {

    private static final Logger logger = LoggerFactory.getLogger(McCardVoucherInfoListService.class);

    private static final DateTimeFormatter FILE_NAME_FORMATTER = DateTimeFormatter.ofPattern("yyyyMMddHHmmss");
    private static final DateTimeFormatter DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd");
    private static final long MAX_EXPORT_COUNT = 500000L;

    private String tempPath;
    private String saveRelativePath;
    private String saveAbsolutePath;
    private String yaSuoFileName;


    private ObjectMapper objectMapper = new ObjectMapper();
    @Autowired
    private ExportCore exportCore;
    @Autowired
    private CouponDbSwitchService couponDbSwitchService;
    @Autowired
    private SendEmailService sendEmailService;
    @Autowired
    private ConfigHelper configHelper;


    @Override
    public void export(UserExportTask item) {
        if (item.getExportTaskType() != ExportTaskType.McCardVoucherInfoList.getCode()) {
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

        LocalDateTime dt = LocalDateTime.now();
        saveAbsolutePath = System.getProperty("user.dir") + "/";
        tempPath = saveRelativePath = "CouponExport/" + dt.getYear() + "/" + dt.getMonthValue() + "/" + dt.getDayOfMonth() + "/" + item.getUid() + "/CardVoucherInfo/";

        // 压缩文件名称
        yaSuoFileName = UUID.randomUUID().toString().replace("-", "");
        // 获取存储目录的相对路径
        saveRelativePath += "Release/" + yaSuoFileName + "/";
        // 获取存储目录的绝对路径
        saveAbsolutePath += saveRelativePath;
        // 获取导出文件临时存放路径
        tempPath = System.getProperty("user.dir") + "/" + tempPath + yaSuoFileName + "/";

        try {
            // 通过查询条件取得数据的总数量
            UseDetailExportParam param = objectMapper.readValue(item.getQueryString(), UseDetailExportParam.class);
            // 获取核销方
            param.setVerification(getVeriType(param).getCode());
            long count = couponDbSwitchService.getUseDetailListTotalCount(param);

            // 判断数据是否超过50w上限
            if (count > MAX_EXPORT_COUNT) {
                String content = String.format("尊敬的客户您好，您申请导出%s至%s 券核销明细记录，数据导出过多，超过导出数量上限（50w条），建议缩短时间后重试导出。",
                        formatDate(param.getOperatorTimeBegin()), formatDate(param.getOperatorTimeEnd()));
                sendEmail(item, content);
                item.setDesc("当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!");
                exportCore.failure(item);
                return;
            }
            Long singleCount = Long.valueOf(configHelper.getSingleQueryCount());
            // 取得获取数据的次数
            int maxPageSize = (int) Math.ceil((double) count / (double) singleCount);

            // 是否集团层（有MallID：表示不是集团层）
            boolean isGroup = item.getMallID() > 0 ? false : true;
            if (maxPageSize == 0) {
                maxPageSize = 1;
            }

            try {
                for (int i = 1; i <= maxPageSize; i++) {
                    oneExport(param, i);
                }

                // 将压缩文件上传到阿里云OSS public 可以公网使用
                String fileKey = configHelper.getUploadBaseKey() + "/McCardVoucherInfo/" + item.getUid();
                exportCore.uploadFile(fileKey, tempPath, saveAbsolutePath, "猫管家核销明细", item);

                String content = String.format("尊敬的客户您好，您申请导出%s至%s 券核销明细记录，附件为相关券核销明细数据，请注意查收。",
                        formatDate(param.getOperatorTimeBegin()), formatDate(param.getOperatorTimeEnd()));
                content += String.format("<br/><br/>点击链接即可下载：<a href='%sDownload/%s' target='_blank'>%s至%s 券核销明细</a>",
                        configHelper.getCouponMpUrl(), item.getUniqueID(),
                        formatDate(param.getOperatorTimeBegin()), formatDate(param.getOperatorTimeEnd()));

                sendEmail(item, content);

            } catch (Exception ex) {
                item.setDesc("生成失败，异常原因：【" + ex.toString() + "】");
                exportCore.failure(item);
            }

        } catch (Exception e) {
            item.setDesc("生成失败，异常原因：【" + e.toString() + "】");
            exportCore.failure(item);
        }
    }

    /**
     * 获取核销方
     */
    private VerificationType getVeriType(UseDetailExportParam request) {
        VerificationType veriType = VerificationType.MallVerification;
        if (request.getShopID() > 0) {
            veriType = VerificationType.ShopVerification;
        }
        return veriType;
    }

    /**
     * 推送邮件
     */
    private void sendEmail(UserExportTask item, String content) {
        if (item.getEmail() == null || item.getEmail().isEmpty()) {
            return;
        }

        try {
            SendEmailRequest req = new SendEmailRequest();
            req.setIsHtml(1);
            req.setSenderId(Long.parseLong(configHelper.getEmailAccount()));
            req.setTitle("券核销明细记录导出");
            req.setTo(item.getEmail());
            req.setContent(content);

            ResultVO<String> res = sendEmailService.send(req);


            if (res.code != Code.Success.getCode()) {
                item.setDesc("发送邮件失败：" + res.msg);
                exportCore.failure(item);
            }
        } catch (Exception e) {
            logger.error("发送邮件失败", e);
            item.setDesc("发送邮件失败：" + e.getMessage());
            exportCore.failure(item);
        }
    }

    /**
     * 单个excel文件导出
     */
    private void oneExport(UseDetailExportParam param, int pageIndex) throws Exception {
        Integer singleCount = Integer.valueOf(configHelper.getSingleQueryCount());
        List<CardVoucherInfo> couponList = couponDbSwitchService.getUseDetailList(param, pageIndex, singleCount);

        // Excel文件名称
        String fileName = "猫管家核销明细 " + LocalDateTime.now().format(FILE_NAME_FORMATTER) + "-[" + pageIndex + "].xls";
        // 生成Excel
        List<Map<String, Object>> dataTable = DataTableBusiness.couponToDataTableForMc(couponList);
        ExcelHelper.exportExcel(dataTable, tempPath, fileName);
    }

    /**
     * 格式化日期
     */
    private String formatDate(LocalDateTime dateTime) {
        if (dateTime == null) {
            return "";
        }
        return dateTime.format(DATE_FORMATTER);
    }

}