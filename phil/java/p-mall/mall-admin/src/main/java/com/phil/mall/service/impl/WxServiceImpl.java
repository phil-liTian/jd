package com.phil.mall.service.impl;

import com.phil.mall.config.WxConfig;
import com.phil.mall.service.WxService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.StringRedisTemplate;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import javax.xml.parsers.DocumentBuilder;
import javax.xml.parsers.DocumentBuilderFactory;
import org.w3c.dom.Document;
import org.w3c.dom.Node;
import org.w3c.dom.NodeList;

import java.io.ByteArrayInputStream;
import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.SecureRandom;
import java.util.Arrays;
import java.util.concurrent.TimeUnit;

@Service
public class WxServiceImpl implements WxService {

    private static final SecureRandom RANDOM = new SecureRandom();

    @Autowired
    private WxConfig wxConfig;

    @Autowired
    private StringRedisTemplate redisTemplate;

    @Override
    public boolean checkSignature(String signature, String timestamp, String nonce) {
        if (!StringUtils.hasText(signature) || !StringUtils.hasText(timestamp) || !StringUtils.hasText(nonce)) {
            return false;
        }
        return signature.equals(sign(wxConfig.getToken(), timestamp, nonce));
    }

    @Override
    public String handleMessage(String requestXml) {
        String fromUser = extractTag(requestXml, "FromUserName");
        String toUser = extractTag(requestXml, "ToUserName");
        String msgType = extractTag(requestXml, "MsgType");
        String content = extractTag(requestXml, "Content");

        if (!StringUtils.hasText(fromUser) || !StringUtils.hasText(toUser)) {
            return "success";
        }

        String reply;
        if ("text".equals(msgType) && hitKeyword(content)) {
            String code = generateCode(wxConfig.getCode().getLength());
            redisTemplate.opsForValue().set(
                    wxConfig.getCode().getPrefix() + fromUser,
                    code,
                    wxConfig.getCode().getValidTime(),
                    TimeUnit.SECONDS);
            long min = wxConfig.getCode().getValidTime() / 60;
            reply = "您的验证码是 " + code + "，" + min + " 分钟内有效，请勿泄露。";
        } else {
            reply = "回复\"" + wxConfig.getKeyword() + "\"即可获取验证码。";
        }

        // 被动回复：ToUserName/FromUserName 相对请求互换
        return buildTextReply(fromUser, toUser, reply);
    }

    @Override
    public boolean verifyCode(String openid, String code) {
        if (!StringUtils.hasText(openid) || !StringUtils.hasText(code)) {
            throw new IllegalArgumentException("openid 和验证码不能为空");
        }
        String key = wxConfig.getCode().getPrefix() + openid;
        String cached = redisTemplate.opsForValue().get(key);
        if (cached != null && cached.equals(code)) {
            redisTemplate.delete(key);
            return true;
        }
        return false;
    }

    private boolean hitKeyword(String content) {
        String keyword = wxConfig.getKeyword();
        return StringUtils.hasText(content) && StringUtils.hasText(keyword)
                && content.toLowerCase().contains(keyword.toLowerCase());
    }

    // ---- 以下为不依赖 Spring 的纯逻辑，便于自测 ----

    /** 微信签名：token/timestamp/nonce 字典序排序后拼接取 SHA1。 */
    static String sign(String token, String timestamp, String nonce) {
        String[] arr = {token, timestamp, nonce};
        Arrays.sort(arr);
        try {
            MessageDigest md = MessageDigest.getInstance("SHA-1");
            byte[] digest = md.digest(String.join("", arr).getBytes(StandardCharsets.UTF_8));
            StringBuilder sb = new StringBuilder();
            for (byte b : digest) {
                sb.append(Character.forDigit((b >> 4) & 0xF, 16));
                sb.append(Character.forDigit(b & 0xF, 16));
            }
            return sb.toString();
        } catch (Exception e) {
            throw new RuntimeException("签名计算失败", e);
        }
    }

    static String generateCode(int length) {
        StringBuilder sb = new StringBuilder(length);
        for (int i = 0; i < length; i++) {
            sb.append(RANDOM.nextInt(10));
        }
        return sb.toString();
    }

    /** 从微信消息 XML 中提取指定标签的文本值，取不到返回 null。 */
    static String extractTag(String xml, String tag) {
        if (!StringUtils.hasText(xml)) {
            return null;
        }
        try {
            DocumentBuilderFactory factory = DocumentBuilderFactory.newInstance();
            // 关闭外部实体，防止 XXE
            factory.setFeature("http://apache.org/xml/features/disallow-doctype-decl", true);
            factory.setExpandEntityReferences(false);
            DocumentBuilder builder = factory.newDocumentBuilder();
            Document doc = builder.parse(new ByteArrayInputStream(xml.getBytes(StandardCharsets.UTF_8)));
            NodeList nodes = doc.getElementsByTagName(tag);
            if (nodes.getLength() == 0) {
                return null;
            }
            Node node = nodes.item(0);
            return node.getTextContent() == null ? null : node.getTextContent().trim();
        } catch (Exception e) {
            return null;
        }
    }

    static String buildTextReply(String toUser, String fromUser, String content) {
        return "<xml>"
                + "<ToUserName><![CDATA[" + toUser + "]]></ToUserName>"
                + "<FromUserName><![CDATA[" + fromUser + "]]></FromUserName>"
                + "<CreateTime>" + (System.currentTimeMillis() / 1000) + "</CreateTime>"
                + "<MsgType><![CDATA[text]]></MsgType>"
                + "<Content><![CDATA[" + content + "]]></Content>"
                + "</xml>";
    }
}
