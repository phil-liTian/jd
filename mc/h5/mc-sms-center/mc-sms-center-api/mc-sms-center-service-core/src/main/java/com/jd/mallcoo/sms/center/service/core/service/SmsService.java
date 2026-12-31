package com.jd.mallcoo.sms.center.service.core.service;


import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.sms.center.common.data.AllSupplier;
import com.jd.mallcoo.sms.center.common.enums.MMSType;
import com.jd.mallcoo.sms.center.common.enums.SmsSendTypeEnum;
import com.jd.mallcoo.sms.center.common.enums.SmsState;
import com.jd.mallcoo.sms.center.common.enums.sendRecord.InvokeAPIStatusEnum;
import com.jd.mallcoo.sms.center.common.enums.sendRecord.SendRecordLogStatusEnum;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.headerContext.HeaderContextUtil;
import com.jd.mallcoo.sms.center.common.utils.*;
import com.jd.mallcoo.sms.center.pojo.mongo.SendRecord.SendRecord;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSendThirdLog;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.pojo.mongo.base.DBConst;
import com.jd.mallcoo.sms.center.service.contract.request.*;
import com.jd.mallcoo.sms.center.service.contract.response.*;
import com.jd.mallcoo.sms.center.service.core.Utils.SmsHelper;
import com.jd.mallcoo.sms.center.service.core.client.redis.RedisClient;
import com.jd.mallcoo.sms.center.service.core.client.thirdapi.TrdHttpClient;
import com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto.WatchContractsRequest;
import com.jd.mallcoo.sms.center.service.core.client.tsp.TspClient;
import com.jd.mallcoo.sms.center.service.core.client.tsp.dto.EnqueueRequest;
import com.jd.mallcoo.sms.center.service.core.repository.mongo.SmsSendThirdLogRepo;
import com.jd.mallcoo.sms.center.service.core.repository.mongo.SmsSettingRepo;
import com.jd.mallcoo.sms.center.service.core.service.async.AsyncService;
import com.jd.mallcoo.sms.center.service.core.supplier.SupplierAdapter;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.Map;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;

/**
 * @author lxq
 * @date 2023-05-23
 */
@Service
public class SmsService {

    @Autowired
    private RedisClient redisClient;

    @Autowired
    private SmsSettingRepo smsSettingRepo;

    @Autowired
    private SmsSendThirdLogRepo smsSendThirdLogRepo;

    @Autowired
    private  SendRecordService sendRecordService;

    @Autowired
    private AsyncService asyncService;
    @Autowired
    private TspClient tspClient;

    /**
     * appid
     */
    @Value("${monitor.tsp.appId:}")
    private String monitorTSPAppId;
    //region 常量
    /**
     * 单发营销短信配置列表
     */
    private final String SingleMulti_Setting = "SingleMultiSetting:";
    /**
     * 验证短信配置列表
     */
    private final String Single_Setting = "SingleSetting:";

    /**
     * 短信配置缓存过期时间
     */
    private final long Expire_Time = 60 * 60 * 24 * 7;
    /**
     * 营销短信配置列表
     */
    private final String Multi_Setting="MultiSetting:";
    /**
     * 彩信短信配置--上传彩信包
     */
    private final String MMSSubmitPackage_Setting="MMSSetting:SubmitPackage:";
    /**
     * 彩信短信配置--发送彩信
     */
    private final String MMSSend_Setting = "MMSMultiSetting:SendMMS:";
    //endregion

    /**
     * 发送验证码
     *
     * @param request
     * @return
     */
    public void send(SendRequest request,int single) {
        //region 前置判断
        if (StringUtils.isEmpty(request.getMobile()) || StringUtils.isEmpty(request.getMobile())) {
            throw new AllowException("发送失败,请输入确定是手机号");
        }
        var setting = GetSingleSmsSetting(request.getMallId(), request.getMobile(), request.getSmsSendType());
        if (setting == null) {
            throw new AllowException(MessageFormat.format("短信通道未开通【{0}】", request.getMallId()));
        }
        if (setting == null) {
            throw new AllowException("该商场验证短信配置不存在，请检查！");
        }
        if (setting.getStatus() != SmsState.NORMAL) {
            throw new AllowException("短信通道已被冻结");
        }
        //endregion
        //region 软通动力 临时特殊处理
        if ((single == 1 || single == 3) && !StringUtils.isEmpty(setting.getSupplier()) && setting.getSupplier().trim().equals("软通动力")) {
            request.setSmsSendType(2);
            send(request, 2);
            return;
        }
        //endregion
        //region 记录数据
        SendRecord record = sendRecordService.addRecord(JsonUtil.obj2String(request), request.getMsgId(),setting,request.isHasAsync());
        //endregion
        if (!request.isHasAsync()) {
            SupplierAdapter adapter = new SupplierAdapter(setting, request.getMobile(), request.getMessage(), new ArrayList<>());
            var ret = adapter.makeRequest();
            log(ret, setting);
            sendRecordService.updateInvokeAPIStatus(record,ret);
            if (!ret.isSuccess()) {
                throw new AllowException(StringUtils.isEmpty(ret.getError()) ? "短信发布失败" : ret.getError());
            }
        } else {  //异步处理
            addTsp(record,"Sms/Tsp/Send");
        }
    }

