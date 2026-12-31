package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.enums.AttachmentType;
import com.jd.mallcoo.sms.center.common.enums.MMSTemplateStatus;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.SHAHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.contract.request.*;
import com.jd.mallcoo.sms.center.service.contract.response.CreateMMSTemplateResult;
import com.jd.mallcoo.sms.center.service.contract.response.FindMMSTemplateStatusResult;
import com.jd.mallcoo.sms.center.service.contract.response.MMSV2SendResult;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import com.jd.mallcoo.sms.center.service.core.Utils.SmsHelper;
import org.apache.commons.lang3.StringUtils;
import org.apache.http.client.methods.CloseableHttpResponse;
import org.apache.http.client.methods.HttpGet;
import org.apache.http.impl.client.CloseableHttpClient;
import org.apache.http.impl.client.HttpClients;
import org.springframework.stereotype.Component;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuples;

import java.io.ByteArrayOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.time.LocalDateTime;
import java.util.*;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * @author liuxiaoqing45
 * @date 2024-04-02
 */
@Component("DiYangSupplier")
public class DiYangSupplier extends DefaultSupplier {
   //region 视频彩信

    /**
     * 创建短信连接
     *
     * @param smsSetting
     * @param http
     * @param request
     */
    @Override
    public void createMMSTemplateConnect(SmsSetting smsSetting, HttpHelper http, CreateMMSTemplateRequest request) {
        super.createMMSTemplateConnect(smsSetting, http, request);
        try {
            SortedMap<String, Object> objs = new TreeMap<>();
            String timestamp = DateTimeUtil.ToTimestamp(LocalDateTime.now());
            String nonce = Md5Helper.StrToMd5AllToLower(timestamp);
            objs.put("uid", smsSetting.getUserId());
            objs.put("timestamp", timestamp);
            objs.put("nonce", nonce);
            objs.put("sign", SHAHelper.SHA256Encrypt(nonce+timestamp+smsSetting.getPassword()).toUpperCase());
            SortedMap<String, Object> bodyObjs = new TreeMap<>();
            bodyObjs.put("subject", request.getTemplateName());
            if (!StringUtils.isEmpty(request.getSubject())) {
                bodyObjs.put("name", request.getSubject());
            }
            bodyObjs.put("expire", 30);
            bodyObjs.put("m", request.getHasParameterVariable() ? 1 : 0);
            bodyObjs.put("mms", getBodyForDiYang(smsSetting, request.getAttachments(), request.getHasParameterVariable(),false).getT1());
            objs.put("body", bodyObjs);
            http.data = JsonUtil.obj2String(objs);
        } catch (Exception ex) {
            throw new AllowException("处理参数异常");
        }

    }

