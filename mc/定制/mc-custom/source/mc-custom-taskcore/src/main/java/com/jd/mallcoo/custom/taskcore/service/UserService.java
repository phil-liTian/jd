package com.jd.mallcoo.custom.taskcore.service;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import com.jd.mallcoo.custom.taskcore.repository.mysql.UserRepository;

/**
 * 用户service
 *
 * @author mallcoo
 */
@Service
public class UserService {

    @Autowired
    private UserRepository userRepository;

}
