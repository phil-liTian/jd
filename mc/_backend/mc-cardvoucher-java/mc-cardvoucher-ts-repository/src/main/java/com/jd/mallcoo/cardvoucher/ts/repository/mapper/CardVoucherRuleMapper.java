package com.jd.mallcoo.cardvoucher.ts.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;

@DS(DynamicDsConst.COUPON)
public interface CardVoucherRuleMapper extends BaseMapper<CardVoucherRule> {
}