    /**
     * 发送营销短信--营销短信通道
     * @param request
     */
    public void sends(SendRequest request){
        if (CollectionUtils.isEmpty(request.getMobiles()))
        {
            throw new AllowException("请输入手机号");
        }
        // 过滤国内短信与国际短信
        List<String> national_mobiles = new ArrayList<>();
        List<String> home_mobiles = new ArrayList<>();
        for (var mobile : request.getMobiles())
        {
            if (ExtendHelper.IsInternationalMobile(mobile) == 1)
            {
                national_mobiles.add(mobile);
            }
            else
            {
                home_mobiles.add(mobile);
            }
        }
        if(!CollectionUtils.isEmpty(national_mobiles)) {
            var nation_setting = GetMultiSmsSetting(request.getMallId(), 1);
            if (nation_setting == null) {
                //日志
                throw new AllowException(MessageFormat.format("【{0}】不支持国际短信群发功能", String.valueOf(request.getMallId())));
            }
            mutiSend(nation_setting, national_mobiles, request.getMessage());
        }
        if(!CollectionUtils.isEmpty(home_mobiles)) {
            var home_setting = GetMultiSmsSetting(request.getMallId(), 0);
            if (home_setting == null) {
                throw new AllowException(MessageFormat.format("【{0}】不支持国内短信群发功能", String.valueOf(request.getMallId())));
            }
            mutiSend(home_setting, home_mobiles, request.getMessage());
        }
    }

    //region  发送语音
    /**
     * 发送语音
     * @return
     */
    public void SendMMS(MMSRequest request){
        if (CollectionUtils.isEmpty(request.getMobiles()))
        {
            throw new AllowException("请输入发送手机号");
        }
        if (CollectionUtils.isEmpty(request.getMmsFrames()))
        {
            throw new AllowException("请输入彩信内容");
        }
        //国际短信
        List<String> national_mobiles =new ArrayList<>();
        //国内短信
        List<String> home_mobiles = new ArrayList<>();
        for (var mobile : request.getMobiles())
        {
            if (ExtendHelper.IsInternationalMobile(mobile) == 1)
            {
                var all_mobile = mobile.split("-");
                national_mobiles.add(all_mobile[all_mobile.length - 2] + all_mobile[all_mobile.length - 1]);
            }
            else
            {
                home_mobiles.add(mobile);
            }
        }
        if (!CollectionUtils.isEmpty(national_mobiles))
        {
            var nation_PackSetting = GetMMSSmsSettingPackage(request.getMallId(), 1);
            var nation_SendSetting = GetMMSSend_Setting(request.getMallId(), 1);

            if (nation_PackSetting == null && nation_SendSetting == null)
            {
                throw new AllowException(MessageFormat.format("未找到【{0}】彩信配置",request.getMallId()));
            }
            try
            {
                MMsSend(nation_PackSetting, nation_SendSetting, national_mobiles, request.getMessageTitle(), request.getMmsFrames());
            }
            catch (Exception ex)
            {
                throw new AllowException(ex.getMessage());
            }
        }
        if (!CollectionUtils.isEmpty(home_mobiles))
        {
            var home_PackSetting = GetMMSSmsSettingPackage(request.getMallId(),0);
            var home_SendSetting = GetMMSSend_Setting(request.getMallId(),0);

            if (home_PackSetting == null && home_SendSetting == null)
            {
                throw new AllowException(MessageFormat.format("未找到【{0}】彩信配置",request.getMallId()));
            }
            try
            {
                MMsSend(home_PackSetting, home_SendSetting, home_mobiles, request.getMessageTitle(), request.getMmsFrames());
            }
            catch (Exception ex)
            {
                throw new AllowException(ex.getMessage());
            }
        }
    }

    /**
     * 发送彩信
     * @param settingPackage
     * @param smsSetting
     * @param Mobiles
     * @param MessageTitle
     * @param MMSFrames
     * @throws Exception
     */
    public static void MMsSend(SmsSetting settingPackage, SmsSetting smsSetting, List<String> Mobiles, String MessageTitle, List<MMSFrameRequest> MMSFrames) throws Exception {
        if (smsSetting == null)
        {
            throw new AllowException("未配置彩信短信");
        }
        if (Mobiles.size() > smsSetting.getSmsNonstandard().getMaxMobiles())
        {
            throw new AllowException("单次群发不允许超过" + smsSetting.getSmsNonstandard().getMaxMobiles());
        }
        if (MMSFrames == null)
        {
            throw new AllowException("彩信内容不可为空");
        }
        if (smsSetting.getStatus() != SmsState.NORMAL)
        {
            throw new AllowException("短信通道已被冻结");
        }
        if (smsSetting.getSmsNonstandard().getMaxFrame() != 0 && MMSFrames.size() > smsSetting.getSmsNonstandard().getMaxFrame())
        {
            throw new AllowException("帧数超出短信最大内容");
        }
        var mobilesPara = String.join(smsSetting.getSmsNonstandard().getMobileSpit(), Mobiles.stream().distinct().collect(Collectors.toList()));

        if (settingPackage == null)
        {
            var ret = SmsHelper.RequestMMS(smsSetting,mobilesPara, MessageTitle, MMSFrames,"");
            if (!ret.isSuccess())
            {
                throw new AllowException(ret.getError());
            }
        }
        else
        {
            String mmsid = "";
            if (settingPackage != null)
            {
                var pack = SmsHelper.RequestMMS(smsSetting,mobilesPara, MessageTitle, MMSFrames,"");
                if (pack.isSuccess())
                {
                    mmsid =SmsHelper.getJsonXmlStringPath(pack.getResponse(),"desc");
                }
                else
                {
                    throw new AllowException(pack.getError());
                }
            }
            var ret = SmsHelper.RequestMMS(smsSetting,mobilesPara, MessageTitle, null, mmsid);
            if (!ret.isSuccess())
            {
                throw new AllowException(ret.getError());
            }
        }
    }
    //endregion

