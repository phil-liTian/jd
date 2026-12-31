package com.jd.mallcoo.tuan.task.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.task.core.client.dto.ExtConfig;
import com.jd.mallcoo.tuan.task.core.client.dto.OrderCollection;
import com.jd.mallcoo.tuan.task.core.client.dto.UserAuth;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Map;

/**
 * 消息发送记录
 */
@Data
public class SendMessageRequest {
    /**
     * 业务名称
     */
    @JsonProperty("Module")
    @Schema(description = "业务名称")
    private String module;

    /**
     * 时间名称
     */
    @JsonProperty("Event")
    @Schema(description = "时间名称")
    private String event;

    /**
     * 路由，特殊参数，如果要传值的时候请联系消息中心的开发人员
     */
    @JsonProperty("Route")
    @Schema(description = "路由，特殊参数，如果要传值的时候请联系消息中心的开发人员")
    private String route;

    /**
     * 商场名称
     */
    @JsonProperty("MallId")
    @Schema(description = "商场名称")
    private Long mallId;

    /**
     * 订单信息
     */
    @JsonProperty("Order")
    @Schema(description = "订单信息")
    private OrderCollection order;

    /**
     * 业务传递参数
     */
    @JsonProperty("Parameters")
    @Schema(description = "业务传递参数")
    private Map<String, String> parameters;

    /**
     * 用户信息
     */
    @JsonProperty("UserAuth")
    @Schema(description = "用户信息")
    private UserAuth userAuth;

    /**
     * 额外扩展配置信息
     */
    @JsonProperty("ExtConfig")
    @Schema(description = "额外扩展配置信息")
    private ExtConfig extConfig;
}
