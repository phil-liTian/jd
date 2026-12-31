package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.repository.dao.UserLogoutHistoryMapper;
import com.jd.mallcoo.crm.mp.repository.dao.UserTagMapper;
import com.jd.mallcoo.crm.pojo.UserActive;
import com.jd.mallcoo.crm.pojo.UserLogoutHistory;
import com.jd.mallcoo.crm.pojo.UserTag;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-27
 */
@Repository
public class UserLogoutHistoryRepository extends ServiceImpl<UserLogoutHistoryMapper, UserLogoutHistory> {

    public List<UserLogoutHistory> getListByMobile(Long groupId, String mobile) {
        LambdaQueryWrapper<UserLogoutHistory> queryWrapper = new LambdaQueryWrapper<UserLogoutHistory>()
                .eq(UserLogoutHistory::getGroupId, groupId)
                .eq(UserLogoutHistory::getMobile, mobile)
                .eq(UserLogoutHistory::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return super.list(queryWrapper);
    }
}