    //region 群发短信
    /**
     * 群发短信
     * @param setting
     * @param mobiles
     * @param message
     */
    public void mutiSend(SmsSetting setting, List<String> mobiles, String message){
        if (mobiles.size() > setting.getSmsNonstandard().getMaxMobiles())
        {
            throw new AllowException("单次群发不允许超过" + setting.getSmsNonstandard().getMaxMobiles());
        }
        if (setting.getStatus() != SmsState.NORMAL)
        {
            throw new AllowException("短信通道已被冻结");
        }
        var mobilesPara = String.join(setting.getSmsNonstandard().getMobileSpit(), mobiles.stream().distinct().collect(Collectors.toList()));
        SupplierAdapter adapter = new SupplierAdapter(setting,mobilesPara,message,new ArrayList<>());
        var ret = adapter.makeRequest();
        log(ret,setting);
        if (!ret.isSuccess())
        {
            throw new AllowException(ret.getError());
        }
    }

    /**
     * 获取营销短信配置列表
     * @return
     */
    public SendResponse mulSettings() {
        var settings = smsSettingRepo.GetMallListDetailBySendType(1);
        List<MulSmsSettingDto> result = new ArrayList<>();
        if (!CollectionUtils.isEmpty(settings)) {
            result = settings.stream().map(item -> {
                MulSmsSettingDto mulSmsSettingDto = new MulSmsSettingDto();
                mulSmsSettingDto.setMallId(item.getMallId());
                mulSmsSettingDto.setLimit(item.getSmsNonstandard().getMaxMobiles());
                return mulSmsSettingDto;
            }).collect(Collectors.toList());
        }
        return new SendResponse(JsonUtil.obj2String(result));
    }
    //endregion

    //region 获取配置
    private SmsSetting GetSingleSmsSetting(long mallId,String mobile,int single){
        single = single == 1 ? 0 : single;
        var setting_key = single == 2 ? SingleMulti_Setting : Single_Setting;
        var cache_key = SmsRedisKeyUtils.GetKey(setting_key + mallId + "-" + ExtendHelper.IsInternationalMobile(mobile) + "-" + single);
        SmsSetting setting=null;
        try {
             setting = new ObjectMapper().convertValue(redisClient.get(cache_key), SmsSetting.class);
        }catch (Exception ex){
            setting=null;
        }
        if (setting == null) {
            //如果redis缓存中未获取到短信配置，则查询数据库，并将查到的数据更新到缓存
           if(single==2){
               setting = smsSettingRepo.GetMallByMallIdAndSendType(mallId, SmsSendTypeEnum.SINGLE_MARKETING_SMS.getCode(), ExtendHelper.IsInternationalMobile(mobile));
               if (setting == null)
               {
                   setting = smsSettingRepo.GetMallByMallIdAndSendType(mallId, SmsSendTypeEnum.MARKETING_SMS.getCode(), ExtendHelper.IsInternationalMobile(mobile));
               }
           }else{
               setting = smsSettingRepo.GetMallByMallIdAndSendType(mallId, SmsSendTypeEnum.VERIFY_SMS.getCode(),  ExtendHelper.IsInternationalMobile(mobile));
           }
            if (setting == null)
            {
                var err = single == 0 ? "验证" : "营销";
                throw new AllowException(MessageFormat.format("未找到{0}短信配置",err));
            }
            redisClient.set(cache_key, setting, Expire_Time, TimeUnit.SECONDS);
        }
        return setting;
    }

    /**
     * 从缓存中获取营销短信配置列表
     * @param mallId
     * @param smsType   0 国内短信  1国际短信
     * @return
     */
    private  SmsSetting GetMultiSmsSetting(long mallId, int smsType)
    {
        var cache_key = SmsRedisKeyUtils.GetKey(Multi_Setting + mallId + "-" + smsType + "-1");
        SmsSetting setting=null;
        //try {
        //    setting = new ObjectMapper().convertValue(redisClient.get(cache_key), SmsSetting.class);
        //}catch (Exception ex){
        //    setting=null;
        //}
        if (setting == null)
        {//如果redis缓存中未获取到短信配置，则查询数据库，并将查到的数据更新到缓存
            setting = smsSettingRepo.GetMallByMallIdAndSendType(mallId, 1, smsType);
            if (setting != null)
            {
                //更新缓存,默认7天有效期
                //redisClient.set(cache_key, setting, Expire_Time, TimeUnit.SECONDS);
            }
        }
        return setting;
    }

    /**
     * 获取彩信配置
     * 彩信包
     * @param mallId
     * @param smsType
     * @return
     */
    public  SmsSetting GetMMSSmsSettingPackage(long mallId, int smsType)
    {
        var cache_key_Package = SmsRedisKeyUtils.GetKey(MMSSubmitPackage_Setting + mallId + "-" + smsType + "-3");
        //从redis缓存中获取支持营销短信的配置
        SmsSetting settingPackage=null;
        //try {
        //    settingPackage =new ObjectMapper().convertValue(redisClient.get(cache_key_Package), SmsSetting.class);
        //}catch (Exception ex){
        //    settingPackage=null;
        //}
        if (settingPackage == null)
        {//如果redis缓存中未获取到短信配置，则查询数据库，并将查到的数据更新到缓存
            settingPackage = smsSettingRepo.GetSmsSetting(mallId, 3, smsType, MMSType.SubmitPackage);
            if (settingPackage != null)
            {
                //更新缓存,默认7天有效期
                //redisClient.set(cache_key_Package, settingPackage, Expire_Time, TimeUnit.SECONDS);
            }
        }
        return settingPackage;
    }

