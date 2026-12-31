package mc.jd.mallcoo.mp.core.repository.mongo;

import org.springframework.stereotype.Repository;
import mc.jd.mallcoo.pojo.mongo.User;

/**
 * @author mallcoo
 * @date 2022-05-12
 */
@Repository
public class UserMongoRepository extends UserBaseRepository<User, Long> {
}
