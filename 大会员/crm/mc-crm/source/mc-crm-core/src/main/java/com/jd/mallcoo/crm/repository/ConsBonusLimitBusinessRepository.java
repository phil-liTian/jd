package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.pojo.ConsBonusLimitBusiness;
import com.jd.mallcoo.crm.repository.dao.ConsBonusLimitBusinessMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class ConsBonusLimitBusinessRepository  extends ServiceImpl<ConsBonusLimitBusinessMapper, ConsBonusLimitBusiness> {
    @Resource
    private ConsBonusLimitBusinessMapper consBonusLimitBusinessMapper;
}