    /**
     * 获取彩信配置
     * 发送彩信
     * @param mallId
     * @param smsType
     * @return
     */
    private  SmsSetting GetMMSSend_Setting(long mallId, int smsType)
    {
        var cache_key = SmsRedisKeyUtils.GetKey(MMSSend_Setting + mallId + "-" + smsType + "-3");
        //从redis缓存中获取支持营销短信的配置
        SmsSetting setting=null;
        //try {
        //    setting =new ObjectMapper().convertValue(redisClient.get(cache_key), SmsSetting.class);
        //}catch (Exception ex){
        //    setting=null;
        //}

        if (setting == null)
        {//如果redis缓存中未获取到短信配置，则查询数据库，并将查到的数据更新到缓存
            setting = smsSettingRepo.GetSmsSetting(mallId, 3, smsType, MMSType.SendMMS);
            if (setting != null)
            {
                //更新缓存,默认7天有效期
                //redisClient.set(cache_key, setting, Expire_Time, TimeUnit.SECONDS);
            }
        }
        return setting;
    }
    //endregion

    //region 写日志
    @Autowired
    private TrdHttpClient trdHttpClient;

    @Autowired
    private RedisTemplate<String, Object> redisTemplate;

    private static final String TIMEOUT_KEY = "SmsCenter:Timeout:count";
    private static final String REMINDER_KEY = "SmsCenter:Reminder:count";
    private static final long  TIMEOUT_THRESHOLD = 30;
    private static final long MAX_REMINDERS_PER_HOUR = 3;

    private static final Logger logger = LoggerFactory.getLogger(SmsService.class);
    private void log(HttpReturn httpReturn, SmsSetting smsSetting)
    {
        asyncService.asyncDo(() -> {
            try {
                String request = httpReturn.getRequest();
                if (request.length() > 1200) {
                    request = request.substring(0, 1200);
                }
                String response = httpReturn.getResponse();
                if (response.length() > 1200) {
                    response = response.substring(0, 1200);
                }
                SmsSendThirdLog smsSendThirdLog = new SmsSendThirdLog();
                smsSendThirdLog.setException(httpReturn.getError());
                smsSendThirdLog.setHasSuccess(httpReturn.isSuccess());
                smsSendThirdLog.setMallId(httpReturn.getMallId());
                smsSendThirdLog.setMethod(httpReturn.getMethod());
                smsSendThirdLog.setMills(httpReturn.getMills());
                smsSendThirdLog.setRequest(request);
                smsSendThirdLog.setResponse(response);
                smsSendThirdLog.setTimestamp(LocalDateTime.now());
                smsSendThirdLog.setUrl(httpReturn.getUrl());
                smsSendThirdLog.setMobile(httpReturn.getMobile());
                smsSendThirdLog.setContent(request);
                smsSendThirdLog.setUserId(smsSetting.getUserId());
                smsSendThirdLog.setPassword(smsSetting.getPassword());
                smsSendThirdLog.setSign(smsSetting.getSign());
                smsSendThirdLog.setSmsType(smsSetting.getSmsType() == null ? "" : smsSetting.getSmsType().getDesc());
                smsSendThirdLog.setSmsSendType(smsSetting.getSmsSendType() == null ? "" : smsSetting.getSmsSendType().getDesc());
                smsSendThirdLog.setSupplier(smsSetting.getSupplier());
                smsSendThirdLog.setOwner(smsSetting.getOwner() == null ? "" : smsSetting.getOwner().getDesc());
                smsSendThirdLog.setCreateTime(LocalDateTime.now());
                smsSendThirdLog.setTracingId(MyThreadLocalHelper.getTraceId());
                smsSendThirdLog.setProjectType(smsSetting.getProjectType());
                smsSendThirdLogRepo.save(smsSendThirdLog);
                try {
                    if(!httpReturn.isSuccess()){//表示超时
                        long timeoutNumber=0;
                        long sendSmsNumber=0;
                        var watchContractsRes=trdHttpClient.WatchContracts(new WatchContractsRequest(){
                            {
                                setMallId(httpReturn.getMallId());
                                setType(2);
                            }
                        });
                        if(watchContractsRes.getCode()==1&&watchContractsRes.getData()!=null&&!CollectionUtils.isEmpty(watchContractsRes.getData().getMobiles())){//需要
                            handleTimeout(smsSetting,watchContractsRes.getData().getMobiles());
                        }
                    }
                }catch (Exception ex){
                   System.out.println(ex.getMessage());
                    logger.info("："+ex.getMessage());
                }

            } catch (Exception ex) {
                logger.info("写入日志报错："+ex.getMessage());
            }
        });
    }

