package com.jd.mallcoo.cardvoucher.mp.repository.couponcenter;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.common.utils.BaseNumberUtil;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponDonationInfo;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券转赠记录信息表仓储
 * 对应 C#: CouponDonationInfoRepositoryAsync (Mc.CardVoucher.MP.Repository.CouponCenter)
 */
@Repository
public class CouponDonationInfoRepository extends ExtCardVoucherBaseRepository<CouponDonationInfo, Long> {

    /**
     * 列表分页查询
     *
     * @param param
     * @return 分页列表
     */
    public List<CouponDonationInfo> getPageList(com.jd.mallcoo.cardvoucher.contract.dto.mp.donation.DonationPageListView param) {
        QueryWrapper<CouponDonationInfo> qw = getSearchWhere(param);
        qw.orderByDesc("CreateTime");
        int skipCount = (param.getPageIndex() - 1) * param.getPageSize();
        qw.last("LIMIT " + skipCount + ", " + param.getPageSize());
        return getList(qw);
    }

    /**
     * 列表数量查询
     *
     * @param param
     * @return 数量
     */
    public long getPageCount(com.jd.mallcoo.cardvoucher.contract.dto.mp.donation.DonationPageListView param) {
        QueryWrapper<CouponDonationInfo> qw = getSearchWhere(param);
        return count(qw);
    }

    /**
     * 列表查询条件拼接（V2：按 NodeID IN orgIdList 过滤，去掉 MallID/BlevelType）
     */
    private QueryWrapper<CouponDonationInfo> getSearchWhere(com.jd.mallcoo.cardvoucher.contract.dto.mp.donation.DonationPageListView param) {
        QueryWrapper<CouponDonationInfo> qw = new QueryWrapper<>();
        qw.eq("State", State.Normal.getCode());

        if (param.getNodeIdList() != null && !param.getNodeIdList().isEmpty()) {
            qw.in("NodeID", param.getNodeIdList());
        }

        if (param.getCouponIdList() != null && !param.getCouponIdList().isEmpty()) {
            qw.in("CVIID", param.getCouponIdList());
        } else {
            Long couponId = param.getCouponID();
            if (BaseNumberUtil.gtZero(couponId) || BaseNumberUtil.eq(couponId, -1L)) {
                qw.eq("CVIID", couponId);
            }
        }
        if (BaseNumberUtil.gtZero(param.getPlatformType())) {
            qw.eq("PlatformType", param.getPlatformType());
        }
        if (param.getCvrid() != null && !BaseNumberUtil.isZero(param.getCvrid())) {
            qw.eq("CVRID", param.getCvrid());
        }
        if (param.getType() != null && !BaseNumberUtil.isZero(param.getType())) {
            qw.eq("Type", param.getType());
        }

        if (BaseNumberUtil.gtZero(param.getBestowUserID())) {
            qw.eq("BestowUserID", param.getBestowUserID());
        }
        if (param.getBestowMobile() != null && !param.getBestowMobile().isEmpty()) {
            qw.eq("BestowMobile", param.getBestowMobile());
        }
        if (BaseNumberUtil.gtZero(param.getAcceptUserID())) {
            qw.eq("AcceptUserID", param.getAcceptUserID());
        }
        if (param.getAcceptMobile() != null && !param.getAcceptMobile().isEmpty()) {
            qw.eq("AcceptMobile", param.getAcceptMobile());
        }

        if (param.getDonationState() != null && !BaseNumberUtil.isZero(param.getDonationState())) {
            qw.eq("DonationState", param.getDonationState());
        }

        applyTimeRange(qw, "CreateTime", param.getCreateTimeBegin(), param.getCreateTimeEnd());
        applyTimeRange(qw, "AcceptTime", param.getAcceptTimeBegin(), param.getAcceptTimeEnd());

        return qw;
    }

    private static void applyTimeRange(QueryWrapper<CouponDonationInfo> qw, String column,
                                       LocalDateTime begin, LocalDateTime end) {
        if (begin != null) {
            qw.ge(column, begin);
        }
        if (end != null) {
            qw.le(column, end);
        }
    }
}
