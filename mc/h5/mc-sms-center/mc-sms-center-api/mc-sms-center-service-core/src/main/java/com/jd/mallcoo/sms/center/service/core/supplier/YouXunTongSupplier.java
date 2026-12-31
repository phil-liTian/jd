package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.enums.*;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.contract.request.*;
import com.jd.mallcoo.sms.center.service.contract.response.CreateMMSTemplateResult;
import com.jd.mallcoo.sms.center.service.contract.response.FindMMSTemplateStatusResult;
import com.jd.mallcoo.sms.center.service.contract.response.MMSV2SendResult;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import com.jd.mallcoo.sms.center.service.core.Utils.SmsHelper;
import org.springframework.stereotype.Component;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuples;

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

/**
 * @author liuxiaoqing45
 * @date 2023-11-17
 * 优讯通-国际
 */
@Component("YouXunTongSupplier")
public class YouXunTongSupplier extends DefaultSupplier {

    @Override
    public void connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile) {
        if(smsSetting.getSmsType()== SmsType.International){
            try {
                http.setParameter(getSendRequestParameter(http,smsSetting,mobile,content));
            }catch (Exception ex){
                throw new AllowException("解析请求值失败："+ex.getMessage());
            }
        }else{
            super.connect(http,smsSetting,content,mobile);
        }
    }
    /**
     *
     * @return
     */
    private List<String> getSendRequestParameter(HttpHelper http, SmsSetting smsSetting, String mobile, String content) throws NoSuchAlgorithmException, InvalidKeyException {
        if (smsSetting.getSmsSendType() == SmsSendTypeEnum.MARKETING_SMS) {
            var mobiles = mobile.split(",");
            mobile = String.join(",", Arrays.stream(mobiles).map(item -> "00" + item).distinct().collect(Collectors.toList()));
        } else {
            mobile = "00" + mobile;
        }
        content = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);
        String body = "{\"phone\":\"" + mobile + "\",\"text\":\"" + content + "\"}";
        //region digest nonce&时间
        String nonce = Md5Helper.StrToMd5AllToLower(String.valueOf(System.currentTimeMillis()));
        // 获取当前的 UTC 时间
        ZonedDateTime utcDateTime = ZonedDateTime.now().withZoneSameInstant(ZoneOffset.UTC);

        // 格式化日期时间为 RFC1123 格式的字符串
        String date = DateTimeFormatter.RFC_1123_DATE_TIME.format(utcDateTime);
        //endregion

        //region  digest
        MessageDigest sha256 = MessageDigest.getInstance("SHA-256");
        byte[] data = body.getBytes(StandardCharsets.UTF_8);

        // Compute digest
        byte[] digest = sha256.digest(data);

        // Convert digest to Base64 string
        String digestString = "SHA-256=" + Base64.getEncoder().encodeToString(digest);
        //endregion
        byte[] appSecretBytes = smsSetting.getPassword().getBytes(StandardCharsets.UTF_8);
        byte[] signDataBytes = (nonce + digestString + date).getBytes(StandardCharsets.UTF_8);

        SecretKeySpec secretKeySpec = new SecretKeySpec(appSecretBytes, "HmacSHA256");
        Mac hmac = Mac.getInstance("HmacSHA256");
        hmac.init(secretKeySpec);

        byte[] hmacBytes = hmac.doFinal(signDataBytes);
        String hmacBase64 = Base64.getEncoder().encodeToString(hmacBytes);

        String authorization = String.format("hmac appkey=\"%s\", algorithm=\"hmac-sha256\", headers=\"nonce digest date\", signature=\"%s\"", smsSetting.getUserId(), hmacBase64);

        String encodedDate = java.net.URLEncoder.encode(date, StandardCharsets.UTF_8);
        String encodedDigestString = java.net.URLEncoder.encode(digestString, StandardCharsets.UTF_8);
        String encodedAuthorization = java.net.URLEncoder.encode(authorization, StandardCharsets.UTF_8);

        String headers = String.format("Nonce:%s,Date:%s,Digest:%s,Authorization:%s", nonce, encodedDate, encodedDigestString, encodedAuthorization);

        http.headers=new ArrayList<>(Arrays.asList(headers.split(",")));

        List<String> param = new ArrayList<>();
        param.add(body);
        return param;
    }

    //region 视频彩信

    /**
     * 创建短信连接
     * @param smsSetting
     * @param http
     * @param request
     */
    @Override
    public void createMMSTemplateConnect(SmsSetting smsSetting,HttpHelper http,CreateMMSTemplateRequest request) {
        super.createMMSTemplateConnect(smsSetting,http,request);
        if (request.getHasParameterVariable()) {
            throw new AllowException("优讯通不支持动态彩信模板");
        }
        try {
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            String timestamp = DateTimeUtil.format(LocalDateTime.now(),"MMddHHmmss");
            objs.put("account", smsSetting.getUserId());
            objs.put("password", Md5Helper.StrToMd5AllToLower(smsSetting.getUserId() + "00000000" + smsSetting.getPassword() + timestamp));
            objs.put("timestamp", timestamp);
            objs.put("expire", 7);
            objs.put("title", request.getTemplateName());
            objs.put("reslist", getBody(smsSetting, request.getAttachments()).getT1());
            http.data= JsonUtil.obj2String(objs);
        }catch (Exception ex)
        {
            throw new AllowException("处理参数异常");
        }

    }

    /**
     * 获取创建短信返回值
     * @param ret
     * @return
     */
    @Override
    public CreateMMSTemplateResult getCreateMMSTemplateResult(HttpReturn ret)
    {
        try {
            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(),"json|result");
            var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(),"json|desc");
            CreateMMSTemplateResult result = new CreateMMSTemplateResult();
            result.setCode(code);
            result.setMessage(message);
            if(ret.isSuccess()){
                result.setTemplateId(SmsHelper.getJsonXmlStringPath(ret.getResponse(),"json|tplid"));
            }
            return  result;
        }catch (Exception ex){
           throw  new AllowException("获取结果异常");
        }
    }

    @Override
    public void findMMSTemplateConnect(SmsSetting smsSetting,HttpHelper http, FindMMSTemplateStatusRequest request)
    {
        super.findMMSTemplateConnect(smsSetting,http,request);
        try {
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            String timestamp = DateTimeUtil.format(LocalDateTime.now(),"MMddHHmmss");
            objs.put("account", smsSetting.getUserId());
            objs.put("password", Md5Helper.StrToMd5AllToLower(smsSetting.getUserId() + "00000000" + smsSetting.getPassword() + timestamp));
            objs.put("timestamp", timestamp);
            objs.put("tplid", request.getTemplateId());
            http.data= JsonUtil.obj2String(objs);
        }catch (Exception ex)
        {
            throw new AllowException("处理参数异常");
        }
    }

    @Override
    public FindMMSTemplateStatusResult getFindMMSTemplateResult(HttpReturn ret){
        try {
            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(),"json|result");
            var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(),"json|desc");
            FindMMSTemplateStatusResult result = new FindMMSTemplateStatusResult();
            result.setCode(code);
            result.setMessage(message);
            if(ret.isSuccess()){
                var status = SmsHelper.getJsonString(ret.getResponse(),"tplsts.status[0]");
                var statusName = SmsHelper.getJsonString(ret.getResponse(),"tplsts.desc[0]");

                var checkStatus = SmsHelper.getJsonString(ret.getResponse(),"tplsts.checkStatus[0]");
                var checkStatusName = SmsHelper.getJsonString(ret.getResponse(),"tplsts.checkStatusDesc[0]");
                var statusObj = getTemplateStatus(status, statusName,checkStatus, checkStatusName);
                result.setStatus(statusObj.getT1());
                result.setThirdStatus(status);
                result.setThirdStatusName(statusName);
            }
            return  result;
        }catch (Exception ex){
            throw  new AllowException("获取结果异常");
        }

    }


    /**
     *
     * @param smsSetting
     * @param request
     */
    @Override
    public void sendMMSConnect(SmsSetting smsSetting,HttpHelper http, MMSV2Request request) {
        try {
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            String timestamp = DateTimeUtil.format(LocalDateTime.now(), "MMddHHmmss");
            objs.put("account", smsSetting.getUserId());
            objs.put("password", Md5Helper.StrToMd5AllToLower(smsSetting.getUserId() + "00000000" + smsSetting.getPassword() + timestamp));
            objs.put("timestamp", timestamp);
            objs.put("tplid", request.getTemplateId());
            objs.put("mobile", String.join(",", request.getMobiles()));
            http.data= JsonUtil.obj2String(objs);
        } catch (Exception ex) {
            throw new AllowException("处理参数异常");
        }
    }

    /**
     *
     * @param ret
     */
    @Override
    public MMSV2SendResult getSendMMSResult(HttpReturn ret){
        try {
            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(),"json|result");
            var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(),"json|desc");
            MMSV2SendResult result = new MMSV2SendResult();
            result.setCode(code);
            result.setMessage(message);
            if(ret.isSuccess()){
                result.setBatchId(SmsHelper.getJsonString(ret.getResponse(),"rpts.msgid[0]"));
            }
            return  result;
        }catch (Exception ex){
            throw  new AllowException("获取结果异常");
        }
    }
    /**
     * 获取返回状态
     * @param status
     * @param statusName
     * @param checkStatus
     * @param checkStatusName
     * @return
     */
    private static Tuple2<Integer, String> getTemplateStatus(String status, String statusName, String checkStatus, String checkStatusName) {
        switch (status)
        {
            case "0":
                switch (checkStatus)
                {
                    case "0":
                        return Tuples.of(MMSTemplateStatus.PENDING_REVIEW.getCode(), "待审核");
                    case "1":
                        return Tuples.of(MMSTemplateStatus.AUDIT_SUCCESS.getCode(), "审核成功");
                    case "2":
                        return Tuples.of(MMSTemplateStatus.AUDIT_REJECT.getCode(), "审核驳回:"+ checkStatusName);
                    default:
                        return Tuples.of(MMSTemplateStatus.NONE.getCode(), "未知的状态");
                }
            case "1":
                return Tuples.of(MMSTemplateStatus.INVALID.getCode(), "已删除");
            case "2":
                return Tuples.of(MMSTemplateStatus.INVALID.getCode(), "已失效");
            default:
                return Tuples.of(MMSTemplateStatus.NONE.getCode(), "未知的状态");
        }
    }
    private Tuple2<List<Object>, List<String>> getBody(SmsSetting smsSetting, List<List<VideoMMSAttachmentsRequest>> attachments) {
        List<Object> body = new ArrayList<>();
        List<String> allVariables = new ArrayList<>();
        for (List<VideoMMSAttachmentsRequest> item : attachments) {
            for (VideoMMSAttachmentsRequest subItem : item) {
                Map<String, Object> map = new HashMap<>();
                map.put("type", getType(CommonEnum.getEnum(subItem.getType(),AttachmentType.class), subItem.getContent()));
                map.put("source", subItem.getType().equals(AttachmentType.TEXT.getCode())? "txt" : "url");
                map.put("content", subItem.getContent());
                body.add(map);
            }
        }
        return Tuples.of(body, allVariables);
    }

    private String getType(AttachmentType type, String url) {
        switch (type) {
            case TEXT:
                return "txt";
            case VIDEO:
                return "mp4/3gp";
            case AUDIO:
                return "mp3/wav";
            case IMAGE:
                if (url == null || url.isEmpty()) {
                    return "";
                } else {
                    return url.substring(url.lastIndexOf(".") + 1).toLowerCase();
                }
            default:
                return "";
        }
    }
    //endregion
}
