package com.jd.mallcoo.mp.common.client.message.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.Map;

@Schema(description = "消息发送记录")
public class SendMessageRequest {

    @JsonProperty("Module")
    @Schema(description = "业务名称")
    private String module;

    @JsonProperty("Event")
    @Schema(description = "时间名称")
    private String event;

    @JsonProperty("Route")
    @Schema(description = "路由，特殊参数，如果要传值的时候请联系消息中心的开发人员")
    private String route;

    @JsonProperty("MallId")
    @Schema(description = "商场名称")
    private Long mallId;

    @JsonProperty("Order")
    @Schema(description = "订单信息")
    private OrderCollection order;

    @JsonProperty("Parameters")
    @Schema(description = "业务传递参数")
    private Map<String, String> parameters;

    @JsonProperty("UserAuth")
    @Schema(description = "用户信息")
    private UserAuth userAuth;

    @JsonProperty("ExtConfig")
    @Schema(description = "额外扩展配置信息")
    private ExtConfig extConfig;

    public String getModule() {
        return module;
    }

    public void setModule(String module) {
        this.module = module;
    }

    public String getEvent() {
        return event;
    }

    public void setEvent(String event) {
        this.event = event;
    }

    public String getRoute() {
        return route;
    }

    public void setRoute(String route) {
        this.route = route;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public OrderCollection getOrder() {
        return order;
    }

    public void setOrder(OrderCollection order) {
        this.order = order;
    }

    public Map<String, String> getParameters() {
        return parameters;
    }

    public void setParameters(Map<String, String> parameters) {
        this.parameters = parameters;
    }

    public UserAuth getUserAuth() {
        return userAuth;
    }

    public void setUserAuth(UserAuth userAuth) {
        this.userAuth = userAuth;
    }

    public ExtConfig getExtConfig() {
        return extConfig;
    }

    public void setExtConfig(ExtConfig extConfig) {
        this.extConfig = extConfig;
    }
}
