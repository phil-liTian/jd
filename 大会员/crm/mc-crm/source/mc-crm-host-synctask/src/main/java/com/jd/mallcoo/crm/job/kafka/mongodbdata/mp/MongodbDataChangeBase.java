package com.jd.mallcoo.crm.job.kafka.mongodbdata.mp;

import com.jd.mallcoo.synccore.model.base.BaseMongoDataNoticeRequest;
import org.springframework.stereotype.Component;

/**
 * mongodb - sp_Mall数据变更处理接口
 *
 * @author wangchongfei
 * @date 2021/7/20 16:25
 */
@Component
public interface MongodbDataChangeBase {

    /**
     * 身份标识
     *
     * @param baseRequest
     * @return
     */
    boolean identity(BaseMongoDataNoticeRequest baseRequest);

    /**
     * 数据通知
     *
     * @param message
     * @return
     */
    boolean notice(String message);
}
