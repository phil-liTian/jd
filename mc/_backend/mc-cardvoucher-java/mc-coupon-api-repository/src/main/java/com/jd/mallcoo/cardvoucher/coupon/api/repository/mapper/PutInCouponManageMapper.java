package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.rule.PutInCouponManage;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

/**
 * 投放券管理 Mapper
 */
@Mapper
@DS(DynamicDsConst.COUPON)
public interface PutInCouponManageMapper extends BaseMapper<PutInCouponManage> {
}
