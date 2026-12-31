package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.utils.GuidUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.SHAHelper;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.UrlHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandardArg;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Component;

import java.text.DateFormat;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
import java.util.*;

/**
 * @author liuxiaoqing45
 * @date 2023-11-17
 * 百度
 */
@Component
@Qualifier("baiduSupplier")
public class BaiduSupplier extends DefaultSupplier {

    /**
     * 换行符号
     */
    private final String LINE_SEPARATOR = "\n";
    /**
     * 空格
     */
    private final char CHAR_SPACE = ' ';

    /**
     * 创建链接
     * @param smsSetting
     * @param mobile
     * @param content
     * @return
     */
    @Override
    public void connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile) {
        var parameters = "clientToken=" + GuidUtil.NewGuid();
        http.url = http.url + "?" + parameters;
        http.headers =Arrays.asList(getPostHeader(smsSetting.getUserId(), smsSetting.getPassword(), "smsv3.bj.baidubce.com", "/api/v3/sendSms", "v1", parameters).split(","));
        http.setParameter(getSendRequestParameter(smsSetting,mobile,content));
    }
    private List<String> getSendRequestParameter(SmsSetting smsSetting, String mobile, String content) {
        //region 提取验证码
        var vCode = getCode(content);

        //String random = String.valueOf(new Random().nextInt(100000000) + 1);
        //endregion
        List<String> param = new ArrayList<>();
        List<SmsNonstandardArg> smsNonstandardArgs = smsSetting.getSmsNonstandard().getSmsNonstandardArgs();
        for (SmsNonstandardArg smsNonstandardArg : smsNonstandardArgs) {
            if (smsNonstandardArg.getName().equals("验证码")) {
                param.add(String.valueOf(vCode));
            }else {
                param.add(getParameter(smsSetting,smsNonstandardArg,LocalDateTime.now(),"",content,mobile));
            }
        }
        return param;
    }

    //region 私有方法

    /**
     * 获取请求头
     *
     * @param accessKeyId
     * @param secretAccessKey
     * @param host
     * @param path
     * @param version
     * @param parameters
     * @return
     */
    private String getPostHeader(String accessKeyId,
                                 String secretAccessKey,
                                 String host,
                                 String path,
                                 String version,
                                 String parameters
    ) {
        Map<String, String> resultHeader = new HashMap<>();
        Map<String, String> header = new HashMap<>();
        header.put("Content-Type", UrlHelper.urlEncode("application/json"));
        header.put("Host", host);
        resultHeader.put("Host", host);
        String nonceId = GuidUtil.NewGuid().toLowerCase();
        Date dateTimeUtcNow = new Date();
        String formattedSigningDateTime =getAppointFormatDate(dateTimeUtcNow);
        header.put("x-bce-date", UrlHelper.urlEncode(formattedSigningDateTime));
        resultHeader.put("x-bce-date", UrlHelper.urlEncode(formattedSigningDateTime));
        String canonicalRequest = createCanonicalRequest("POST", path, parameters, header);
        var authStringPrefix = "bce-auth-" + version + "/" + accessKeyId + "/" + formattedSigningDateTime + "/1800";
        String signingKey = SHAHelper.HMACSHA256HEX(secretAccessKey, authStringPrefix);
        String signature = SHAHelper.HMACSHA256HEX(signingKey, canonicalRequest);
        var authorization=UrlHelper.urlEncode(authStringPrefix + "/" + getSignedHeadersString(header) + "/" + signature);
        resultHeader.put("Authorization", authorization);
        return getCanonicalHeaderString(resultHeader, ",");
    }
    private String getAppointFormatDate(Date date) {
        DateFormat df = new SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss'Z'");
        df.setTimeZone(TimeZone.getTimeZone("UTC"));
        return df.format(date);
    }
    /**
     * @return
     */
    private String createCanonicalRequest(String httpMethod, String path, String parameters, Map<String, String> headers) {
        return new StringBuilder(httpMethod.toUpperCase())
                .append(LINE_SEPARATOR)
                .append(path)
                .append(LINE_SEPARATOR)
                .append(parameters)
                .append(LINE_SEPARATOR)
                .append(getCanonicalHeaderString(headers, LINE_SEPARATOR)).toString();
    }

    private String getCanonicalHeaderString(Map<String, String> headers, String symbol) {
        var keys = headers.keySet();
        List<String> keysList = new ArrayList<>(headers.keySet());
        Collections.sort(keysList, String.CASE_INSENSITIVE_ORDER);
        StringBuilder stringBuilder = new StringBuilder();
        for (int i = 0; i < keysList.size(); i++) {
            var item = keysList.get(i);
            String key = item.toLowerCase(Locale.US);
            String headerCompactedValue = appendCompactedString(key);
            stringBuilder.append(headerCompactedValue).append(":");
            String headerValueCompactedValue = appendCompactedString(headers.get(item));
            if (i == keysList.size() - 1) {
                stringBuilder.append(headerValueCompactedValue);
            } else {
                stringBuilder.append(headerValueCompactedValue).append(symbol);
            }

        }
        return stringBuilder.toString();
    }

    /**
     * 字符串多空格去除拼接
     *
     * @param source 需要进行处理的字符串
     * @return
     */
    public String appendCompactedString(String source) {
        StringBuilder destination = new StringBuilder();
        boolean previousIsWhiteSpace = false;
        int length = source.length();

        for (int i = 0; i < length; i++) {
            char ch = source.charAt(i);
            if (Character.isWhitespace(ch)) {
                if (previousIsWhiteSpace) {
                    continue;
                }
                destination.append(CHAR_SPACE);
                previousIsWhiteSpace = true;
            } else {
                destination.append(ch);
                previousIsWhiteSpace = false;
            }
        }
        return destination.toString();
    }

    /**
     * @return
     */
    private String getSignedHeadersString(Map<String, String> headers) {
        List<String> keysList = new ArrayList<>(headers.keySet());
        Collections.sort(keysList, String.CASE_INSENSITIVE_ORDER);

        StringBuilder stringBuilder = new StringBuilder();
        for (String header : keysList) {
            if (stringBuilder.length() > 0) {
                stringBuilder.append(";");
            }
            stringBuilder.append(header.toLowerCase(Locale.US));
        }

        return stringBuilder.toString();
    }
    //endregion
}
