package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.open.model.mongo.open.entity.ApiReactionError;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import org.springframework.stereotype.Repository;

/**
 * @author zhangzhiheng19
 */
@Repository
public class ApiReactionErrorRepository extends OpenBaseMongoRepository<ApiReactionError, Long> {

    /**
    * 新增
    */
    public ApiReactionError addApiReactionError(ApiReactionError apiReactionError) {
        return insertAndReturn(apiReactionError);
    }

}
