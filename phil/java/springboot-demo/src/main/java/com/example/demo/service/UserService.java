package com.example.demo.service;

import com.example.demo.entity.User;
import java.util.List;

public interface UserService {
    User create(User user);
    List<User> findAll();
    User findById(Long id);
    User update(User user);
    void deleteById(Long id);

    // 事务示例：批量创建用户，任一失败则全部回滚
    List<User> batchCreate(List<User> users);
}
