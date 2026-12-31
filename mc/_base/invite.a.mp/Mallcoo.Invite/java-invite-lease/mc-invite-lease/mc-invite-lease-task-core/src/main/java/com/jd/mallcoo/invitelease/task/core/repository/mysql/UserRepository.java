package com.jd.mallcoo.invitelease.task.core.repository.mysql;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.LambdaUpdateWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;
import com.jd.mallcoo.invitelease.common.enums.BizStatusEnum;
import com.jd.mallcoo.invitelease.pojo.mysql.entity.User;
import com.jd.mallcoo.invitelease.task.core.repository.mysql.mapper.UserMapper;

/**
 * 仓储
 *
 * @author mallcoo
 */
@Repository
public class UserRepository extends ServiceImpl<UserMapper, User> {
    @Autowired
    private UserMapper mapper;

    public User getByName(String name) {
        LambdaQueryWrapper<User> queryWrapper = new LambdaQueryWrapper<User>()
                .eq(User::getName, name)
                .eq(User::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public void updateByName(String name, Integer gender) {
        LambdaUpdateWrapper<User> updateWrapper = new LambdaUpdateWrapper<User>()
                .eq(User::getName, name)
                .set(User::getGender, gender);

        mapper.update(null, updateWrapper);
    }
}
