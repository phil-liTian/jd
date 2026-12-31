package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.BonusLimitMapper;
import com.jd.mallcoo.crm.mp.repository.dao.MSDConfigMapper;
import com.jd.mallcoo.crm.pojo.ActiveProduceBonus;
import com.jd.mallcoo.crm.pojo.BonusLimit;
import com.jd.mallcoo.crm.pojo.MemberServiceDeskConfig;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * @author wangchongfei
 * @date 2024/04/24 11:14
 */
@Repository
public class MSDConfigRepository extends ServiceImpl<MSDConfigMapper, MemberServiceDeskConfig> {

    @Resource
    private MSDConfigMapper mapper;

    @AutoFill
    public boolean insert(MemberServiceDeskConfig msdConfig) {
        return super.save(msdConfig);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(MemberServiceDeskConfig msdConfig) {
        return super.updateById(msdConfig);
    }

    public MemberServiceDeskConfig getByProjectId(Long groupId, Long projectId) {
        LambdaQueryWrapper<MemberServiceDeskConfig> queryWrapper = new QueryWrapper<MemberServiceDeskConfig>().lambda();
        queryWrapper.eq(MemberServiceDeskConfig::getGroupId, groupId)
                .eq(MemberServiceDeskConfig::getProjectId, projectId)
                .eq(MemberServiceDeskConfig::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }
}
