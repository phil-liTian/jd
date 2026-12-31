package com.jd.mallcoo.common.core.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.User;
import org.springframework.stereotype.Component;

/**
 * @author yuanchengman
 * @date 2023-02-21
 */
@Component("userMapperSecond")
public interface UserMapper extends BaseMapper<User> {
}
