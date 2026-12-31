//package com.jd.mallcoo.cardvoucher.ts.service.export;
//
//import com.jd.mallcoo.cardvoucher.contractmodel.dto.mp.Donation.DonationPageListParam;
//import com.jd.mallcoo.cardvoucher.contractmodel.dto.mp.Donation.DonationPageListModel;
//import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
//import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
//import com.jd.mallcoo.cardvoucher.mp.service.CouponDonationService;
//import com.jd.mallcoo.framework.utils.JsonUtil;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.beans.factory.annotation.Value;
//import org.springframework.stereotype.Service;
//
//import java.time.LocalDateTime;
//import java.time.format.DateTimeFormatter;
//import java.util.List;
//
///**
// * 券转增导出Service
// * 对应 C#: Mc.CardVoucher.TaskService.Export.CouponDonationExportService
// */
//@Slf4j
//@Service
//public class CouponDonationExportService implements IExportService {
//
//    @Autowired
//    private CouponDonationService couponDonationService;
//
//    @Autowired
//    private ExportCore exportCore;
//
//    @Value("${export.maxCount:50000}")
//    private Long maxExportCount;
//
//    @Value("${export.singleQueryCount:1000}")
//    private Integer singleQueryCount;
//
//    @Value("${export.upload.baseKey:cardvoucher/export}")
//    private String uploadBaseKey;
//
//    /**
//     * 导出文件存放目录（临时目录）
//     */
//    private String tempPath = "";
//
//    /**
//     * 存储目录(相对路径)
//     */
//    private String saveRelativePath = "";
//
//    /**
//     * 存储目录(绝对路径)
//     */
//    private String saveAbsolutePath = "";
//
//    /**
//     * 压缩文件名称
//     */
//    private String yaSuoFileName = "";
//
//    @Override
//    public void export(UserExportTask item) {
//        if (item.getExportTaskType() != ExportTaskType.COUPON_DONATION_LIST) {
//            return;
//        }
//
//        // 判断查询条件是否存在
//        if (item.getQueryString() == null || item.getQueryString().isEmpty()) {
//            item.setDesc("未检测到查询条件");
//            exportCore.failure(item);
//            return;
//        }
//
//        // 检查此任务是否已经执行过
//        if (exportCore.checkExportIn(item.getId())) {
//            return;
//        }
//
//        // 把当前任务状态改为导出中
//        exportCore.exportIn(item);
//
//        LocalDateTime now = LocalDateTime.now();
//        saveAbsolutePath = System.getProperty("user.dir");
//        tempPath = saveRelativePath = String.format("CouponExport/%d/%d/%d/%d/CouponDonationList/",
//                now.getYear(), now.getMonthValue(), now.getDayOfMonth(), item.getUid());
//
//        // 压缩文件名称
//        yaSuoFileName = generateGuid();
//        // 获取存储目录的相对路径
//        saveRelativePath += "Release/" + yaSuoFileName + "/";
//        // 获取存储目录的绝对路径
//        saveAbsolutePath += saveRelativePath;
//        // 获取导出文件临时存放路径
//        tempPath = System.getProperty("user.dir") + "/" + tempPath + yaSuoFileName + "/";
//
//        // 取得查询条件
//        DonationPageListParam donationParam = JsonUtil.parseObject(item.getQueryString(), DonationPageListParam.class);
//
//        // 导出数量
//        long count = couponDonationService.getPageListTotalCount(donationParam);
//
//        // 判断是否存在数据
//        if (count == 0) {
//            item.setDesc("当前查询条件下无任何数据");
//            exportCore.failure(item);
//            return;
//        }
//
//        // 记录导出总数量
//        exportCore.recordDataCount(item.getId(), count);
//
//        // 判断数据是否超过上限
//        if (count > maxExportCount) {
//            item.setDesc(String.format("当前查询条件下得到的数据数量为：[%d],已经超出导出数据最大值上限!", count));
//            exportCore.failure(item);
//            return;
//        }
//
//        // 是否展示券码
//        boolean vcodeShow = donationParam.getVcode() == null || donationParam.getVcode().trim().isEmpty();
//
//        // 取得获取数据的次数
//        int pageSize = (int) Math.ceil((double) count / singleQueryCount);
//
//        try {
//            // 循环获取并生成Excel
//            for (int i = 0; i < pageSize; i++) {
//                // 获得券投放渠道数据列表
//                donationParam.setPageIndex(i + 1);
//                donationParam.setPageSize(singleQueryCount);
//
//                List<DonationPageListModel> donationList = couponDonationService.getPageList(donationParam, 2);
//
//                // 判断是否存在第三方券记录
//                if (donationList == null || donationList.isEmpty()) {
//                    if (donationParam.getPageIndex() == 1) {
//                        item.setDesc("当前查询条件下无任何数据");
//                        exportCore.failure(item);
//                    }
//                    break;
//                }
//
//                // Excel文件名称
//                String fileName = String.format("券转赠记录列表 %s-[%d].xls",
//                        LocalDateTime.now().toString().replace(":", ""), i);
//
//                // 生成DataTable
//                Object dataTable = donationDataTable(donationList, vcodeShow);
//
//                // TODO: 导出Excel
//                // ExportExcelUtil.export(dataTable, tempPath, fileName);
//                log.info("生成Excel文件: {}", fileName);
//            }
//
//            // 将压缩文件上传到阿里云OSS
//            String fileKey = uploadBaseKey + "/CouponDonationList/" + item.getUid();
//            exportCore.uploadFile(fileKey, tempPath, saveAbsolutePath, "券转赠记录列表", item);
//
//        } catch (Exception ex) {
//            item.setDesc("生成失败，异常原因：【" + ex.toString() + "】");
//            exportCore.failure(item);
//        }
//    }
//
//    /**
//     * 生成转增记录表DataTable
//     * @param donationList 转赠数据Model集合
//     * @param vcodeShow 是否展示券码
//     * @return DataTable数据
//     */
//    private Object donationDataTable(List<DonationPageListModel> donationList, boolean vcodeShow) {
//        // TODO: 实现DataTable生成
//        // 原 C# 代码：
//        // DataTable table = new DataTable();
//        // table.Columns.Add("券渠道", typeof(string));
//        // table.Columns.Add("券属性", typeof(string));
//        // table.Columns.Add("券类型", typeof(string));
//        // table.Columns.Add("商场券模板编号", typeof(string));
//        // table.Columns.Add("券名称", typeof(string));
//        // table.Columns.Add("券码", typeof(string));
//        // table.Columns.Add("赠与人手机号", typeof(string));
//        // table.Columns.Add("赠与人UID", typeof(string));
//        // table.Columns.Add("赠与发起时间", typeof(string));
//        // table.Columns.Add("受赠人手机号", typeof(string));
//        // table.Columns.Add("受赠人UID", typeof(string));
//        // table.Columns.Add("受赠领取时间", typeof(string));
//        // table.Columns.Add("转赠状态", typeof(string));
//        //
//        // foreach (var item in donationList) {
//        //     DataRow row = table.NewRow();
//        //     row["券渠道"] = ((PlatformType)item.getPlatformType()).getDescription();
//        //     row["券属性"] = item.getLevelType().getDescription();
//        //     row["券类型"] = item.getType().getDescription();
//        //     row["商场券模板编号"] = item.getCvrNo();
//        //     row["券名称"] = item.getCviName();
//        //     row["券码"] = CouponBusiness.formatMpvCode(item.getVcode(), item.getUseState(), vcodeShow);
//        //     row["赠与人手机号"] = item.getBestowMobile();
//        //     row["赠与人UID"] = item.getBestowUserId();
//        //     row["赠与发起时间"] = formatDateTime(item.getCreateTime());
//        //     row["受赠人手机号"] = item.getAcceptMobile();
//        //     row["受赠人UID"] = item.getAcceptUserId();
//        //     row["受赠领取时间"] = item.getAcceptTime() != null ? formatDateTime(item.getAcceptTime()) : "";
//        //     row["转赠状态"] = item.getDonationState().getDescription();
//        //     table.Rows.Add(row);
//        // }
//        // return table;
//        return null;
//    }
//
//    /**
//     * 格式化日期时间
//     * @param dateTime 日期时间
//     * @return 格式化后的字符串
//     */
//    private String formatDateTime(LocalDateTime dateTime) {
//        if (dateTime == null) {
//            return "";
//        }
//        return dateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
//    }
//
//    /**
//     * 生成GUID（简化版）
//     * @return GUID字符串
//     */
//    private String generateGuid() {
//        return java.util.UUID.randomUUID().toString().replace("-", "").substring(0, 16);
//    }
//}
