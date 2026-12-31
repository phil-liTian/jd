package com.jd.mallcoo.crm.mp.repository;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.collection.ListUtil;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.UserDataWrapper;
import com.jd.mallcoo.crm.mp.domain.UserWrapperPageParam;
import com.jd.mallcoo.crm.mp.repository.dao.UserMapper;
import com.jd.mallcoo.crm.pojo.User;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-15
 */
@Repository
public class UserRepository {

    @Resource
    private UserMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public int updateById(User user) {
        return mapper.updateById(user);
    }

    public User selectById(Long id) {
        return mapper.selectById(id);
    }

    public User selectUserByMobile(String mobile) {
        return mapper.selectUserByMobile(mobile);
    }

    public User selectUserByMobile(Long groupId, String mobile) {
        LambdaQueryWrapper<User> queryWrapper = new LambdaQueryWrapper<User>();
        queryWrapper.eq(User::getGroupId, groupId)
                .eq(User::getMobile, mobile)
                .in(User::getBizStatus, ListUtil.of(BizStatusEnum.NORMAL.getCode(), BizStatusEnum.FREEZED.getCode()))
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public User selectNotDeleteUserById(Long userId) {
        LambdaQueryWrapper<User> queryWrapper = new LambdaQueryWrapper<User>();
        queryWrapper.eq(User::getId, userId)
                .in(User::getBizStatus, ListUtil.of(BizStatusEnum.NORMAL.getCode(), BizStatusEnum.FREEZED.getCode()))
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public long countWrapperUsers(UserWrapperPageParam param) {
        return mapper.countWrapperUsers(param);
    }

    public List<UserDataWrapper> selectWrapperUsers(UserWrapperPageParam param) {
        return mapper.selectWrapperUsers(param);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public void insertUser(User user) {
        mapper.insert(user);
    }

    public List<User> selectByIds(List<Long> userIds) {
        if (CollUtil.isEmpty(userIds)) {
            return new ArrayList<>();
        }

        LambdaQueryWrapper<User> queryWrapper = new LambdaQueryWrapper<>();
        queryWrapper.in(User::getId, userIds);
        return mapper.selectList(queryWrapper);
    }

    public User getUserByRefId(Long groupId, String refId) {
        LambdaQueryWrapper<User> query = new LambdaQueryWrapper<User>()
                .eq(User::getGroupId, groupId)
                .eq(User::getRefId, refId)
                .ne(User::getBizStatus, BizStatusEnum.DELETED.getCode())
                .last("limit 1");

        return mapper.selectOne(query);
    }
}
