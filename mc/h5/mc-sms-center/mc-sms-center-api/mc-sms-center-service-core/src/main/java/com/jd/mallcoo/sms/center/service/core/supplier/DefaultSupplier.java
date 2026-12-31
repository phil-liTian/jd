package com.jd.mallcoo.sms.center.service.core.supplier;

import com.google.common.base.Stopwatch;
import com.jd.mallcoo.sms.center.common.enums.SMSInterfaceType;
import com.jd.mallcoo.sms.center.common.enums.setting.ThirdPushMethodEnum;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.GuidUtil;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.*;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandardArg;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.contract.request.*;
import com.jd.mallcoo.sms.center.service.contract.response.CreateMMSTemplateResult;
import com.jd.mallcoo.sms.center.service.contract.response.FindMMSTemplateStatusResult;
import com.jd.mallcoo.sms.center.service.contract.response.MMSV2SendResult;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import com.jd.mallcoo.sms.center.service.core.Utils.SmsHelper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

import java.net.URLDecoder;
import java.nio.charset.Charset;
import java.nio.charset.StandardCharsets;
import java.security.NoSuchAlgorithmException;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.TimeUnit;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2023-07-27
 */
@Component("defaultSupplier")
public class DefaultSupplier implements SupplierInterface {
    //region 普通短信
    /**
     * 初始化参数
     */
    @Override
    public void  connect(HttpHelper http,SmsSetting smsSetting,String content,String mobile){
        try {
            var time = LocalDateTime.now();
            String random = String.valueOf(new Random().nextInt(100000000) + 1);
            List<String> objList = new ArrayList<>();
            for (var smsNonstandardArg : smsSetting.getSmsNonstandard().getSmsNonstandardArgs()) {
                objList.add(getParameter(smsSetting,smsNonstandardArg, time,random,content,mobile));
            }
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentEncodingOther()))
            {
                objList = processArgs(smsSetting.getSmsNonstandard().getContentEncodingOther(), objList);
            }
            http.setParameter(objList);
        }catch (Exception ex){
            throw new AllowException("解析请求值失败：" + ex.getMessage());
        }
    }

    @Override
    public HttpReturn sendRequest(HttpHelper http,HttpReturn ret) {
        Stopwatch stopwatch = Stopwatch.createStarted();
        try {
            ret.setUrl(http.url);
            ret.setRequest(http.data);
            var response = http.send();
            ret.setResponse(response);
        }catch (Exception ex) {
            ret.setSuccess(false);
            ret.setResponse(ex.getMessage());
            ret.setException(ex);
            ret.setHasException(true);
        } finally {
            stopwatch.stop();
            ret.setMills(stopwatch.elapsed(TimeUnit.MILLISECONDS));
        }
        return ret;
    }

    /**
     * 处理返回值
     */
    @Override
    public HttpReturn receiveResponse(HttpReturn ret,SmsSetting smsSetting) {
        try {
            SmsHelper.checkResponse(smsSetting,ret);
            if(ret.isSuccess()&&!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getMsgIdPath())){
                ret.setThirdMsgId(SmsHelper.getJsonXmlStringPath(ret.getResponse(), smsSetting.getSmsNonstandard().getMsgIdPath()));
            }
        }catch (Exception ex){
            ret.setSuccess(false);
            ret.setException(ex);
            ret.setHasException(true);
        }
        return ret;

    }

    /**
     *
     * @return
     */
    private  List<String> processArgs(String contentEncodingOther, List<String> args) throws NoSuchAlgorithmException {
        if (contentEncodingOther.equals("gzfc")) {
            String time = LocalDateTime.now().format(DateTimeFormatter.ofPattern("MMddHHmmss"));
            args.set(4, time);
            args.set(1, Md5Helper.StrToMd5AllToUpper("302782" + args.get(1) + time));
        }
        if (contentEncodingOther.equals("gzfcyx")) {
            String time = LocalDateTime.now().format(DateTimeFormatter.ofPattern("MMddHHmmss"));
            args.set(4, time);
            args.set(1, Md5Helper.StrToMd5AllToUpper("304313" + args.get(1) + time));
        }
        if (contentEncodingOther.equals("thc")) {
            String[] ms = args.get(3).split("[,%]2c", -1);
            if (ms[0].equals("1")) {
                ms[1] = args.get(0);
            }
            StringBuilder sb = new StringBuilder();
            for (int i = 1; i < ms.length; i++) {
                sb.append(String.format("&key%d=%s", i, ms[i]));
            }
            args.set(4, ms[0]);
            args.set(3, sb.toString());
        }
        if (contentEncodingOther.equals("longshen")) {
            try {
                String context = URLDecoder.decode(args.get(3), StandardCharsets.UTF_8.toString());
                StringBuilder strhex = new StringBuilder();
                byte[] bytSource = context.getBytes(StandardCharsets.UTF_8);
                for (byte b : bytSource) {
                    strhex.append(String.format("%02X", b));
                }
                args.set(3, strhex.toString());
            } catch (Exception e) {
                e.printStackTrace();
            }
        }
        return args;
    }
    /**
     * 获取参数
     * @return
     */
    public String getParameter(SmsSetting smsSetting,SmsNonstandardArg smsNonstandardArg, LocalDateTime nowTime, String random,String content,String mobile) {
        try {
            var smsContent = "";
            switch (smsNonstandardArg.getName()) {
                case "账号":

                case "帐号":
                    return smsSetting.getUserId();
                case "密码":
                    return smsSetting.getPassword();
                case "密码(组合)":
                    String pwd = MessageFormat.format("{0}00000000{1}{2}", smsSetting.getUserId(), smsSetting.getPassword(), DateTimeUtil.format(nowTime, "MMddHHmmss"));
                    return Md5Helper.StrToMd5AllToLower(pwd);
                case "密码(MD5加密)":
                    return Md5Helper.StrToMd5AllToLower(smsSetting.getPassword());
                case "密码(MD5加密大写)":
                    return Md5Helper.StrToMd5AllToUpper(smsSetting.getPassword());
                case "手机号":
                    return mobile;
                case "短信内容":
                    if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getSmsContentTemplate())) {
                        smsContent = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);

                        if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentEncoding())) {
                            smsContent = UrlHelper.urlEncodeToLowerCase(smsContent, smsSetting.getSmsNonstandard().getContentEncoding());
                        } else if (smsSetting.getSmsNonstandard().getSmsInterfaceType() == SMSInterfaceType.HTTP_GET) {
                            smsContent = UrlHelper.urlEncodeToLowerCase(smsContent);
                        }
                    }
                    return smsContent;
                case "短信内容（code）":
                    return getCode(content);
                case "短信内容(GBK编码)":
                    smsContent = content;
                    if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getSmsContentTemplate())) {
                        smsContent = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);
                    }
                    smsContent = UrlHelper.urlEncodeToLowerCase(smsContent, "GBK");
                    return smsContent;
                case "短信内容(UTF8编码)":
                    smsContent = content;
                    if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getSmsContentTemplate())) {
                        smsContent = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), smsContent);
                    }
                    smsContent = UrlHelper.urlEncodeToLowerCase(smsContent);
                    return smsContent;
                case "短信内容(UTF8-Base64)":
                case "短信内容(Base64)":
                    smsContent = content;
                    if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getSmsContentTemplate())) {
                        smsContent = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);
                    }
                    smsContent = Base64Helper.Base64Encode(smsContent);
                    return smsContent;
                case "短信内容Base64":
                    smsContent = "";
                    if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getSmsContentTemplate())) {
                        smsContent = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);
                    }
                    if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentEncoding())) {
                        smsContent = Base64Helper.Base64Encode(content, Charset.forName(smsSetting.getSmsNonstandard().getContentEncoding()));
                    } else if (smsSetting.getSmsNonstandard().getSmsInterfaceType() == SMSInterfaceType.HTTP_GET) {
                        smsContent = Base64Helper.Base64Encode(content);
                    }
                    return smsContent;
                case "GuidToStringN":
                case "Guid":
                    return GuidUtil.NewGuid();
                case "时间戳"://非正式时间戳yyyyMMddHHmmss
                    return DateTimeUtil.format(nowTime, "yyyyMMddHHmmss");
                case "时间戳(MMddHHmmss)"://非正式时间戳MMddHHmmss
                    return DateTimeUtil.format(nowTime, "MMddHHmmss");
                case "MD5(UserId+Password+时间戳毫秒)":
                    String sign = smsSetting.getUserId() + smsSetting.getPassword() + DateTimeUtil.ToTimestampMs(nowTime);
                    return Md5Helper.StrToMd5AllToLower(sign);
                case "MD5(UserId+时间戳(秒)+Password)":
                    sign = smsSetting.getUserId()  + DateTimeUtil.ToTimestamp(nowTime)+smsSetting.getPassword();
                    return Md5Helper.StrToMd5AllToLower(sign);
                case "签名MD5":
                    sign = smsSetting.getUserId() + smsSetting.getPassword() + DateTimeUtil.format(nowTime, "yyyyMMddHHmmss");
                    return Md5Helper.StrToMd5AllToUpper(sign);
                case "签名MD5L":
                    sign = smsSetting.getUserId() + smsSetting.getPassword() + DateTimeUtil.format(nowTime, "yyyyMMddHHmmss");
                    return Md5Helper.StrToMd5AllToLower(sign);
                case "密码MD5（密码+时间）":
                    String pwdAndTime = smsSetting.getPassword() + DateTimeUtil.format(nowTime, "yyyyMMddHHmmss");
                    return Md5Helper.StrToMd5AllToLower(pwdAndTime);
                case "密码MD5（密码MD5+时间）":
                    String pwdMd5AndTime = Md5Helper.StrToMd5AllToLower(smsSetting.getPassword()) + DateTimeUtil.format(nowTime, "yyyyMMddHHmmss");
                    return Md5Helper.StrToMd5AllToLower(pwdMd5AndTime);
                case "签名MD5-2":
                    var md5Pwd = Md5Helper.StrToMd5AllToLower(smsSetting.getPassword());
                    var md5Sign = Md5Helper.StrToMd5AllToLower(smsSetting.getUserId() + md5Pwd + DateTimeUtil.ToTimestamp(nowTime));
                    return md5Sign;
                case "流水号"://信息编号，流水号（时间戳加随机数）
                    var serialNo = MessageFormat.format("{0}{1}", DateTimeUtil.ToTimestamp(nowTime), new Random().nextInt(100000 - 10000 + 1)) + 10000;
                    return serialNo;
                case "时间戳1"://真正时间戳，精确到秒
                    return DateTimeUtil.ToTimestamp(nowTime);
                case "时间戳（毫秒）"://真正时间戳，精确到秒
                    return DateTimeUtil.ToTimestampMs(nowTime);
                case "sign10911":
                    pwdAndTime = smsSetting.getUserId() + smsSetting.getPassword() + DateTimeUtil.ToTimestampMs(nowTime);
                    return Md5Helper.StrToMd5AllToLower(pwdAndTime);
                case "短信内容10911":
                    List<String> list = new ArrayList<>();
                    String[] mobileList = mobile.split(",");

                    for (var phone : mobileList) {
                        Map<String, String> param = new LinkedHashMap<>();
                        param.put("mobile", phone);
                        param.put("msgid", DateTimeUtil.ToTimestamp(nowTime) + "" + new Random().nextInt(90000) + 10000);
                        param.put("exno", "");
                        list.add(JsonUtil.obj2String(param));
                    }
                    return String.join(",", list);
                case "token10460": //10460专属token
                    var hp = new HttpHelper();
                    String data = "{\"appid\":\"n135c2rmzjtlezhzte\",\"secret\":\"ouhn8ktd7czqoea1pidlc723cr3rh2rr\"}";
                    hp.contentType = "application/json";
                    hp.data = data;
                    var result = hp.postRequest("http://spc.exands.com/api/access_token");
                    var token = SmsHelper.getJsonXmlStringPath(result, "json|data");
                    return token;
                case "Common"://10689
                    String apiKey = smsSetting.getUserId();//ApiKey
                    String timestamp = DateTimeUtil.ToTimestampMs(nowTime);
                    String secretKey = smsSetting.getPassword();//EncryptedSecretKey
                    String signature = SHAHelper.HMACSHA1Encrypt(apiKey + timestamp, secretKey, StandardCharsets.UTF_8).toLowerCase();
                    Map<String, Object> param = new LinkedHashMap<>();
                    param.put("client", new HashMap<>());
                    Map<String, String> auth = new LinkedHashMap<>();
                    auth.put("apiKey", apiKey);
                    auth.put("timestamp", timestamp);
                    auth.put("signature", signature);
                    param.put("auth", auth);
                    var commonJson = JsonUtil.obj2String(param);
                    byte[] bytes = commonJson.getBytes(StandardCharsets.UTF_8);
                    String common = BytesHelper.bytesToHex(bytes).toLowerCase();
                    return common;
                case "短信内容hex":
                    content = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);
                    return BytesHelper.bytesToHex(content.getBytes(StandardCharsets.UTF_8)).toLowerCase();
                case "短信内容(HEX)":
                    content = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);
                    return BytesHelper.StrToHex(content, "GB2312").toLowerCase();
                case "MLC_ScheduleDate"://上海美罗城
                    return UrlHelper.urlEncode(DateTimeUtil.format(nowTime.plusDays(-1), "yyyy-MM-dd HH:mm:ss"));
                case "MLC_deadLineTime"://上海美罗城
                    return UrlHelper.urlEncode(DateTimeUtil.format(nowTime.plusHours(2), "yyyy-MM-dd HH:mm:ss"));
                case "HSSJ_Sign":
                    var signList = new ArrayList<String>(Arrays.asList(DateTimeUtil.ToTimestamp(nowTime), DateTimeUtil.ToTimestamp(nowTime), "1515490893", "141", "f6a82cf0926d4ded915f2f3f5d76210e"));
                    Collections.sort(signList);
                    return SHAHelper.SHAEncrypt(String.join("", signList));
                case "HSSJ_Sign_Common":
                    var configs = smsNonstandardArg.getValue().split("_");
                    if (configs.length != 3)
                        return "";
                    else {
                        signList = new ArrayList<>(Arrays.asList(DateTimeUtil.ToTimestamp(nowTime),
                                DateTimeUtil.ToTimestamp(nowTime),
                                configs[0],
                                configs[1],
                                configs[2]));

                        Collections.sort(signList);
                        return SHAHelper.SHAEncrypt(String.join("", signList));
                    }
                case "HSSJ_Sign_235":
                    signList = new ArrayList<>(Arrays.asList(DateTimeUtil.ToTimestamp(nowTime),
                            DateTimeUtil.ToTimestamp(nowTime), "1515490991", "235", "0e3856b556f54cd3877881af56485625"));
                    Collections.sort(signList);
                    return SHAHelper.SHAEncrypt(String.join("", signList));
                case "HSSJ_SignNB1872":
                    signList = new ArrayList<>(Arrays.asList(DateTimeUtil.ToTimestamp(nowTime),
                            DateTimeUtil.ToTimestamp(nowTime), "1515490901", "149", "99714a6bb61b4aada4c6b6132b229384"));
                    Collections.sort(signList);
                    return SHAHelper.SHAEncrypt(String.join("", signList));
                case "HSSJ_Nonce":
                    return DateTimeUtil.ToTimestamp(nowTime);
                case "HSSJ_Content":
                    return getCode(content);
                case "RHZD_Msg":
                    List<Object> msglist = new ArrayList<>();
                    content = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);
                    content = UrlHelper.urlEncode(content);
                    if (mobile.contains(",")) {
                        for (int i = 0; i < mobile.split(",").length; i++) {
                            Map<String, String> msg = new LinkedHashMap<>();
                            msg.put("Phone", mobile.split(",")[i]);
                            msg.put("context", content);
                            msglist.add(msg);
                        }
                    } else {
                        Map<String, String> msg = new LinkedHashMap<>();
                        msg.put("Phone", mobile);
                        msg.put("context", content);
                        msglist.add(msg);
                    }
                    return JsonUtil.obj2String(msglist);
                case "AoZhong":
                    pwdMd5AndTime = Md5Helper.MD5Encrypt((Md5Helper.MD5Encrypt(smsSetting.getPassword(), 16).toLowerCase() + DateTimeUtil.format(nowTime, "HHmmssSSS")), 32);
                    return pwdMd5AndTime.toLowerCase();
                case "AoZhong_Time":
                    return DateTimeUtil.format(nowTime, "HHmmssSSS");
                case "DFYXSign":
                    String signStr = UrlHelper.urlEncode(MessageFormat.format("{0}{1}{2}{3}", smsSetting.getUserId(), Md5Helper.StrToMd5AllToLower(smsSetting.getPassword()), content, DateTimeUtil.ToTimestamp(nowTime))).replace("%20", "+");
                    return Md5Helper.StrToMd5AllToLower(signStr);
                case "mobileList":
                    return JsonUtil.obj2String(mobile.split(","));
                case "mobile&content":
                    String finalContent = content;
                    return String.join("&", Arrays.stream(mobile.split(",")).map(item -> MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), item + "=" + finalContent)).collect(Collectors.toList()));
                case "YMTLAccessKey":
                    pwd = Md5Helper.StrToMd5AllToUpper(smsSetting.getPassword() + "SMmsEncryptKey");
                    var Phone = "";
                    if (!StringUtils.isEmpty(mobile)) {
                        Phone = mobile.split(smsSetting.getSmsNonstandard().getMobileSpit())[0];
                    }

                    Map<String, String> dic = new LinkedHashMap<>();
                    dic.put("AccountId", smsSetting.getUserId());
                    dic.put("PhoneNos", Phone);
                    dic.put("Password", pwd);
                    dic.put("Random", random);
                    dic.put("Timestamp", DateTimeUtil.ToTimestamp(nowTime));
                    StringBuilder stringBuilder = new StringBuilder();
                    for (Map.Entry<String, String> entry : dic.entrySet()) {
                        stringBuilder.append(entry.getKey()).append("=").append(entry.getValue()).append("&");
                    }
                    String strEncrypt = stringBuilder.toString();
                    if (strEncrypt.endsWith("&")) {
                        strEncrypt = strEncrypt.substring(0, strEncrypt.length() - 1);
                    }
                    return SHAHelper.SHA256Encrypt(strEncrypt).toLowerCase();
                case "RandomInt":
                    return random;
                case "SmsSign":
                    return smsSetting.getSign();
                case "MsToken":
                    var secret = smsSetting.getPassword();
                    return SHAHelper.SHAEncrypt("account=" + smsSetting.getUserId() + "&ts=" + DateTimeUtil.format(nowTime, "yyyyMMddHHmmss") + "&secret=" + secret);
                case "JHHDContent":
                    List<String> con = new ArrayList<>();
                    if (!StringUtils.isEmpty(mobile)) {
                        var arr = mobile.split(smsSetting.getSmsNonstandard().getMobileSpit());
                        if (arr != null && arr.length > 0) {
                            for (var item : arr) {
                                con.add(smsNonstandardArg.getValue().replace("{0}", item).replace("{1}", content));
                            }
                        }
                    }
                    if (!CollectionUtils.isEmpty(con)) {
                        return String.join(",", con);
                    }
                    return "";
                case "时间(yyyy-MM-dd HH:mm:ss)"://时间yyyy-MM-dd HH:mm:ss
                    return DateTimeUtil.format(nowTime, "yyyy-MM-dd HH:mm:ss");
                case "回调地址"://时间yyyy-MM-dd HH:mm:ss
                    return smsSetting.getThirdPushMethod()== ThirdPushMethodEnum.PUSH? smsSetting.getReportUrl():"";
                default:
                    return smsNonstandardArg.getValue();
            }
        } catch (Exception ex) {
            throw new AllowException("解析返回值失败：" + ex.getMessage());
        }
    }


    /**
     * 取短信验证码
     * @return
     */
    public String getCode(String content)
    {
        Pattern pattern = Pattern.compile("\\d+"); // 匹配一个或多个数字
        Matcher matcher = pattern.matcher(content);

        while (matcher.find()) {
            String number = matcher.group();
            if(number.length()>=4){
               return  number;
            }
        }
        return  "";
    }
    //endregion

    //region 视频彩信

    /**
     * 创建模板
     * @param smsSetting
     * @param request
     * @return
     */
    @Override
    public void createMMSTemplateConnect(SmsSetting smsSetting,HttpHelper http, CreateMMSTemplateRequest request) {
        var url = smsSetting.getSmsNonstandard().getSmsNonstandardArgs().stream()
                .filter(s -> s.getName().equals("Add_MMS_Template_Url")).findFirst().orElse(null).getValue();
        if (StringUtils.isEmpty(url)) {
            throw new AllowException(MessageFormat.format("未找到【{0}】视频彩信创建模板配置", request.getMallId()));
        }
        http.url=url;
    }

    @Override
    public CreateMMSTemplateResult getCreateMMSTemplateResult(HttpReturn ret)
    {
        return  null;
    }

    /**
     *
     * @param smsSetting
     * @param http
     * @param request
     */
    @Override
    public void findMMSTemplateConnect(SmsSetting smsSetting,HttpHelper http, FindMMSTemplateStatusRequest request)
    {
        var url = smsSetting.getSmsNonstandard().getSmsNonstandardArgs().stream()
                .filter(s -> s.getName().equals("Find_MMS_Template_Url")).findFirst().orElse(null).getValue();
        if (StringUtils.isEmpty(url)) {
            throw new AllowException(MessageFormat.format("未找到【{0}】视频彩信查询模板状态配置",String.valueOf(request.getMallId())));
        }
        http.url=url;
    }
    @Override
    public FindMMSTemplateStatusResult getFindMMSTemplateResult(HttpReturn ret){
        return  null;
    }

    /**
     *
     * @param smsSetting
     * @param request
     */
    @Override
    public void sendMMSConnect(SmsSetting smsSetting,HttpHelper http, MMSV2Request request){

    }

    /**
     *
     * @param ret
     */
    @Override
    public MMSV2SendResult getSendMMSResult(HttpReturn ret){
        return  null;
    }
    //endregion

    //region 手机号处理
    @Override
    public String getMobile(String mobile) {
        var mobilesObj = mobile.split(",");
        return String.join(",", Arrays.stream(mobilesObj).map(item -> {
            var all_mobile = item.split("-");
            if (Arrays.stream(all_mobile).count() >= 2) {
                return all_mobile[all_mobile.length - 2] + all_mobile[all_mobile.length - 1];
            }else{
                return item;
            }
        }).distinct().collect(Collectors.toList()));
    }
    //endregion

    //region  告警短信

    @Override
    public void sendAlarmConnect(SmsSetting smsSetting, HttpHelper http, SendAlarmRequest request) {
        try {
            var time = LocalDateTime.now();
            String random = String.valueOf(new Random().nextInt(100000000) + 1);
            List<String> objList = new ArrayList<>();
            for (var smsNonstandardArg : smsSetting.getSmsNonstandard().getSmsNonstandardArgs()) {
                var param=getParameter(smsSetting,smsNonstandardArg, time,random,"",request.getMobile());
                if(StringUtils.isEmpty(param)){
                     param=getParameter(smsNonstandardArg,request);
                }
                objList.add(param);
            }
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentEncodingOther()))
            {
                objList = processArgs(smsSetting.getSmsNonstandard().getContentEncodingOther(), objList);
            }
            http.setParameter(objList);
        }catch (Exception ex){
            throw new AllowException("解析请求值失败：" + ex.getMessage());
        }
    }

    /**
     * 获取参数
     * @return
     */
    public String getParameter(SmsNonstandardArg smsNonstandardArg, SendAlarmRequest request) {
        try {
            switch (smsNonstandardArg.getName()) {
                case "商场名称":
                    return request.getMallName();
                case "商场ID":
                    return String.valueOf(request.getMallId());
                case "接口名称":
                    return request.getMethodName();
                default:
                    return smsNonstandardArg.getValue();
            }
        } catch (Exception ex) {
            throw new AllowException("解析返回值失败：" + ex.getMessage());
        }
    }
    //endregion
}
