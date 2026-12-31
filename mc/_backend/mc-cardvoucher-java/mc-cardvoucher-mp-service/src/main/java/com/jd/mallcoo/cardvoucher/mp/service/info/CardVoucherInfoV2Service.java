package com.jd.mallcoo.cardvoucher.mp.service.info;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherInfoV2ListItemDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherInfoV2ListRequest;
import com.jd.mallcoo.cardvoucher.mp.service.objmapping.CardVoucherInfoV2Mapping;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherInfoV2ListResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CouponLifeCycleItemDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CouponLifeCycleRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CouponLifeCycleResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.info.CouponLifeCycle;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.OrgType;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.mp.repository.couponcenter.CouponAffiliateV2Repository;
import com.jd.mallcoo.cardvoucher.mp.repository.info.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.mp.repository.mapper.CardVoucherInfoV2SqlMapper;
import com.jd.mallcoo.cardvoucher.mp.repository.record.CouponLifeCycleRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleOrgRepository;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UserExportTaskService;
import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 券明细V2 Service
 */
@Service
public class CardVoucherInfoV2Service {

    // code → desc 静态 Map，避免每次枚举遍历
    private static final Map<Integer, String> CHANNEL_DESC_MAP = Arrays.stream(CouponChangeChannelV2.values())
            .collect(Collectors.toMap(CouponChangeChannelV2::getCode, CouponChangeChannelV2::getDesc));

    private final CardVoucherInfoV2Repository infoV2Repository;
    private final CardVoucherInfoV2SqlMapper infoV2SqlMapper;
    private final CouponLifeCycleRepository lifeCycleRepository;
    private final UserExportTaskService uetService;
    private final CouponAffiliateV2Repository affiliateV2Repository;
    private final CardVoucherRuleOrgRepository ruleOrgRepository;

    public CardVoucherInfoV2Service(CardVoucherInfoV2Repository infoV2Repository,
                                    CardVoucherInfoV2SqlMapper infoV2SqlMapper,
                                    CouponLifeCycleRepository lifeCycleRepository,
                                    UserExportTaskService uetService,
                                    CouponAffiliateV2Repository affiliateV2Repository,
                                    CardVoucherRuleOrgRepository ruleOrgRepository) {
        this.infoV2Repository = infoV2Repository;
        this.infoV2SqlMapper = infoV2SqlMapper;
        this.lifeCycleRepository = lifeCycleRepository;
        this.uetService = uetService;
        this.affiliateV2Repository = affiliateV2Repository;
        this.ruleOrgRepository = ruleOrgRepository;
    }

    /**
     * 分页查询券明细列表
     */
    public CardVoucherInfoV2ListResponse getList(CardVoucherInfoV2ListRequest req) {
        int pageSize = req.getPageSize() <= 0 ? 10 : req.getPageSize();
        int pageIndex = req.getPageIndex() <= 0 ? 1 : req.getPageIndex();

        long total = infoV2Repository.getCount(req);

        CardVoucherInfoV2ListResponse response = new CardVoucherInfoV2ListResponse();
        response.setTotal(total);

        if (total == 0) {
            response.setList(Collections.emptyList());
            return response;
        }

        List<CardVoucherInfoV2> entities = infoV2Repository.getPageList(req, pageSize, pageIndex);

        // 批量查询 CouponAffiliateV2，按 couponID 建 Map
        List<Long> couponIds = entities.stream().map(CardVoucherInfoV2::getId).collect(Collectors.toList());
        Map<Long, CouponAffiliateV2> affiliateMap = affiliateV2Repository.findMapByCouponIds(couponIds);

        // 批量查询 CardVoucherRuleOrg：发放方按 RuleID，核销方按 RuleID+VrID
        Map<Long, Set<Long>> ruleIdToVrIds = new LinkedHashMap<>();
        for (CardVoucherInfoV2 e : entities) {
            ruleIdToVrIds.computeIfAbsent(e.getCardVoucherRuleID(), k -> new LinkedHashSet<>())
                    .add(e.getVerifiRuleVersionID());
        }
        Map<Long, List<CardVoucherRuleOrg>> orgByRuleId = ruleOrgRepository
                .getByRuleIDsAndVrIDs(ruleIdToVrIds).stream()
                .collect(Collectors.groupingBy(CardVoucherRuleOrg::getRuleID));

        List<CardVoucherInfoV2ListItemDTO> items = new ArrayList<>(entities.size());
        for (CardVoucherInfoV2 entity : entities) {
            List<CardVoucherRuleOrg> orgs = orgByRuleId.getOrDefault(entity.getCardVoucherRuleID(), Collections.emptyList());
            items.add(toListItem(entity, affiliateMap.get(entity.getId()), orgs));
        }
        response.setList(items);
        return response;
    }

