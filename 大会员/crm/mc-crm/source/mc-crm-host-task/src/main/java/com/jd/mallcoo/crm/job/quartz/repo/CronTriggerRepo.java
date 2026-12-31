package com.jd.mallcoo.crm.job.quartz.repo;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.job.quartz.entity.CronTriggers;
import com.jd.mallcoo.crm.job.quartz.mapper.CronTriggerMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

/**
 * @author yuanchengman
 * @date 2022-09-22
 */
@Repository
public class CronTriggerRepo extends ServiceImpl<CronTriggerMapper, CronTriggers> {
    @Autowired
    private CronTriggerMapper mapper;

    public CronTriggers getByName(String schedName, String triggerName) {
        LambdaQueryWrapper<CronTriggers> queryWrapper = new QueryWrapper<CronTriggers>().lambda()
                .eq(CronTriggers::getSchedName, schedName)
                .eq(CronTriggers::getTriggerName, triggerName)
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }
}
