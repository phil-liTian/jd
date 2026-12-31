package com.jd.mallcoo.cardvoucher.mp.repository.couponcenter;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.PlatformConfig;
import com.jd.mallcoo.cardvoucher.repository.mongo.CouponCenterBaseRepository;
import com.jd.mallcoo.cardvoucher.enums.Basic.StandardType;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券中心 - 渠道配置仓储
 * 对应 C#: PlatformConfigRepositoryAsync
 */
@Repository
public class PlatformConfigRepository extends CouponCenterBaseRepository<PlatformConfig, String> {

    /**
     * 获取指定商场所有可用的券渠道
     *
     * @param mallID 商场ID
     * @return 渠道配置列表
     */
    public List<PlatformConfig> getListByMall(long mallID) {
        QueryWrapper<PlatformConfig> qw = new QueryWrapper<>();
        qw.and(w -> w.eq("StandardType", StandardType.Standard.getCode())
                .or(nested -> nested.eq("StandardType", StandardType.Custom.getCode())
                        .in("MallIDList", mallID)));
        return getList(qw);
    }
}
