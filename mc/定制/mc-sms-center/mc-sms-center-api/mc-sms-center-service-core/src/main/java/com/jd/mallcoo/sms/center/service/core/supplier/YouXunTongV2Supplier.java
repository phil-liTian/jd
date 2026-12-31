package com.jd.mallcoo.sms.center.service.core.supplier;

/**
 * @author liuxiaoqing45
 * @date 2025/9/8
 */

import com.jd.mallcoo.sms.center.common.enums.SmsSendTypeEnum;
import com.jd.mallcoo.sms.center.common.enums.SmsType;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.ExtendHelper;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Component;
import org.springframework.util.DigestUtils;

import javax.crypto.Mac;
import javax.crypto.spec.SecretKeySpec;
import java.nio.charset.StandardCharsets;
import java.security.InvalidKeyException;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.time.ZoneOffset;
import java.time.ZonedDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

@Component("YouXunTongV2Supplier")
public class YouXunTongV2Supplier extends DefaultSupplier {
    @Override
    public void connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile) {
        try {
            http.data=getSendRequestParameter(http, smsSetting, mobile, content);
        } catch (Exception ex) {
            throw new AllowException("解析请求值失败：" + ex.getMessage());
        }
    }

    /**
     * @return
     */
    private String getSendRequestParameter(HttpHelper http, SmsSetting smsSetting, String mobile, String content) throws NoSuchAlgorithmException, InvalidKeyException {
        TreeMap<String, String> paramMap=new TreeMap<>();
        paramMap.put("account",smsSetting.getUserId());
        paramMap.put("mobile",mobile);
        paramMap.put("msg",MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content));
        paramMap.put("nonce",ExtendHelper.ToTimestampMs(LocalDateTime.now()));
        http.headers.add(SIGN+":"+sendSign(smsSetting.getPassword(),paramMap));
        http.headers.add("nonce"+":"+paramMap.remove("nonce"));
        return JsonUtil.obj2String(paramMap);
    }

    private static final String SIGN = "sign";

    /**
     * •	发送验签
     */
    public boolean verifySendSign(String password, TreeMap<String, String> paramMap) {
        String sign = paramMap.remove(SIGN);
        String computed = sendSign(password, paramMap);
        return StringUtils.equals(sign, computed);
    }

    /**
     * •
     * •	发送加签
     */
    public String sendSign(String password, TreeMap<String, String> paramMap) {
        paramMap.remove(SIGN);
        StringBuilder sb = new StringBuilder();
        for (Map.Entry<String, String> entry : paramMap.entrySet()) {
            if (StringUtils.isNotBlank(entry.getValue())) {
                sb.append(entry.getKey());
                sb.append(entry.getValue());
            }
        }
        return DigestUtils.md5DigestAsHex((sb.toString() + password).getBytes()).toLowerCase();
    }
    //public static void main(String[] args) { /*发送加签验签/ String password = "4Z7bMS1eLI6895"; TreeMap<String, String> paramMap = new TreeMap<>(); paramMap.put("nonce", "222222"); paramMap.put("account", "IM6742671"); paramMap.put("mobile", "8618916198813"); paramMap.put("msg", "test 666661 "); System.out.println(JSONObject.toJSONString(paramMap)); String sign = sendSign(password, paramMap); System.out.println(sign);

}
