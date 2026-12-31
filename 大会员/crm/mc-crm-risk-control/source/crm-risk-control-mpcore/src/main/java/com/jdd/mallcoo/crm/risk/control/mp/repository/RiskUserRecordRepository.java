package com.jdd.mallcoo.crm.risk.control.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.LambdaUpdateWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserAuditHistory;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import com.jdd.mallcoo.crm.risk.control.enums.BizStatusEnum;
import com.jdd.mallcoo.crm.risk.control.enums.ProcessStatusEnum;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskUserRecordPageParam;
import com.jdd.mallcoo.crm.risk.control.mp.repository.dao.RiskUserRecordMapper;
import com.jdd.mallcoo.risk.control.common.autofill.Autofill;
import com.jdd.mallcoo.risk.control.common.autofill.AutofillTypeEnum;
import com.jdd.mallcoo.risk.control.common.constant.BizConstant;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Repository
public class RiskUserRecordRepository extends ServiceImpl<RiskUserRecordMapper, RiskUserRecord> {


    @Value("${crm.version}")
    private String crmVersion;

    @Autowired
    private RiskUserRecordMapper mapper;

    @Autofill
    public boolean insert(@NotNull RiskUserRecord entity) {
        return super.save(entity);
    }

    @Autofill(type = AutofillTypeEnum.UPDATE)
    @Override
    public boolean updateById(@NotNull RiskUserRecord item) {
        if (item.getProjectId() == null) {
            item.setProjectId(0L);
        }
        if (item.getUserId() == null) {
            item.setUserId(0L);
        }
        //return super.updateById(entity);
        LambdaUpdateWrapper<RiskUserRecord> updateWrapper = new LambdaUpdateWrapper<RiskUserRecord>()
                .eq(RiskUserRecord::getId, item.getId());
        updateWrapper
                .set(RiskUserRecord::getRuleIds, item.getRuleIds())
                .set(RiskUserRecord::getStartTime, item.getStartTime())
                .set(RiskUserRecord::getEndTime, item.getEndTime())
                .set(RiskUserRecord::getGroupId, item.getGroupId())
                .set(RiskUserRecord::getProjectId, item.getProjectId())
                .set(RiskUserRecord::getUserId, item.getUserId())
                .set(RiskUserRecord::getMobile, item.getMobile())
                .set(RiskUserRecord::getBlackWhite, item.getBlackWhite())
                .set(RiskUserRecord::getMarkId, item.getMarkId())
                .set(RiskUserRecord::getMarker, item.getMarker())
                .set(RiskUserRecord::getMarkTime, item.getMarkTime())
                .set(RiskUserRecord::getCreaterId, item.getCreaterId())
                .set(RiskUserRecord::getCreater, item.getCreater())
                .set(RiskUserRecord::getCreateTime, item.getCreateTime())
                .set(RiskUserRecord::getUpdaterId, item.getUpdaterId())
                .set(RiskUserRecord::getUpdater, item.getUpdater())
                .set(RiskUserRecord::getUpdateTime, item.getUpdateTime())
                .set(RiskUserRecord::getBizStatus, item.getBizStatus());
        mapper.update(null, updateWrapper);
        return true;
    }

    public boolean updateRemoveBlackWhite(Long groupId, Long projectId, List<Long> userIds, List<String> mobiles, String updater, Long updaterId) {
        if (projectId == null) {
            projectId = 0L;
        }
        if (CollectionUtils.isEmpty(userIds) && CollectionUtils.isEmpty(mobiles)) {
            return true;
        }
        //return super.updateById(entity);
        LambdaUpdateWrapper<RiskUserRecord> updateWrapper = new LambdaUpdateWrapper<RiskUserRecord>()
                .eq(RiskUserRecord::getGroupId, groupId);
        if (projectId.longValue() > 0) {
            updateWrapper.eq(RiskUserRecord::getProjectId, projectId);
        }

        if (!CollectionUtils.isEmpty(userIds) && !CollectionUtils.isEmpty(mobiles)) {
            updateWrapper.and(t -> t.in(RiskUserRecord::getUserId, userIds).or().in(RiskUserRecord::getMobile, mobiles));
        } else if (!CollectionUtils.isEmpty(userIds)) {
            updateWrapper.in(RiskUserRecord::getUserId, userIds);
        } else if (!CollectionUtils.isEmpty(mobiles)) {
            updateWrapper.in(RiskUserRecord::getMobile, mobiles);
        }

        updateWrapper.set(RiskUserRecord::getBlackWhite, 0)
                .set(RiskUserRecord::getMarkId, updaterId)
                .set(RiskUserRecord::getMarker, updater)
                .set(RiskUserRecord::getMarkTime, LocalDateTime.now())
                .set(RiskUserRecord::getUpdaterId, updaterId)
                .set(RiskUserRecord::getUpdater, updater)
                .set(RiskUserRecord::getUpdateTime, LocalDateTime.now());
        mapper.update(null, updateWrapper);
        return true;
    }

