package com.jd.mallcoo.cardvoucher.taskservice.export;

import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.entity.basic.UseChannel;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.VerificationRule;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.common.utils.ExcelHelper;
import com.jd.mallcoo.cardvoucher.common.utils.GUDIHelper;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.mp.business.DataTableBusiness;
import com.jd.mallcoo.cardvoucher.mp.repository.basic.PutInChannelRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.couponcenter.CouponAffiliateRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.couponcenter.VerificationRuleRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.es.CardVoucherInfoESRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.info.CardVoucherInfoRepository;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UseChannelService;
import com.jd.mallcoo.cardvoucher.mp.service.info.CouponDbSwitchService;
import com.jd.mallcoo.cardvoucher.taskservice.core.AuthCommon;
import com.jd.mallcoo.cardvoucher.taskservice.util.ConfigHelper;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.Comparator;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 券详细导出任务
 */
@Service
public class CardVoucherInfoListService implements IExportService {

    // ==================== 初始化 ====================

    /**
     * 券详细es仓储
     */
    @Autowired
    private CardVoucherInfoESRepository couponRep_ES;

    /**
     * 券详细仓储
     */

    @Autowired
    private CardVoucherInfoRepository cvinfo;

    @Autowired
    private CouponDbSwitchService couponDbSwitchService;

    /**
     * 投放渠道仓储
     */
    @Autowired
    private PutInChannelRepository channel;

    /**
     * 券中心 - 券附属模板表 异步仓储
     */
    @Autowired
    private CouponAffiliateRepository ccCouponAffiliateRep;

    /**
     * 券中心 - 券核销版本表 异步仓储
     */
    @Autowired
    private VerificationRuleRepository vrRep;

    /**
     * 导出文件存放目录（临时目录）
     */
    private static String tempPath = "";

    /**
     * 存储目录(相对路径)
     */
    private static String saveRelativePath = "";

    /**
     * 存储目录(绝对路径)
     */
    private static String saveAbsolutePath = "";

    private static String yaSuoFileName = "";

    @Autowired
    private ExportCore exportCore;
    
    @Autowired
    private AuthCommon authCommon;


    @Autowired
    private ConfigHelper configHelper;


    @Autowired
    private UseChannelService useChannelService;


    // ==================== 导出 ====================

