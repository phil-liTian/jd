package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.config.AppConfig;
import com.jd.mallcoo.common.core.message.MessageConfig;
import com.jd.mallcoo.common.core.repository.ApiInvokeTaskRepository;
import com.jd.mallcoo.common.core.repository.UserRepository;
import com.jd.mallcoo.crm.enums.CommonEnum;
import com.jd.mallcoo.crm.enums.MessageSendTypeEnum;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.BaseApiMsg;
import com.jd.mallcoo.crm.message.model.BaseMsg;
import com.jd.mallcoo.crm.message.mq.BaseMqMsg;
import com.jd.mallcoo.crm.pojo.ApiInvokeTask;
import com.jd.mallcoo.crm.pojo.User;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.springframework.aop.framework.AopContext;
import org.springframework.beans.factory.annotation.Autowired;

import javax.validation.constraints.NotNull;
import java.text.MessageFormat;

/**
 * 抽象消息保存器。
 *
 * @param <TBaseMsg>    事件标准Model
 * @param <TBaseMqMsg>  事件MQModel
 * @param <TBaseApiMsg> 事件APIModel
 * @author yuanchengman
 */
public abstract class AbstractMessageKeeper<TBaseMsg extends BaseMsg, TBaseMqMsg extends BaseMqMsg, TBaseApiMsg extends BaseApiMsg>
        implements MessageKeeper<TBaseMsg> {

    @Autowired
    private AppConfig appConfig;

    @Autowired
    private MessageConfig messageConfig;

    @Autowired
    private ApiInvokeTaskRepository apiInvokeTaskRepository;

    @Autowired
    protected UserRepository userRepository;

    /**
     * Model转换，标准model转换成MQ model
     *
     * @param msg
     */
    protected abstract TBaseMqMsg toMqMsg(TBaseMsg msg);

    /**
     * Model转换，标准model转换成API model；若需要UTF-8中文转码的，则重写时需要实现。
     *
     * @param msg
     */
    protected abstract TBaseApiMsg toApiMsg(TBaseMsg msg);

    @Override
    public boolean save(@NotNull TBaseMsg msg) {
        ApiInvokeTask task = buildTask(msg, this.getMessageType());
        return apiInvokeTaskRepository.save(task);
    }

    private ApiInvokeTask buildTask(TBaseMsg msg, MessageTypeEnum messageTypeEnum) {
        ApiInvokeTask task = new ApiInvokeTask();

        // 非Saas部署 或 短信消息，走接口。
        if (!appConfig.isCloudDeploy() || MessageTypeEnum.SMS_BIZ_MSG.equals(messageTypeEnum)) {
            task.setCallType(MessageSendTypeEnum.API.getCode());
            task.setApiUrl(messageConfig.getApiUrl(messageTypeEnum.getCode()));
        } else {
            task.setCallType(MessageSendTypeEnum.MQ.getCode());
            String exchangeName = messageConfig.getRabbitMqExchangeName().get(messageTypeEnum.getCode());
            String routingKey = messageConfig.getRabbitMqRoutingKey().get(messageTypeEnum.getCode());
            task.setRabbitMqConfig(MessageFormat.format("{0},{1}", exchangeName, routingKey));
        }

        task.setGroupId(msg.getGroupId());
        task.setProjectId(msg.getProjectId());
        Integer retryCount = messageConfig.getApiRetryCount(messageTypeEnum.getCode());
        task.setRetryTime(retryCount);
        task.setMaxRetryTime(retryCount);
        task.setRequestType(messageTypeEnum.getCode());
        task.setCallRequest(buildCallRequest(msg, task.getCallType()));

        return task;
    }

    private String buildCallRequest(TBaseMsg msg, Integer callType) {
        MessageSendTypeEnum messageSendTypeEnum = CommonEnum.getEnum(callType, MessageSendTypeEnum.class);
        AbstractMessageKeeper<TBaseMsg, TBaseMqMsg, TBaseApiMsg> keeper = this;
        //尝试从Spring Aop Context中获取当前增加过的实例，以便于它调用的方法可以被AOP增加（目前增强功能是：中文UTF8转码）
        try {
            Object proxy = AopContext.currentProxy();
            if (proxy instanceof AbstractMessageKeeper) {
                //noinspection unchecked
                keeper = (AbstractMessageKeeper<TBaseMsg, TBaseMqMsg, TBaseApiMsg>) proxy;
            }
        } catch (IllegalStateException e) {
            //Cannot find current proxy
        }

        //调用实际的MessageKeeper msg转换方法来获取正确的callRequest
        switch (messageSendTypeEnum) {
            case API:
                return JsonUtil.serialize(keeper.toApiMsg(msg));
            case MQ:
                return JsonUtil.serialize(keeper.toMqMsg(msg));
            default:
                //前面已经做过枚举转换，所以这种情况不会出现。
                return null;
        }
    }

    protected String getUserRefId(Long userId) {
        if (userId == null) {
            return null;
        }
        User user = userRepository.getById(userId);
        if (user != null) {
            return user.getRefId();
        }

        return null;
    }
}
