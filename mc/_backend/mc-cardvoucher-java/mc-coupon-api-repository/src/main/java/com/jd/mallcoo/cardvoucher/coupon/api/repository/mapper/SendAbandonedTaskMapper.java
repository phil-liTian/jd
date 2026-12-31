package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.task.SendAbandonedTask;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

/**
 * 已发券删除任务 Mapper
 */
@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface SendAbandonedTaskMapper extends BaseMapper<SendAbandonedTask> {
}
