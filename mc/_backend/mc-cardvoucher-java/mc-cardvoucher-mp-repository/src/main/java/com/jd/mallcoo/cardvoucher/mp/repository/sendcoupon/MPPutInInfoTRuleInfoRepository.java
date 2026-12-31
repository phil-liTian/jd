package com.jd.mallcoo.cardvoucher.mp.repository.sendcoupon;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInInfoTRuleInfo;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 发券的详细信息仓储
 * 对应 C#: MPPutInInfoTRuleInfoRepositoryAsync
 */
@Repository
public class MPPutInInfoTRuleInfoRepository extends CardVoucherBaseRepository<MPPutInInfoTRuleInfo, Long> {

    /**
     * 根据条件查询数据
     *
     * @param mallID          商场ID
     * @param mpputRuleID     后台发券ID
     * @param userId          用户ID
     * @param userCard        用户卡号
     * @param userPhone       用户手机号
     * @param isExcptionUser  是否异常用户
     * @param sendStatus      发券状态
     * @param pageIndex       页码
     * @param pageSize        每页大小
     * @return 查询结果（列表和总数）
     */
    public MPPutInInfoTRuleInfoQueryResult getList(long mallID, long mpputRuleID, Long userId,
                                                     String userCard, String userPhone,
                                                     Boolean isExcptionUser, Boolean sendStatus,
                                                     int pageIndex, int pageSize) {
        QueryWrapper<MPPutInInfoTRuleInfo> countQw = new QueryWrapper<>();
        countQw.eq("MallID", mallID).eq("MPPICRID", mpputRuleID);
        if (com.jd.mallcoo.cardvoucher.common.utils.BaseNumberUtil.gtZero(userId)) {
            countQw.eq("UserID", userId);
        }
        if (userCard != null && !userCard.isEmpty()) {
            countQw.eq("CardNumber", userCard);
        }
        if (userPhone != null && !userPhone.isEmpty()) {
            countQw.eq("PhoneNumber", userPhone);
        }
        if (isExcptionUser != null) {
            countQw.eq("IsEnable", isExcptionUser);
        }
        if (sendStatus != null) {
            countQw.eq("IsSuccess", sendStatus);
        }
        long count = count(countQw);

        QueryWrapper<MPPutInInfoTRuleInfo> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).eq("MPPICRID", mpputRuleID);
        if (com.jd.mallcoo.cardvoucher.common.utils.BaseNumberUtil.gtZero(userId)) {
            qw.eq("UserID", userId);
        }
        if (userCard != null && !userCard.isEmpty()) {
            qw.eq("CardNumber", userCard);
        }
        if (userPhone != null && !userPhone.isEmpty()) {
            qw.eq("PhoneNumber", userPhone);
        }
        if (isExcptionUser != null) {
            qw.eq("IsEnable", isExcptionUser);
        }
        if (sendStatus != null) {
            qw.eq("IsSuccess", sendStatus);
        }
        int skip = (pageIndex - 1) * pageSize;
        qw.orderByDesc("_id");
        qw.last("LIMIT " + skip + ", " + pageSize);

        List<MPPutInInfoTRuleInfo> list = getList(qw);
        return new MPPutInInfoTRuleInfoQueryResult(list, count);
    }

    public List<MPPutInInfoTRuleInfo> getQuery(QueryWrapper<MPPutInInfoTRuleInfo> qw, Integer limit, int skip) {
        qw.orderByDesc("_id");
        qw.last("LIMIT " + skip + ", " + limit);
        return getList(qw);
    }

    /**
     * 查询结果封装类
     */
    public static class MPPutInInfoTRuleInfoQueryResult {
        private final List<MPPutInInfoTRuleInfo> list;
        private final long count;

        public MPPutInInfoTRuleInfoQueryResult(List<MPPutInInfoTRuleInfo> list, long count) {
            this.list = list;
            this.count = count;
        }

        public List<MPPutInInfoTRuleInfo> getList() {
            return list;
        }

        public long getCount() {
            return count;
        }
    }
}
