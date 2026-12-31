package com.jd.mallcoo.cardvoucher.mp.repository.basic;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.basic.CouponConfig;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 卡券系统配置仓储
 * 对应 C#: CouponConfigRepositoryAsync (Mc.CardVoucher.MP.Repository.Basic)
 */
@Repository
public class CouponConfigRepository extends CardVoucherBaseRepository<CouponConfig, String> {

    /**
     * 更改商户券配置
     *
     * @param mallId         商场ID
     * @param isAuditShopRule 是否需要审核商户券
     */
    public void updateShopRuleAudit(long mallId, boolean isAuditShopRule) {
        UpdateWrapper<CouponConfig> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallId).set("IsAuditShopRule", isAuditShopRule);
        updateOne(uw);
    }

    /**
     * 获取商场关于卡券系统的配置信息
     *
     * @param mallId 商场ID
     * @return 卡券系统配置
     */
    public CouponConfig get(long mallId) {
        QueryWrapper<CouponConfig> qw = new QueryWrapper<>();
        qw.eq("MallID", mallId);
        return get(qw);
    }
}
