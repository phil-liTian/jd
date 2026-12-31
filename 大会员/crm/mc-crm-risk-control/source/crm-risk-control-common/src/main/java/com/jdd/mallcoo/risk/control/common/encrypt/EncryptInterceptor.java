package com.jdd.mallcoo.risk.control.common.encrypt;

import com.github.lianjiatech.retrofit.spring.boot.interceptor.BasePathMatchInterceptor;
import okhttp3.MediaType;
import okhttp3.Request;
import okhttp3.RequestBody;
import okhttp3.Response;
import okio.Buffer;
import org.apache.commons.codec.digest.DigestUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import java.io.IOException;
import java.nio.charset.Charset;
import java.nio.charset.StandardCharsets;
import java.time.Clock;
import java.time.Duration;
import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.Map;

/**
 * @author yuanchengman
 * @date 2020-12-17
 */
@Component
public class EncryptInterceptor extends BasePathMatchInterceptor {

    private static final String PUBLIC_KEY_FIELD = "PublicKey";
    private static final String PRIVATE_KEY_FIELD = "PrivateKey";
    private static final String SIGN_FIELD = "Sign";
    private static final String TIME_STAMP_FIELD = "TimeStamp";
    private static final String DATA_FIELD = "Data";

    @Value("${crm.api.publickey}")
    private String publicKey;

    @Value("${crm.api.privatekey}")
    private String privateKey;

    @Override
    protected Response doIntercept(Chain chain) throws IOException {
        long timeStamp = getTimeStamp();

        Request request = chain.request();

        Map<String, Object> map = new HashMap<>();
        map.put(PUBLIC_KEY_FIELD, publicKey);
        map.put(TIME_STAMP_FIELD, timeStamp);
        map.put(DATA_FIELD, getBodyString(request.body()));
        map.put(PRIVATE_KEY_FIELD, privateKey);

        String signString = buildSignString(timeStamp, request);

        Request newRequest = request.newBuilder()
                .addHeader(PUBLIC_KEY_FIELD, publicKey)
                .addHeader(SIGN_FIELD, md5EncryptTo16(signString))
                .addHeader(TIME_STAMP_FIELD, String.valueOf(timeStamp))
                .build();

        return chain.proceed(newRequest);
    }

    private String buildSignString(long timeStamp, Request request) {
        StringBuffer sb = new StringBuffer();
        sb.append("{");
        sb.append(PUBLIC_KEY_FIELD);
        sb.append(":");
        sb.append(publicKey);
        sb.append(",");
        sb.append(TIME_STAMP_FIELD);
        sb.append(":");
        sb.append(timeStamp);
        sb.append(",");
        sb.append(DATA_FIELD);
        sb.append(":");
        sb.append(getBodyString(request.body()));
        sb.append(",");
        sb.append(PRIVATE_KEY_FIELD);
        sb.append(":");
        sb.append(privateKey);
        sb.append("}");

        return sb.toString();
    }

    private long getTimeStamp() {
        LocalDateTime now = LocalDateTime.now(Clock.systemUTC());
        Duration duration = Duration.between(LocalDateTime.of(1970, 1, 1, 0, 0, 0), now);
        return duration.toSeconds();
    }

    private String getBodyString(RequestBody requestBody) {
        Buffer buffer = new Buffer();
        try {
            requestBody.writeTo(buffer);
        } catch (IOException e) {
            e.printStackTrace();
            return "";
        }

        //编码设为UTF-8
        Charset charset = StandardCharsets.UTF_8;
        MediaType contentType = requestBody.contentType();
        if (contentType != null) {
            charset = contentType.charset(StandardCharsets.UTF_8);
        }

        //拿到request
        return buffer.readString(charset);
    }

    private String md5EncryptTo16(String str) {
        String encryptStr = DigestUtils.md5Hex(str);
        if (StringUtils.isBlank(encryptStr) || encryptStr.length() < 30) {
            return "";
        } else {
            return encryptStr.substring(8, 24).toUpperCase();
        }
    }

}
