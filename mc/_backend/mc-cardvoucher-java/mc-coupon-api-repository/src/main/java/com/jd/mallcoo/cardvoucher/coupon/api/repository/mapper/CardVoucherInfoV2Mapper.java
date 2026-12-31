package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

/**
 * 券明细V2 Mapper
 */
@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface CardVoucherInfoV2Mapper extends BaseMapper<CardVoucherInfoV2> {
}
