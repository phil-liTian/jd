package com.jd.mallcoo.cardvoucher.client.messagecenter2.request;


import com.jd.mallcoo.cardvoucher.client.messagecenter2.entity.ExtConfig;
import com.jd.mallcoo.cardvoucher.client.messagecenter2.entity.OrderCollection;
import com.jd.mallcoo.cardvoucher.client.messagecenter2.entity.UserAuth;

import java.util.Map;

/**
 * @author gelian
 * @date 2023/7/5
 */
public class SendMessageRequest {
    private String module;

    private String event;

    private long mallId;

    private OrderCollection order;

    private Map<String, String> parameters;

    private UserAuth userAuth;

    private ExtConfig extConfig;

    public String getModule() {
        return this.module;
    }

    public void setModule(String module) {
        this.module = module;
    }

    public String getEvent() {
        return this.event;
    }

    public void setEvent(String event) {
        this.event = event;
    }

    public long getMallId() {
        return this.mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public OrderCollection getOrder() {
        return this.order;
    }

    public void setOrder(OrderCollection order) {
        this.order = order;
    }

    public Map<String, String> getParameters() {
        return this.parameters;
    }

    public void setParameters(Map<String, String> parameters) {
        this.parameters = parameters;
    }

    public UserAuth getUserAuth() {
        return this.userAuth;
    }

    public void setUserAuth(UserAuth userAuth) {
        this.userAuth = userAuth;
    }

    public ExtConfig getExtConfig() {
        return this.extConfig;
    }

    public void setExtConfig(ExtConfig extConfig) {
        this.extConfig = extConfig;
    }
}
