//package com.jd.mallcoo.cardvoucher.ts.service.export;
//
//import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
//import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
//import com.jd.mallcoo.cardvoucher.entity.basic.UseChannel;
//import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
//import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
//import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoRepository;
//import com.jd.mallcoo.cardvoucher.ts.repository.basic.PutInChannelRepository;
//import com.jd.mallcoo.cardvoucher.ts.repository.couponcenter.CouponAffiliateRepository;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.beans.factory.annotation.Value;
//import org.springframework.stereotype.Service;
//
//import java.time.LocalDateTime;
//import java.util.List;
//import java.util.stream.Collectors;
//
///**
// * 券详细导出任务
// * 对应 C#: Mc.CardVoucher.TaskService.CardVoucherInfoListService
// */
//@Slf4j
//@Service
//public class CardVoucherInfoListService implements IExportService {
//
//    @Autowired
//    private CardVoucherInfoRepository cardVoucherInfoRepository;
//
//    @Autowired
//    private CouponAffiliateRepository couponAffiliateRepository;
//
//    @Autowired
//    private PutInChannelRepository putInChannelRepository;
//
//    @Autowired
//    private VerificationRuleRepository verificationRuleRepository;
//
//    @Autowired
//    private CouponDbSwitchService couponDbSwitchService;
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
//        if (item.getExportTaskType() != ExportTaskType.CARD_VOUCHER_INFO_LIST) {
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
//        // TODO: 判断当前导出用户是否有导出敏感数据的权限
//        // Tuple<Boolean, String> sdeCheckTup = authService.sensitiveDataExportCheck(item.getUid());
//        // if (sdeCheckTup.getSecond() != null && !sdeCheckTup.getSecond().isEmpty()) {
//        //     item.setDesc(sdeCheckTup.getSecond());
//        //     exportCore.failure(item);
//        //     return;
//        // }
//
//        // 把当前任务状态改为导出中
//        exportCore.exportIn(item);
//
//        LocalDateTime now = LocalDateTime.now();
//        saveAbsolutePath = System.getProperty("user.dir");
//        tempPath = saveRelativePath = String.format("CouponExport/%d/%d/%d/%d/CardVoucherInfo/",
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
//        // 通过查询条件取得数据的总数量
//        long count = couponDbSwitchService.getExportCount(item.getQueryString());
//
//        // 判断是否存在数据
//        if (count == 0) {
//            item.setDesc("当前查询条件下无任何数据");
//            exportCore.failure(item);
//            return;
//        }
//
//        // 判断数据是否超过上限
//        if (count > maxExportCount) {
//            item.setDesc(String.format("当前查询条件下得到的数据数量为：[%d],已经超出导出数据最大值上限!", count));
//            exportCore.failure(item);
//            return;
//        }
//
//        // 取得获取数据的次数
//        int maxPageSize = (int) Math.ceil((double) count / singleQueryCount);
//
//        // 是否集团层（有MallID：表示不是集团层）
//        boolean isGroup = item.getMallId() == null || item.getMallId() <= 0;
//
//        try {
//            // 循环获取并生成Excel
//            Long searchAfterId = null;
//            for (int i = 0; i < maxPageSize; i++) {
//                searchAfterId = oneExport(isGroup, item, searchAfterId, i);
//            }
//
//            // 将压缩文件上传到阿里云OSS
//            String fileKey = uploadBaseKey + "/CardVoucherInfo/" + item.getUid();
//            exportCore.uploadFile(fileKey, tempPath, saveAbsolutePath, "券明细列表", item);
//
//        } catch (Exception ex) {
//            item.setDesc("生成失败，异常原因：【" + ex.toString() + "】");
//            exportCore.failure(item);
//        }
//    }
//
//    /**
//     * 单个excel文件导出
//     * @param isGroup 是否集团层
//     * @param item 导出任务
//     * @param searchAfterId 搜索起始ID
//     * @param pageIndex 页码
//     * @return 当前批次最小ID
//     */
//    private Long oneExport(boolean isGroup, UserExportTask item, Long searchAfterId, int pageIndex) {
//        // 获取奖券记录
//        List<CardVoucherInfo> couponList = couponDbSwitchService.getExportList(
//                item.getQueryString(), singleQueryCount, searchAfterId);
//
//        // 判断是否存在奖券记录
//        if (couponList == null || couponList.isEmpty()) {
//            item.setDesc("当前查询条件下无任何数据");
//            exportCore.failure(item);
//            return null;
//        }
//
//        List<Long> couponIdList = couponList.stream()
//                .map(CardVoucherInfo::getId)
//                .collect(Collectors.toList());
//
//        List<CouponAffiliate> cardRuleList = couponAffiliateRepository.getExportList(couponIdList);
//
//        List<Long> channelIdList = couponList.stream()
//                .map(CardVoucherInfo::getPutInChannelId)
//                .distinct()
//                .collect(Collectors.toList());
//
//        List<PutInChannel> channelList = putInChannelRepository.findByIdIn(channelIdList);
//
//        // TODO: 获取使用渠道列表
//        // List<UseChannel> useChannelList = useChannelService.getAll();
//
//        List<Long> vrIdList = couponList.stream()
//                .map(CardVoucherInfo::getVerifiRuleVersionId)
//                .distinct()
//                .collect(Collectors.toList());
//
//        List<VerificationRule> vrList = verificationRuleRepository.getJoinMallListByIds(vrIdList);
//
//        // Excel文件名称
//        String fileName = String.format("券明细列表 %s-[%d].xls",
//                LocalDateTime.now().toString().replace(":", ""), pageIndex);
//
//        // TODO: 生成DataTable
//        // DataTable dataTable = dataTableBusiness.couponToDataTable(isGroup, haveSensitiveDataExport,
//        //     cmsUser, couponList, cardRuleList, channelList, useChannelList, vrList);
//
//        // TODO: 导出Excel
//        // ExportExcelUtil.export(dataTable, tempPath, fileName);
//        log.info("生成Excel文件: {}", fileName);
//
//        // 返回当前批次最小ID用于下一次查询
//        return couponList.stream()
//                .mapToLong(CardVoucherInfo::getId)
//                .min()
//                .orElse(0L);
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
