package com.jd.mallcoo.cardvoucher.taskservice.export;

import com.jd.mallcoo.cardvoucher.common.utils.ExcelHelper;
import com.jd.mallcoo.cardvoucher.common.utils.GUDIHelper;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherInfoV2ListRequest;
import com.jd.mallcoo.cardvoucher.entity.basic.UseChannel;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.cardvoucher.mp.business.DataTableBusiness;
import com.jd.mallcoo.cardvoucher.mp.repository.couponcenter.CouponAffiliateV2Repository;
import com.jd.mallcoo.cardvoucher.mp.repository.info.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UseChannelService;
import com.jd.mallcoo.cardvoucher.taskservice.core.AuthCommon;
import com.jd.mallcoo.cardvoucher.taskservice.util.ConfigHelper;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 券明细V2导出任务
 * <p>
 * 接管 ExportTaskType.CardVoucherInfoList 类型（V1 已废弃）。
 */
@Service
public class CardVoucherInfoV2ListService implements IExportService {

    @Autowired
    private CardVoucherInfoV2Repository infoV2Repository;

    @Autowired
    private CouponAffiliateV2Repository affiliateV2Repository;

    @Autowired
    private UseChannelService useChannelService;

    @Autowired
    private ExportCore exportCore;

    @Autowired
    private AuthCommon authCommon;

    @Autowired
    private ConfigHelper configHelper;

    @Override
    public void export(UserExportTask item) {
        if (item.getExportTaskType() != ExportTaskType.CardVoucherInfoList.getCode()) {
            return;
        }

        if (item.getQueryString() == null || item.getQueryString().isEmpty()) {
            item.setDesc("未检测到查询条件");
            exportCore.failure(item);
            return;
        }

        try {
            boolean isChecked = exportCore.checkExportIn(item.getId());
            if (isChecked) {
                return;
            }

            // 检查导出敏感数据权限
            var sdeCheckTup = authCommon.sensitiveDataExportCheck(item.getUid());
            if (sdeCheckTup.getItem2() != null && !sdeCheckTup.getItem2().isEmpty()) {
                item.setDesc(sdeCheckTup.getItem2());
                exportCore.failure(item);
                return;
            }

            exportCore.exportIn(item);

            // 反序列化查询条件
            CardVoucherInfoV2ListRequest request = JsonUtil.parseObject(item.getQueryString(), CardVoucherInfoV2ListRequest.class);
            if (request == null) {
                item.setDesc("查询条件解析失败");
                exportCore.failure(item);
                return;
            }

            // 设置目录
            LocalDateTime dt = LocalDateTime.now();
            String saveAbsolutePath = System.getProperty("user.dir") + "/";
            String saveRelativePath = "CouponExport/" + dt.getYear() + "/" +
                    dt.getMonthValue() + "/" + dt.getDayOfMonth() + "/" + item.getUid() + "/CardVoucherInfoV2/";
            String yaSuoFileName = GUDIHelper.getBy16();
            saveRelativePath += "Release/" + yaSuoFileName + "/";
            saveAbsolutePath += saveRelativePath;
            String tempPath = System.getProperty("user.dir") + "CouponExport/" + dt.getYear() + "/" +
                    dt.getMonthValue() + "/" + dt.getDayOfMonth() + "/" + item.getUid() + "/CardVoucherInfoV2/" + yaSuoFileName + "/";

            long count = infoV2Repository.getCount(request);
            if (count == 0) {
                item.setDesc("当前查询条件下无任何数据");
                exportCore.failure(item);
                return;
            }

            if (count > Integer.parseInt(configHelper.getMaxExportCount())) {
                item.setDesc("当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!");
                exportCore.failure(item);
                return;
            }

            long singleCount = Long.parseLong(configHelper.getSingleQueryCount());
            int maxPageSize = (int) Math.ceil((double) count / singleCount);

            // 第三方券场景：导出列与第三方券列表页表格保持一致（9 列）
            boolean isThirdVCode = Boolean.TRUE.equals(request.getIsThirdVCode());

            CMSUserDTO cmsUser = authCommon.getCmsUserById(item.getUid());
            List<UseChannel> useChannelList = useChannelService.getAll();

            for (int i = 0; i < maxPageSize; i++) {
                oneExport(sdeCheckTup.getItem1(), cmsUser, item, request,
                        useChannelList, tempPath, i, (int) singleCount, isThirdVCode);
            }

            String fileKey = configHelper.getUploadBaseKey() + "/CardVoucherInfoV2/" + item.getUid();
            exportCore.uploadFile(fileKey, tempPath, saveAbsolutePath,
                    isThirdVCode ? "第三方券列表" : "券明细列表V2", item);
        } catch (Exception ex) {
            item.setDesc("生成失败，异常原因：【" + ex.getMessage() + "】");
            exportCore.failure(item);
        }
    }

    private void oneExport(boolean haveSensitiveDataExport, CMSUserDTO cmsUser,
                           UserExportTask item, CardVoucherInfoV2ListRequest request,
                           List<UseChannel> useChannelList, String tempPath,
                           int pageIndex, int pageSize, boolean isThirdVCode) throws Exception {
        List<CardVoucherInfoV2> couponList = infoV2Repository.getPageList(request, pageSize, pageIndex + 1);

        if (couponList == null || couponList.isEmpty()) {
            item.setDesc("当前查询条件下无任何数据");
            exportCore.failure(item);
            return;
        }

        List<Long> couponIdList = couponList.stream()
                .map(CardVoucherInfoV2::getId)
                .collect(Collectors.toList());

        List<CouponAffiliateV2> affiliateList = affiliateV2Repository.getExportList(couponIdList);

        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyyMMddHHmmss");
        String filePrefix = isThirdVCode ? "第三方券列表" : "券明细列表V2";
        String fileName = filePrefix + " " + LocalDateTime.now().format(formatter) +
                "-[" + pageIndex + "].xls";

        List<Map<String, Object>> dataTable = isThirdVCode
                ? DataTableBusiness.thirdPartyVCodeToDataTable(couponList, affiliateList)
                : DataTableBusiness.couponToDataTableV2(
                        haveSensitiveDataExport, cmsUser, couponList, affiliateList, useChannelList);

        ExcelHelper.exportExcel(dataTable, tempPath, fileName);
    }
}
