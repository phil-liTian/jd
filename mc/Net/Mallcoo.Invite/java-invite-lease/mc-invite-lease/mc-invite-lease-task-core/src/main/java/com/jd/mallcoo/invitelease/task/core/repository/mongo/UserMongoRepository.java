package com.jd.mallcoo.invitelease.task.core.repository.mongo;

import org.springframework.stereotype.Repository;
import com.jd.mallcoo.invitelease.pojo.mongo.User;

/**
 * @author mallcoo
 * @date 2022-05-12
 */
@Repository
public class UserMongoRepository extends UserBaseRepository<User, Long> {
}
