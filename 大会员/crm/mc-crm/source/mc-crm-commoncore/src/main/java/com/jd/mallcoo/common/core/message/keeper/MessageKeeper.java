package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.model.BaseMsg;
import org.springframework.validation.annotation.Validated;

import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2021-07-22
 */
@Validated
public interface MessageKeeper<TBaseMsg extends BaseMsg> {
    /**
     * 保存消息。
     *
     * @param msg 具体消息
     * @return
     */
    boolean save(@NotNull TBaseMsg msg);

    MessageTypeEnum getMessageType();
}
