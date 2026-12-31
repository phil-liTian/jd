package com.jd.mallcoo.crm.job.quartz.repo;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.job.quartz.entity.JobDetails;
import com.jd.mallcoo.crm.job.quartz.mapper.JobDetailMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

/**
 * @author yuanchengman
 * @date 2022-09-23
 */
@Repository
public class JobDetailRepo extends ServiceImpl<JobDetailMapper, JobDetails> {
    @Autowired
    private JobDetailMapper mapper;

    public JobDetails getByName(String schedName, String jobName, String jobGroup) {
        LambdaQueryWrapper<JobDetails> queryWrapper = new QueryWrapper<JobDetails>().lambda()
                .eq(JobDetails::getSchedName, schedName)
                .eq(JobDetails::getJobName, jobName)
                .eq(JobDetails::getJobGroup, jobGroup)
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }
}
