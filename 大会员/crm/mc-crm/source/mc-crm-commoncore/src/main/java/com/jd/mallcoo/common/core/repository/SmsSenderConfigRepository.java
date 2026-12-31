package com.jd.mallcoo.common.core.repository;

import cn.hutool.core.collection.ListUtil;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.common.core.repository.dao.SmsSenderConfigMapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.SmsSenderConfig;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-08-02
 */
@Repository("smsSenderConfigRepositorySecond")
public class SmsSenderConfigRepository extends ServiceImpl<SmsSenderConfigMapper, SmsSenderConfig> {

    @Resource(name = "smsSenderConfigMapperSecond")
    private SmsSenderConfigMapper mapper;

    public List<SmsSenderConfig> getByGroupId(Long groupId) {
        LambdaQueryWrapper<SmsSenderConfig> queryWrapper = new LambdaQueryWrapper<SmsSenderConfig>()
                .eq(SmsSenderConfig::getGroupId, groupId)
                .in(SmsSenderConfig::getBizStatus, ListUtil.of(BizStatusEnum.NORMAL.getCode(), BizStatusEnum.FREEZED.getCode()));

        return mapper.selectList(queryWrapper);
    }

    /**
     * 查询短信通道配置，集团id和项目id可任意传一个
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    public SmsSenderConfig getSmsSenderConfig(Long groupId, Long projectId) {
        if (groupId == null) {
            groupId = 0L;
        }
        if (projectId == null) {
            projectId = 0L;
        }

        LambdaQueryWrapper<SmsSenderConfig> queryWrapper = new LambdaQueryWrapper<SmsSenderConfig>()
                .eq(SmsSenderConfig::getGroupId, groupId)
                .eq(SmsSenderConfig::getProjectId, projectId)
                .eq(SmsSenderConfig::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");

        return mapper.selectOne(queryWrapper);
    }
}