    /**
     * 获取创建短信返回值
     *
     * @param ret
     * @return
     */
    @Override
    public CreateMMSTemplateResult getCreateMMSTemplateResult(HttpReturn ret) {
        try {
            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|Code");
            var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|Msg");
            CreateMMSTemplateResult result = new CreateMMSTemplateResult();
            result.setCode(code);
            result.setMessage(message);
            if (ret.isSuccess()) {
                result.setTemplateId(SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|Body.MmsId"));
            }
            return result;
        } catch (Exception ex) {
            throw new AllowException("获取结果异常");
        }
    }

    @Override
    public void findMMSTemplateConnect(SmsSetting smsSetting, HttpHelper http, FindMMSTemplateStatusRequest request) {
        super.findMMSTemplateConnect(smsSetting, http, request);
        try {
            TreeMap<String, Object> objs = new TreeMap<>();
            String timestamp = DateTimeUtil.ToTimestamp(LocalDateTime.now());
            String nonce = Md5Helper.StrToMd5AllToLower(timestamp);
            TreeMap<String, String>  body = new TreeMap<>();
            body.put("mmsid", request.getTemplateId());
            objs.put("uid", smsSetting.getUserId());
            objs.put("timestamp", timestamp);
            objs.put("nonce", nonce);
            objs.put("sign", SHAHelper.SHA256Encrypt(nonce+timestamp+smsSetting.getPassword()).toUpperCase());
            objs.put("body", body);
            http.data = JsonUtil.obj2String(objs);
        } catch (Exception ex) {
            throw new AllowException("处理参数异常");
        }
    }

    @Override
    public FindMMSTemplateStatusResult getFindMMSTemplateResult(HttpReturn ret) {
        try {
            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|Code");
            var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|Msg");
            FindMMSTemplateStatusResult result = new FindMMSTemplateStatusResult();
            result.setCode(code);
            result.setMessage(message);
            if (ret.isSuccess()) {
                var status = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|Body.State");
                var statusObj = getTemplateDiYangStatus(status);
                result.setStatus(statusObj.getT1());
                result.setThirdStatus(status);
                result.setThirdStatusName(statusObj.getT2());
            }
            return result;
        } catch (Exception ex) {
            throw new AllowException("获取结果异常");
        }

    }


    /**
     * @param smsSetting
     * @param request
     */
    @Override
    public void sendMMSConnect(SmsSetting smsSetting, HttpHelper http, MMSV2Request request) {
        try {
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            String timestamp = DateTimeUtil.ToTimestamp(LocalDateTime.now());
            var nonce = request.getSubmitNo();
            Map<String, Object> body = new HashMap<>();
            body.put("mmsid", request.getTemplateId());
            if (!request.isHasParameterVariable())
            {
                body.put("mobiles", String.join(",", request.getMobiles()));
            }
            else
            {
                http.url = http.url + "m";
                body.put("map", GetDynamicVarsForDiYang(smsSetting, request));
            }
            objs.put("uid", smsSetting.getUserId());
            objs.put("timestamp", timestamp);
            objs.put("nonce", nonce);
            objs.put("sign", SHAHelper.SHA256Encrypt(nonce + timestamp + smsSetting.getPassword()).toUpperCase());
            objs.put("body", body);
            http.data = JsonUtil.obj2String(objs);
        } catch (Exception ex) {
            throw new AllowException("处理参数异常");
        }
    }

    /**
     * @param ret
     */
    @Override
    public MMSV2SendResult getSendMMSResult(HttpReturn ret) {
        try {
            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|Code");
            var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|Msg");
            MMSV2SendResult result = new MMSV2SendResult();
            result.setCode(code);
            result.setMessage(message);
            if (ret.isSuccess()) {
                result.setBatchId(SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|Body.MsgId"));
            }
            return result;
        } catch (Exception ex) {
            throw new AllowException("获取结果异常");
        }
    }

    /**
     * 获取body
     *
     * @param attachments
     * @param isParameterVariable
     * @return
     */
    private Tuple2<Object, List<String>> getBodyForDiYang(SmsSetting smsSetting,List<List<VideoMMSAttachmentsRequest>> attachments, boolean isParameterVariable,boolean isSend) {
        List<Map<String, List<Map<String, String>>>> mms = new ArrayList<>();
        List<String> allVariables = new ArrayList<>();
        Tuple2<Integer, Integer>  hasFirstText = null;
        Tuple2<Integer, Integer>  hasLastText = null;
        for (int index = 0; index < attachments.size(); index++) {
            List<Map<String, String>> obj = new ArrayList<>();
            for (int subIndex = 0; subIndex < attachments.get(index).size(); subIndex++) {
                VideoMMSAttachmentsRequest subItem = attachments.get(index).get(subIndex);
                if (subItem.getType().equals(AttachmentType.TEXT.getCode())) {
                    if (isParameterVariable) {
                        Pattern pattern = Pattern.compile("\\{\\{(.*?)\\}\\}");
                        Matcher matcher= pattern.matcher(subItem.getContent());
                        StringBuffer sb = new StringBuffer();
                        int count = 0;
                        while (matcher.find()) {
                            String value =matcher.group(1);
                            int variableIndex = allVariables.indexOf(value);
                            if(variableIndex==-1){
                                allVariables.add(value);
                            }
                            matcher.appendReplacement(sb, "\\$p" + allVariables.indexOf(value));
                        }
                        matcher.appendTail(sb);
                        subItem.setContent(sb.toString());
                    }
                    Map<String, String> textMap = new HashMap<>();
                    textMap.put("type", "text");
                    textMap.put("content", subItem.getContent());
                    obj.add(textMap);
                    if (hasFirstText == null) {
                        hasFirstText = Tuples.of(index, subIndex);
                    }
                    hasLastText = Tuples.of(index, subIndex);
                } else {
                    // Assuming getDiYanType and GetFileUrlAsBase64 methods are defined elsewhere
                    Map<String, String> fileMap = new HashMap<>();
                    fileMap.put("type", getDiYanType(subItem.getType(), subItem.getContent()));
                    if(isSend){
                        fileMap.put("content", subItem.getContent());
                    }else{
                        fileMap.put("content", GetFileUrlAsBase64(subItem.getContent()));
                    }
                    obj.add(fileMap);
                }
            }
            Map<String, List<Map<String, String>>> dicObj = new HashMap<>();
            dicObj.put("attachments", obj);
            mms.add(dicObj);
        }
        if (hasLastText == null) {
            List<Map<String, String>> firstAttachments = mms.get(0).get("attachments");
            Map<String, String> textMap = new HashMap<>();
            textMap.put("type", "text");
            textMap.put("content", "【" + smsSetting.getSign() + "】拒收请回复R");
            firstAttachments.add(0, textMap);
            mms.get(0).put("attachments", firstAttachments);
        } else {
            if (hasFirstText != null) {
                Map<String, String> textAttachments = mms.get(hasFirstText.getT1()).get("attachments").get(hasFirstText.getT2());
                String content = textAttachments.get("content");
                textAttachments.put("content", "【" + smsSetting.getSign() + "】" + content);
                mms.get(hasFirstText.getT1()).get("attachments").set(hasFirstText.getT2(), textAttachments);
            }
            if (hasLastText != null) {
                Map<String, String> textAttachments = mms.get(hasLastText.getT1()).get("attachments").get(hasLastText.getT2());
                String content = textAttachments.get("content");
                textAttachments.put("content", content + "拒收请回复R");
                mms.get(hasLastText.getT1()).get("attachments").set(hasLastText.getT2(), textAttachments);
            }
        }
        return Tuples.of(mms,allVariables);
    }

    /**
     * 获取type
     *
     * @param type
     * @return
     */
    private String getDiYanType(Integer type, String url) {
        switch (type)
        {
            case 0:
                return "text";
            default:
                if (StringUtils.isEmpty(url))
                {
                    return "";
                }
                else
                {
                    String[] parts = url.split("\\.");
                    String extension = parts[parts.length - 1];
                    return ("file/"+extension).toLowerCase();
                }
        }
    }

    /**
     * 网络地址转base64
     * @param fileUrl
     * @return
     */
    private String GetFileUrlAsBase64(String fileUrl){
        try (CloseableHttpClient httpClient = HttpClients.createDefault()){
            HttpGet httpGet = new HttpGet(fileUrl);
            CloseableHttpResponse response = httpClient.execute(httpGet);
            InputStream inputStream = response.getEntity().getContent();
            ByteArrayOutputStream outputStream = new ByteArrayOutputStream();
            byte[] buffer = new byte[1024];
            int bytesRead;
            while ((bytesRead = inputStream.read(buffer)) != -1) {
                outputStream.write(buffer, 0, bytesRead);
            }
            byte[] fileContent = outputStream.toByteArray();
            return Base64.getEncoder().encodeToString(fileContent);
        } catch (IOException ex){
            throw new AllowException("获取资源内容失败");
        }
    }


    /**
     * 发送彩信的入参
     * @param smsSetting
     * @param model
     * @return
     */
    private  List<Object> GetDynamicVarsForDiYang(SmsSetting smsSetting, MMSV2Request model) {
        List<String> allVariables = new ArrayList<>();
        if (model.isHasParameterVariable()) {
            allVariables = (getBodyForDiYang(smsSetting, model.getAttachments(), model.isHasParameterVariable(),true)).getT2();
        }
        //region  处理参数
        List<Object> objList = new ArrayList<>();
        for (var item : model.getMobileAndParameters()) {

            Map<String, Object> dynamicVar = new HashMap<>();
            dynamicVar.put("mobile", item.getMobile());
            List<Object> parameters = new ArrayList<>();
            for (int i = 0; i < allVariables.size(); i++) {
                var element = allVariables.get(i);
                Optional<Object> inFor = Optional.ofNullable(item.getParameter().get(element));
                if (inFor.isPresent()) {
                    parameters.add(new HashMap<String, Object>() {{
                        put("type", "text");
                        put("content", inFor.get());
                    }});
                } else {
                    parameters.add(new HashMap<String, Object>() {{
                        put("type", "text");
                        put("content", "");
                    }});
                }

            }
            dynamicVar.put("parameters", parameters);
            objList.add(dynamicVar);
        }
        //endregion
        return objList;
    }

    /**
     * 获取模板状态
     * @param status
     * @return
     */
    private static Tuple2<Integer, String> getTemplateDiYangStatus(String status)
    {
        switch (status)
        {
            case "0":
                return Tuples.of(MMSTemplateStatus.PENDING_REVIEW.getCode(),"待审核");
            case "1":
                return Tuples.of(MMSTemplateStatus.AUDIT_SUCCESS.getCode(),"审核通过");
            case "2":
                return  Tuples.of(MMSTemplateStatus.AUDIT_REJECT.getCode(),"审核驳回");
            case "3":
                return Tuples.of(MMSTemplateStatus.AUDIT_FAIL.getCode(),"已失效");
            default:
                return Tuples.of(MMSTemplateStatus.NONE.getCode(),"未知的状态");
        }
    }
    //endregion
}
