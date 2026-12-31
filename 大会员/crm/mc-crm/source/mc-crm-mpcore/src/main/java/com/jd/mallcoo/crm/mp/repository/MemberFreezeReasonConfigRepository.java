package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.MemberFreezeReasonConfigMapper;
import com.jd.mallcoo.crm.pojo.MemberFreezeReasonConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-12-02
 */
@Repository
public class MemberFreezeReasonConfigRepository extends ServiceImpl<MemberFreezeReasonConfigMapper, MemberFreezeReasonConfig> {
    @Autowired
    private MemberFreezeReasonConfigMapper mapper;

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(MemberFreezeReasonConfig config) {
        return super.updateById(config);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(MemberFreezeReasonConfig config) {
        return super.save(config);
    }


    public MemberFreezeReasonConfig getByReason(Long projectId, String reason) {
        LambdaQueryWrapper<MemberFreezeReasonConfig> queryWrapper = new LambdaQueryWrapper<MemberFreezeReasonConfig>()
                .eq(MemberFreezeReasonConfig::getProjectId, projectId)
                .eq(MemberFreezeReasonConfig::getReason, reason)
                .ne(MemberFreezeReasonConfig::getBizStatus, BizStatusEnum.DELETED.getCode())
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public List<MemberFreezeReasonConfig> getList(Long projectId) {
        LambdaQueryWrapper<MemberFreezeReasonConfig> queryWrapper = new LambdaQueryWrapper<MemberFreezeReasonConfig>()
                .eq(MemberFreezeReasonConfig::getProjectId, projectId)
                .ne(MemberFreezeReasonConfig::getBizStatus, BizStatusEnum.DELETED.getCode())
                .orderByDesc(MemberFreezeReasonConfig::getCreateTime)
                .last("limit 200");
        return mapper.selectList(queryWrapper);
    }
}
