package com.jd.mallcoo.mp.task.core.repository.mongo;

import org.springframework.stereotype.Repository;
import com.jd.mallcoo.mp.pojo.entity.User;

/**
 * @author mallcoo
 * @date 2022-05-12
 */
@Repository
public class UserMongoRepository extends UserBaseRepository<User, Long> {
}