    public void handleTimeout(SmsSetting smsSetting,List<String> mobiles) {
        long timeoutCount=1l;
        var redisKey=TIMEOUT_KEY+smsSetting.getMallId()+"-"+smsSetting.getUserId();
        Boolean exists = redisTemplate.opsForValue().setIfAbsent(redisKey, 1L, 1, TimeUnit.MINUTES);
        if (exists == null || !exists) {
            timeoutCount= redisTemplate.opsForValue().increment(redisKey);
        }
        if( timeoutCount >= TIMEOUT_THRESHOLD) {
            redisTemplate.delete(redisKey);
            sendReminderIfAllowed(smsSetting,mobiles);
        }
    }

    private void sendReminderIfAllowed(SmsSetting smsSetting,List<String> mobiles) {
        long reminderCount=1l;
        var redisKey=REMINDER_KEY+smsSetting.getMallId()+"-"+smsSetting.getUserId();
        Boolean exists = redisTemplate.opsForValue().setIfAbsent(redisKey, 1L, 1, TimeUnit.HOURS);
        if (exists == null || !exists) {
            reminderCount= redisTemplate.opsForValue().increment(redisKey);
        }
        if (reminderCount <= MAX_REMINDERS_PER_HOUR) {
            sendSmsReminder(smsSetting,mobiles);
        }
    }

    private  void  sendSmsReminder(SmsSetting smsSetting,List<String> mobiles){
        for (var mobile: mobiles) {
            SendAlarmRequest sendAlarmRequest=new SendAlarmRequest();
            sendAlarmRequest.setMobile(mobile);
            sendAlarmRequest.setMallId(smsSetting.getMallId());
            sendAlarmRequest.setMallName(smsSetting.getMallName());
            sendAlarmRequest.setMethodName(smsSetting.getSupplier());
            sendAlarmRequest.setAlarmType(2);
            sendAlarm(sendAlarmRequest);
        }
    }
    //endregion

    //region 视频彩信

    /**
     * 创建彩信模板
     * @param request
     * @return
     */
    public MMSV2Response<CreateMMSTemplateResult> CreateMMSTemplateV3(CreateMMSTemplateRequest request) throws Exception {
        if (StringUtils.isEmpty(request.getTemplateName())) {
            throw new AllowException("模板名称必须填写");
        }
        if (CollectionUtils.isEmpty(request.getAttachments())) {
            throw new AllowException("模板内容必须填写");
        }
        var smsSetting = GetVideoMMSSend_Setting(request.getMallId(), 0);
        if (smsSetting == null) {
            throw new AllowException(MessageFormat.format("未找到【{0}】视频彩信配置", String.valueOf(request.getMallId())));
        }
        SupplierAdapter adapter = new SupplierAdapter(smsSetting,request);
        var ret = adapter.createMMSTemplate();
        log(ret, smsSetting);
        return adapter.getCreateMMSTemplateResult();
    }

    /**
     * 发送彩信
     * @param request
     * @return
     */
    public  MMSV2Response<MMSV2SendResult> SendMMSV3(MMSV2Request request)
    {
        if (StringUtils.isEmpty(request.getTemplateId()))
        {
            throw new AllowException("请选择要发送的模板");
        }
        if (!request.isHasParameterVariable() && (CollectionUtils.isEmpty(request.getMobiles())))
        {
            throw new AllowException("请输入发送手机号");
        }
        if (request.isHasParameterVariable() && (CollectionUtils.isEmpty(request.getMobileAndParameters())))
        {
            throw new AllowException("请输入发送手机号");
        }

        var smsSetting = GetVideoMMSSend_Setting(request.getMallId(),0);
        if (smsSetting == null)
        {
            throw new AllowException(MessageFormat.format("未找到【{0}】视频彩信配置",String.valueOf(request.getMallId())));
        }
        //region 记录数据
        SendRecord record = sendRecordService.addRecord(JsonUtil.obj2String(request), request.getSubmitNo(),smsSetting,request.isHasAsync());
        //endregion
        if (!request.isHasAsync()) {
            SupplierAdapter adapter = new SupplierAdapter(smsSetting,request);
            var ret = adapter.sendMMS();
            log(ret, smsSetting);
            var result=adapter.getSendMMSResult();
            if(ret.isSuccess()){
                ret.setThirdMsgId(result.getData().getBatchId());
            }
            sendRecordService.updateInvokeAPIStatus(record,ret);
            return result;
        } else {  //异步处理
            addTsp(record,"Sms/Tsp/SendMMSV3");
            return new MMSV2Response(1, "");
        }
    }

