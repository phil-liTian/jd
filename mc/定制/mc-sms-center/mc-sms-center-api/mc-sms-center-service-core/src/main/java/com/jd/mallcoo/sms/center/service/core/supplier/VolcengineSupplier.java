package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.StringUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.SHAHelper;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.UrlHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandardArg;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Component;

import java.nio.charset.StandardCharsets;
import java.text.DateFormat;
import java.text.MessageFormat;
import java.text.SimpleDateFormat;
import java.util.*;

/**
 * @author liuxiaoqing45
 * @date 2023-11-30
 */
@Component
@Qualifier("volcengineSupplier")
public class VolcengineSupplier extends  DefaultSupplier{
    /**
     * 换行符号
     */
    private final String LINE_SEPARATOR = "\n";

    private List<String> getSendRequestParameter(HttpHelper http,SmsSetting smsSetting, String mobile, String content) {
        List<String> param = new ArrayList<>();
        for (SmsNonstandardArg smsNonstandardArg : smsSetting.getSmsNonstandard().getSmsNonstandardArgs()) {
            if (smsNonstandardArg.getName().equals("透传字段")) {
                param.add(java.util.UUID.randomUUID().toString());
            } else if (smsNonstandardArg.getName().equals("手机号")) {
                param.add(mobile);
            } else if (smsNonstandardArg.getName().equals("短信内容")) {
                content = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);
                param.add(content);
            } else if (smsNonstandardArg.getName().equals("验证码")) {
                param.add(getCode(content));
            } else {
                param.add(smsNonstandardArg.getValue());
            }
        }
        String parameters = "Action=SendSms&Version=2020-01-01";
        smsSetting.setBaseUrl(smsSetting.getBaseUrl() + "?" + parameters);

        Map<String, String> header = new HashMap<>();
        header.put("AccessKey", smsSetting.getUserId());
        header.put("SecretKey", smsSetting.getPassword());
        header.put("ServiceName", "volcSMS");
        header.put("Region", "cn-north-1");

