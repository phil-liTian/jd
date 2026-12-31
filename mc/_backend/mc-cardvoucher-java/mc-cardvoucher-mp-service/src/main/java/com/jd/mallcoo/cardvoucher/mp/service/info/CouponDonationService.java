package com.jd.mallcoo.cardvoucher.mp.service.info;

import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.donation.DonationPageListModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.donation.DonationPageListResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.donation.DonationPageListView;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponDonationInfo;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.mp.business.DataPermissionType;
import com.jd.mallcoo.cardvoucher.mp.business.PrivacyDataBusiness;
import com.jd.mallcoo.cardvoucher.mp.repository.couponcenter.CouponAffiliateV2Repository;
import com.jd.mallcoo.cardvoucher.mp.repository.couponcenter.CouponDonationInfoRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.info.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UserExportTaskService;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.stream.Collectors;

/**
 * 券转赠Service
 * 对应 C#: Mc.CardVoucher.MP.Service.Info.CouponDonationService
 */
@Service
public class CouponDonationService {

    @Autowired
    private CouponDonationInfoRepository couponDonationRepository;

    @Autowired
    private CardVoucherInfoV2Repository couponRepository;

    @Autowired
    private CouponAffiliateV2Repository couponAffiliateRepository;

    @Autowired
    private UserExportTaskService userExportTaskService;

    @Value("${search.minute:30}")
    private int searchMinute;

    /**
     * 列表分页查询
     */
    public BizResult<DonationPageListResponse> getPage(DonationPageListView param) {
        DonationPageListResponse response = new DonationPageListResponse();

        if (param == null) {
            response.setTotal(0L);
            response.setList(List.of());
            return BizResultUtil.success(response);
        }

        var currentUser = AuthContextUtil.getCurrentUser();
        param.setNodeIdList(currentUser != null ? currentUser.getOrgIdList() : null);

        if (param.getNodeIdList() == null || param.getNodeIdList().isEmpty()) {
            response.setTotal(0L);
            response.setList(List.of());
            return BizResultUtil.success(response);
        }

        param = getPageListParamConvert(param);

        response.setTotal(couponDonationRepository.getPageCount(param));
        response.setList(getPageList(param, currentUser, 1, false));

        boolean vcodeShow = param.getVCode() == null || param.getVCode().isBlank();
        if (response.getList() != null) {
            for (DonationPageListModel item : response.getList()) {
                item.setVCode(CouponBusiness.formatMpVCode(
                        item.getVCode(),
                        CommonEnum.getEnum(item.getUseState(), UseCouponState.class),
                        vcodeShow));
            }
        }

        return BizResultUtil.success(response);
    }

    /**
     * 获取列表分页集合
     */
    public List<DonationPageListModel> getPageList(DonationPageListView param, CMSUserDTO cmsUser, int getPageType) {
        return getPageList(param, cmsUser, getPageType, true);
    }

    private List<DonationPageListModel> getPageList(DonationPageListView param, CMSUserDTO cmsUser,
                                                    int getPageType, boolean convertParam) {
        if (convertParam) {
            param = getPageListParamConvert(param);
        }
        List<CouponDonationInfo> donationList = couponDonationRepository.getPageList(param);
        if (donationList.isEmpty()) {
            return List.of();
        }

        List<Long> couponIDs = donationList.stream().map(CouponDonationInfo::getCviid).collect(Collectors.toList());
        List<CardVoucherInfoV2> couponList = couponRepository.getListByIDs(couponIDs);
        Map<Long, CouponAffiliateV2> affiliateMap = couponAffiliateRepository.findMapByCouponIds(couponIDs);

        return getPageListResponseHandle(cmsUser, getPageType, donationList, couponList, affiliateMap);
    }

    public long getPageListTotalCount(DonationPageListView param) {
        param = getPageListParamConvert(param);
        return couponDonationRepository.getPageCount(param);
    }

    /**
     * 列表分页查询方法的入参处理
     */
    private DonationPageListView getPageListParamConvert(DonationPageListView param) {
        if (param == null) {
            return param;
        }

        if (param.getVCode() != null && !param.getVCode().isBlank()) {
            param.setCouponID(couponRepository.getIDByVCode(param.getVCode()));
            if (param.getCouponID() == 0) {
                param.setCouponID(-1L);
            }
        }

        if (StringUtils.isNotBlank(param.getSendBusiness()) && param.getSendChannel() == null) {
            param.setSendChannel(resolveSendChannel(param.getSendBusiness()));
        }

        applyCouponIdFilters(param);
        return param;
    }

    private void applyCouponIdFilters(DonationPageListView param) {
        List<Long> couponIds = null;

        List<Long> byCouponTable = couponRepository.findIdsForDonationFilter(param);
        if (byCouponTable != null) {
            couponIds = new ArrayList<>(byCouponTable);
        }

        if (StringUtils.isNotBlank(param.getCvrNo())) {
            couponIds = intersect(couponIds, couponAffiliateRepository.findCouponIdsByRuleNo(param.getCvrNo()));
        }

        if (param.getCouponID() != null && param.getCouponID() > 0) {
            couponIds = intersect(couponIds, List.of(param.getCouponID()));
        } else if (param.getCouponID() != null && param.getCouponID() == -1L) {
            param.setCouponIdList(List.of(-1L));
            return;
        }

        if (couponIds != null) {
            param.setCouponIdList(couponIds.isEmpty() ? List.of(-1L) : couponIds);
        }
    }

