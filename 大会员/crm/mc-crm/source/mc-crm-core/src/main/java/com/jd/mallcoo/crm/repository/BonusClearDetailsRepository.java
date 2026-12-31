package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.pojo.BonusClearDetails;
import com.jd.mallcoo.crm.pojo.BonusOrderTask;
import com.jd.mallcoo.crm.repository.dao.BonusClearDetailsMapper;
import com.jd.mallcoo.crm.repository.dao.BonusOrderTaskMapper;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;

@Service
public class BonusClearDetailsRepository extends ServiceImpl<BonusClearDetailsMapper, BonusClearDetails> {
    @Resource
    private BonusClearDetailsMapper bonusClearDetailsMapper;

}
