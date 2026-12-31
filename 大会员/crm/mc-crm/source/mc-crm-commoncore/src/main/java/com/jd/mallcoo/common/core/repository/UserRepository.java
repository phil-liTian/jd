package com.jd.mallcoo.common.core.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.common.core.repository.dao.UserMapper;
import com.jd.mallcoo.crm.pojo.User;
import org.springframework.stereotype.Repository;

/**
 * @author yuanchengman
 * @date 2023-02-21
 */
@Repository("userRepositorySecond")
public class UserRepository extends ServiceImpl<UserMapper, User> {
}