    public List<RiskUserRecord> getRiskUserRecordByIds(List<Long> userIds, List<String> mobiles, Long groupId) {
        LambdaQueryWrapper<RiskUserRecord> queryWrapper = new QueryWrapper<RiskUserRecord>().lambda();
        queryWrapper.eq(RiskUserRecord::getGroupId, groupId)
                .ne(RiskUserRecord::getBizStatus, BizStatusEnum.DELETED.getCode());
        if (!CollectionUtils.isEmpty(userIds) && !CollectionUtils.isEmpty(mobiles)) {
            queryWrapper.and(t -> t.in(RiskUserRecord::getUserId, userIds).or().in(RiskUserRecord::getMobile, mobiles));
        } else if (!CollectionUtils.isEmpty(userIds)) {
            queryWrapper.in(RiskUserRecord::getUserId, userIds);
        } else if (!CollectionUtils.isEmpty(mobiles)) {
            queryWrapper.in(RiskUserRecord::getMobile, mobiles);
        } else {
            return new ArrayList<>();
        }

        List<RiskUserRecord> users = mapper.selectList(queryWrapper);
        return users;
    }

    public long countData(RiskUserRecordPageParam param) {
        if (crmVersion.equals(BizConstant.CRM_V3)) {
            return mapper.countData(param);
        }
        return mapper.countDataV2(param);
    }

    public List<RiskUserRecord> listData(RiskUserRecordPageParam param) {
        if (crmVersion.equals(BizConstant.CRM_V3)) {
            return mapper.listData(param);
        }
        return mapper.listDataV2(param);
    }

    public RiskUserRecord getByUserId(Long groupId, Long userId) {
        return mapper.selectByGroupIdUserId(groupId, userId);
    }

    public void updateByIds(List<RiskUserRecord> list) {
        if (CollectionUtils.isEmpty(list)) {
            return;
        }
        for (var item : list) {
            //super.updateById(item);
            LambdaUpdateWrapper<RiskUserRecord> updateWrapper = new LambdaUpdateWrapper<RiskUserRecord>()
                    .eq(RiskUserRecord::getId, item.getId());
            updateWrapper
                    .set(RiskUserRecord::getRuleIds, item.getRuleIds())
                    .set(RiskUserRecord::getStartTime, item.getStartTime())
                    .set(RiskUserRecord::getEndTime, item.getEndTime())
                    .set(RiskUserRecord::getGroupId, item.getGroupId())
                    .set(RiskUserRecord::getProjectId, item.getProjectId())
                    .set(RiskUserRecord::getUserId, item.getUserId())
                    .set(RiskUserRecord::getMobile, item.getMobile())
                    .set(RiskUserRecord::getBlackWhite, item.getBlackWhite())
                    .set(RiskUserRecord::getMarkId, item.getMarkId())
                    .set(RiskUserRecord::getMarker, item.getMarker())
                    .set(RiskUserRecord::getMarkTime, item.getMarkTime())
                    .set(RiskUserRecord::getCreaterId, item.getCreaterId())
                    .set(RiskUserRecord::getCreater, item.getCreater())
                    .set(RiskUserRecord::getCreateTime, item.getCreateTime())
                    .set(RiskUserRecord::getUpdaterId, item.getUpdaterId())
                    .set(RiskUserRecord::getUpdater, item.getUpdater())
                    .set(RiskUserRecord::getUpdateTime, item.getUpdateTime())
                    .set(RiskUserRecord::getBizStatus, item.getBizStatus());
            mapper.update(null, updateWrapper);
        }
    }

    public RiskUserRecord getByMobile(Long groupId, String mobile) {
        return mapper.selectByGroupIdMobile(groupId, mobile);
    }
}
