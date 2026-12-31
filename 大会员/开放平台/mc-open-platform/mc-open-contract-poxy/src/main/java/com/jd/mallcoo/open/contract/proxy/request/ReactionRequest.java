package com.jd.mallcoo.open.contract.proxy.request;

/**
 * 回调/通知请求数据
 *
 * @author zhangzhiheng19
 */
public class ReactionRequest {

    /**
     * 唯一id，UniqueId
     */
    private String id;

    /**
     * 创建时间 格式 yyyy-MM-dd HH:mm:ss.SS
     */
    private String requestTime;

    /**
     * 加密使用的随机串初始化向量(BASE64编码，可能为空)
     * AES加密才拥有
     */
    private String nonce;

    /**
     * 密文(BASE64编码)
     */
    private String ciphertext;

    public String getId() {
        return this.id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getRequestTime() {
        return this.requestTime;
    }

    public void setRequestTime(String requestTime) {
        this.requestTime = requestTime;
    }

    public String getCiphertext() {
        return this.ciphertext;
    }

    public void setCiphertext(String ciphertext) {
        this.ciphertext = ciphertext;
    }

    public String getNonce() {
        return this.nonce;
    }

    public void setNonce(String nonce) {
        this.nonce = nonce;
    }
}
