package com.jd.mallcoo.sms.center.service.core.supplier;

import cn.hutool.json.JSONUtil;
import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.sms.center.common.enums.SmsSendTypeEnum;
import com.jd.mallcoo.sms.center.common.enums.SmsType;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.ExtendHelper;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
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
import java.security.NoSuchAlgorithmException;
import java.time.LocalDateTime;
import java.util.*;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import java.util.stream.Collectors;
import java.util.stream.IntStream;

/**
 * @author liuxiaoqing45
 * @date 2024-12-27
 */
@Component("MallCooOpenSupplier")
public class MallCooOpenSupplier extends DefaultSupplier {
    @Override
    public void connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile) {
        if(smsSetting.getSmsType()== SmsType.International){
            if (smsSetting.getSmsSendType() == SmsSendTypeEnum.MARKETING_SMS) {
                var mobiles = mobile.split(",");
                mobile = String.join(",", Arrays.stream(mobiles).map(item -> "00-" + item).distinct().collect(Collectors.toList()));
            } else {
                mobile = "00-" + mobile;
            }
        }
        //region 初始化入参
        try {
            var time = LocalDateTime.now();
            String random = String.valueOf(new Random().nextInt(100000000) + 1);
            List<String> objList = new ArrayList<>();
            for (var smsNonstandardArg : smsSetting.getSmsNonstandard().getSmsNonstandardArgs()) {
                objList.add(getParameter(smsSetting,smsNonstandardArg, time,random,content,mobile));
            }
            JSONObject jsonObject = JSON.parseObject(http.data);
            for (String key: jsonObject.keySet()) {
                String value = jsonObject.getString(key);
                for (int i = 0; i < objList.size(); i++) {
                    value = value.replace("{" + i + "}", objList.get(i));
                }
                jsonObject.put(key, value);
            }
            String timeStamp=DateTimeUtil.format(time,"yyyyMMddHHmmss");
            http.data=JsonUtil.obj2String(jsonObject);
            http.headers=Arrays.asList("AppID:"+smsSetting.getCompanyId(),"PublicKey:"+smsSetting.getUserId(),"TimeStamp:"+ timeStamp,"Sign:"+getSign(smsSetting.getUserId(),smsSetting.getPassword(),http.data,timeStamp));
            //http.setParameter(objList);
        }catch (Exception ex){
            throw new AllowException("解析请求值失败：" + ex.getMessage());
        }
        //endregion
    }

    private  String getSign(String publicKey,String privateKey,String jsonData,String timeStamp) throws NoSuchAlgorithmException {
        var encryptString = "{publicKey:" + publicKey +
                ",timeStamp:" + timeStamp +
                ",data:" + jsonData +
                ",privateKey:" + privateKey + "}";
         var  md5Str= Md5Helper.StrToMd5AllToUpper(encryptString);
        if (md5Str == "" || md5Str.length() < 30)
        {
            return "";
        }
        else
        {
            return md5Str.substring(8,24);
            //0 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 21 22 23 24 25 26 27 28 29 30 31 32
            //                1 2  3 4  5  6  7  8  9  10 11 12 13 14 15 16
        }
    }
    //region 视频彩信
    /**
     * 创建短信连接
     * @param smsSetting
     * @param http
     * @param request
     */
    @Override
    public void createMMSTemplateConnect(SmsSetting smsSetting, HttpHelper http, CreateMMSTemplateRequest request) {
        super.createMMSTemplateConnect(smsSetting,http,request);
        try {
            var ts= ExtendHelper.ToTimestampByLong(LocalDateTime.now());
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            objs.put("mallID", smsSetting.getMallId());
            objs.put("sign", smsSetting.getSign());
            objs.put("subject", request.getTemplateName());
            objs.put("templateName", request.getTemplateName());
            var  body= getCreateBody(request.getAttachments(), request.getHasParameterVariable(),false).getT1();
            objs.put("contents",body);
            http.data= JsonUtil.obj2String(objs);
            String timeStamp=DateTimeUtil.format(LocalDateTime.now(),"yyyyMMddHHmmss");
            http.headers=Arrays.asList("AppID:"+smsSetting.getCompanyId(),"PublicKey:"+smsSetting.getUserId(),"TimeStamp:"+ timeStamp,"Sign"+getSign(smsSetting.getUserId(),smsSetting.getPassword(),http.data,timeStamp));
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
            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|m");
            var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|e");
            CreateMMSTemplateResult result = new CreateMMSTemplateResult();
            result.setCode(code);
            result.setMessage(message);
            if(ret.isSuccess()){
                result.setTemplateId(SmsHelper.getJsonXmlStringPath(ret.getResponse(),"json|d.templateCode"));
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
            var ts=ExtendHelper.ToTimestamp(LocalDateTime.now());
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            objs.put("mallID", smsSetting.getMallId());
            objs.put("templateCode", request.getTemplateId());
            http.data = JsonUtil.obj2String(objs);
            String timeStamp=DateTimeUtil.format(LocalDateTime.now(),"yyyyMMddHHmmss");
            http.headers=Arrays.asList("AppID:"+smsSetting.getCompanyId(),"PublicKey:"+smsSetting.getUserId(),"TimeStamp:"+ timeStamp,"Sign"+getSign(smsSetting.getUserId(),smsSetting.getPassword(),http.data,timeStamp));
        }catch (Exception ex)
        {
            throw new AllowException("处理参数异常");
        }
    }

    @Override
    public FindMMSTemplateStatusResult getFindMMSTemplateResult(HttpReturn ret){
        try {
            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|m");
            var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|e");
            FindMMSTemplateStatusResult result = new FindMMSTemplateStatusResult();
            result.setCode(code);
            result.setMessage(message);
            if(ret.isSuccess()) {
                var status = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|d.auditStatus");
                var statusMsg=SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|d.auditMsg");
                var statusObj = getTemplateStatus(status);
                result.setStatus(statusObj.getT1());
                result.setThirdStatus(status);
                result.setThirdStatusName(statusMsg);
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
            var ts=ExtendHelper.ToTimestamp(LocalDateTime.now());
            TreeMap<String, Object> objs = new TreeMap<>(Comparator.naturalOrder());
            objs.put("mallID", smsSetting.getMallId());
            objs.put("source", 0);
            objs.put("templateCode", request.getTemplateId());
            objs.put("receivers", getSendBody(request));
            http.data = JsonUtil.obj2String(objs);
            String timeStamp=DateTimeUtil.format(LocalDateTime.now(),"yyyyMMddHHmmss");
            http.headers=Arrays.asList("AppID:"+smsSetting.getCompanyId(),"PublicKey:"+smsSetting.getUserId(),"TimeStamp:"+ timeStamp,"Sign"+getSign(smsSetting.getUserId(),smsSetting.getPassword(),http.data,timeStamp));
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
            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|m");
            var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|e");
            MMSV2SendResult result = new MMSV2SendResult();
            result.setCode(code);
            result.setMessage(message);
            if(ret.isSuccess()){
                result.setBatchId(SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|d.reqId"));
            }
            return  result;
        }catch (Exception ex){
            throw  new AllowException("获取结果异常");
        }
    }

    /**
     * 处理手机号和参数
     * @param model
     * @return
     */
    private  Object getSendBody(MMSV2Request model)
    {

        List<Object> objlist = new ArrayList<>();
        if (model.isHasParameterVariable())
        {
            List<String> parameters =new ArrayList<>();
            parameters = getCreateBody(model.getAttachments(), model.isHasParameterVariable(),true).getT2();
            //region  处理参数
            for (var item : model.getMobileAndParameters())
            {

                Map<String, Object> dynamicVar = new HashMap();
                dynamicVar.put("phone", item.getMobile());
                dynamicVar.put("sequence", model.getSubmitNo());
                List<String> vars=new ArrayList<>();
                for (int i = 0; i < parameters.size(); i++)
                {
                    var element = parameters.get(i);
                    String infor = "";
                    try {
                        infor=item.getParameter().get(element).toString();
                    }catch (Exception ex){

                    }
                    vars.add(infor);
                }
                new HashMap<>(Map.of(
                        "key1", "value1",
                        "key2", 123,
                        "key3", true
                ));
                dynamicVar.put("variables", IntStream.range(0, vars.size())
                        .mapToObj(index -> new HashMap<>(Map.of(
                                "index", index+1,
                                "content", vars.get(index)
                        )))
                        // .mapToObj(index -> new AbstractMap.SimpleEntry<>(index+1, vars.get(index)))
                        .collect(Collectors.toList()));
                objlist.add(dynamicVar);
            }
            //endregion
        }else{
            for (var item :model.getMobiles()){
                Map<String, Object> dynamicVar = new HashMap();
                dynamicVar.put("phone", item);
                dynamicVar.put("sequence", model.getSubmitNo());
                objlist.add(dynamicVar);
            }
        }

        return objlist;
    }
    /**
     * 获取body
     * @param attachments
     * @param isParameterVariable
     * @return
     */
    private Tuple2<List<Object>, List<String>> getCreateBody(List<List<VideoMMSAttachmentsRequest>> attachments, boolean isParameterVariable,boolean isSend)
    {
        List<Object> body =new ArrayList<>();
        List<String> allVariables = new ArrayList<>();
        int sort = 1;
        for (var item: attachments) {
            for (var subItem : item)
            {
                int finalSort = sort;
                var exType=getExType(subItem.getType(),subItem.getContent());
                if (subItem.getType().equals(0))
                {
                    if (isParameterVariable)
                    {
                        Pattern pattern = Pattern.compile("\\{\\{(.*?)\\}\\}");
                        var content=subItem.getContent();
                        Matcher matcher = pattern.matcher(content);
                        while (matcher.find())
                        {
                            var r=matcher.group();
                            var value = matcher.group().replace("{{","").replace("}}","");
                            var index = allVariables.indexOf(value);
                            if (index > -1)
                            {
                                content=content.replaceFirst("\\{\\{"+value+"\\}\\}",Matcher.quoteReplacement("${txt_"+(index + 1)+"}"));
                            }
                            else
                            {
                                allVariables.add(value);
                                content=content.replaceFirst("\\{\\{"+value+"\\}\\}",Matcher.quoteReplacement("${txt_"+allVariables.size()+"}"));
                            }
                        }
                        subItem.setContent(content);
                    }
                    body.add(new HashMap<String, Object>(){{
                        put("type",exType);
                        put("index",finalSort);
                        put("name", "资源"+finalSort);
                        put("content",subItem.getContent());
                    }});
                }
                else
                {
                    body.add(new HashMap<String, Object>(){{
                        put("type",exType);
                        put("index", finalSort);
                        put("name", "资源"+finalSort);
                        if(isSend){
                            put("content",subItem.getContent());
                        }else{
                            put("content",GetFileUrlAsBase64(subItem.getContent()));
                        }
                    }});
                }
                sort++;
            }
        }
        return Tuples.of(body, allVariables);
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
     *获取ExType
     * @param type
     * @param url
     * @return
     */
    private  String getExType(Integer type, String url)
    {
        switch (type)
        {
            case 0:
                return "txt";
            default:
                if (StringUtils.isEmpty(url))
                {
                    return "";
                }
                else
                {
                    int startIndex = url.lastIndexOf(".")+1;
                    int endIndex=url.indexOf("?");
                    if(endIndex>-1){
                        return url.substring(startIndex, endIndex);
                    }
                    return url.substring(startIndex);
                }
        }
    }
    /**
     * map转待加密的明文
     * @param parameters
     * @param secret
     * @return
     */
    public String getCHUANGLANSign(Map<String, Object> parameters, String secret)
    {
        // 第一步：把字典按Key的字母顺序排序
        TreeMap<String, Object> dem = new TreeMap<>(parameters);
        StringBuilder builder = new StringBuilder();
        dem.forEach((k, v) -> {
            if (!"body".equals(k)) {
                if (v instanceof List) {
                    if (JSONUtil.toJsonStr(v).contains("{")) {
                        List<TreeMap> list = JSONUtil.toList(JSONUtil.toJsonStr(v), TreeMap.class);
                        builder.append(k).append("=").append(listTreeMapToString(list));
                    } else {
                        List<Object> list = JSONUtil.toList(JSONUtil.toJsonStr(v), Object.class);
                        builder.append(k).append("=").append(listObjectToString(list));
                    }
                } else {
                    builder.append(k).append("=").append(v);
                }
            }
        });
        return ExtendHelper.sha256(builder.toString(),secret);
    }
    /**
     * 对象list转化为list
     * @param list
     * @return
     */
    private String listTreeMapToString(List<TreeMap> list)
    {
        StringBuilder s = new StringBuilder("[");
        for (int i = 0; i < list.size(); i++) {
            s.append("{");
            list.get(i).forEach((k, v) -> {
                s.append(k.toString());
                s.append("=");
                s.append(v.toString());
            });
            s.append("}");
            if (i < list.size() - 1) {
                s.append(",");
            }
        }
        s.append("]");
        return s.toString();
    }
    /**
     * list转化为string
     * @param list
     * @return
     */
    private  String listObjectToString(List<Object> list)
    {
        StringBuilder s = new StringBuilder("[");
        for (int i = 0; i < list.size(); i++) {
            s.append(list.get(i).toString());
            if (i < list.size() - 1) {
                s.append(",");
            }
        }
        s.append("]");
        return s.toString();
    }
    /**
     * 获取模板状态
     * @param status
     * @return
     */
    private static Tuple2<Integer, String> getTemplateStatus(String status)
    {
        switch (status)
        {
            case "0":
                return Tuples.of(1, "平台审核中");
            case "1":
                return Tuples.of(2, "审核成功");
            case "2":
                return Tuples.of(-1, "审核失败");
            default:
                return Tuples.of(0, "未知的状态");
        }
    }
    //endregion
}

