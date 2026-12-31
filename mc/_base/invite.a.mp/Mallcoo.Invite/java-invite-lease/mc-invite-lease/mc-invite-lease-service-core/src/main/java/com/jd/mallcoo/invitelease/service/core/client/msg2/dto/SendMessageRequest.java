package com.jd.mallcoo.invitelease.service.core.client.msg2.dto;

import java.util.Map;

public class SendMessageRequest {
    public String Module;
    public String Event;
    public long MallId;
    public OrderCollection Order;
    public Map<String, String> Parameters;
    public UserAuth UserAuth;


}
