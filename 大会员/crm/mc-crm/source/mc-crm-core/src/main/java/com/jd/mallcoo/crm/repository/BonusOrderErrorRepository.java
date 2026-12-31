package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusOrderError;
import com.jd.mallcoo.crm.pojo.BonusOrderTask;
import com.jd.mallcoo.crm.repository.dao.BonusOrderErrorMapper;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

@Service
public class BonusOrderErrorRepository {
    @Resource
    private BonusOrderErrorMapper bonusOrderErrorMapper;

    public void insert(BonusOrderTask obj, String errorMessage, long memberPoolId) {
        BonusOrderError insertObj = new BonusOrderError();
        insertObj.setProjectId(obj.getProjectId());
        insertObj.setMemberPoolId(memberPoolId);
        insertObj.setMemberId(obj.getMemberId());
        insertObj.setMobile(obj.getMobile());
        insertObj.setCardNo(obj.getCardNo());
        insertObj.setBonusHistoryUserId(obj.getBonusHistoryUserId());
        insertObj.setCreateTime(LocalDateTime.now());
        insertObj.setUpdateTime(LocalDateTime.now());
        insertObj.setGroupId(obj.getGroupId());
        insertObj.setErrorMessage(errorMessage);// ("积分值为0");
        insertObj.setBizStatus(BizStatusEnum.NORMAL.getCode());
        insertObj.setBonusPoolId(obj.getBonusPoolId());
        insertObj.setUserId(obj.getUserId());
        insertObj.setRemark(obj.getBizDesc());
        insertObj.setUserProjectExpireBonus(new BigDecimal("0"));
        insertObj.setUserProjectSurplusBonus(new BigDecimal("0"));
        insertObj.setUserProduceBonus(new BigDecimal("0"));
        insertObj.setUserTotalBonus(obj.getUsableBonus());
        bonusOrderErrorMapper.insert(insertObj);

    }

    public void deleteManyAsync(long bonusPoolId, long userId) {
        LambdaQueryWrapper<BonusOrderError> queryWrapper = new QueryWrapper<BonusOrderError>().lambda();
        queryWrapper.eq(BonusOrderError::getBonusPoolId, bonusPoolId)
                .eq(BonusOrderError::getUserId, userId)
        //.eq(BonusOrderError::getMemberId, memberId)
        ;
        bonusOrderErrorMapper.delete(queryWrapper);
    }

    public void deleteListAsync(Long bonusPoolId, List<Long> userIds) {
        if (CollectionUtils.isEmpty(userIds)) {
            return;
        }
        LambdaQueryWrapper<BonusOrderError> queryWrapper = new QueryWrapper<BonusOrderError>().lambda();
        queryWrapper.eq(BonusOrderError::getBonusPoolId, bonusPoolId)
                .in(BonusOrderError::getUserId, userIds)
        //.eq(BonusOrderError::getMemberId, memberId)
        ;
        bonusOrderErrorMapper.delete(queryWrapper);
    }
}
