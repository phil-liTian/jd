package com.jd.mallcoo.cardvoucher.ts.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInInfoTRuleInfo;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

@DS(DynamicDsConst.COUPON)
@Mapper
public interface MPPutInInfoTRuleInfoMapper extends BaseMapper<MPPutInInfoTRuleInfo> {
}
