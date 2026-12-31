package com.jd.mallcoo.mp.mp.core.business.mq;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.mp.core.repository.mongo.bzlog.BzLogRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.BasicDataRepo;
import com.jd.mallcoo.mp.mp.core.util.BsonDocumentHelper;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;
import com.jd.mallcoo.mp.pojo.entity.BzLog;
import jakarta.annotation.Resource;
import org.bson.BsonDocument;
import org.bson.BsonValue;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.rabbit.annotation.Exchange;
import org.springframework.amqp.rabbit.annotation.Queue;
import org.springframework.amqp.rabbit.annotation.QueueBinding;
import org.springframework.amqp.rabbit.annotation.RabbitListener;
import org.springframework.stereotype.Component;

import java.time.Instant;
import java.time.LocalDateTime;
import java.time.ZoneId;

/**
 * 业务日志 RabbitMQ 消费者
 * 对应 .NET: Mallcoo.BzLog.MP.Service.BzLogMQService
 * <p>
 * 订阅队列 Mallcoo.BzLog（交换机 BzLog.Notify，路由键 BzLog.RouteKey），
 * 接收业务日志 JSON 消息，解析格式化后入库。
 * 异常不阻断主流程（try-catch + 日志记录）。
 *
 * @author mallcoo
 */
@Component
public class BzLogMQService {

    private static final Logger logger = LoggerFactory.getLogger(BzLogMQService.class);

    /** 队列名 */
    private static final String queueName = "Mallcoo.BzLog";

    /** 路由键 */
    private static final String routeKey = "BzLog.RouteKey";

    /** 交换机 */
    private static final String exchange = "BzLog.Notify";


    @Resource
    private BzLogRepository bzLogRepository;

    @Resource
    private BasicDataRepo basicDataRepo;

    /**
     * 处理业务日志消息
     * 对应 .NET: BzLogMQService.InsertBzLog + FormatBzLog
     * <p>
     * 反序列化 JSON → 查 BasicData 获取 bzTypeName/dllPath → 解析 BsonDoc 提取
     * operatorId/operator/mallId/mallName/operateTime → 格式化 jsonDoc → 入库。
     *
     * @param message 日志 JSON 字符串
     */
    @RabbitListener(bindings = @QueueBinding(
            value = @Queue(value = queueName, durable = "true"),
            exchange = @Exchange(value = exchange),
            key = routeKey
    ))
    public void handleBzLog(String message) {
        try {
            if (message == null || message.trim().isEmpty()) {
                return;
            }
            BzLog bzLog = JsonUtil.string2Obj(message, BzLog.class);
            if (bzLog == null || bzLog.getJsonDoc() == null || bzLog.getJsonDoc().trim().isEmpty()) {
                return;
            }
            boolean formatted = formatBzLog(bzLog);
            if (formatted) {
                bzLogRepository.insert(bzLog);
                logger.debug("业务日志入库成功, id={}", bzLog.getId());
            }
        } catch (Exception e) {
            logger.error("处理业务日志消息失败", e);
        }
    }

    /**
     * 解析格式化业务日志
     * 对应 .NET: BzLogMQService.FormatBzLog
     * <p>
     * 1. 查 BasicData 获取 bzTypeName 和 dllPath
     * 2. 反序列化 JsonDoc 为 BsonDocument，递归格式化
     * 3. 从 BsonDoc 提取 operatorId/operator/mallId/mallName/operateTime
     *
     * @param bzLog 业务日志
     * @return 是否格式化成功
     */
    private boolean formatBzLog(BzLog bzLog) {
        if (bzLog == null || bzLog.getJsonDoc() == null || bzLog.getJsonDoc().trim().isEmpty()) {
            return false;
        }
        try {
            // 查 BasicData 获取业务类型名称和 DLL 路径
            if (bzLog.getBzTypeId() != null) {
                BasicData basicData = basicDataRepo.getBasicData(String.valueOf(bzLog.getBzTypeId()));
                if (basicData != null) {
                    bzLog.setBzTypeName(basicData.getName());
                    bzLog.setDllPath(basicData.getDesc());
                }
            }

            // 反序列化 JsonDoc 为 BsonDocument
            BsonDocument bsonDoc = BsonDocument.parse(bzLog.getJsonDoc());

            // 保留原始 JSON 作为 Content（用于切换视图与对比展示）
            // jsonDoc 随后会被格式化为 Mongo shell 风格字符串，二者因此产生差异
            bzLog.setContent(bsonDoc.toJson());

            // 递归格式化 BsonDocument（Mongo shell 风格）
            BsonDocument formattedDoc = BsonDocument.parse(bsonDoc.toJson());
            BsonDocumentHelper.convertBsonDocument(formattedDoc);
            bzLog.setJsonDoc(formattedDoc.toJson());

            // 从 BsonDoc 提取操作人、商场、操作时间等字段
            extractFieldsFromBsonDoc(bzLog, bsonDoc);

            return true;
        } catch (Exception e) {
            logger.error("格式化业务日志失败", e);
            return false;
        }
    }

    /**
     * 从 BsonDocument 提取字段
     * 对应 .NET: BzLogMQService.FormatBzLog 中的 TryGetValue 逻辑
     * <p>
     * 优先级：UpdateID > UpdatorID（operatorId），UpdateName > Updator（operator）
     *
     * @param bzLog    业务日志
     * @param bsonDoc  BsonDocument
     */
    private void extractFieldsFromBsonDoc(BzLog bzLog, BsonDocument bsonDoc) {
        // 操作人ID：优先 UpdateID，其次 UpdatorID
        BsonValue updateId = bsonDoc.get("UpdateID");
        BsonValue updatorId = bsonDoc.get("UpdatorID");
        if (updateId != null && updateId.isInt64()) {
            bzLog.setOperatorId(updateId.asInt64().getValue());
        } else if (updatorId != null && updatorId.isInt64()) {
            bzLog.setOperatorId(updatorId.asInt64().getValue());
        }

        // 操作人账号：优先 UpdateName，其次 Updator
        BsonValue updateName = bsonDoc.get("UpdateName");
        BsonValue updator = bsonDoc.get("Updator");
        if (updateName != null && updateName.isString()) {
            bzLog.setOperator(updateName.asString().getValue());
        } else if (updator != null && updator.isString()) {
            bzLog.setOperator(updator.asString().getValue());
        }

        // 操作时间
        BsonValue updateTime = bsonDoc.get("UpdateTime");
        if (updateTime != null && updateTime.isDateTime()) {
            Instant instant = Instant.ofEpochMilli(updateTime.asDateTime().getValue());
            bzLog.setOperateTime(LocalDateTime.ofInstant(instant, ZoneId.systemDefault()));
        }

        // 商场ID：优先 MallID，其次 MallId
        BsonValue mallIdValue = bsonDoc.get("MallID");
        BsonValue mallIdAlt = bsonDoc.get("MallId");
        if (mallIdValue != null && mallIdValue.isInt64()) {
            bzLog.setMallId(mallIdValue.asInt64().getValue());
        } else if (mallIdAlt != null && mallIdAlt.isInt64()) {
            bzLog.setMallId(mallIdAlt.asInt64().getValue());
        }

        // 商场名
        BsonValue mallName = bsonDoc.get("MallName");
        if (mallName != null && mallName.isString()) {
            bzLog.setMallName(mallName.asString().getValue());
        }
    }
}
