package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.ConsumePromotion;
import org.apache.ibatis.annotations.Param;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * <p>
 * 消费优惠表 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-10
 */
public interface ConsumePromotionMapper extends BaseMapper<ConsumePromotion> {

    List<ConsumePromotion> selectByProjectIdTradeId(@NotNull @Param("groupId") Long groupId, @NotNull @Param("projectId") Long projectId, @NotNull @Param("tradeId") String tradeId);
}
