package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.repository.dao.ConsBonusStatisticsMapper;
import com.jd.mallcoo.crm.pojo.ConsBonusStatistics;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class ConsBonusStatisticsRepository extends ServiceImpl<ConsBonusStatisticsMapper, ConsBonusStatistics> {
    @Resource
    private ConsBonusStatisticsMapper consBonusStatisticsMapper;
}
