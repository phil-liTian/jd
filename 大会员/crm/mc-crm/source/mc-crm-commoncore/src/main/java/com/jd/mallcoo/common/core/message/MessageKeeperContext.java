package com.jd.mallcoo.common.core.message;

import com.jd.mallcoo.common.core.message.keeper.MessageKeeper;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.model.BaseMsg;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 消息执行器上下文
 *
 * @author yuanchengman
 * @date 2021-07-23
 */
@Component
public class MessageKeeperContext {
    @Autowired
    private List<MessageKeeper<? extends BaseMsg>> keepers;

    /**
     * 获取通知持有者。
     *
     * @param messageType 消息类型枚举
     * @return
     */
    public MessageKeeper<BaseMsg> getKeeper(MessageTypeEnum messageType) {
        for (MessageKeeper<? extends BaseMsg> keeper : keepers) {
            if (keeper.getMessageType().equals(messageType)) {
                //noinspection unchecked
                return (MessageKeeper<BaseMsg>) keeper;
            }
        }

        throw new RuntimeException("message keeper was not found in beans.");
    }
}
