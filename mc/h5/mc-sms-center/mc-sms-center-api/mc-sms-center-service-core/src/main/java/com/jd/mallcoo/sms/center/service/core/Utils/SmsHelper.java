package com.jd.mallcoo.sms.center.service.core.Utils;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONObject;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.google.common.base.Stopwatch;
import com.jd.mallcoo.sms.center.common.enums.SMSInterfaceType;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.ExtendHelper;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.contract.request.HttpReturn;
import com.jd.mallcoo.sms.center.service.contract.request.MMSFrameRequest;
import org.apache.commons.io.FilenameUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.util.CollectionUtils;

import java.io.ByteArrayOutputStream;
import java.io.InputStream;
import java.io.UnsupportedEncodingException;
import java.net.HttpURLConnection;
import java.net.URL;
import java.nio.charset.Charset;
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
 * @author lxq
 * @date 2023-05-23
 */
public class SmsHelper {

    /**
     * 通用请求
     * @param smsSetting
     * @param mobile
     * @param content
     * @return
     */
    public static HttpReturn Request(SmsSetting smsSetting, String mobile, String content) {
        Stopwatch stopwatch = Stopwatch.createStarted();
        var ret = new HttpReturn(smsSetting.getSmsNonstandard().getSmsInterfaceType().getDesc(), smsSetting.getBaseUrl(), content, smsSetting.getMallId(), mobile);
        try {
            List<String> objList = new ArrayList<>();
            objList = DefaultSMS(smsSetting, mobile, content);
            var http = new HttpHelper();
            //region 短信内容特殊处理   //暂不处理
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentEncodingOther())) {


            }
            //endregion
            //region 处理请求
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getHttpEncoding())) {
                http.encoding = smsSetting.getSmsNonstandard().getHttpEncoding();
            }
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentType())) {
                http.contentType = smsSetting.getSmsNonstandard().getContentType();
            }
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getUserAgent())) {
                if (smsSetting.getSmsNonstandard().getUserAgent().equals("空")) {
                    http.userAgent = null;
                } else {
                    http.userAgent = smsSetting.getSmsNonstandard().getUserAgent();
                }
            }
            var url = smsSetting.getBaseUrl();
            //endregion
            //region 请求
            if (smsSetting.getSmsNonstandard().getSmsInterfaceType() == SMSInterfaceType.HTTP_GET) {
                for (int i = 0; i < objList.size(); i++) {
                    url = url.replace("{" + i + "}", objList.get(i));
                }
                ret.setUrl(url);
                ret.setResponse(http.getRequest(url));
            } else {
                for (int i = 0; i < objList.size(); i++) {
                    url = url.replace("{" + i + "}", objList.get(i));
                }
                ret.setUrl(url);
                var webServiceTemplate = StringUtils.isEmpty(smsSetting.getSmsNonstandard().getWebServiceTemplate()) ? "" : smsSetting.getSmsNonstandard().getWebServiceTemplate();
                for (int i = 0; i < objList.size(); i++) {
                    webServiceTemplate = webServiceTemplate.replace("{" + i + "}", objList.get(i));
                }
                http.data = webServiceTemplate;
                ret.setRequest(webServiceTemplate);
                ret.setResponse(http.postRequest(url));
            }
            checkResponse(smsSetting,ret);
            //endregion
        } catch (Exception ex) {
            ret.setSuccess(false);
            ret.setException(ex);
            ret.setHasException(true);
        } finally {
            stopwatch.stop();
            ret.setMills(stopwatch.elapsed(TimeUnit.MILLISECONDS));
            return ret;
        }
    }

    /// <summary>
    /// 发送彩信
    /// </summary>
    /// <param name="smsSetting"></param>
    /// <param name="mobile"></param>
    /// <param name="content"></param>
    /// <param name="MMSFrames"></param>
    /// <returns></returns>
    public static HttpReturn RequestMMS(SmsSetting smsSetting, String mobile, String MMSTitle, List<MMSFrameRequest> MMSFrames, String mmsId)
    {
        Stopwatch stopwatch = Stopwatch.createStarted();
        var ret = new HttpReturn(
                smsSetting.getSmsNonstandard().getSmsInterfaceType().getDesc(),
                smsSetting.getBaseUrl(),
                "",
                smsSetting.getMallId(),
                mobile
        );
        try
        {
            List<String> objList =new ArrayList<>();
            //ret.Content = await MMSContent(smsSetting, MMSTitle, MMSFrames);
            objList = DefaultMMS(smsSetting, mobile, MMSTitle, MMSFrames, mmsId);

            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentEncodingOther()))
            {

            }
            ret.setRequestObj(objList);
            var http = new HttpHelper();
            //region 处理请求
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getHttpEncoding())) {
                http.encoding = smsSetting.getSmsNonstandard().getHttpEncoding();
            }
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentType())) {
                http.contentType = smsSetting.getSmsNonstandard().getContentType();
            }
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getUserAgent())) {
                if (smsSetting.getSmsNonstandard().getUserAgent().equals("空")) {
                    http.userAgent = null;
                } else {
                    http.userAgent = smsSetting.getSmsNonstandard().getUserAgent();
                }
            }
            var url = smsSetting.getBaseUrl();
            //endregion
            //region 请求
            if (smsSetting.getSmsNonstandard().getSmsInterfaceType() == SMSInterfaceType.HTTP_GET) {
                for (int i = 0; i < objList.size(); i++) {
                    url = url.replace("{" + i + "}", objList.get(i));
                }
                ret.setUrl(url);
                ret.setResponse(http.getRequest(url));
            } else {
                for (int i = 0; i < objList.size(); i++) {
                    url = url.replace("{" + i + "}", objList.get(i));
                }
                ret.setUrl(url);
                var webServiceTemplate = StringUtils.isEmpty(smsSetting.getSmsNonstandard().getWebServiceTemplate()) ? "" : smsSetting.getSmsNonstandard().getWebServiceTemplate();
                for (int i = 0; i < objList.size(); i++) {
                    webServiceTemplate = webServiceTemplate.replace("{" + i + "}", objList.get(i));
                }
                http.data = webServiceTemplate;
                ret.setRequest(webServiceTemplate);
                ret.setResponse(http.postRequest(url));
            }
            checkResponse(smsSetting,ret);
            //endregion
        }
        catch (Exception ex) {
            ret.setSuccess(false);
            ret.setException(ex);
            ret.setHasException(true);
        } finally {
            stopwatch.stop();
            ret.setMills(stopwatch.elapsed(TimeUnit.MILLISECONDS));
            return ret;
        }
    }

    //region 处理请求参数

    /**
     * 默认处理参数 -普通短信
     * @param smsSetting
     * @param mobile
     * @param content
     * @return
     */
    private static List<String> DefaultSMS(SmsSetting smsSetting, String mobile, String content) throws NoSuchAlgorithmException, UnsupportedEncodingException {
        List<String> objList = new ArrayList<>();
        var random = String.valueOf(new Random().nextInt(100000000-1+1 ))+1;
        var time= LocalDateTime.now();
        for (var smsNonstandardArg : smsSetting.getSmsNonstandard().getSmsNonstandardArgs())
        {
            switch (smsNonstandardArg.getName())
            {
                case "帐号":
                    objList.add(smsSetting.getUserId());
                    break;
                case "密码":
                    objList.add(smsSetting.getPassword());
                    break;
                case "密码(组合)":
                    String pwd = MessageFormat.format("{0}00000000{1}{2}", smsSetting.getUserId(), smsSetting.getPassword(), time.format(DateTimeFormatter.ofPattern("MMddHHmmss")));
                    objList.add(ExtendHelper.MD5Encrypt(pwd,32).toLowerCase());
                    break;
                case "密码(MD5加密)":
                    objList.add(ExtendHelper.MD5Encrypt(smsSetting.getPassword(),32).toLowerCase());
                    break;
                case "密码(MD5加密大写)":
                    objList.add(ExtendHelper.StrToMd5All(smsSetting.getPassword()));
                    break;
                case "手机号":
                    objList.add(mobile);
                    break;
                case "短信内容":
                    if(StringUtils.isEmpty(smsSetting.getSmsNonstandard().getSmsContentTemplate())){
                        objList.add("");
                    }else {
                        content = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);

                        if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentEncoding())) {
                            content = ExtendHelper.getEncode(content, Charset.forName(smsSetting.getSmsNonstandard().getContentEncoding()));
                        } else if (smsSetting.getSmsNonstandard().getSmsInterfaceType() == SMSInterfaceType.HTTP_GET) {
                            content = ExtendHelper.getEncode(content, Charset.defaultCharset());
                        }
                        objList.add(content);
                    }
                    break;
                case "短信内容（code）":
                    objList.add(content.substring(12, 4));
                    break;
                case "短信内容(GBK编码)":
                    if(StringUtils.isEmpty(smsSetting.getSmsNonstandard().getMmsContentTemplate())){
                        objList.add("");
                    }else {
                        content = MessageFormat.format(smsSetting.getSmsNonstandard().getMmsContentTemplate(), content);
                        content = ExtendHelper.getEncode(content, Charset.forName("GBK"));
                        objList.add(content);
                    }
                    break;
                case "短信内容(UTF8编码)":
                    if(StringUtils.isEmpty(smsSetting.getSmsNonstandard().getMmsContentTemplate())){
                        objList.add("");
                    }else {
                        content = MessageFormat.format(smsSetting.getSmsNonstandard().getMmsContentTemplate(), content);
                        content = ExtendHelper.getEncode(content, Charset.forName("utf-8"));
                        objList.add(content);
                    }
                    break;
                case "短信内容(UTF8-Base64)":
                case "短信内容(Base64)":
                    if(StringUtils.isEmpty(smsSetting.getSmsNonstandard().getMmsContentTemplate())){
                        objList.add("");
                    }else {
                        content = MessageFormat.format(smsSetting.getSmsNonstandard().getMmsContentTemplate(), content);
                        content = ExtendHelper.Base64Encode(content);
                        objList.add(content);
                    }
                    break;
                case "短信内容Base64":
                    if(StringUtils.isEmpty(smsSetting.getSmsNonstandard().getMmsContentTemplate())){
                        objList.add("");
                    }else {
                        if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentEncoding()))
                        {
                            content = ExtendHelper.Base64Encode(content,Charset.forName(smsSetting.getSmsNonstandard().getContentEncoding()));
                        }
                        else if (smsSetting.getSmsNonstandard().getSmsInterfaceType() == SMSInterfaceType.HTTP_GET)
                        {
                            content = ExtendHelper.Base64Encode(content);
                        }
                        objList.add(content);
                    }
                    break;
                case "GuidToStringN":
                     objList.add(UUID.randomUUID().toString().replace("-",""));
                    break;
                case "Guid":
                    objList.add(UUID.randomUUID().toString());
                    break;
                case "时间戳"://非正式时间戳yyyyMMddHHmmss
                    objList.add(time.format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")));
                    break;
                case "时间戳(MMddHHmmss)"://非正式时间戳MMddHHmmss
                    objList.add(time.format(DateTimeFormatter.ofPattern("MMddHHmmss")));
                    break;
                case "MD5(UserId+Password+时间戳毫秒)"://非正式时间戳MMddHHmmss
                    String sign = smsSetting.getUserId() + smsSetting.getPassword() + ExtendHelper.ToTimestampMs(time);
                    objList.add(ExtendHelper.MD5Encrypt(sign,32));
                    break;
                case "签名MD5":
                    String sign_1 = smsSetting.getUserId() + smsSetting.getPassword() + time.format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
                    objList.add(ExtendHelper.StrToMd5All(sign_1));
                    break;
                case "签名MD5L":
                    String sign_2 = smsSetting.getUserId() + smsSetting.getPassword() + time.format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
                    objList.add(ExtendHelper.MD5Encrypt(sign_2,32));
                    break;
                case "密码MD5（密码+时间）":
                    String pwdAndTime = smsSetting.getPassword() + time.format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
                    objList.add(ExtendHelper.MD5Encrypt(pwdAndTime,32));
                    break;
                case "密码MD5（密码MD5+时间）":
                    String pwdMd5AndTime = ExtendHelper.MD5Encrypt(smsSetting.getPassword(),32) + time.format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
                    objList.add(ExtendHelper.MD5Encrypt(pwdMd5AndTime,32));
                    break;
                case "签名MD5-2":
                    var md5Pwd = ExtendHelper.MD5Encrypt(smsSetting.getPassword(),32);
                    var md5Sign = ExtendHelper.MD5Encrypt(smsSetting.getUserId() + md5Pwd +ExtendHelper.ToTimestamp(time),32);
                    objList.add(md5Sign);
                    break;
                case "流水号"://信息编号，流水号（时间戳加随机数）
                    var serialNo = MessageFormat.format("{0}{1}",ExtendHelper.ToTimestamp(time) , new Random().nextInt(100000-10000+1))+10000;
                    objList.add(serialNo);
                    break;
                case "时间戳1"://真正时间戳，精确到秒
                    objList.add(ExtendHelper.ToTimestamp(time));
                    break;
                case "时间戳（毫秒）"://真正时间戳，精确到秒
                    objList.add(ExtendHelper.ToTimestampMs(time));
                    break;
                default:
                    break;
            }
        }
        return  objList;
    }


    /**
     *  默认处理参数 - 彩信
     * @param smsSetting
     * @param mobile
     * @param MMSTitle
     * @param MMSFrames
     * @param mmsId
     * @return
     */
    private static List<String> DefaultMMS(SmsSetting smsSetting, String mobile, String MMSTitle, List<MMSFrameRequest> MMSFrames, String mmsId) throws Exception {
        List<String> objs = new ArrayList<>();
        LocalDateTime time = LocalDateTime.now();
        var fream = "";//帧
        String smsContent = "";
            //region 彩信内容
        if (smsSetting.getMmsType()!=null)
        {
            if (!CollectionUtils.isEmpty(MMSFrames))
            {
                for (var item : MMSFrames)
                {
                    String frameTemplate = smsSetting.getSmsNonstandard().getMmsFrameTemplate();
                    if (item.getFramePlayTime() == 0)
                    {
                        frameTemplate = frameTemplate.replace("{Time}", String.valueOf(smsSetting.getSmsNonstandard().getMaxDur()));
                    }
                    else
                    {
                        frameTemplate = frameTemplate.replace("{Time}", String.valueOf(item.getFramePlayTime()));
                    }
                    // 图片
                    if (!StringUtils.isEmpty(item.getImgUrl()))
                    {
                        var imgBase64 = ConvertFileURLToBase64(item.getImgUrl());
                        var fileExt =  FilenameUtils.getExtension(item.getImgUrl());
                        frameTemplate = frameTemplate.replace("{ImgBase64}", imgBase64);
                        frameTemplate = frameTemplate.replace("{ImgExt-TU}", fileExt.toUpperCase().replace("{ImgExt-TL}", fileExt.toLowerCase()));
                    }
                    else
                    {
                        String imgXmlNode = getXmlElementNode(frameTemplate,"img");
                        if (!StringUtils.isEmpty(imgXmlNode))
                        {
                            frameTemplate = frameTemplate.replace(imgXmlNode, "");
                        }
                    }

                    // 视频
                    if (!StringUtils.isEmpty(item.getVideoUrl()))
                    {
                        var videoBase64 = ConvertFileURLToBase64(item.getVideoUrl());
                        var fileExt =  FilenameUtils.getExtension(item.getImgUrl());
                        frameTemplate = frameTemplate.replace("{VideoBase64}", videoBase64);
                        frameTemplate = frameTemplate.replace("{VideoExt-TU}", fileExt.toUpperCase().replace("{VideoExt-TL}", fileExt.toLowerCase()));
                    }
                    else
                    {
                        String audioxmlnode = getXmlElementNode(frameTemplate,"video");
                        if (!StringUtils.isEmpty(audioxmlnode))
                        {
                            frameTemplate = frameTemplate.replace(audioxmlnode, "");
                        }
                    }
                    // 音频
                    if (!StringUtils.isEmpty(item.getVoiceUrl()))
                    {
                        var voiceBase64 = ConvertFileURLToBase64(item.getVoiceUrl());
                        var fileExt =  FilenameUtils.getExtension(item.getImgUrl());
                        frameTemplate = frameTemplate.replace("{VoiceBase64}", voiceBase64);
                        frameTemplate = frameTemplate.replace("{VoiceExt-TU}", fileExt.toUpperCase()).replace("{VoiceExt-TL}", fileExt.toLowerCase());
                    }
                    else
                    {
                        String videoXmlNode = getXmlElementNode(frameTemplate,"audio");
                        if (!StringUtils.isEmpty(videoXmlNode))
                        {
                            frameTemplate = frameTemplate.replace(videoXmlNode, "");
                        }
                    }
                    // 文本
                    if (!StringUtils.isEmpty(item.getMessageContent()))
                    {
                        frameTemplate = frameTemplate.replace("{MMSContent}", ExtendHelper.Base64Encode(item.getMessageContent()));
                    }
                    else
                    {
                        String textXmlNode = getXmlElementNode(frameTemplate,"text");
                        frameTemplate = frameTemplate.replace(textXmlNode, "");
                    }
                    frameTemplate = frameTemplate.replace("{ContentPosition}", item.getPosition());

                    frameTemplate = frameTemplate.replace("{FrameIndex}", String.valueOf(item.getIndexId()));
                    fream += frameTemplate;
                }
            }
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getMmsContentTemplate()))
            {
                fream = smsSetting.getSmsNonstandard().getMmsContentTemplate().replace("{Frame}", fream).replace("{MMSTitle}", ExtendHelper.Base64Encode(MMSTitle));
            }
            smsContent = fream;
        }
            //endregion

        //region 获取参数
        for (var smsNonstandardArg : smsSetting.getSmsNonstandard().getSmsNonstandardArgs())
        {
            if (smsNonstandardArg.getName() == "帐号")
            {
                objs.add(smsSetting.getUserId());
            }
            else if (smsNonstandardArg.getName() == "密码")
            {
                objs.add(smsSetting.getPassword());
            }
            else if (smsNonstandardArg.getName() == "短信内容")
            {
                objs.add(smsContent);
            }
            else if (smsNonstandardArg.getName() == "短信内容Encod*2")
            {
                objs.add(ExtendHelper.getEncode(ExtendHelper.getEncode(smsContent)));
            }
            else if (smsNonstandardArg.getName() == "帧")
            {
                objs.add(smsContent);
            }
            else if (smsNonstandardArg.getName() == "MMSID")
            {
                objs.add(mmsId);
            }
            else if (smsNonstandardArg.getName() == "密码(MD5加密)")
            {
                objs.add(ExtendHelper.MD5Encrypt(smsSetting.getPassword(),32));
            }
            else if (smsNonstandardArg.getName() == "密码(MD5加密大写)")
            {
                objs.add(ExtendHelper.StrToMd5All(smsSetting.getPassword()));
            }
            else if (smsNonstandardArg.getName() == "企业ID")
            {
                objs.add(smsSetting.getCompanyId());
            }
            else if (smsNonstandardArg.getName() == "手机号")
            {
                objs.add(mobile);
            }
            else if (smsNonstandardArg.getName() == "短信内容(GBK编码)")
            {
                smsContent = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), smsContent);
                smsContent = ExtendHelper.getEncode(smsContent, Charset.forName("GBK"));

                objs.add(smsContent);
            }
            else if (smsNonstandardArg.getName() == "短信内容(UTF8编码)")
            {
                smsContent = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), smsContent);
                smsContent = ExtendHelper.getEncode(smsContent);
                objs.add(smsContent);
            }
            else if (smsNonstandardArg.getName() == "短信内容(UTF8-Base64)")
            {
                smsContent = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), smsContent);
                smsContent =ExtendHelper.Base64Encode(smsContent);
                objs.add(smsContent);
            }
            else if (smsNonstandardArg.getName() == "短信内容(Base64)")
            {
                smsContent = ExtendHelper.Base64Encode(smsContent);
                objs.add(smsContent);
            }
            else if (smsNonstandardArg.getName() == "GuidToStringN")
            {
                objs.add(UUID.randomUUID().toString().replace("-",""));
            }
            else if (smsNonstandardArg.getName() == "Guid")
            {
                objs.add(UUID.randomUUID().toString());
            }
            else if (smsNonstandardArg.getName() == "时间戳")   //非真正时间戳，10449商场所用
            {
                objs.add(time.format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")));
            }
            else if (smsNonstandardArg.getName() == "时间戳(MMddHHmmss)")
            {
                objs.add(time.format(DateTimeFormatter.ofPattern("MMddHHmmss")));
            }
            else if (smsNonstandardArg.getName() == "签名MD5")
            {
                String sign_1 = smsSetting.getUserId() + smsSetting.getPassword() + time.format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
                objs.add(ExtendHelper.StrToMd5All(sign_1));
            }
            else if (smsNonstandardArg.getName().equals("签名MD5L"))
            {
                String sign_2 = smsSetting.getUserId() + smsSetting.getPassword() + time.format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
                objs.add(ExtendHelper.MD5Encrypt(sign_2,32));
            }
            else if (smsNonstandardArg.getName() == "密码MD5（密码+时间）")
            {
                String pwdAndTime = smsSetting.getPassword() + time.format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
                objs.add(ExtendHelper.MD5Encrypt(pwdAndTime,32));
            }
            else if (smsNonstandardArg.getName() == "密码MD5（密码MD5+时间）")
            {
                String pwdMd5AndTime = ExtendHelper.MD5Encrypt(smsSetting.getPassword(),32) + time.format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
                objs.add(ExtendHelper.MD5Encrypt(pwdMd5AndTime,32));
            }
            else if (smsNonstandardArg.getName() == "签名MD5-2")   //md5(username+md5(password)+timestamp)
            {
                var md5Pwd = ExtendHelper.MD5Encrypt(smsSetting.getPassword(),32);
                var md5Sign = ExtendHelper.MD5Encrypt(smsSetting.getUserId() + md5Pwd +ExtendHelper.ToTimestamp(time),32);
                objs.add(md5Sign);
            }
            else if (smsNonstandardArg.getName() == "流水号")   //信息编号，流水号（时间戳加随机数）
            {
                var serialNo = MessageFormat.format("{0}{1}",ExtendHelper.ToTimestamp(time) , new Random().nextInt(100000-10000+1))+10000;
                objs.add(serialNo);
            }
            else if (smsNonstandardArg.getName() == "时间戳1")   //真正时间戳，精确到秒
            {
                objs.add(ExtendHelper.ToTimestamp(time));
            }
            else if (smsNonstandardArg.getName() == "时间戳（毫秒）")   //真正时间戳，精确到毫秒
            {
                objs.add(ExtendHelper.ToTimestampMs(time));
            }
            else if (smsNonstandardArg.getName() == "短信内容hex")   //10689
            {
                smsContent = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), smsContent);
                smsContent = ExtendHelper.strToHex(smsContent);
                objs.add(smsContent);
            }
            else if (smsNonstandardArg.getName() == "短信内容(HEX)")
            {
                smsContent = ExtendHelper.strToHex(smsContent,Charset.forName("GB2312"));
                objs.add(smsContent);
            }
            else
            {
                objs.add(smsNonstandardArg.getValue());
            }
        }
        //endregion

        return objs;
    }
    //endregion

    //region  处理返回值

    /**
     * 验证返回值
     * @param smsSetting
     * @param ret
     * @throws Exception
     */
    public static void checkResponse(SmsSetting smsSetting,HttpReturn ret) throws Exception {
        if (StringUtils.isEmpty(ret.getResponse())) {
            throw new AllowException("返回值为空");
        } else {
            var result = ret.getResponse();
            //获取成功路径
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getResultPath())) {
                result = getJsonXmlStringPath(ret.getResponse(), smsSetting.getSmsNonstandard().getResultPath());
            }
            //region  没有设置正确返回和正确包含
            //没有配置正确返回和正确包含
            if (StringUtils.isEmpty(smsSetting.getSmsNonstandard().getTrueResult()) &&
                    StringUtils.isEmpty(smsSetting.getSmsNonstandard().getTrueResultContain())) {
                //异常返回值
                if (!CollectionUtils.isEmpty(smsSetting.getSmsNonstandard().getWsExceptions())) {
                    String finalResult = result;
                    if (StringUtils.isEmpty(smsSetting.getSmsNonstandard().getWsExceptionType())) {//等于
                        var errorCode = smsSetting.getSmsNonstandard().getWsExceptions().stream().filter(r -> r.getName().equals(finalResult)).findFirst().orElse(null);
                        if (errorCode != null) {
                            ret.setHasThirdException(true);
                            throw new AllowException(errorCode.getValue());
                        }
                    } else {//包含
                        var errorCode = smsSetting.getSmsNonstandard().getWsExceptions().stream().filter(r -> finalResult.contains(r.getName())).findFirst().orElse(null);
                        if (errorCode != null) {
                            ret.setHasThirdException(true);
                            throw new AllowException(errorCode.getValue());
                        }
                    }
                    //返回路径
                } else if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getExceptionPath())) {
                    var errorCode = getJsonXmlStringPath(ret.getResponse(), smsSetting.getSmsNonstandard().getExceptionPath());
                    ret.setHasThirdException(true);
                    throw new AllowException(errorCode);
                }
            }
            //endregion
            //region 配置这个的返回值
            else if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getTrueResult())) {
                if (smsSetting.getSmsNonstandard().getTrueResult().equals("without exception")) {
                    if (!CollectionUtils.isEmpty(smsSetting.getSmsNonstandard().getWsExceptions())) {
                        for (var item : smsSetting.getSmsNonstandard().getWsExceptions()) {
                            if (result.contains(">" + item.getName() + "<")) {
                                ret.setHasThirdException(true);
                                throw new AllowException(item.getValue());
                            }
                        }
                    }
                    ret.setSuccess(true);
                } else if (!result.trim().equalsIgnoreCase(smsSetting.getSmsNonstandard().getTrueResult())) {//不区分大小写的比较
                    ret.setSuccess(false);
                    String finalResult = result;
                    if (!CollectionUtils.isEmpty(smsSetting.getSmsNonstandard().getWsExceptions())) {
                        if (StringUtils.isEmpty(smsSetting.getSmsNonstandard().getWsExceptionType())) {
                            var errorCode = smsSetting.getSmsNonstandard().getWsExceptions().stream().filter(r -> r.getName().equals(finalResult)).findFirst().orElse(null);
                            if (errorCode != null) {
                                ret.setHasThirdException(true);
                                throw new AllowException(errorCode.getValue());
                            }
                        } else {
                            var errorCode = smsSetting.getSmsNonstandard().getWsExceptions().stream().filter(r -> finalResult.contains(r.getName())).findFirst().orElse(null);
                            if (errorCode != null) {
                                ret.setHasThirdException(true);
                                throw new AllowException(errorCode.getValue());
                            }
                        }
                    }
                    else if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getExceptionPath()))
                    {
                        var errorCode = getJsonXmlStringPath(ret.getResponse(), smsSetting.getSmsNonstandard().getExceptionPath());
                        ret.setHasThirdException(true);
                        throw new AllowException(errorCode);
                    }
                }
            }
            //endregion
            //region 配置正确包含
            else if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getTrueResultContain())) {
                if (!result.contains(smsSetting.getSmsNonstandard().getTrueResultContain()))
                {
                    ret.setSuccess(false);
                    String finalResult = result;
                    if (!CollectionUtils.isEmpty(smsSetting.getSmsNonstandard().getWsExceptions())) {
                        if (StringUtils.isEmpty(smsSetting.getSmsNonstandard().getWsExceptionType())) {
                            var errorCode = smsSetting.getSmsNonstandard().getWsExceptions().stream().filter(r -> r.getName().equals(finalResult)).findFirst().orElse(null);
                            if (errorCode != null) {
                                ret.setHasThirdException(true);
                                throw new AllowException(errorCode.getValue());
                            }
                        } else {
                            var errorCode = smsSetting.getSmsNonstandard().getWsExceptions().stream().filter(r -> finalResult.contains(r.getName())).findFirst().orElse(null);
                            if (errorCode != null) {
                                ret.setHasThirdException(true);
                                throw new AllowException(errorCode.getValue());
                            }
                        }
                    }
                    else if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getExceptionPath()))
                    {
                        var errorCode = getJsonXmlStringPath(ret.getResponse(), smsSetting.getSmsNonstandard().getExceptionPath());
                        ret.setHasThirdException(true);
                        throw new AllowException(errorCode);
                    }
                }
            }
            //endregion
            else
            {
                throw new AllowException("配置严重错误,请正确配置.");
            }
        }
    }
    /**
     *获取json，或者xml节点的值
     * @param content
     * @param path
     * @return
     * @throws Exception
     */
    public static String getJsonXmlStringPath(String content, String path) throws Exception {
        try {
            var resultPath = "";
            if (path.contains("json|")) {
                List<String> t = Arrays.stream(path.replace("json|", "").split("\\.")).collect(Collectors.toList());
                JSONObject json=null;
                for (int i = 0; i < t.size(); i++) {
                    if (i == 0) {
                        if (t.get(i).contains("xml")) {
                            resultPath = getJsonXmlStringPath(content, t.get(i).replace("xml|", ""));
                            json = JSON.parseObject(resultPath);
                            if (json == null)
                            {
                                throw new Exception("");
                            }
                        }else{
                            json = JSON.parseObject(content);
                            if (json == null)
                            {
                                throw new Exception("");
                            }
                            if(json.containsKey(t.get(i)))
                            {
                                resultPath = json.get(t.get(i)).toString();
                            }else
                            {
                                resultPath = "";
                            }

                        }
                    }else{
                        json = JSON.parseObject(resultPath);
                        if (json == null)
                        {
                            throw new Exception("未解析到返回值："+t.get(i));
                        }
                        if(json.containsKey(t.get(i)))
                        {
                            resultPath = json.get(t.get(i)).toString();
                        }else
                        {
                            resultPath = "";
                        }
                    }
                }
            }else{
                if(path.contains("{0}"))
                {
                    var p = path.replace("{0}", ".*?");
                    Pattern pattern = Pattern.compile(p);
                    Matcher matcher = pattern.matcher(content);
                    for (int i = 0; i < path.length() - 2; i++)
                    {
                        if (path.charAt(i)== '{' && path.charAt(i + 1)== '0' && path.charAt(i + 2) == '}')
                        {
                            var head = path.substring(0, i);
                            var end = path.substring(i + 3);
                            var t = matcher.group().replace(head, "").replace(end, "");
                            return t;
                        }
                    }
                }else{
                    String tag = "<" + path + ">";
                    String tag1 = "</" + path + ">";
                    String regexPattern = Pattern.quote(tag) + ".*?" + Pattern.quote(tag1);
                    Pattern regex = Pattern.compile(regexPattern);
                    Matcher match = regex.matcher(content);
                    if (match.find()) {
                        resultPath = match.group();
                        resultPath = resultPath.replace(tag, "").replace(tag1, "");

                        if (resultPath.trim().isEmpty()) {
                            regexPattern = Pattern.quote(tag) + "[\\w\\W]*" + Pattern.quote(tag1);
                            regex = Pattern.compile(regexPattern);
                            match = regex.matcher(content);

                            if (match.find()) {
                                resultPath = match.group();
                                resultPath = resultPath.replace(tag, "").replace(tag1, "");
                            }
                        }

                        if (resultPath.contains("&")) {
                            if (resultPath.contains("&quot;")) {
                                resultPath = resultPath.replace("&quot;", "\"");
                            }
                            if (resultPath.contains("&apos;")) {
                                resultPath = resultPath.replace("&apos;", "'");
                            }
                            if (resultPath.contains("&gt;")) {
                                resultPath = resultPath.replace("&gt;", ">");
                            }
                            if (resultPath.contains("&lt;")) {
                                resultPath = resultPath.replace("&lt;", "<");
                            }
                            if (resultPath.contains("&amp;")) {
                                resultPath = resultPath.replace("&amp;", "&");
                            }
                        }
                    }
                }
            }
            return resultPath;
        }catch (Exception ex){
            throw ex;
        }
    }

    /**
     * 获取指定json路径的值
     *
     * @param content JSON字符串
     * @param path    JSON路径
     * @return 指定路径的值
     */
    public static String getJsonString(String content, String path) {
        try {
            String[] arr = path.split("\\.");
            ObjectMapper mapper = new ObjectMapper();
            JsonNode j = mapper.readTree(content);
            JsonNode jToken = null;
            for (String item : arr) {
                boolean hasIndex = item.endsWith("]");
                if (hasIndex) {
                    String key = item.replace("]", "");
                    String[] arrp = key.split("\\[");
                    key = arrp[0];
                    int index = Integer.parseInt(arrp[1]);
                    if (jToken != null) {
                        jToken = jToken.get(index).get(key);
                    } else {
                        jToken = j.get(index).get(key);
                    }
                } else {
                    if (jToken != null) {
                        jToken = jToken.get(item);
                    } else {
                        jToken = j.get(item);
                    }
                }
            }
            return jToken.asText();
        } catch (Exception e) {
            return "";
        }
    }
    //endregion

    //region 彩信公共方法

    /**
     * 获取资源文件的base64String
     * @param fileUrl
     * @return
     * @throws Exception
     */
    public static String ConvertFileURLToBase64(String fileUrl) throws Exception {
            byte[] _byte = GetFile(fileUrl);
            return Base64.getEncoder().encodeToString(_byte);
    }

    /**
     * 获取资源文件的byte[]
     * @param fileUrl
     * @return
     * @throws Exception
     */
    private static byte[] GetFile(String fileUrl) throws Exception {
        URL url = new URL(fileUrl);
        HttpURLConnection conn = (HttpURLConnection) url.openConnection();
        conn.setRequestMethod("GET");
        //设置超时时间
        conn.setConnectTimeout(5 * 1000);
        //通过输入流获取图片数据
        InputStream inStream = conn.getInputStream();
        //得到图片的二进制数据
        byte[] btImg = readInputStream(inStream);
        return btImg;
    }
    /**
     * 从输入流中获取数据
     *
     * @param inStream 输入流
     * @return
     * @throws Exception
     */
    public static byte[] readInputStream(InputStream inStream) throws Exception {
        ByteArrayOutputStream outStream = new ByteArrayOutputStream();
        byte[] buffer = new byte[1024];
        int len = 0;
        while ((len = inStream.read(buffer)) != -1)
        {
            outStream.write(buffer, 0, len);
        }
        inStream.close();
        return outStream.toByteArray();
    }

    public static String getXmlElementNode(String xmlText, String elementName)
    {
        if (StringUtils.isEmpty(xmlText)) { return ""; }
        //删掉所有的xmlns、xsi属性
        String filter = "xmlns(:\\w+)?=\"\"([^\"\"]*)\"\"|xsi(:\\w+)?=\"\"([^\"\"]+)\"\"";
        xmlText =  xmlText.replaceAll(filter, "");;
        var regexPattern = MessageFormat.format("<{0}[\\s\\S]*>[\\s\\S]*</{0}>", elementName);
        Pattern pattern = Pattern.compile(regexPattern);
        Matcher matcher = pattern.matcher(xmlText);
        if (matcher.find()) {
            return matcher.group();
        } else {
            return "";
        }
    }
    //endregion

    /**
     * 通用请求
     * @param smsSetting
     * @param parameters
     * @return
     */
    public static HttpReturn RequestMMSV3(SmsSetting smsSetting, Map<String, Object> parameters,List<String> mobiles) {
        Stopwatch stopwatch = Stopwatch.createStarted();
        var ret = new HttpReturn(smsSetting.
                getSmsNonstandard().getSmsInterfaceType().getDesc(), smsSetting.getBaseUrl(),
                JsonUtil.obj2String(parameters), smsSetting.getMallId(), JsonUtil.obj2String(mobiles));
        try {
            List<String> objList = new ArrayList<>();
            objList.add(JsonUtil.obj2String(parameters));
            HttpHelper http = new HttpHelper();
            //region 短信内容特殊处理   //暂不处理
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentEncodingOther())) {


            }
            //endregion
            //region 处理请求
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getHttpEncoding())) {
                http.encoding = smsSetting.getSmsNonstandard().getHttpEncoding();
            }
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentType())) {
                http.contentType = smsSetting.getSmsNonstandard().getContentType();
            }
            if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getUserAgent())) {
                if (smsSetting.getSmsNonstandard().getUserAgent().equals("空")) {
                    http.userAgent = null;
                } else {
                    http.userAgent = smsSetting.getSmsNonstandard().getUserAgent();
                }
            }
            var url = smsSetting.getBaseUrl();
            //endregion
            //region 请求
            if (smsSetting.getSmsNonstandard().getSmsInterfaceType() == SMSInterfaceType.HTTP_GET) {
                for (int i = 0; i < objList.size(); i++) {
                    url = url.replace("{" + i + "}", objList.get(i));
                }
                ret.setUrl(url);
                ret.setResponse(http.getRequest(url));
            } else {
                for (int i = 0; i < objList.size(); i++) {
                    url = url.replace("{" + i + "}", objList.get(i));
                }
                ret.setUrl(url);
                var webServiceTemplate = StringUtils.isEmpty(smsSetting.getSmsNonstandard().getWebServiceTemplate()) ? "" : smsSetting.getSmsNonstandard().getWebServiceTemplate();
                for (int i = 0; i < objList.size(); i++) {
                    webServiceTemplate = webServiceTemplate.replace("{" + i + "}", objList.get(i));
                }
                http.data = webServiceTemplate;
                ret.setRequest(webServiceTemplate);
                ret.setResponse(http.postRequest(url));
            }
            checkResponse(smsSetting,ret);
            //endregion
        } catch (Exception ex) {
            ret.setSuccess(false);
            if(!ret.isHasThirdException()){
                ret.setException(ex);
                ret.setHasException(true);
            }
        } finally {
            stopwatch.stop();
            ret.setMills(stopwatch.elapsed(TimeUnit.MILLISECONDS));
            return ret;
        }
    }
}
