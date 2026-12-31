package com.jd.mallcoo.cardvoucher.mp.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.info.CouponLifeCycle;
import org.apache.ibatis.annotations.Mapper;

/**
 * 券生命周期 Mapper
 */
@Mapper
public interface CouponLifeCycleSqlMapper extends BaseMapper<CouponLifeCycle> {
}
