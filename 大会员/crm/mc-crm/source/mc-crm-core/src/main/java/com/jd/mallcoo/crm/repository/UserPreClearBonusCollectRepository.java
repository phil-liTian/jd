package com.jd.mallcoo.crm.repository;


import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusStatementCollect;
import com.jd.mallcoo.crm.pojo.UserPreClearBonusCollect;
import com.jd.mallcoo.crm.repository.dao.BonusStatementCollectMapper;
import com.jd.mallcoo.crm.repository.dao.UserPreClearBonusCollectMapper;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;

@Repository
public class UserPreClearBonusCollectRepository extends ServiceImpl<UserPreClearBonusCollectMapper, UserPreClearBonusCollect> {
    @Resource
    private UserPreClearBonusCollectMapper userPreClearBonusCollectMapper;


}
