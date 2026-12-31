package com.jd.mallcoo.open.contract.mpapi.dto;

import java.util.List;

/**
 * 应用可用签名密钥。
 */
public class ApiDebugKeyDTO {

    /** 可用密钥列表，不包含私钥。 */
    private List<Key> keys;

    /**
     * 密钥选项。
     */
    public static class Key {

        /** 密钥 ID。 */
        private String ref;

        /** 页面展示名称。 */
        private String label;

        /** 公钥，供页面选择和核对；私钥不返回。 */
        private String publicKey;

        public String getRef() { return ref; }
        public void setRef(String ref) { this.ref = ref; }

        public String getLabel() { return label; }
        public void setLabel(String label) { this.label = label; }

        public String getPublicKey() { return publicKey; }
        public void setPublicKey(String publicKey) { this.publicKey = publicKey; }
    }

    public List<Key> getKeys() { return keys; }
    public void setKeys(List<Key> keys) { this.keys = keys; }
}
