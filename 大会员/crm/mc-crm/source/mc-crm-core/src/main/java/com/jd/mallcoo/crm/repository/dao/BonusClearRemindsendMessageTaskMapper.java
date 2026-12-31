package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.BonusClearRemindsendMessageTask;
import org.apache.ibatis.annotations.Param;

/**
 * <p>
 * 积分订单化积分过期提醒Task Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-23
 */
public interface BonusClearRemindsendMessageTaskMapper extends BaseMapper<BonusClearRemindsendMessageTask> {
    Long  selectMinId (@Param("bonusPoolId") Long bonusPoolId);
    Long  selectMaxId (@Param("bonusPoolId") Long bonusPoolId);

}
