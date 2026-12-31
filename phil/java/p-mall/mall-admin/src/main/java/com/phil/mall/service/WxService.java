package com.phil.mall.service;

public interface WxService {

    /**
     * 校验请求签名是否来自微信服务器。
     */
    boolean checkSignature(String signature, String timestamp, String nonce);

    /**
     * 处理微信推送的消息 XML，命中关键词则生成验证码并存入 Redis，
     * 返回被动回复的 XML 字符串。
     */
    String handleMessage(String requestXml);

    /**
     * 校验 openid 对应的验证码，成功后使其失效。
     */
    boolean verifyCode(String openid, String code);
}