    /**
     * 导出
     */
    @Override
    public void export(UserExportTask item) {
        if (item.getExportTaskType() != ExportTaskType.CardVoucherInfoList.getCode()) {
            return;
        }

        // V1 已废弃，券明细导出由 CardVoucherInfoV2ListService 处理
        return;
//        if (item.getQueryString() == null || item.getQueryString().isEmpty()) {
//            item.setDesc("未检测到查询条件");
//            exportCore.failure(item);
//            return;
//        }
//
//        // 检查此任务是否已经执行过
//        try {
//            boolean isChecked = exportCore.checkExportIn(item.getId());
//            if (isChecked) {
//                return;
//            }
//
//            // ==================== 判断当前导出用户是否有 导出敏感数据 的权限
//            var sdeCheckTup = authCommon.sensitiveDataExportCheck(item.getUid());
//
//            if (StringUtils.isNotBlank(sdeCheckTup.getItem2())) {
//                item.setDesc(sdeCheckTup.getItem2());
//                exportCore.failure(item);
//                return;
//            }
//
//            // 把当前任务状态改为导出中
//            exportCore.exportIn(item);
//
//            LocalDateTime dt = LocalDateTime.now();
//            saveAbsolutePath = System.getProperty("user.dir") + "/";
//            tempPath = saveRelativePath = "CouponExport/" + dt.getYear() + "/" +
//                    dt.getMonthValue() + "/" + dt.getDayOfMonth() + "/" + item.getUid() + "/CardVoucherInfo/";
//
//            // ==================== 券详细导出
//            // 压缩文件名称
//            yaSuoFileName = GUDIHelper.getBy16();
//            // 获取存储目录的相对路径
//            saveRelativePath += "Release/" + yaSuoFileName + "/";
//            // 获取存储目录的绝对路径
//            saveAbsolutePath += saveRelativePath;
//            // 获取导出文件临时存放路径
//            tempPath = System.getProperty("user.dir") + tempPath + yaSuoFileName + "/";
//
//
//            // 通过查询条件取得数据的总数量
//            long count1 = couponDbSwitchService.getExportCount(item.getQueryString());
//            // 判断是否存在数据
//            if (count1 == 0) {
//                item.setDesc("当前查询条件下无任何数据");
//                exportCore.failure(item);
//                return;
//            }
//
//            // 判断数据是否超过上限
//            if (count1 > Integer.valueOf(configHelper.getMaxExportCount())) {
//                item.setDesc("当前查询条件下得到的数据数量为：[" + count1 + "],已经超出导出数据最大值上限!");
//                exportCore.failure(item);
//                return;
//            }
//            Long singleCount = Long.valueOf(configHelper.getSingleQueryCount());
//            // 取得获取数据的次数
//            int maxPageSize = (int) Math.ceil((double) count1 / singleCount);
//
//            // 是否集团层（有MallID：表示不是集团层）
//            boolean isGroup = item.getMallID() > 0 ? false : true;
//
//            CMSUserDTO cmsUser = authCommon.getCmsUserById(item.getUid());
//
//            // ==================== 循环获取并生成Excel
//            Long searchAfterID = null;
//
//            for (int i = 0; i < maxPageSize; i++) {
//                searchAfterID = oneExport(sdeCheckTup.getItem1(), cmsUser, item,
//                        searchAfterID, i, isGroup);
//            }
//
//            // 将压缩文件上传到阿里云OSS
//            String fileKey = configHelper.getUploadBaseKey() + "/CardVoucherInfo/" + item.getUid();
//            exportCore.uploadFile(fileKey, tempPath, saveAbsolutePath,
//                    "券明细列表", item);
//        } catch (Exception ex) {
//            item.setDesc("生成失败，异常原因：【" + ex.getMessage() + "】");
//            exportCore.failure(item);
//        }
    }

    /**
     * 单个excel文件导出
     */
    private Long oneExport(boolean haveSensitiveDataExport, CMSUserDTO cmsUser,
                           UserExportTask item, Long searchAfterID, int i, boolean isGroup) throws  Exception {
        Integer singleCount = Integer.valueOf(configHelper.getSingleQueryCount());
        // 获取奖券记录
        List<CardVoucherInfo> couponList = couponDbSwitchService.getExportList(item.getQueryString(),
                singleCount, searchAfterID);

        // 判断是否存在奖券记录
        if (couponList == null || couponList.isEmpty()) {
            item.setDesc("当前查询条件下无任何数据");
            exportCore.failure(item);
            return null;
        }

        List<Long> couponIDList = couponList.stream()
                .map(CardVoucherInfo::getId)
                .collect(Collectors.toList());

        List<CouponAffiliate> cardRuleList = ccCouponAffiliateRep.getExportList(couponIDList);

        List<Long> channelIDList = couponList.stream()
                .map(CardVoucherInfo::getPutInChannelID)
                .distinct()
                .collect(Collectors.toList());

        List<PutInChannel> channelList = channel.getByIds(channelIDList);

        List<UseChannel> useChannelList = useChannelService.getAll();

        List<Long> vrIDList = couponList.stream()
                .map(CardVoucherInfo::getVerifiRuleVersionID)
                .distinct()
                .collect(Collectors.toList());

        List<VerificationRule> vrList = vrRep.getJoinMallListByIDs(vrIDList);

        // Excel文件名称
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyyMMddHHmmss");
        String fileName = "券明细列表 " + LocalDateTime.now().format(formatter) +
                "-[" + i + "].xls";

        // 生成DataTable
        List<Map<String,Object>> dataTable = DataTableBusiness.couponToDataTable(isGroup, haveSensitiveDataExport,
                cmsUser, couponList,cardRuleList, channelList, useChannelList, vrList);

        // 导出Excel
        ExcelHelper.exportExcel(dataTable, tempPath, fileName);

        return couponList.stream()
                .min(Comparator.comparingLong(CardVoucherInfo::getId))
                .map(t->t.getId())
                .orElse(0L);
    }


}