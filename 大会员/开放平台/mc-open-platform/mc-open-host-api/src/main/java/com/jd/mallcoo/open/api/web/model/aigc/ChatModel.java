package com.jd.mallcoo.open.api.web.model.aigc;

import lombok.Data;
import java.util.List;

/**
 * 聊天模型
 */
@Data
public class ChatModel {

    /**
     * ID
     */
    private String id;

    /**
     * 是否结束
     */
    private Boolean finish;

    /**
     * 选择项列表
     */
    private List<Choice> choices;

    /**
     * 消息
     */
    private String msg;

    /**
     * 使用量
     */
    private Usage usage;

    /**
     * 订单ID
     */
    private Long orderID;
}
