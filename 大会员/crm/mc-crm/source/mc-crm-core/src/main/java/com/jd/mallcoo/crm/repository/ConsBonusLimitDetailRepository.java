package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.pojo.ConsBonusLimitDetail;
import com.jd.mallcoo.crm.repository.dao.ConsBonusLimitDetailMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class ConsBonusLimitDetailRepository extends ServiceImpl<ConsBonusLimitDetailMapper, ConsBonusLimitDetail> {
    @Resource
    private ConsBonusLimitDetailMapper consBonusLimitDetailMapper;
}
