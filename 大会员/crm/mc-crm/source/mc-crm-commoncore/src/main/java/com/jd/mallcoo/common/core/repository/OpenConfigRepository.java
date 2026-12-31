package com.jd.mallcoo.common.core.repository;

import cn.hutool.core.collection.ListUtil;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.common.core.repository.dao.OpenConfigMapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.OpenConfig;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

/**
 * @author yuanchengman
 * @date 2021-08-02
 */
@Repository("openConfigRepositorySecond")
public class OpenConfigRepository extends ServiceImpl<OpenConfigMapper, OpenConfig> {

    @Resource(name = "openConfigMapperSecond")
    private OpenConfigMapper mapper;

    public OpenConfig getByGroupIdAndProjectId(Long groupId, Long projectId) {
        if (groupId == null) {
            groupId = 0L;
        }
        if (projectId == null) {
            projectId = 0L;
        }

        LambdaQueryWrapper<OpenConfig> queryWrapper = new LambdaQueryWrapper<OpenConfig>()
                .eq(OpenConfig::getGroupId, groupId)
                .eq(OpenConfig::getProjectId, projectId)
                .in(OpenConfig::getBizStatus, ListUtil.of(BizStatusEnum.NORMAL.getCode(), BizStatusEnum.FREEZED.getCode()))
                .orderByDesc(OpenConfig::getId)
                .last("limit 1");

        return mapper.selectOne(queryWrapper);
    }
}
