package com.jd.mallcoo.invitelease.task.core.service;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import com.jd.mallcoo.invitelease.pojo.mysql.entity.User;
import com.jd.mallcoo.invitelease.task.core.repository.mysql.UserRepository;

/**
 * 用户service
 *
 * @author mallcoo
 */
@Service
public class UserService {

    @Autowired
    private UserRepository userRepository;

    public User getUser(String name){
        return userRepository.getByName(name);
    }
}
