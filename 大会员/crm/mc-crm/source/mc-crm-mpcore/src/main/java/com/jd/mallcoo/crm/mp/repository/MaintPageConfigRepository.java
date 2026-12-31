package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.repository.dao.MaintPageConfigMapper;
import com.jd.mallcoo.crm.pojo.MaintPageConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2023-03-22
 */
@Repository
public class MaintPageConfigRepository extends ServiceImpl<MaintPageConfigMapper, MaintPageConfig> {
    @Autowired
    private MaintPageConfigMapper mapper;

    public List<MaintPageConfig> getList(String pageUrl) {
        LambdaQueryWrapper<MaintPageConfig> queryWrapper = new LambdaQueryWrapper<MaintPageConfig>()
                .eq(MaintPageConfig::getPageRoute, pageUrl)
                .eq(MaintPageConfig::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByDesc(MaintPageConfig::getOrderNo);
        return mapper.selectList(queryWrapper);
    }
}
