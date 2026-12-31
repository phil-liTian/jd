package com.jd.mallcoo.custom.common.utils;

import com.google.common.base.Joiner;
import org.springframework.util.DigestUtils;

import java.nio.charset.StandardCharsets;
import java.util.Map;
import java.util.TreeMap;

/**
 * keytop 签名工具
 * 算法: 非空属性(排除 key/appId/Map/Iterable)按 ASCII 字典序拼接为 k1=v1&k2=v2...
 * 再拼接 &appSecret, 对结果做 MD5 并转大写
 */
public class KeytopSignUtils {

    /**
     * 参数签名
     *
     * @param requestBody 参数对象
     * @param appSecret   秘钥
     * @return 大写 MD5 签名值
     */
    public static String sign(Map<String, Object> requestBody, String appSecret) {
        TreeMap<String, String> params = new TreeMap<>();
        if (requestBody != null) {
            requestBody.entrySet().stream().filter(
                            p -> !"key".equals(p.getKey())
                                    && !"appId".equals(p.getKey())
                                    && p.getValue() != null
                                    && !(p.getValue() instanceof Map)
                                    && !(p.getValue() instanceof Iterable))
                    .forEach(p -> {
                        String value = p.getValue().toString();
                        if (!value.isEmpty()) {
                            params.put(p.getKey(), value);
                        }
                    });
        }
        String temp = Joiner.on("&").withKeyValueSeparator("=").join(params).concat("&").concat(appSecret);
        return DigestUtils.md5DigestAsHex(temp.getBytes(StandardCharsets.UTF_8)).toUpperCase();
    }
}