    /**
     * 查询视频彩信模板状态
     * @param request
     * @return
     */
    public MMSV2Response<FindMMSTemplateStatusResult> FindMMSTemplateStatus(FindMMSTemplateStatusRequest request) throws Exception {
        if (StringUtils.isEmpty(request.getTemplateId()))
        {
            throw new AllowException("模板ID不能为空");
        }
        var smsSetting = GetVideoMMSSend_Setting(request.getMallId(),0);
        if (smsSetting == null)
        {
            throw new AllowException(MessageFormat.format("未找到【{0}】视频彩信配置",request.getMallId()));
        }
        SupplierAdapter adapter = new SupplierAdapter(smsSetting,request);
        var ret = adapter.findMMSTemplateStatus();
        log(ret, smsSetting);
        return adapter.getFindMMSTemplateStatusResult();
        //Map<String, Object> objs = new TreeMap<>();
        //var url = smsSetting.getSmsNonstandard().getSmsNonstandardArgs()
        //        .stream().filter(s -> s.getName().equals("Find_MMS_Template_Url")).findFirst().orElse(null).getValue();
        //if (StringUtils.isEmpty(url))
        //{
        //    //errorLogRepo.AddLog(new ErrorLog()
        //    //{
        //    //    Type = "FindMMSTemplateStatus",
        //    //    InnerMessage = $"【{mallId}】不支持视频彩信查询模板状态功能",
        //    //    MallID = mallId,
        //    //    Message = $"【{mallId}】不支持视频彩信创建模板功能",
        //    //    StackTrace = $"【{mallId}】不支持视频彩信创建模板功能",
        //    //});
        //    throw new AllowException(MessageFormat.format("未找到【{0}】视频彩信创建模板配置",request.getMallId()));
        //}
        //smsSetting.setBaseUrl(url);
        //    //region  处理参数
        //if (smsSetting.getSupplier().equals("创蓝"))
        //{
        //    objs.put("appId", smsSetting.getUserId());
        //    objs.put("templateId", request.getTemplateId());
        //    objs.put("timestamp", ExtendHelper.ToTimestamp(LocalDateTime.now()));
        //    objs.put("signature", getCHUANGLANSign(objs, smsSetting.getPassword()));
        //}
        //    //endregion
        //
        //    //region 请求
        //var result = new FindMMSTemplateStatusResult() { };
        //var ret = SmsHelper.RequestMMSV3(smsSetting, objs,null);
        //    //endregion
        ////if (!ret.isSuccess()) {
        ////    throw new AllowException(StringUtils.isEmpty(ret.getError()) ? "短信发布失败" : ret.getError());
        ////}
        ////endregion
        ////region 处理返回值
        //if (ret.isHasException()) { //处理异常
        //    throw new AllowException(MessageFormat.format("处理结果异常：{0}", ret.getException().getMessage()));
        //} else {
        //    if (!StringUtils.isEmpty(ret.getResponse())) {
        //        //region 处理返回值
        //        if (smsSetting.getSupplier().equals("创蓝")) {
        //            var code = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|code");
        //            var message = SmsHelper.getJsonXmlStringPath(ret.getResponse(), "json|message");
        //            result.setCode(code);
        //            result.setMessage(message);
        //        }
        //        //endregion
        //    }
        //    if (ret.isSuccess()) {
        //        if (smsSetting.getSupplier().equals("创蓝")) {
        //            var status = SmsHelper.getJsonXmlStringPath(ret.getResponse(),"json|data.status");
        //            var statusObj = getTemplateStatus_CHUANGLAN(status);
        //            result.setStatus(statusObj.getT1());
        //            result.setThirdStatus(status);
        //            result.setThirdStatusName(statusObj.getT2());
        //        }
        //        return new MMSV2Response<FindMMSTemplateStatusResult>(1, result, "");
        //    } else {
        //        return new MMSV2Response<FindMMSTemplateStatusResult>(1001, result, result.getMessage());
        //    }
        //}
        ////endregion
    }
    /**
     * 获取彩信配置
     * @param mallId
     * @param smsType
     * @return
     */
    public SmsSetting GetVideoMMSSend_Setting(long mallId, int smsType)
    {
        var cache_key= SmsRedisKeyUtils.GetKey(SmsRedisKeyUtils.VideoMMSSend_Setting + mallId + "-" + smsType + "-4");
        //从redis缓存中获取支持营销短信的配置
        SmsSetting setting=null;
        //try {
        //    setting =new ObjectMapper().convertValue(redisClient.get(cache_key), SmsSetting.class);
        //}catch (Exception ex){
        //    setting=null;
        //}
        if (setting == null)
        {//如果redis缓存中未获取到短信配置，则查询数据库，并将查到的数据更新到缓存
            setting = smsSettingRepo.GetVideoSmsSetting(mallId);
            if (setting != null)
            {
                //更新缓存,默认7天有效期
                //redisClient.set(cache_key, setting, Expire_Time, TimeUnit.SECONDS);
            }
        }
        return setting;
    }

    //region 刷数据使用
    /**
     * 添加短信配置或者更新短信配置
     * @return
     */
    public SmsSetting addSmsSetting(Map<String,Object> query,Map<String,Object> update)
    {
        var smsSetting=smsSettingRepo.get(query);
        if(smsSetting!=null){
            return  null;
        }
        return  smsSettingRepo.findOneAndUpdate(query,update,true);
    }

    public List<SmsSetting> getSmsSetting(SmsSendTypeEnum smsSendType){
         Criteria criteria =Criteria.where("SmsSendType").is(smsSendType.getCode())
                .and("Status").is(SmsState.NORMAL.getCode()).and(DBConst.IS_DEL).ne(true);
         var smsList=smsSettingRepo.getList(new Query(criteria));
         return smsList;
    }
    //endregion
    //endregion

    //region 获取商场配置

    /**
     * 获取商场配置
     * @return
     */
    public SendResponse<MallSettingResult>  getMallSetting(MallSettingRequest request){
        var list=smsSettingRepo.getSmsSettingListByMallID(request.getMallId());
        var result=ModelConverterUtil.toVos(list, MallSettingResult.class);
        return new SendResponse(result);
    }
    //endregion

