package com.jd.mallcoo.cardvoucher.mp.repository.couponcenter;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.mp.repository.base.MPExtCardVoucherBaseRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.mapper.CouponAffiliateV2Mapper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.Collections;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 券附属模板 V2 仓储（MySQL / MyBatis-Plus）
 */
@Repository
public class CouponAffiliateV2Repository extends MPExtCardVoucherBaseRepository<CouponAffiliateV2, Long> {

    @Autowired
    private CouponAffiliateV2Mapper couponAffiliateV2Mapper;

    @Override
    protected BaseMapper<CouponAffiliateV2> getMapper() {
        return couponAffiliateV2Mapper;
    }


    /**
     * 按券中心模板编号模糊查询券明细ID
     */
    public List<Long> findCouponIdsByRuleNo(String ruleNo) {
        if (StringUtils.isBlank(ruleNo)) {
            return Collections.emptyList();
        }
        QueryWrapper<CouponAffiliateV2> wrapper = new QueryWrapper<>();
        wrapper.like("CouponCenterRuleNo", ruleNo).select("CouponID");
        return getList(wrapper).stream()
                .map(CouponAffiliateV2::getCouponID)
                .distinct()
                .collect(Collectors.toList());
    }

    /**
     * 按券明细ID批量查询，返回 couponID → CouponAffiliateV2 的 Map（同一 couponID 多条时取第一条）
     */
    public Map<Long, CouponAffiliateV2> findMapByCouponIds(List<Long> couponIds) {
        QueryWrapper<CouponAffiliateV2> wrapper = new QueryWrapper<>();
        wrapper.in("CouponID", couponIds);
        return getList(wrapper).stream()
                .collect(Collectors.toMap(CouponAffiliateV2::getCouponID, a -> a, (a, b) -> a));
    }

    /**
     * 按券明细ID批量查询导出数据（选取导出所需字段）
     */
    public List<CouponAffiliateV2> getExportList(List<Long> couponIdList) {
        if (couponIdList == null || couponIdList.isEmpty()) {
            return java.util.Collections.emptyList();
        }
        QueryWrapper<CouponAffiliateV2> wrapper = new QueryWrapper<>();
        wrapper.select("CouponID", "PlatformRuleNo", "CouponCenterRuleNo", "SingleCosts", "Subsidy",
                "PartTimeList", "DPTList", "UseChannelList", "IsAllSendChannel", "SendChannelList",
                "DonationCount");
        wrapper.in("CouponID", couponIdList);
        return getList(wrapper);
    }
}