    private static List<Long> intersect(List<Long> current, List<Long> incoming) {
        if (incoming == null || incoming.isEmpty()) {
            return List.of();
        }
        if (current == null) {
            return new ArrayList<>(incoming);
        }
        Set<Long> allowed = new HashSet<>(incoming);
        List<Long> result = new ArrayList<>();
        for (Long id : current) {
            if (allowed.contains(id)) {
                result.add(id);
            }
        }
        return result;
    }

    private static Integer resolveSendChannel(String sendBusiness) {
        if (StringUtils.isBlank(sendBusiness)) {
            return null;
        }
        try {
            int code = Integer.parseInt(sendBusiness.trim());
            if (CommonEnum.getEnum(code, CouponChangeChannelV2.class) != null) {
                return code;
            }
        } catch (NumberFormatException ignored) {
            // not numeric, match by desc below
        }
        for (CouponChangeChannelV2 channel : CouponChangeChannelV2.values()) {
            if (StringUtils.isBlank(channel.getDesc())) {
                continue;
            }
            if (channel.getDesc().equals(sendBusiness) || channel.getDesc().contains(sendBusiness)) {
                return channel.getCode();
            }
        }
        return null;
    }

    private List<DonationPageListModel> getPageListResponseHandle(CMSUserDTO cmsUser, int getPageType,
                                                                  List<CouponDonationInfo> donationList,
                                                                  List<CardVoucherInfoV2> couponList,
                                                                  Map<Long, CouponAffiliateV2> affiliateMap) {
        Map<Long, CardVoucherInfoV2> couponMap = couponList.stream()
                .collect(Collectors.toMap(CardVoucherInfoV2::getId, c -> c, (a, b) -> a));

        List<DonationPageListModel> list = donationList.stream()
                .map(d -> {
                    DonationPageListModel model = new DonationPageListModel();
                    model.setId(d.getId());
                    model.setCviid(d.getCviid());
                    model.setCvrid(d.getCvrid());
                    model.setBestowUserID(d.getBestowUserID());
                    model.setBestowMobile(d.getBestowMobile());
                    model.setAcceptUserID(d.getAcceptUserID());
                    model.setAcceptMobile(d.getAcceptMobile());
                    model.setAcceptTime(d.getAcceptTime());
                    model.setCreateTime(d.getCreateTime());
                    model.setDonationNo(d.getDonationNo());
                    model.setDonationState(d.getDonationState());
                    model.setPlatformType(d.getPlatformType());
                    model.setType(d.getType());
                    return model;
                })
                .collect(Collectors.toList());

        for (DonationPageListModel item : list) {
            CardVoucherInfoV2 coupon = couponMap.get(item.getCviid());
            CouponAffiliateV2 affiliate = affiliateMap.get(item.getCviid());

            if (coupon != null) {
                item.setVCode(coupon.getVCode());
                item.setCviName(coupon.getName());
                item.setUseState(coupon.getUseState());
                item.setIssueTime(coupon.getCreateTime());
                item.setSendNodeType(coupon.getSendNodeType());
                item.setSendNodeName(coupon.getSendNodeName());
                item.setSendChannel(coupon.getSendChannel());
                item.setThirdPartyChannelID1(coupon.getThirdPartyID());
                item.setThirdPartyChannelID2(coupon.getThirdPartyItemID());
                item.setThirdPartyChannelID3(coupon.getBussinessID());
                item.setThirdPartyChannelID4(coupon.getTraceID());
            }
            if (affiliate != null) {
                item.setCvrNo(affiliate.getCouponCenterRuleNo());
            }

            DataPermissionType dataPermissionType = getPageType == 1
                    ? DataPermissionType.QUERY : DataPermissionType.EXPORT;
            item.setBestowMobile(PrivacyDataBusiness.replaceMobile(cmsUser, item.getBestowMobile(), dataPermissionType));
            item.setAcceptMobile(PrivacyDataBusiness.replaceMobile(cmsUser, item.getAcceptMobile(), dataPermissionType));
        }

        return list;
    }

    /**
     * 提交导出请求
     */
    public BizResult<?> requestExport(DonationPageListView param) {
        var currentUser = AuthContextUtil.getCurrentUser();
        long currentUserID = currentUser != null ? currentUser.getId() : 0L;
        if (currentUserID <= 0) {
            return BizResultUtil.fail("查询条件错误");
        }

        param.setNodeIdList(currentUser.getOrgIdList());
        if (param.getNodeIdList() == null || param.getNodeIdList().isEmpty()) {
            return BizResultUtil.success("当前查询条件下无任何数据");
        }

        param = getPageListParamConvert(param);
        param.setPageIndex(1);
        param.setPageSize(1);

        String queryString = JsonUtil.serialize(param);
        boolean flag = userExportTaskService.getByTimeSlot(currentUserID, queryString, searchMinute,
                ExportTaskType.CouponDonationList);
        if (flag) {
            return BizResultUtil.success(searchMinute + "分钟内已下载过");
        }

        UserExportTask entity = new UserExportTask();
        entity.setQueryString(queryString);
        entity.setUid(currentUserID);
        entity.setExportTaskType(ExportTaskType.CouponDonationList.getCode());
        entity.setStatus(ExportTaskStatus.Queue.getCode());

        userExportTaskService.taskInsert(entity);
        return BizResultUtil.success("请等待一段时间后去下载页面下载");
    }
}
