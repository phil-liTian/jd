package com.jd.mallcoo.cardvoucher.ts.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.statistics.DailyVerifyStatisticsV2;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

@DS(DynamicDsConst.COUPON_EXT)
@Mapper
public interface DailyVerifyStatisticsV2Mapper extends BaseMapper<DailyVerifyStatisticsV2> {
}
