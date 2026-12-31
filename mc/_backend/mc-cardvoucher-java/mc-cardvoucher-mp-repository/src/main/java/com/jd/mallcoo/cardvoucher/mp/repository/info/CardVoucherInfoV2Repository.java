package com.jd.mallcoo.cardvoucher.mp.repository.info;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherInfoV2ListRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.donation.DonationPageListView;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.mp.repository.mapper.CardVoucherInfoV2SqlMapper;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Repository;

import java.util.Collections;
import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

/**
 * 券明细V2 Repository
 */
@Repository
public class CardVoucherInfoV2Repository extends ExtCardVoucherBaseRepository<CardVoucherInfoV2, Long> {


    private final CardVoucherInfoV2SqlMapper sqlMapper;

    public CardVoucherInfoV2Repository(CardVoucherInfoV2SqlMapper sqlMapper) {
        this.sqlMapper = sqlMapper;
    }

    /**
     * 分页查询券明细
     */
    public List<CardVoucherInfoV2> getPageList(CardVoucherInfoV2ListRequest req, int pageSize, int pageIndex) {
        int offset = (pageIndex - 1) * pageSize;
        return sqlMapper.selectInfoV2PageList(req, offset, pageSize);
    }

    /**
     * 查询总数
     */
    public long getCount(CardVoucherInfoV2ListRequest req) {
        return sqlMapper.countInfoV2List(req);
    }

    /**
     * 按券码查询券明细（VCode / PlatformVCode / CenterVCode 三字段匹配）
     */
    public CardVoucherInfoV2 getByVCode(String vCode) {
        if (StringUtils.isBlank(vCode)) {
            return null;
        }
        return sqlMapper.selectOne(new LambdaQueryWrapper<CardVoucherInfoV2>()
                .and(w -> w.eq(CardVoucherInfoV2::getVCode, vCode)
                        .or().eq(CardVoucherInfoV2::getPlatformVCode, vCode)
                        .or().eq(CardVoucherInfoV2::getCenterVCode, vCode))
                .last("LIMIT 1"));
    }

    /**
     * 根据券ID集合批量查询券明细（转赠列表展示）
     */
    public List<CardVoucherInfoV2> getListByIDs(List<Long> ids) {
        if (ids == null || ids.isEmpty()) {
            return Collections.emptyList();
        }
        return sqlMapper.selectList(new LambdaQueryWrapper<CardVoucherInfoV2>()
                .in(CardVoucherInfoV2::getId, ids));
    }

    /**
     * 按券转赠列表的券明细相关筛选条件查询券ID
     */
    public List<Long> findIdsForDonationFilter(DonationPageListView param) {
        if (param == null || !hasDonationCouponFilter(param)) {
            return null;
        }
        LambdaQueryWrapper<CardVoucherInfoV2> qw = new LambdaQueryWrapper<>();
        if (StringUtils.isNotBlank(param.getCviName())) {
            qw.like(CardVoucherInfoV2::getName, param.getCviName());
        }
        if (param.getIssueTimeBegin() != null) {
            qw.ge(CardVoucherInfoV2::getCreateTime, param.getIssueTimeBegin());
        }
        if (param.getIssueTimeEnd() != null) {
            qw.le(CardVoucherInfoV2::getCreateTime, param.getIssueTimeEnd());
        }
        if (param.getSendNodeType() != null && param.getSendNodeType() > 0) {
            qw.eq(CardVoucherInfoV2::getSendNodeType, param.getSendNodeType());
        }
        if (StringUtils.isNotBlank(param.getSendNodeName())) {
            qw.like(CardVoucherInfoV2::getSendNodeName, param.getSendNodeName());
        }
        if (param.getSendChannel() != null && param.getSendChannel() > 0) {
            qw.eq(CardVoucherInfoV2::getSendChannel, param.getSendChannel());
        } else if (StringUtils.isNotBlank(param.getSendBusiness())) {
            String sendBusiness = param.getSendBusiness();
            qw.and(w -> w.eq(CardVoucherInfoV2::getThirdPartyID, sendBusiness)
                    .or().like(CardVoucherInfoV2::getThirdPartyName, sendBusiness));
        }
        if (StringUtils.isNotBlank(param.getThirdPartyChannelID1())) {
            qw.eq(CardVoucherInfoV2::getThirdPartyID, param.getThirdPartyChannelID1());
        }
        if (StringUtils.isNotBlank(param.getThirdPartyChannelID2())) {
            qw.eq(CardVoucherInfoV2::getThirdPartyItemID, param.getThirdPartyChannelID2());
        }
        if (StringUtils.isNotBlank(param.getThirdPartyChannelID3())) {
            qw.eq(CardVoucherInfoV2::getBussinessID, param.getThirdPartyChannelID3());
        }
        if (StringUtils.isNotBlank(param.getThirdPartyChannelID4())) {
            qw.eq(CardVoucherInfoV2::getTraceID, param.getThirdPartyChannelID4());
        }
        qw.select(CardVoucherInfoV2::getId);
        return sqlMapper.selectList(qw).stream()
                .map(CardVoucherInfoV2::getId)
                .filter(Objects::nonNull)
                .collect(Collectors.toList());
    }

    private static boolean hasDonationCouponFilter(DonationPageListView param) {
        return StringUtils.isNotBlank(param.getCviName())
                || param.getIssueTimeBegin() != null
                || param.getIssueTimeEnd() != null
                || (param.getSendNodeType() != null && param.getSendNodeType() > 0)
                || StringUtils.isNotBlank(param.getSendNodeName())
                || (param.getSendChannel() != null && param.getSendChannel() > 0)
                || StringUtils.isNotBlank(param.getSendBusiness())
                || StringUtils.isNotBlank(param.getThirdPartyChannelID1())
                || StringUtils.isNotBlank(param.getThirdPartyChannelID2())
                || StringUtils.isNotBlank(param.getThirdPartyChannelID3())
                || StringUtils.isNotBlank(param.getThirdPartyChannelID4());
    }

    /**
     * 根据券码查询券ID（VCode / PlatformVCode / CenterVCode 三字段匹配）
     */
    public long getIDByVCode(String vCode) {
        CardVoucherInfoV2 coupon = getByVCode(vCode);
        return coupon != null ? coupon.getId() : 0;
    }
}
