package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.metadata.IPage;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.pojo.UserInfoChangeHistory;
import com.jd.mallcoo.crm.repository.dao.UserInfoChangeHistoryMapper;
import org.springframework.stereotype.Repository;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.time.LocalDateTime;

/**
 * 会员积分变更历史
 */
@Repository
public class UserInfoChangeHistoryRepository extends ServiceImpl<UserInfoChangeHistoryMapper, UserInfoChangeHistory> {

    @Resource
    private UserInfoChangeHistoryMapper mapper;

    public boolean insert(UserInfoChangeHistory model) {
        return mapper.insert(model) == 1;
    }

    public IPage<UserInfoChangeHistory> selectHistoryList(Long userId, LocalDateTime createTimeStart, LocalDateTime createTimeEnd,Integer modifySource, Integer pageIndex, Integer pageSize) {
        Page<UserInfoChangeHistory> page = new Page<>(pageIndex, pageSize);
        LambdaQueryWrapper<UserInfoChangeHistory> lambdaQueryWrapper = new QueryWrapper<UserInfoChangeHistory>().lambda()
                .eq(UserInfoChangeHistory::getUserId, userId)
                .eq(UserInfoChangeHistory::getBizStatus, BizStatusEnum.NORMAL.getCode());

        if (createTimeStart != null) {
            lambdaQueryWrapper.ge(UserInfoChangeHistory::getCreateTime, createTimeStart);
        }
        if (createTimeEnd != null) {
            lambdaQueryWrapper.le(UserInfoChangeHistory::getCreateTime, createTimeEnd);
        }
        if(modifySource!=null && modifySource>0)
        {
            lambdaQueryWrapper.eq(UserInfoChangeHistory::getModifySource, modifySource);
        }

        lambdaQueryWrapper.orderByDesc(UserInfoChangeHistory::getCreateTime);

        return mapper.selectPage(page, lambdaQueryWrapper);
    }

    /**
     * 获取总数量
     * @param userId
     * @param createTimeStart
     * @param createTimeEnd
     * @param modifySource
     * @return
     */
    public Integer getHistoryCount(Long userId, LocalDateTime createTimeStart, LocalDateTime createTimeEnd,Integer modifySource) {

        LambdaQueryWrapper<UserInfoChangeHistory> lambdaQueryWrapper = new QueryWrapper<UserInfoChangeHistory>().lambda()
                .eq(UserInfoChangeHistory::getUserId, userId)
                .eq(UserInfoChangeHistory::getBizStatus, BizStatusEnum.NORMAL.getCode());

        if (createTimeStart != null) {
            lambdaQueryWrapper.ge(UserInfoChangeHistory::getCreateTime, createTimeStart);
        }
        if (createTimeEnd != null) {
            lambdaQueryWrapper.le(UserInfoChangeHistory::getCreateTime, createTimeEnd);
        }
        if(modifySource!=null && modifySource>0)
        {
            lambdaQueryWrapper.le(UserInfoChangeHistory::getModifySource, modifySource);
        }

        lambdaQueryWrapper.orderByDesc(UserInfoChangeHistory::getCreateTime);

        return mapper.selectCount(lambdaQueryWrapper);
    }


}
