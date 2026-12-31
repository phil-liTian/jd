package com.jd.mallcoo.crm.job.quartz.repo;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.job.quartz.entity.Triggers;
import com.jd.mallcoo.crm.job.quartz.mapper.TriggerMapper;
import org.springframework.stereotype.Repository;

/**
 * @author yuanchengman
 * @date 2022-09-22
 */
@Repository
public class TriggerRepo extends ServiceImpl<TriggerMapper, Triggers> {
}
