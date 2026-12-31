package com.jd.mallcoo.sms.center.api.core.repository.mongo;

import org.springframework.stereotype.Repository;
import com.jd.mallcoo.sms.center.pojo.mongo.User;

/**
 * @author mallcoo
 * @date 2022-05-12
 */
@Repository
public class UserMongoRepository extends UserBaseRepository<User, Long> {
}
