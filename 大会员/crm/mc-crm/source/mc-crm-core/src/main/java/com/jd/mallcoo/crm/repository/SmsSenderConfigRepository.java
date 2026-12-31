package com.jd.mallcoo.crm.repository;

import cn.hutool.core.collection.ListUtil;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.contract.response.dto.SmsSenderConfigDTO;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.objmapping.SmsSenderConfigMapping;
import com.jd.mallcoo.crm.pojo.SmsSenderConfig;
import com.jd.mallcoo.crm.repository.dao.SmsSenderConfigMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author zzc
 * 短信发送配置Repo
 */
@Repository
public class SmsSenderConfigRepository extends ServiceImpl<SmsSenderConfigMapper, SmsSenderConfig> {
    @Autowired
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
    public SmsSenderConfigDTO getSmsSenderConfig(Long groupId, Long projectId) {
        if (groupId == null) {
            groupId = 0L;
        }
        if (projectId == null) {
            projectId = 0L;
        }
        if (projectId > 0) {
//            LambdaQueryWrapper<SmsSenderConfig> queryWrapper = new LambdaQueryWrapper<SmsSenderConfig>()
//                    //.eq(SmsSenderConfig::getGroupId, groupId)
//                    .eq(SmsSenderConfig::getProjectId, projectId)
//                    .eq(SmsSenderConfig::getBizStatus, BizStatusEnum.NORMAL.getCode())
//                    .last("limit 1");

            //SmsSenderConfig config = mapper.selectOne(queryWrapper);
            SmsSenderConfig config = mapper.getSmsSenderConfig(null, projectId);
            return SmsSenderConfigMapping.INSTANCE.toDTO(config);
        } else {
//            LambdaQueryWrapper<SmsSenderConfig> queryWrapper = new LambdaQueryWrapper<SmsSenderConfig>()
//                    .eq(SmsSenderConfig::getGroupId, groupId)
//                    .eq(SmsSenderConfig::getProjectId, projectId)
//                    .eq(SmsSenderConfig::getBizStatus, BizStatusEnum.NORMAL.getCode())
//                    .last("limit 1");
//
//            SmsSenderConfig config = mapper.selectOne(queryWrapper);
            SmsSenderConfig config = mapper.getSmsSenderConfig(groupId, projectId);
            return SmsSenderConfigMapping.INSTANCE.toDTO(config);
        }
    }
}
