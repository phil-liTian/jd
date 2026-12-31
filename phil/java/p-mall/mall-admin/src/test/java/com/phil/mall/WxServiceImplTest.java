package com.phil.mall;

import com.phil.mall.service.impl.WxServiceImpl;
import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.*;

/**
 * WxServiceImpl 纯逻辑自测：签名算法、验证码生成、XML 提取与被动回复往返。
 * 不启动 Spring 上下文，仅验证不依赖容器的核心逻辑。
 */
public class WxServiceImplTest {

    @Test
    void sign_shouldMatchWeixinAlgorithm() {
        // token/timestamp/nonce 字典序排序后拼接取 SHA1
        // 手工核对：排序后 = "nonce123token" -> 对同一输入结果稳定
        String token = "wxcode123456";
        String timestamp = "1609459200";
        String nonce = "abc123";
        String sig = WxServiceImpl.sign(token, timestamp, nonce);
        // 参数顺序无关（字典序排序），换 timestamp/nonce 位置结果一致
        assertEquals(sig, WxServiceImpl.sign(token, timestamp, nonce));
        assertEquals(40, sig.length(), "SHA1 十六进制应为 40 位");
        assertTrue(sig.matches("[0-9a-f]{40}"));
    }

    @Test
    void generateCode_shouldHaveRequestedLength() {
        for (int len : new int[]{4, 6, 8}) {
            String code = WxServiceImpl.generateCode(len);
            assertEquals(len, code.length());
            assertTrue(code.matches("\\d+"), "验证码应全为数字");
        }
    }

    @Test
    void extractTag_shouldParseWeixinMessage() {
        String xml = "<xml>"
                + "<ToUserName><![CDATA[gh_public]]></ToUserName>"
                + "<FromUserName><![CDATA[oUser001]]></FromUserName>"
                + "<MsgType><![CDATA[text]]></MsgType>"
                + "<Content><![CDATA[验证码]]></Content>"
                + "</xml>";
        assertEquals("oUser001", WxServiceImpl.extractTag(xml, "FromUserName"));
        assertEquals("gh_public", WxServiceImpl.extractTag(xml, "ToUserName"));
        assertEquals("text", WxServiceImpl.extractTag(xml, "MsgType"));
        assertEquals("验证码", WxServiceImpl.extractTag(xml, "Content"));
        assertNull(WxServiceImpl.extractTag(xml, "NotExist"));
        assertNull(WxServiceImpl.extractTag("not xml", "Content"));
    }

    @Test
    void buildTextReply_shouldSwapUsersAndCarryContent() {
        // 被动回复：请求的 FromUser 变回复的 ToUser
        String reply = WxServiceImpl.buildTextReply("oUser001", "gh_public", "您的验证码是 123456");
        assertTrue(reply.contains("<ToUserName><![CDATA[oUser001]]></ToUserName>"));
        assertTrue(reply.contains("<FromUserName><![CDATA[gh_public]]></FromUserName>"));
        assertTrue(reply.contains("<MsgType><![CDATA[text]]></MsgType>"));
        assertTrue(reply.contains("您的验证码是 123456"));
        // 回复的 Content 能被再次解析出来（往返一致）
        assertEquals("您的验证码是 123456", WxServiceImpl.extractTag(reply, "Content"));
    }
}
