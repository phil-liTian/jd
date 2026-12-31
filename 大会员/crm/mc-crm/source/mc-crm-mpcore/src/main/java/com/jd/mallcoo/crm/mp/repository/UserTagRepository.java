package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.repository.dao.UserTagMapper;
import com.jd.mallcoo.crm.pojo.UserTag;
import org.springframework.stereotype.Repository;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-27
 */
@Repository
public class UserTagRepository extends ServiceImpl<UserTagMapper, UserTag> {
}
