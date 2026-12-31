package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponRule;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

/**
 * 券中心券模板 Mapper
 */
@Mapper
@DS(DynamicDsConst.COUPON_CENTER)
public interface CouponRuleMapper extends BaseMapper<CouponRule> {
}