    private CardVoucherInfoV2ListItemDTO toListItem(CardVoucherInfoV2 entity, CouponAffiliateV2 affiliate,
                                                    List<CardVoucherRuleOrg> orgs) {
        CardVoucherInfoV2ListItemDTO dto = CardVoucherInfoV2Mapping.INSTANCE.toListItem(entity);

        if (affiliate != null) {
            dto.setSingleCosts(affiliate.getSingleCosts());
            dto.setSubsidy(affiliate.getSubsidy());
            dto.setUseInfo(affiliate.getUseDesc());
//            dto.setCouponDesc(affiliate.getDesc());
            dto.setDonationCount(affiliate.getDonationCount());
            dto.setAvailableTime(CouponBusiness.getPartTime(affiliate.getPartTimeList(), affiliate.getDptList()));
            dto.setUseChannels(buildUseChannels(affiliate.getUseChannelList()));
            dto.setSendChannels(buildUseChannels(affiliate.getSendChannelList()));
            // 三方券模板编号 / 三方券业务参数（来自 CouponAffiliateV2）
            dto.setTprNo(affiliate.getTprNo());
            dto.setTprCustomParam(affiliate.getTprCustomParam());
        }

        // 可发放方 / 可核销方
        List<CardVoucherRuleOrgDTO> sendOrgs = new ArrayList<>();
        List<CardVoucherRuleOrgDTO> verifyOrgs = new ArrayList<>();
        long entityVrId = entity.getVerifiRuleVersionID();
        for (CardVoucherRuleOrg org : orgs) {
            if (OrgType.Send.getCode() == org.getOrgType()) {
                sendOrgs.add(toOrgDto(org));
            } else if (OrgType.Verify.getCode() == org.getOrgType()
                    && org.getVrID() != null && org.getVrID() == entityVrId) {
                verifyOrgs.add(toOrgDto(org));
            }
        }
        dto.setSendOrgs(sendOrgs);
        dto.setVerifyOrgs(verifyOrgs);

        return dto;
    }

    private static CardVoucherRuleOrgDTO toOrgDto(CardVoucherRuleOrg org) {
        CardVoucherRuleOrgDTO orgDto = new CardVoucherRuleOrgDTO();
        orgDto.setNodeType(org.getNodeType());
        orgDto.setNodeId(org.getNodeId());
        orgDto.setParentId(org.getParentId());
        orgDto.setNodeName(org.getNodeName());
        orgDto.setSelected(org.getSelected());
        return orgDto;
    }

    /**
     * 将可核销业务 code 列表转为中文名称列表
     */
    private List<String> buildUseChannels(List<Integer> useChannelList) {
        if (useChannelList == null || useChannelList.isEmpty()) return Collections.emptyList();
        List<String> result = new ArrayList<>(useChannelList.size());
        for (Integer code : useChannelList) {
            String desc = CHANNEL_DESC_MAP.get(code);
            if (desc != null && !desc.isEmpty()) result.add(desc);
        }
        return result;
    }

    /**
     * 获取券生命周期
     */
    public CouponLifeCycleResponse getLifeCycle(CouponLifeCycleRequest req) {
        if (req.getCouponID() == null) {
            return null;
        }

        CardVoucherInfoV2 info = infoV2SqlMapper.selectById(req.getCouponID());
        if (info == null) {
            return null;
        }

        CouponLifeCycleResponse response = new CouponLifeCycleResponse();
        response.setThirdPartyID(info.getThirdPartyID());
        response.setName(info.getName());
        response.setRuleNo(String.valueOf(info.getCardVoucherRuleID()));
        response.setVCode(info.getVCode());
        response.setType(info.getType());
        response.setUseState(info.getUseState());

        List<CouponLifeCycle> lifeCycles = lifeCycleRepository.findByCouponId(info.getId());
        if (lifeCycles == null || lifeCycles.isEmpty()) {
            response.setLifeCycleList(Collections.emptyList());
            return response;
        }

        List<CouponLifeCycleItemDTO> items = new ArrayList<>(lifeCycles.size());
        for (int i = 0, size = lifeCycles.size(); i < size; i++) {
            CouponLifeCycle lc = lifeCycles.get(i);
            CouponLifeCycleItemDTO item = new CouponLifeCycleItemDTO();
            item.setOperateNodeName(lc.getOperateNodeName());
            item.setChangeTime(lc.getChangeTime());
            item.setChangeChannel(lc.getChangeChannel());
            item.setChangePeople(lc.getChangePeople());
            item.setOperationType(lc.getOperateNodeType());
            item.setChangeType(lc.getChangeType());
            items.add(item);
        }
        response.setLifeCycleList(items);
        return response;
    }

    /**
     * 导出券明细V2
     *
     * @param request      查询条件
     * @param searchMinute 去重时间窗口（分钟）
     * @return 导出结果
     */
    public BizResult<?> export(CardVoucherInfoV2ListRequest request, int searchMinute) {
        var currentUser = AuthContextUtil.getCurrentUser();
        long currentUserID = currentUser != null ? currentUser.getId() : 0L;
        LocalDateTime nowTime = LocalDateTime.now();

        String paramJson = JsonUtil.serialize(request);

        // 同一用户短时间内重复导出检查
        boolean flag = uetService.getByTimeSlot(currentUserID, paramJson, searchMinute, ExportTaskType.CardVoucherInfoList);
        if (flag) {
            return BizResultUtil.success(searchMinute + "分钟内已下载过");
        }

        // 查询满足条件的总数据量
        long count = infoV2Repository.getCount(request);
        if(count==0){
            return BizResultUtil.fail("当前查询条件下无任何数据");
        }
        UserExportTask entity = new UserExportTask();
        entity.setQueryString(paramJson);
        entity.setUid(currentUserID);
        entity.setExportTaskType(ExportTaskType.CardVoucherInfoList.getCode());

        entity.setStatus(ExportTaskStatus.ExportIn.getCode());
        entity.setCount(count);
        entity.setExportInTime(nowTime);
        entity.setExportTiming(nowTime);
        uetService.taskInsert(entity);

        return BizResultUtil.success("请等待一段时间后去下载页面下载");
    }
}
