package com.jd.mallcoo.custom.taskcore.repository.mysql;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.LambdaUpdateWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;
import com.jd.mallcoo.custom.common.enums.BizStatusEnum;
import com.jd.mallcoo.custom.pojo.mysql.entity.User;
import com.jd.mallcoo.custom.taskcore.repository.mysql.mapper.UserMapper;

/**
 * 仓储
 *
 * @author mallcoo
 */
@Repository
public class UserRepository extends ServiceImpl<UserMapper, User> {
    @Autowired
    private UserMapper mapper;

    public User getByName(String studentName) {
        LambdaQueryWrapper<User> queryWrapper = new LambdaQueryWrapper<User>()
                .eq(User::getName, studentName)
                .eq(User::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public void updateByName(String studentName, Integer gender) {
        LambdaUpdateWrapper<User> updateWrapper = new LambdaUpdateWrapper<User>()
                .eq(User::getName, studentName)
                .set(User::getGender, gender);

        mapper.update(null, updateWrapper);
    }
}