    //region 按账号发送
    /**
     * 发送验证码
     *
     * @param request
     * @return
     */
    public  void sendByAccount(SendByAccountRequest request) {
        if (StringUtils.isEmpty(request.getMobile()) || StringUtils.isEmpty(request.getMobile())) {
            throw new AllowException("发送失败,请输入确定是手机号");
        }
        var setting = GetSmsSettingByAccount(request);
        if (setting == null)
        {
            throw new AllowException(String.format("短信通道未开通【%d】",request.getMallId()));
        }
        if (setting == null)
        {
            throw new AllowException("该商场短信配置不存在，请检查！");
        }
        if (setting.getStatus() != SmsState.NORMAL)
        {
            throw new AllowException("短信通道已被冻结");
        }
        var mobiles = request.getMobile().split("-");
        var length=(int) Arrays.stream(mobiles).count();
        if (Arrays.stream(mobiles).count() >= 2)
        {
            request.setMobile( mobiles[length- 2] + mobiles[length- 1]);
        }
        //region 记录数据
        SendRecord record = sendRecordService.addRecord(JsonUtil.obj2String(request),request.getMsgId(), setting,request.isHasAsync());
        //endregion
        if (!request.isHasAsync()) {
            SupplierAdapter adapter = new SupplierAdapter(setting, request.getMobile(), request.getMessage(), new ArrayList<>());
            var ret = adapter.makeRequest();
            log(ret, setting);
            sendRecordService.updateInvokeAPIStatus(record,ret);
            if (!ret.isSuccess()) {
                throw new AllowException(StringUtils.isEmpty(ret.getError()) ? "短信发布失败" : ret.getError());
            }
        } else {  //异步处理
            addTsp(record,"Sms/Tsp/SendByAccount");
        }
    }

    /**
     * 根据账号Id查询配置
     * @param request
     * @return
     */
    public SmsSetting GetSmsSettingByAccount(SendByAccountRequest request){
        if(!StringUtils.isEmpty(request.getSettingId())){
            var cache_key = SmsRedisKeyUtils.GetNoticeKey(request.getMallId(), request.getSmsSendType(),request.getSettingId());
            SmsSetting setting=null;
            try {
                setting = new ObjectMapper().convertValue(redisClient.get(cache_key), SmsSetting.class);
            }catch (Exception ex){
                setting=null;
            }
            if (setting == null) {
                //如果redis缓存中未获取到短信配置，则查询数据库，并将查到的数据更新到缓存
                setting = smsSettingRepo.getSmsSettingBySettingId(request.getMallId(), request.getSmsSendType(), request.getSettingId());
                redisClient.set(cache_key, setting, Expire_Time, TimeUnit.SECONDS);
            }
            if (setting == null)
            {
                throw new AllowException("未找到短信配置");
            }
            return setting;
        }else{
            var cache_key = SmsRedisKeyUtils.GetNoticeKey(request.getMallId(), request.getSmsSendType(),request.getUserId());
            SmsSetting setting=null;
            try {
                setting = new ObjectMapper().convertValue(redisClient.get(cache_key), SmsSetting.class);
            }catch (Exception ex){
                setting=null;
            }
            if (setting == null) {
                //如果redis缓存中未获取到短信配置，则查询数据库，并将查到的数据更新到缓存
                setting = smsSettingRepo.getSmsSetting(request.getMallId(), request.getSmsSendType(), request.getUserId());
                redisClient.set(cache_key, setting, Expire_Time, TimeUnit.SECONDS);
            }
            if (setting == null)
            {
                throw new AllowException("未找到短信配置");
            }
            return setting;
        }
    }
    //endregion

    //region tsp

    /**
     * 来源tsp的调用
     */
    public void sendByTsp(SendByTspRequest request) {
        var record = sendRecordService.getRecordByMallIdAndId(request.getMallId(), Long.parseLong(request.getData()));
        if (record == null) {
            throw new AllowException("未获取到数据");
        }
        if (record.getInvokeAPIStatus() != InvokeAPIStatusEnum.NONE) {
            throw new AllowException("已发送");
        }
        SmsSetting setting = smsSettingRepo.getSettingByMallIdAndId(record.getMallId(), record.getSettingId());
        if (setting == null) {
            throw new AllowException("短信配置不存在");
        }
        SendRequest sendRequest = JsonUtil.string2Obj(record.getSendRequestStr(), SendRequest.class);
        SupplierAdapter adapter = new SupplierAdapter(setting, sendRequest.getMobile(), sendRequest.getMessage(), new ArrayList<>());
        var ret = adapter.makeRequest();
        log(ret, setting);
        sendRecordService.updateInvokeAPIStatus(record, ret);
    }

    /**
     * 来源tsp的调用
     */
    public void sendByAccountToTsp(SendByTspRequest request) {
        var record = sendRecordService.getRecordByMallIdAndId(request.getMallId(), Long.parseLong(request.getData()));
        if (record == null) {
            throw new AllowException("未获取到数据");
        }
        if (record.getInvokeAPIStatus() != InvokeAPIStatusEnum.NONE) {
            throw new AllowException("已发送");
        }
        SmsSetting setting = smsSettingRepo.getSettingByMallIdAndId(record.getMallId(), record.getSettingId());
        if (setting == null) {
            throw new AllowException("短信配置不存在");
        }
        SendByAccountRequest sendByAccountRequest = JsonUtil.string2Obj(record.getSendRequestStr(), SendByAccountRequest.class);
        SupplierAdapter adapter = new SupplierAdapter(setting, sendByAccountRequest.getMobile(), sendByAccountRequest.getMessage(), new ArrayList<>());
        var ret = adapter.makeRequest();
        log(ret, setting);
        sendRecordService.updateInvokeAPIStatus(record, ret);
    }

