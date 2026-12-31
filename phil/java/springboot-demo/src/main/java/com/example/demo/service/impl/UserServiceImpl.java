package com.example.demo.service.impl;

import com.example.demo.entity.User;
import com.example.demo.mapper.UserMapper;
import com.example.demo.service.UserService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.util.List;

@Service
public class UserServiceImpl implements UserService {

    @Autowired
    private UserMapper userMapper;

    @Override
    public User create(User user) {
        userMapper.insert(user);
        return user;
    }

    @Override
    public List<User> findAll() {
        return userMapper.findAll();
    }

    @Override
    public User findById(Long id) {
        return userMapper.findById(id)
            .orElseThrow(() -> new RuntimeException("用户不存在，id: " + id));
    }

    @Override
    public User update(User user) {
        findById(user.getId());
        userMapper.update(user);
        return findById(user.getId());
    }

    @Override
    public void deleteById(Long id) {
        findById(id);
        userMapper.deleteById(id);
    }

    /**
     * 批量创建用户（事务示例）。
     *
     * 核心要点：
     * 1. @Transactional 默认传播级别为 REQUIRED：有事务则加入，没有则新建。
     * 2. 默认只回滚 RuntimeException / Error；受检异常不回滚。
     *    如需对受检异常也回滚，用 rollbackFor = Exception.class。
     * 3. Spring 事务通过 AOP 代理实现，同类内部直接调用（this.xxx()）
     *    不走代理，事务不会生效——所以事务方法必须从外部调用。
     *
     * 运行效果演示：
     * - 正常传入：所有用户均插入成功，统一提交。
     * - username 为 "error" 时：抛出 RuntimeException，
     *   已插入的行全部回滚，数据库里不会留下任何脏数据。
     */
    @Override
    @Transactional(rollbackFor = Exception.class)
    public List<User> batchCreate(List<User> users) {
        for (User user : users) {
            if ("error".equals(user.getUsername())) {
                // 模拟业务异常：触发整个事务回滚
                throw new RuntimeException("用户名非法，事务回滚: " + user.getUsername());
            }
            userMapper.insert(user);
        }
        return users;
    }
}
