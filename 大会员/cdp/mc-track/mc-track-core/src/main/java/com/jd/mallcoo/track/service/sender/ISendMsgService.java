package com.jd.mallcoo.track.service.sender;

/**
 * 消息发送服务接口，定义发送各类埋点日志的方法。
 */
public interface ISendMsgService {

    /**
     * 发送页面埋点日志
     *
     * @param json JSON 字符串
     */
    void sendPageLog(String json);

    /**
     * 发送事件埋点日志
     *
     * @param json JSON 字符串
     */
    void sendEventLog(String json);

    /**
     * 发送页面访问埋点日志
     *
     * @param json JSON 字符串
     */
    void sendPageVisitLog(String json);

    /**
     * 发送第三方埋点日志
     *
     * @param json JSON 字符串
     */
    void sendThirdPartyLog(String json);

    /**
     * 发送第三方埋点原始数据
     *
     * @param body 原始数据
     */
    void sendThirdPartyLogOrigin(String body);
}