    /**
     *来源tsp的调用
     */
    public  void SendMMSV3ByTsp(SendByTspRequest request){
        var record = sendRecordService.getRecordByMallIdAndId(request.getMallId(), Long.parseLong(request.getData()));
        if (record == null) {
            throw new AllowException("未获取到数据");
        }
        if (record.getInvokeAPIStatus() != InvokeAPIStatusEnum.NONE) {
            throw new AllowException("已发送");
        }
        SmsSetting setting = smsSettingRepo.getSettingByMallIdAndId(record.getMallId(), record.getSettingId());
        if (setting == null) {
            throw new AllowException("短信配置不存在");
        }
        MMSV2Request mmsv2Request = JsonUtil.string2Obj(record.getSendRequestStr(), MMSV2Request.class);
        SupplierAdapter adapter = new SupplierAdapter(setting,mmsv2Request);
        var ret = adapter.sendMMS();
        log(ret, setting);
        var result=adapter.getSendMMSResult();
        if(ret.isSuccess()){
            ret.setThirdMsgId(result.getData().getBatchId());
        }
        sendRecordService.updateInvokeAPIStatus(record, ret);
    }
    /**
     * 写入tsp
     * @param record
     */
    public void addTsp(SendRecord record,String routeUrl){
        try {
            EnqueueRequest enqueueRequest=new EnqueueRequest();
            enqueueRequest.setAppID(monitorTSPAppId);
            enqueueRequest.setDelay(false);
            enqueueRequest.setRouteUrl(routeUrl);
            String context =String.valueOf(record.getId());
            enqueueRequest.setData(context);
            enqueueRequest.setMallID(record.getMallId());
            enqueueRequest.setSuffix(AllSupplier.Supplier.get(record.getSupplier()));
            var tspRes=tspClient.Enqueue(enqueueRequest);
            if(tspRes.getCode()==1){
                sendRecordService.addLog(record, SendRecordLogStatusEnum.INVOKE_TSP,"推送数据到TSP成功","");
            }else{
                sendRecordService.addLog(record, SendRecordLogStatusEnum.INVOKE_TSP,"推送数据到TSP失败："+ tspRes.getMessage(),JsonUtil.obj2String(tspRes));
                throw new AllowException("推送数据到TSP失败");
            }
        }catch (AllowException ex){
            throw new AllowException(ex.getMessage());
        }
        catch (Exception ex){
            sendRecordService.addLog(record, SendRecordLogStatusEnum.INVOKE_TSP,"推送数据到TSP异常："+ex.getMessage(),"");
        }
    }
    //endregion

    //region 发送告警信息

    /**
     *发送告警信息
     * @param request
     * @return
     */
    public   void  sendAlarms(SendAlarmsRequest request){
        if (CollectionUtils.isEmpty(request.getMobiles())) {
            throw new AllowException("请输入手机号");
        }
        for (var item: request.getMobiles()) {
            var itemRequest=ModelConverterUtil.toVo(request,SendAlarmRequest.class);
            itemRequest.setMobile(item);
            sendAlarm(itemRequest);
        }
    }
    /**
     *发送告警信息
     * @param request
     * @return
     */
    public   void  sendAlarm(SendAlarmRequest request) {
        if (StringUtils.isEmpty(request.getMobile())) {
            throw new AllowException("请输入手机号");
        }
        var setting = getSmsAlarmSetting(request.getSendMallId(), request.getAlarmType());
        if (setting == null) {
            throw new AllowException(String.format("短信告警未开通【%d】", request.getMallId()));
        }
        //region 记录数据
        SendRecord record = sendRecordService.addRecord(JsonUtil.obj2String(request), DateTimeUtil.ToTimestampMs(LocalDateTime.now()), setting,false);
        //endregion
        SupplierAdapter adapter = new SupplierAdapter(setting, request);
        var ret = adapter.sendAlarm();
        log(ret, setting);
        sendRecordService.updateInvokeAPIStatus(record, ret);
        if (!ret.isSuccess()) {
            throw new AllowException(StringUtils.isEmpty(ret.getError()) ? "短信发布失败" : ret.getError());
        }
    }

    public SmsSetting getSmsAlarmSetting(long mallId,int alarmType){
        var cache_key = SmsRedisKeyUtils.GetAlarmKey(mallId,alarmType);
        SmsSetting setting=null;
        //try {
        //    setting = new ObjectMapper().convertValue(redisClient.get(cache_key), SmsSetting.class);
        //}catch (Exception ex){
        //    setting=null;
        //}
        if (setting == null) {
            //如果redis缓存中未获取到短信配置，则查询数据库，并将查到的数据更新到缓存
            var settings = smsSettingRepo.getNoticeSmsSetting(mallId);
            if(!CollectionUtils.isEmpty(settings)){
                for (var item: settings ) {
                    if(item.getSmsNonstandard()!=null&&!CollectionUtils.isEmpty(item.getSmsNonstandard().getSmsNonstandardArgs())){
                         if(item.getSmsNonstandard().getSmsNonstandardArgs().stream().anyMatch(x->x.getName().equals("AlarmType")&&x.getValue().equals(String.valueOf(alarmType)))){
                             setting=item;
                             redisClient.set(cache_key, setting, Expire_Time, TimeUnit.SECONDS);
                             continue;
                         }
                    }
                }
            }
        }
        if (setting == null)
        {
            throw new AllowException("未找到短信配置");
        }
        return setting;
    }
    //endregion

}

