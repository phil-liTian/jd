package com.jd.mallcoo.crm.job.kafka;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.crm.job.kafka.mongodbdata.mp.MongodbDataChangeBase;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.synccore.model.base.BaseMongoDataNoticeRequest;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.autoconfigure.condition.ConditionalOnExpression;
import org.springframework.kafka.annotation.KafkaListener;
import org.springframework.kafka.support.Acknowledgment;
import org.springframework.stereotype.Component;

import java.util.List;
import java.util.Optional;

/**
 * 接收 mongodb 数据变更通知
 * 新表监听接入方法：
 * 1. DataChange.Names中加入过滤字段Key= db_collection
 * 2. DataChange.notice中加入switch-case
 * 3. mc-crm-core中添加对应的监听service
 * 4. mc-crm-contract中添加对应的监听request
 * @ConditionalOnExpression("${job.activate}")：预发布环境不创建此bean
 * @author wangchongfei
 * @date 2021/7/20 15:46
 */
@ConditionalOnExpression("${job.activate}")
@Component
public class MongodbDataChangeNoticeMq {

    private static final Logger LOGGER = LoggerFactory.getLogger(MongodbDataChangeNoticeMq.class);

    @Autowired
    private List<MongodbDataChangeBase> dataChangeList;

    public static ObjectMapper objectMapper = new ObjectMapper();
    private static final String dateTimePattern = "yyyy-MM-dd HH:mm:ss";

    /**
     * mongodb 数据变更通知接收
     *
     * @param message
     * @param ack
     */
    @KafkaListener(id = "crm.mongodb.data.change.notice", topics ={"MONGO-STAND-SP_Mall","MONGO-USERCENTER-SP_UserCenter"})
    public void listen(String message, Acknowledgment ack) {

        LOGGER.info("listen fired! Message:"+message);

        BaseMongoDataNoticeRequest baseRequest = JsonUtil.parseObject(message, BaseMongoDataNoticeRequest.class);
        if (baseRequest == null) {
            ack.acknowledge();
            return;
        }

        //找到数据对应的处理类去处理，如果未找到，则直接返回成功
        Optional<MongodbDataChangeBase> dataChange = dataChangeList.stream().filter(x -> x.identity(baseRequest)).findFirst();
        if (!dataChange.isEmpty()) {
            boolean noticeResult = dataChange.get().notice(message);
            if (noticeResult) {
                ack.acknowledge();
                return;
            }
        }

        ack.acknowledge();
        return;
    }
}
