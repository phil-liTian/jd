package com.jd.mallcoo.cardvoucher.coupon.api.repository.couponcenter;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponRule;
import com.jd.mallcoo.cardvoucher.repository.mongo.CouponCenterBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券中心 - 券模板配置映射表仓储
 * 对应 C#: CouponRuleRepositoryAsync (Mc.Coupon.API.Repository.CouponCenter)
 */
@Repository
public class CouponRuleRepository extends CouponCenterBaseRepository<CouponRule, Long> {

    /**
     * 获取对应券中心模板集合数据【发券接口专用】
     */
    public List<CouponRule> getListForSend(List<Long> platformIDs, int platformType) {
        QueryWrapper<CouponRule> qw = new QueryWrapper<>();
        qw.in("PlatformID", platformIDs)
          .eq("PlatformType", platformType)
          .select("id", "PlatformID", "PlatformType", "RuleNo");
        return getList(qw);
    }
}