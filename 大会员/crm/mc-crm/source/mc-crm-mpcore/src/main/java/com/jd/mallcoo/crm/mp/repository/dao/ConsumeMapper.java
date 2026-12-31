package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.Consume;
import org.apache.ibatis.annotations.Param;

import javax.validation.constraints.NotNull;

/**
 * <p>
 * 消费表 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-10
 */
public interface ConsumeMapper extends BaseMapper<Consume> {

    Consume selectByProjectIdTradeId(@NotNull @Param("projectId") Long projectId, @NotNull @Param("tradeId") String tradeId);
}
