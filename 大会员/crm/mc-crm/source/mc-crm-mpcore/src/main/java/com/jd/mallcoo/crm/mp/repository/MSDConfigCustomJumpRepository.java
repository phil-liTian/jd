package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.MSDConfigCustomJumpMapper;
import com.jd.mallcoo.crm.pojo.CustomJumpConfig;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author wangchongfei
 * @date 2024/04/24 11:14
 */
@Repository
public class MSDConfigCustomJumpRepository extends ServiceImpl<MSDConfigCustomJumpMapper, CustomJumpConfig> {

    @Resource
    private MSDConfigCustomJumpMapper mapper;

    @AutoFill
    public boolean insert(List<CustomJumpConfig> jumpConfigs) {
        return super.saveBatch(jumpConfigs);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean saveOrUpdateBatch(List<CustomJumpConfig> jumpConfigs) {
        return super.saveOrUpdateBatch(jumpConfigs);
    }

    public List<CustomJumpConfig> getByMsdConfigId(Long groupId, Long projectId,Long msdConfigId) {
        LambdaQueryWrapper<CustomJumpConfig> queryWrapper = new QueryWrapper<CustomJumpConfig>().lambda();
        queryWrapper.eq(CustomJumpConfig::getGroupId, groupId)
                .eq(CustomJumpConfig::getProjectId, projectId)
                .eq(CustomJumpConfig::getMsdConfigId, msdConfigId)
                .eq(CustomJumpConfig::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByDesc(CustomJumpConfig::getSort);

        return mapper.selectList(queryWrapper);
    }

    public List<CustomJumpConfig> getByIds(List<Long> ids) {
        LambdaQueryWrapper<CustomJumpConfig> queryWrapper = new QueryWrapper<CustomJumpConfig>().lambda();
        queryWrapper.in(CustomJumpConfig::getId, ids);

        return mapper.selectList(queryWrapper);
    }
}