        String contentStr = smsSetting.getSmsNonstandard().getWebServiceTemplate() != null ? smsSetting.getSmsNonstandard().getWebServiceTemplate() : "";
        for (int i = 0; i < param.size(); i++) {
            contentStr = contentStr.replace("{" + i + "}", param.get(i));
        }
        //smsSetting.getSmsNonstandard().setContentType("application/json");
        http.url=smsSetting.getBaseUrl();
        http.headers=(getPostHeader(header, smsSetting.getUserId(), smsSetting.getPassword(), "sms.volcengineapi.com", "/", parameters, contentStr,http));
        return param;
    }
    /**
     * 初始化参数
     */
    @Override
    public void connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile) {
        try {
            http.setParameter(getSendRequestParameter(http,smsSetting,mobile,content));
        }catch (Exception ex){
            throw new AllowException("解析返回值失败：" + ex.getMessage());
        }
    }

    //region 私有方法
    private  List<String> getPostHeader(Map<String, String> resultHeader, String accessKeyId, String secretAccessKey,
                                             String host,
                                             String path,
                                             String parameters,
                                             String bodyStr,
                                        HttpHelper http
    ) {

        Map<String, String> header = new HashMap<>();
        Date dateTimeUtcNow = new Date();
        ////region 测试
        //LocalDateTime dateTime = LocalDateTime.of(2023, Month.NOVEMBER, 30, 20, 45, 0);
        //
        // //将LocalDateTime转换为ZoneId.UTC时区的Instant对象
        // Date dateTimeUtcNow = Date.from(dateTime.atZone(ZoneId.of("UTC")).toInstant());
        ////endregion
        var  formatDate=getAppointFormatDate(dateTimeUtcNow);
        header.put("X-Date", formatDate);
        resultHeader.put("X-Date", formatDate);

        String SHA256BodyStr = SHAHelper.SHA256Encrypt(bodyStr).toLowerCase();
        resultHeader.put("X-Content-Sha256", SHA256BodyStr);
        header.put("X-Content-Sha256", SHA256BodyStr);
        header.put("Content-Type", http.contentType);
        header.put("Host", host);
        resultHeader.put("Host", host);

        String canonicalRequest = CreateCanonicalRequest("POST", path, parameters, header, SHA256BodyStr);
        byte[] signingkey = genSigningSecretKeyV4(secretAccessKey, toDate(formatDate), "cn-north-1", "volcSMS");
        String signature = signatureV4(signingkey, getStringToSign(formatDate, toDate(formatDate) , canonicalRequest));
        String authorization = "HMAC-SHA256 Credential=" + accessKeyId + "/" + toDate(formatDate) + "/cn-north-1/volcSMS/request, SignedHeaders=" + getSignedHeaders(header) + ", Signature=" + signature;
        resultHeader.put("Authorization", UrlHelper.urlEncode(authorization));
        String canonicalizedHeaderString = getCanonicalizedHeaderString(resultHeader, ",");
        return Arrays.asList(canonicalizedHeaderString.split(","));
    }
    private static String signatureV4(byte[] signingKey, String stringToSign) {
        byte[] bytes = SHAHelper.HMacSha256(signingKey, stringToSign);
        StringBuilder sb = new StringBuilder();
        for (byte b : bytes) {
            int v = b & 0xFF;
            String hv = String.format("%02x", v).toLowerCase();
            sb.append(hv);
        }
        return sb.toString();
    }
    private  String getStringToSign(String formattedSigningDateTime, String formattedDateTimeUtcNow, String canonicalRequest) {

        return new StringBuilder("HMAC-SHA256")
                .append(LINE_SEPARATOR)
                .append(formattedSigningDateTime)
                .append(LINE_SEPARATOR)
                .append(formattedDateTimeUtcNow)
                .append("/cn-north-1/volcSMS/request")
                .append(LINE_SEPARATOR)
                .append(SHAHelper.SHA256Encrypt(canonicalRequest).toLowerCase())
                .toString();
    }
    private String getAppointFormatDate(Date date) {
        DateFormat df = new SimpleDateFormat("yyyyMMdd'T'HHmmss'Z'");
        df.setTimeZone(TimeZone.getTimeZone("UTC"));
        return df.format(date);
    }

    private String toDate(String timestamp) {
        return timestamp.substring(0, 8);
    }
    private  byte[] genSigningSecretKeyV4(String secretAccessKey, String date, String region, String service) {
        byte[] secretKey = secretAccessKey.getBytes(StandardCharsets.UTF_8);
        byte[] kDate =SHAHelper. HMacSha256(secretKey, date);
        byte[] kRegion = SHAHelper. HMacSha256(kDate, region);
        byte[] kService = SHAHelper. HMacSha256(kRegion, service);
        return SHAHelper.HMacSha256(kService, "request");
    }

    private  String CreateCanonicalRequest(String httpMethod, String canonicalURI, String canonicalQueryString, Map<String, String> headers, String bodyStr) {
        StringBuilder canonicalRequestBuilder = new StringBuilder();
        canonicalRequestBuilder.append(httpMethod.toUpperCase()).append(LINE_SEPARATOR);
        canonicalRequestBuilder.append(canonicalURI).append(LINE_SEPARATOR);
        canonicalRequestBuilder.append(canonicalQueryString).append(LINE_SEPARATOR);
        canonicalRequestBuilder.append(getCanonicalizedHeaderString(headers, LINE_SEPARATOR)).append(LINE_SEPARATOR);
        canonicalRequestBuilder.append(LINE_SEPARATOR).append(getSignedHeaders(headers)).append(LINE_SEPARATOR);
        canonicalRequestBuilder.append(bodyStr);
        return canonicalRequestBuilder.toString();
    }
    private  String getCanonicalizedHeaderString(Map<String, String> headers, String symbol) {
        {
            List<String> keysList = new ArrayList<>(headers.keySet());
            Collections.sort(keysList, String.CASE_INSENSITIVE_ORDER);

            StringBuilder stringBuilder = new StringBuilder();
            for (int i = 0; i < keysList.size(); i++) {
                String key = keysList.get(i).toLowerCase(Locale.US);
                String headerCompactedValue = StringUtil.appendCompactedString(key);
                stringBuilder.append(headerCompactedValue).append(":");
                String headerValueCompactedValue = StringUtil.appendCompactedString(headers.get(keysList.get(i)));
                if (i == keysList.size() - 1) {
                    stringBuilder.append(headerValueCompactedValue);
                } else {
                    stringBuilder.append(headerValueCompactedValue).append(symbol);
                }
            }

            return stringBuilder.toString();
        }
    }

    private  String getSignedHeaders(Map<String, String> headers) {
        List<String> keysList = new ArrayList<>(headers.keySet());
        Collections.sort(keysList, String.CASE_INSENSITIVE_ORDER);

        StringBuilder stringBuilder = new StringBuilder();
        for (int i = 0; i < keysList.size(); i++) {
            String key = keysList.get(i).toLowerCase(Locale.US);
            String headerCompactedValue = StringUtil.appendCompactedString(key);
            if (i == keysList.size() - 1) {
                stringBuilder.append(headerCompactedValue);
            } else {
                stringBuilder.append(headerCompactedValue).append(";");
            }
        }

        return stringBuilder.toString();
    }
    //endregion
}
