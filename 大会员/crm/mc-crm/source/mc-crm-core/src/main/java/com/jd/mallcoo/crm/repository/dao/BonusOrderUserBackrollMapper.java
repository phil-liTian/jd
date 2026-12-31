package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.BonusOrderTask;
import com.jd.mallcoo.crm.pojo.BonusOrderUserBackroll;

/**
 * <p>
 * 积分订单化用户重算任务表 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-23
 */
public interface BonusOrderUserBackrollMapper extends BaseMapper<BonusOrderUserBackroll> {

    /**
     * <p>
     * 积分订单化任务表 Mapper 接口
     * </p>
     *
     * @author zzc
     * @since 2020-09-23
     */
    interface BonusOrderTaskMapper extends BaseMapper<BonusOrderTask> {

    }
}
