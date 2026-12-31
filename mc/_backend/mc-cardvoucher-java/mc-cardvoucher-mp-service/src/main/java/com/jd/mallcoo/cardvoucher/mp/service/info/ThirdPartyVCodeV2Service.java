package com.jd.mallcoo.cardvoucher.mp.service.info;

import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.ThirdPartyVCodeListRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.ThirdPartyVCodeListResponse;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.mp.repository.info.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.mp.repository.info.ThirdPartyVCodeRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleV2Repository;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UserExportTaskService;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.Collections;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 第三方券V2 Service
 * <p>
 * 对应控制器 {@link com.jd.mallcoo.cardvoucher.mp.website.controller.ThirdPartyCouponController}。
 * 采用 V2 方式：DTO 直传 V2 Repository（SqlMapper + XML）执行查询，
 * 导出采用 {@link JsonUtil#serialize(Object)} 记录查询条件、
 * {@link ExportTaskStatus#ExportIn} 状态及 count/exportInTime/exportTiming 字段。
 */
@Service
public class ThirdPartyVCodeV2Service {

    private final ThirdPartyVCodeRepository thirdPartyVCodeRepository;
    private final CardVoucherInfoV2Repository cviV2Repository;
    private final CardVoucherRuleV2Repository cvrV2Repository;
    private final UserExportTaskService uetService;

    public ThirdPartyVCodeV2Service(ThirdPartyVCodeRepository thirdPartyVCodeRepository,
                                    CardVoucherInfoV2Repository cviV2Repository,
                                    CardVoucherRuleV2Repository cvrV2Repository,
                                    UserExportTaskService uetService) {
        this.thirdPartyVCodeRepository = thirdPartyVCodeRepository;
        this.cviV2Repository = cviV2Repository;
        this.cvrV2Repository = cvrV2Repository;
        this.uetService = uetService;
    }

    /**
     * 分页查询第三方券列表
     * <p>
     * 查询条件下沉至 V2 Repository（SqlMapper），返回 list + total，
     * 并补全 CVIList/CVRList 供前端展示券名称/模板名称。
     * 未按券码精确筛选时，对未核销券码做模糊处理。
     */
    public ThirdPartyVCodeListResponse getList(ThirdPartyVCodeListRequest req) {
        int pageSize = req.getPageSize() == null || req.getPageSize() <= 0 ? 10 : req.getPageSize();
        int pageIndex = req.getPageIndex() == null || req.getPageIndex() <= 0 ? 1 : req.getPageIndex();

        long total = thirdPartyVCodeRepository.getCount(req);

        ThirdPartyVCodeListResponse response = new ThirdPartyVCodeListResponse();
        response.setTotal(total);
        response.setPageIndex(pageIndex);
        response.setPageSize(pageSize);

        if (total == 0) {
            response.setList(Collections.emptyList());
            return response;
        }

        List<ThirdPartyVCode> list = thirdPartyVCodeRepository.getPageList(req, pageSize, pageIndex);

        // 批量补全券明细（V2）
        List<Long> cviIDList = list.stream().map(ThirdPartyVCode::getCardVoucherInfoID)
                .filter(id -> id > 0).collect(Collectors.toList());
        if (!cviIDList.isEmpty()) {
            List<CardVoucherInfoV2> cviList = cviV2Repository.getListByIDs(cviIDList);
            response.setCviList(cviList);
        }

        // 批量补全券模板（V2）
        List<Long> cvrIDList = list.stream().map(ThirdPartyVCode::getCardVoucherRuleID)
                .filter(id -> id > 0).collect(Collectors.toList());
        if (!cvrIDList.isEmpty()) {
            List<CardVoucherRuleV2> cvrList = cvrV2Repository.getListByIDs(cvrIDList);
            response.setCvrList(cvrList);
        }

        // 券码模糊：未按券码精确筛选时，未核销券码脱敏
        boolean vCodeExactFilter = req.getVCode() != null && !req.getVCode().trim().isEmpty();
        for (ThirdPartyVCode item : list) {
            if (item.getUseState() != UseCouponState.Used.getCode()
                    && !vCodeExactFilter
                    && item.getVCode() != null && item.getVCode().length() > 1) {
                String str1 = item.getVCode().substring(0, 1);
                String str2 = item.getVCode().substring(item.getVCode().length() - 1);
                item.setVCode(str1 + "*******" + str2);
            }
        }

        response.setList(list);
        return response;
    }

    /**
     * 导出第三方券
     * <p>
     * 查询条件以 {@link JsonUtil#serialize(Object)} 序列化后写入 UserExportTask.QueryString，
     * 导出 worker 反序列化为 {@link ThirdPartyVCodeListRequest} 后走 V2 Repository 查询。
     */
    public BizResult<?> export(ThirdPartyVCodeListRequest req, int searchMinute) {
        var currentUser = AuthContextUtil.getCurrentUser();
        long currentUserID = currentUser != null ? currentUser.getId() : 0L;
        LocalDateTime nowTime = LocalDateTime.now();

        String paramJson = JsonUtil.serialize(req);

        // 同一用户短时间内重复导出检查
        boolean flag = uetService.getByTimeSlot(currentUserID, paramJson, searchMinute, ExportTaskType.ThirdPartyVCode);
        if (flag) {
            return BizResultUtil.success(searchMinute + "分钟内已下载过");
        }

        // 查询满足条件的总数据量
        long count = thirdPartyVCodeRepository.getCount(req);
        if (count == 0) {
            return BizResultUtil.fail("当前查询条件下无任何数据");
        }

        UserExportTask entity = new UserExportTask();
        entity.setQueryString(paramJson);
        entity.setUid(currentUserID);
        entity.setExportTaskType(ExportTaskType.ThirdPartyVCode.getCode());
        entity.setStatus(ExportTaskStatus.ExportIn.getCode());
        entity.setCount(count);
        entity.setExportInTime(nowTime);
        entity.setExportTiming(nowTime);
        uetService.taskInsert(entity);

        return BizResultUtil.success("请等待一段时间后去下载页面下载");
    }
}
