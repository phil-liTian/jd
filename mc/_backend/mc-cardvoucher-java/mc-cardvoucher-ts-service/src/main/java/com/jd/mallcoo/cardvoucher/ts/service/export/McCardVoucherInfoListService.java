//package com.jd.mallcoo.cardvoucher.ts.service.export;
//
//import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
//import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
//import com.jd.mallcoo.cardvoucher.ts.service.ConfigHelper;
//import org.slf4j.Logger;
//import org.slf4j.LoggerFactory;
//import org.springframework.stereotype.Service;
//
//import java.io.File;
//import java.text.SimpleDateFormat;
//import java.util.Date;
//import java.util.TimeZone;
//import java.util.UUID;
//
//@Service
//public class McCardVoucherInfoListService implements IExportService {
//
//    private static final Logger logger = LoggerFactory.getLogger(McCardVoucherInfoListService.class);
//
//    private static String tempPath = "";
//    private static String saveRelativePath = "";
//    private static String saveAbsolutePath = "";
//    private static String yaSuoFileName = "";
//
//    @Override
//    public void export(UserExportTask item) {
//        if (item == null || item.getExportTaskType() != ExportTaskType.MC_CARD_VOUCHER_INFO_LIST) {
//            return;
//        }
//
//        if (item.getQueryString() == null || item.getQueryString().trim().isEmpty()) {
//            item.setDesc("未检测到查询条件");
//            ExportCore.getInstance().failure(item);
//            return;
//        }
//
//        if (ExportCore.getInstance().checkExportIn(item.getId())) {
//            return;
//        }
//
//        ExportCore.getInstance().exportIn(item);
//
//        try {
//            Date now = new Date();
//            SimpleDateFormat yearFmt = new SimpleDateFormat("yyyy");
//            SimpleDateFormat monthFmt = new SimpleDateFormat("MM");
//            SimpleDateFormat dayFmt = new SimpleDateFormat("dd");
//            yearFmt.setTimeZone(TimeZone.getTimeZone("UTC"));
//            monthFmt.setTimeZone(TimeZone.getTimeZone("UTC"));
//            dayFmt.setTimeZone(TimeZone.getTimeZone("UTC"));
//
//            saveAbsolutePath = System.getProperty("user.dir");
//            tempPath = saveRelativePath = "CouponExport/" + yearFmt.format(now) + "/" + monthFmt.format(now) + "/" + dayFmt.format(now) + "/" + item.getUid() + "/CardVoucherInfo/";
//            yaSuoFileName = generate16();
//            saveRelativePath += "Release/" + yaSuoFileName + "/";
//            saveAbsolutePath += saveRelativePath;
//            tempPath = System.getProperty("user.dir") + File.separator + tempPath + yaSuoFileName + File.separator;
//
//            // TODO: 实现查询和数据导出逻辑
//            String fileKey = ConfigHelper.getUploadBaseKey() + "/McCardVoucherInfo/" + item.getUid();
//            ExportCore.getInstance().uploadFile(fileKey, tempPath, saveAbsolutePath, "猫管家核销明细", item);
//
//        } catch (Exception ex) {
//            item.setDesc("生成失败，异常原因：【" + ex.toString() + "】");
//            ExportCore.getInstance().failure(item);
//        }
//    }
//
//    private void sendEmail(UserExportTask item, String content) {
//        if (item.getEmail() == null || item.getEmail().trim().isEmpty()) {
//            return;
//        }
//        logger.info("Sending export email to {}: {}", item.getEmail(), content);
//    }
//
//    private String generate16() {
//        return UUID.randomUUID().toString().replace("-", "").substring(0, 16);
//    }
//}