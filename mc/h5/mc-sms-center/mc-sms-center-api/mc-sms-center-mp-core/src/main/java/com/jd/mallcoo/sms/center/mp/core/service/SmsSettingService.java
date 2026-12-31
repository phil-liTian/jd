package com.jd.mallcoo.sms.center.mp.core.service;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.sms.center.common.Pager;
import com.jd.mallcoo.sms.center.common.enums.*;
import com.jd.mallcoo.sms.center.common.enums.setting.ThirdPushMethodEnum;
import com.jd.mallcoo.sms.center.common.headerContext.HeaderContextUtil;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.common.utils.ModelConverterUtil;
import com.jd.mallcoo.sms.center.common.utils.SmsRedisKeyUtils;
import com.jd.mallcoo.sms.center.common.utils.StringUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
import com.jd.mallcoo.sms.center.mp.contract.base.IdStringBaseRequest;
import com.jd.mallcoo.sms.center.mp.contract.request.*;
import com.jd.mallcoo.sms.center.mp.contract.response.BaseSmsSettingDto;
import com.jd.mallcoo.sms.center.mp.contract.response.SmsSettingDto;
import com.jd.mallcoo.sms.center.mp.core.client.redis.RedisClient;
import com.jd.mallcoo.sms.center.mp.core.repository.mongo.SmsSettingRepo;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandard;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandardArg;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.pojo.mongo.base.DBConst;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.RequestBody;

import java.security.NoSuchAlgorithmException;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

/**
 * @author lxq
 * @date 2023-04-25
 */
@Service
public class SmsSettingService extends BaseService {
    @Autowired
    private SmsSettingRepo smsSettingRepo;

    @Autowired
    private RedisClient redisClient;

    @Autowired
    private  CommonService commonService;

    /**
     * 营销短信配置列表
     */
    private final String Multi_Setting="MultiSetting:";
    /**
     * 彩信短信配置--上传彩信包
     */
    private final String MMSSubmitPackage_Setting="MMSSetting:SubmitPackage:";
    /// <summary>
    /// 彩信短信配置--发送彩信
    /// </summary>
    private final String MMSSend_Setting = "MMSMultiSetting:SendMMS:";
    /**
     * 单发营销短信配置列表
     */
    private final String SingleMulti_Setting = "SingleMultiSetting:";
    /**
     * 验证短信配置列表
     */
    private final String Single_Setting = "SingleSetting:";

    private String profiles;

    @Value("${spring.profiles.active:}")
    public void setProfiles(String profiles) {
        this.profiles = profiles;
    }
    /**
     * 分页获取短信配置
     * @param request
     * @return
     */
    public BizResult<Pager<BaseSmsSettingDto>> getSmsSettingPage(SmsSettingPageRequest request){
        var user= AuthContextUtil.getCurrentUser();
        List<Criteria> criteriaList=new ArrayList<>();
        criteriaList.add(Criteria.where(DBConst.IS_DEL).ne(true)) ;
        criteriaList.add(Criteria.where("ProjectType").is(HeaderContextUtil.getProjectType()));
        if(request.getMallId()!=null&&request.getMallId()>0){
            if(!user.isSupperAdmin() && !user.getUserType().equals(1)&&!commonService.getAllMallList().stream().anyMatch(x->request.getMallId().equals(x.getMallId()))){
                  return new BizResult<>(0,"没有权限");
            }
            criteriaList.add(Criteria.where(DBConst.MAll_ID).is(request.getMallId())) ;
        }else if(!user.isSupperAdmin() && !user.getUserType().equals(1)){
            criteriaList.add(Criteria.where(DBConst.MAll_ID).in(commonService.getAllMallList().stream().map(x->x.getMallId()).collect(Collectors.toList()))) ;
        }
        if(request.getSmsSendType()!=null){
            criteriaList.add(Criteria.where("SmsSendType").is(request.getSmsSendType())) ;
        }
        if(request.getOwner()!=null){
            criteriaList.add(Criteria.where("Owner").is(request.getOwner()));
        }
        if(!StringUtils.isEmpty(request.getSupplier())){
            criteriaList.add(Criteria.where("Supplier").is(request.getSupplier()));
        }
        if(!StringUtils.isEmpty(request.getUserId())){
            criteriaList.add(Criteria.where("UserId").is(request.getUserId()));
        }
        if(request.getSmsType()!=null){
            criteriaList.add(Criteria.where("SmsType").is(request.getSmsType()));
        }
        if(request.getStatus()!=null){
            criteriaList.add(Criteria.where("Status").is(request.getStatus()));
        }
        Query query=new Query();
        if(!CollectionUtils.isEmpty(criteriaList)){
            Criteria criteria=new Criteria().andOperator(criteriaList);
            query.addCriteria(criteria);
        }
        query.with(Sort.by(Sort.Direction.DESC, DBConst.UPDATE_TIME));
        var result=smsSettingRepo.getPage(query,request.getPageIndex(),request.getPageSize(),BaseSmsSettingDto.class);
        return  new BizResult<>(result);
    }

    /**
     * 获取短信配置详情
     * @param request
     * @return
     */
    public BizResult<SmsSettingDto> getSmsSetting(IdStringBaseRequest request){
        var user= AuthContextUtil.getCurrentUser();
        var smsSetting=getSmsSetting(request.getId());
        if(smsSetting==null){
            return  new BizResult<>(0,"短信配置不存在");
        }
        if(!user.isSupperAdmin() && !user.getUserType().equals(1)&&!commonService.getAllMallList().stream().anyMatch(x->smsSetting.getMallId()==x.getMallId())){
            return new BizResult<>(0,"没有权限");
        }
        return new BizResult<>(ModelConverterUtil.toVo(smsSetting, SmsSettingDto.class));
    }

    /**
     * 获取配置
     * @param id
     * @return
     */
    private SmsSetting getSmsSetting(String id){
        Criteria criteria=Criteria.where(DBConst.ID).is(id);
        Query query=new Query(criteria);
        var smsSetting= smsSettingRepo.get(query);
        if(smsSetting!=null&&!smsSetting.getProjectType().equals(HeaderContextUtil.getProjectType())){
            return null;
        }
        return  smsSetting;
    }
    /**
     * 更新短信配置
     * @param request
     * @return
     */
    public BizResult updateSmsSetting(UpdateSmsSettingRequest request){
        var entity=ModelConverterUtil.toVo(request,SmsSetting.class,(source, target)->{
             if(target!=null&&source!=null){
                 var targetObj=(SmsSetting)target;
                 var sourceObj=(UpdateSmsSettingRequest)source;
                 targetObj.setSmsType(CommonEnum.getEnum(sourceObj.getSmsType(), SmsType.class));
                 targetObj.setSmsSendType(CommonEnum.getEnum(sourceObj.getSmsSendType(), SmsSendTypeEnum.class));
                 targetObj.setMmsType(CommonEnum.getEnum(sourceObj.getMmsType(), MMSType.class));
                 targetObj.setOwner(CommonEnum.getEnum(sourceObj.getOwner(),Owner.class));
                 targetObj.setThirdPushMethod(CommonEnum.getEnum(sourceObj.getThirdPushMethod(), ThirdPushMethodEnum.class));
                 var smsNonstandardTarget=targetObj.getSmsNonstandard();
                 var smsNonstandardSource=sourceObj.getSmsNonstandard();
                 if(smsNonstandardTarget!=null&&smsNonstandardSource!=null){
                     smsNonstandardTarget.setSmsInterfaceType(smsNonstandardSource.getSmsInterfaceType());
                 }
                 targetObj.setSmsNonstandard(smsNonstandardTarget);
                 targetObj.setProjectType(HeaderContextUtil.getProjectType());
             }
        });
        return  updateSmsSetting(entity);
    }

    /**
     * 更新短信配置
     * @param entity
     * @return
     */
    public BizResult updateSmsSetting(SmsSetting entity){
        var user= AuthContextUtil.getCurrentUser();
        defaultVal(entity);
        if(!user.isSupperAdmin() && !user.getUserType().equals(1)&&!commonService.getAllMallList().stream().anyMatch(x-> entity.getMallId()==x.getMallId())){
            return new BizResult<>(0,"没有权限");
        }
        if(entity.getSmsSendType()!=SmsSendTypeEnum.NOTICE_SMS&&smsSettingRepo.exists(entity.getMallId(),entity.getId(),entity.getSmsSendType(),entity.getSmsType())){
            return new BizResult<>(0,"该商场已存在"+entity.getSmsSendType().getDesc());
        }
        if(!StringUtils.isEmpty(entity.getId())){//表示已经存在
            //获取老的配置
            var smsSetting=smsSettingRepo.get(entity.getId());
            if(smsSetting==null){
                return new BizResult<>(0,"未获取到配置");
            }
            SmsSetting finalSmsSetting = smsSetting;
            if(!user.isSupperAdmin() && !user.getUserType().equals(1)&&!commonService.getAllMallList().stream().anyMatch(x-> finalSmsSetting.getMallId()==x.getMallId())){
                return new BizResult<>(0,"没有权限");
            }
            //获取redis的key
            removeRedis(smsSetting);
            //更新配置
            smsSetting= smsSettingRepo.findOneAndUpdate(entity,
                    DBConst.MAll_ID,DBConst.MALL_NAME,DBConst.UPDATER_ID,DBConst.UPDATER,DBConst.UPDATE_TIME,
                    "UserId","Password","Owner","Supplier","BaseUrl","SmsSendType","SmsType","SmsNonstandard","Sign","MMSType","MMSFileType"
                    ,"CompanyID","ThirdPushMethod","ReportUrl");
            if(smsSetting==null){
                return new BizResult<>(0,"更新失败");
            }
            //获取redis的key
            removeRedis(smsSetting);
        }else{
            entity.setId(null);
            entity.setStatus(SmsState.NORMAL);
            smsSettingRepo.save(entity);
            if(StringUtils.isEmpty(entity.getId())){
                return new BizResult<>(0,"保存失败");
            }
            //获取redis的key
            removeRedis(entity);
        }
        return new BizResult();
    }

    /**
     * 更新短信配置状态
     * @return
     */

    public BizResult updateSmsSettingStatus(UpdateSmsSettingStatusRequest request){
        if(StringUtils.isEmpty(request.getId())){
           return new BizResult(0,"参数异常：id不能为空");
        }
        if(request.getStatus()==null){
            return new BizResult(0,"参数异常：状态不能为空");
        }
        var user= AuthContextUtil.getCurrentUser();
        var oldSmsSetting=getSmsSetting(request.getId());
        if(oldSmsSetting==null){
            return  new BizResult<>(0,"短信配置不存在");
        }
        if(!user.isSupperAdmin() && !user.getUserType().equals(1)&&!commonService.getAllMallList().stream().anyMatch(x->oldSmsSetting.getMallId()==x.getMallId())){
            return new BizResult<>(0,"没有权限");
        }
        SmsSetting smsSetting=null;
        if(request.getStatus().equals(-2)){//删除
            smsSetting=smsSettingRepo.delete(request.getId());
        }else if(request.getStatus().equals(-1)||request.getStatus().equals(0)){
            smsSetting=smsSettingRepo.updateStatus(request.getId(),request.getStatus());
        }else {
            return new BizResult(0,"参数异常：超出处理栈");
        }
        if(smsSetting==null){
            smsSetting=smsSettingRepo.get(request.getId());
            if(smsSetting!=null){
                removeRedis(smsSetting);
            }
            return new BizResult(0,"操作失败");
        }
        removeRedis(smsSetting);
        return  new BizResult();
    }

    /**
     * 快捷新增
     * @return
     */
    public BizResult updateShortcutSmsSetting(UpdateShortcutSmsSettingRequest request) throws NoSuchAlgorithmException {
        if (request.getSmsSendType().equals(SmsSendTypeEnum.MMS_SMS.getCode()) && !request.getSupplier().equals("D平台"))
        {
            return new BizResult(0, "暂不支持彩信配置");
        }
        if (request.getSmsSendType().equals(SmsSendTypeEnum.VIDEO_MMS_SMS.getCode()) && (!request.getSupplier().equals("创蓝")&&!request.getSupplier().equals("京东短信云")))
        {
            return new BizResult(0, "暂不支持视频彩信配置");
        }
        SmsSetting entity=null;
        if(request.getSupplier().equals("漫道")){
            entity=createManDaoTemplate(request);
        }
        if(request.getSupplier().equals("优讯通")){
            entity=createYouXinTongTemplate(request);
        }
        if(request.getSupplier().equals("玖伍二七")){
            entity=createJiuWuErQiTemplate(request);
        }
        if(request.getSupplier().equals("创蓝")){
            entity=createChuangLanTemplate(request);
        }
        if(request.getSupplier().equals("东方易信")){
            entity=createEastYiXinTemplate(request);
        }
        if(request.getSupplier().equals("D平台")){
            entity=createDPlatformTemplate(request);
        }
        if(request.getSupplier().equals("京东短信云")){
            entity=createJdClouldTemplate(request);
        }
        if(request.getSupplier().equals("壹通道")){
            entity=yiTDTemplate(request);
        }
        if(entity==null){
            return new BizResult(0,"该供应商不支持快捷配置");
        }
        return  updateSmsSetting(entity);
    }

    //region 快捷配置
    /**
     * 壹通道
     * @param request
     * @return
     */
    private SmsSetting yiTDTemplate(UpdateShortcutSmsSettingRequest request) {
        return ModelConverterUtil.toVo(request,SmsSetting.class,(source, target)->{
            if(target!=null&&source!=null){
                var targetObj=(SmsSetting)target;
                var sourceObj=(UpdateShortcutSmsSettingRequest)source;
                targetObj.setSmsType(CommonEnum.getEnum(sourceObj.getSmsType(), SmsType.class));
                targetObj.setSmsSendType(CommonEnum.getEnum(sourceObj.getSmsSendType(), SmsSendTypeEnum.class));
                targetObj.setOwner(CommonEnum.getEnum(sourceObj.getOwner(),Owner.class));
                var url="http://open.yitd.cn/sms/multiUTF8";
                targetObj.setBaseUrl(url);
                SmsNonstandard smsNonstandard = new SmsNonstandard();
                smsNonstandard.setSmsNonstandardArgs(Arrays.asList(
                        "手机号",
                        "短信内容(UTF8编码)").stream().map(item -> {
                    return new SmsNonstandardArg(item);
                }).collect(Collectors.toList()));
                String smsContentTemplate = "{\n" +
                        "\t\"messages\": [{\n" +
                        "\t\t\"content\": \"{1}\",\n" +
                        "\t\t\"mobile\": \"{0}\",\n" +
                        "\t\t\"sendTime\": \"\",\n" +
                        "\t\t\"extno\": \"\",\n" +
                        "\t\t\"smsid\": \"\"\n" +
                        "\t}]\n" +
                        "}";
                smsNonstandard.setWebServiceTemplate(smsContentTemplate);
                smsNonstandard.setSmsContentTemplate("【{sign}】{0}".replace("{sign}", request.getSign()));
                smsNonstandard.setContentType("application/json");
                smsNonstandard.setResultPath("json|code");
                smsNonstandard.setTrueResult("Success");
                smsNonstandard.setSmsInterfaceType(SMSInterfaceType.HTTP_POST);
                List<SmsNonstandardArg> wsExceptions = new ArrayList<>();
                wsExceptions.add(new SmsNonstandardArg("Faild", "请求失败"));
                wsExceptions.add(new SmsNonstandardArg("1", "用户名或密码不能为空"));
                wsExceptions.add(new SmsNonstandardArg("2", "用户名或密码错误"));
                wsExceptions.add(new SmsNonstandardArg("4", "参数不正确"));
                wsExceptions.add(new SmsNonstandardArg("5", "超出最大限制,最多500条一次请求"));
                wsExceptions.add(new SmsNonstandardArg("999", "其它错误"));
                smsNonstandard.setWsExceptions(wsExceptions);
                targetObj.setSmsNonstandard(smsNonstandard);
            }
        });
    }
    /**
     * 京东短信云
     * @param request
     * @return
     */
    private SmsSetting createJdClouldTemplate(UpdateShortcutSmsSettingRequest request) {
        var baseUrl="http://sms.service.mallcoo.cn/";
        if (profiles.equals("simulation"))
        {
            baseUrl="http://sms.service-p.mallcoo.cn/";
        }
        else if (profiles.equals("test")||profiles.equals("dev"))
        {
            baseUrl="http://sms.service-t.mallcoo.cn/";
        }
        String finalBaseUrl = baseUrl;
        return ModelConverterUtil.toVo(request,SmsSetting.class,(source, target)->{
            if(target!=null&&source!=null){
                var targetObj=(SmsSetting)target;
                var sourceObj=(UpdateShortcutSmsSettingRequest)source;
                targetObj.setSmsType(CommonEnum.getEnum(sourceObj.getSmsType(), SmsType.class));
                targetObj.setSmsSendType(CommonEnum.getEnum(sourceObj.getSmsSendType(), SmsSendTypeEnum.class));
                targetObj.setOwner(CommonEnum.getEnum(sourceObj.getOwner(),Owner.class));
                var url="";
                if(targetObj.getSmsSendType()==SmsSendTypeEnum.VIDEO_MMS_SMS){
                    url = finalBaseUrl +"rms/variable/send";
                }else{
                    url = finalBaseUrl +"sms/sendSingle";
                }
                targetObj.setBaseUrl(url);
                SmsNonstandard smsNonstandard = new SmsNonstandard();
                if(targetObj.getSmsSendType()!=SmsSendTypeEnum.VIDEO_MMS_SMS){
                    smsNonstandard.setSmsNonstandardArgs(Arrays.asList(
                            "手机号",
                            "短信内容",
                            "密码MD5（密码+时间）",
                            "时间戳").stream().map(item -> {
                        return new SmsNonstandardArg(item);
                    }).collect(Collectors.toList()));
                    Map<String, Object> templateJson = new LinkedHashMap<>();
                    templateJson.put("phone", "{0}");
                    templateJson.put("content", "{1}");
                    templateJson.put("password", "{2}");
                    templateJson.put("mttime", "{3}");
                    templateJson.put("mallID", request.getMallId());
                    if(targetObj.getSmsSendType() == SmsSendTypeEnum.VERIFY_SMS){
                        if(targetObj.getSmsType()==SmsType.International){
                            targetObj.setUserId(request.getMallId() + "3");
                            templateJson.put("smsType", 3);
                        }else if(targetObj.getSmsType()==SmsType.Home){
                            templateJson.put("smsType", 1);
                            targetObj.setUserId(request.getMallId() + "1");
                        }
                    }
                    if(targetObj.getSmsSendType() == SmsSendTypeEnum.MARKETING_SMS||targetObj.getSmsSendType() == SmsSendTypeEnum.SINGLE_MARKETING_SMS||targetObj.getSmsSendType() == SmsSendTypeEnum.NOTICE_SMS){
                        if(targetObj.getSmsType()==SmsType.International){
                            templateJson.put("smsType", 4);
                            targetObj.setUserId(request.getMallId() + "4");
                        }else if(targetObj.getSmsType()==SmsType.Home){
                            templateJson.put("smsType", 2);
                            targetObj.setUserId(request.getMallId() + "2");
                        }
                        targetObj.setThirdPushMethod(ThirdPushMethodEnum.PUSH);
                    }
                    templateJson.put("source",0);
                    smsNonstandard.setWebServiceTemplate(JsonUtil.obj2String(templateJson));
                }else{
                    smsNonstandard.setWebServiceTemplate("{0}");
                    List<SmsNonstandardArg> smsNonstandardArgs = new ArrayList<>();
                    smsNonstandardArgs.add(new SmsNonstandardArg("Add_MMS_Template_Url",  finalBaseUrl +"rms/addTemplate"));
                    smsNonstandardArgs.add(new SmsNonstandardArg("Find_MMS_Template_Url", finalBaseUrl +"/rms/getTemplateStatus"));
                    smsNonstandard.setSmsNonstandardArgs(smsNonstandardArgs);
                    targetObj.setUserId(request.getMallId() + "5");
                    targetObj.setThirdPushMethod(ThirdPushMethodEnum.PUSH);
                }
                smsNonstandard.setSmsContentTemplate("{0}");
                smsNonstandard.setContentType("application/json;charset=utf-8");
                smsNonstandard.setResultPath("json|m");
                smsNonstandard.setTrueResult("1");
                smsNonstandard.setExceptionPath("json|e");
                smsNonstandard.setMsgIdPath("json|d.ReqId");
                smsNonstandard.setSmsInterfaceType(SMSInterfaceType.HTTP_POST);
                if (targetObj.getSmsSendType() == SmsSendTypeEnum.MARKETING_SMS) {
                    smsNonstandard.setMobileSpit(",");
                    if(targetObj.getSmsType()==SmsType.International){
                        smsNonstandard.setMaxMobiles(50);
                    }else if(targetObj.getSmsType()==SmsType.Home){
                        smsNonstandard.setMaxMobiles(100);
                    }
                }
                targetObj.setSmsNonstandard(smsNonstandard);
            }
        });
    }

    /**
     * D平台
     * @param request
     * @return
     */
    private SmsSetting createDPlatformTemplate(UpdateShortcutSmsSettingRequest request) {
        return ModelConverterUtil.toVo(request,SmsSetting.class,(source, target)->{
            if(target!=null&&source!=null){
                var targetObj=(SmsSetting)target;
                var sourceObj=(UpdateShortcutSmsSettingRequest)source;
                targetObj.setSmsType(CommonEnum.getEnum(sourceObj.getSmsType(), SmsType.class));
                targetObj.setSmsSendType(CommonEnum.getEnum(sourceObj.getSmsSendType(), SmsSendTypeEnum.class));
                targetObj.setOwner(CommonEnum.getEnum(sourceObj.getOwner(),Owner.class));
                if(targetObj.getSmsSendType()== SmsSendTypeEnum.MMS_SMS){
                    targetObj.setBaseUrl("http://api.79yt.cn:8080/default.asmx/SendMms");
                    targetObj.setMmsType(MMSType.SendMMS);
                    SmsNonstandard smsNonstandard = new SmsNonstandard();
                    smsNonstandard.setMaxFrame(10);
                    smsNonstandard.setMaxDur(50);
                    smsNonstandard.setMobileSpit(",");
                    smsNonstandard.setMaxMobiles(10000);
                    smsNonstandard.setSmsContentTemplate("{0}【{sign}】".replace("{sign}", request.getSign()));
                    smsNonstandard.setMmsContentTemplate("<mms><subject>{MMSTitle}</subject><pages>{Frame}</pages></mms>");
                    smsNonstandard.setMmsFrameTemplate("<page dur=\"{Time}\"><img type=\"{ImgExt-TL}\">{ImgBase64}</img><text>{MMSContent}</text></page>");
                    smsNonstandard.setSmsInterfaceType(SMSInterfaceType.HTTP_POST);
                    smsNonstandard.setResultPath("<string xmlns=\"http://tempuri.org/\">{0}</string>");
                    smsNonstandard.setTrueResult("");
                    smsNonstandard.setTrueResultContain("|");
                    smsNonstandard.setExceptionPath("<string xmlns=\"http://tempuri.org/\">{0}</string>");
                    smsNonstandard.setWebServiceTemplate("username={0}&password={1}&productid=2&phonelist={2}&msg={3}&longnum=");
                    smsNonstandard.setContentType("application/x-www-form-urlencoded");

                    List<SmsNonstandardArg> smsNonstandardArgs = new ArrayList<>();
                    smsNonstandardArgs.add(new SmsNonstandardArg("帐号", ""));
                    smsNonstandardArgs.add(new SmsNonstandardArg("密码", ""));
                    smsNonstandardArgs.add(new SmsNonstandardArg("手机号", ""));
                    smsNonstandardArgs.add(new SmsNonstandardArg("短信内容Encod*2", ""));
                    smsNonstandard.setSmsNonstandardArgs(smsNonstandardArgs);

                    List<SmsNonstandardArg> wsExceptions = new ArrayList<>();
                    wsExceptions.add(new SmsNonstandardArg("-19", "彩信内容错误"));
                    smsNonstandard.setWsExceptions(wsExceptions);
                    targetObj.setSmsNonstandard(smsNonstandard);
                }else{
                    targetObj.setBaseUrl("http://www.10690210.com:18002/send.do");
                    SmsNonstandard smsNonstandard = new SmsNonstandard();
                    smsNonstandard.setSmsNonstandardArgs(Arrays.asList(
                            "帐号",
                            "密码MD5（密码+时间）",
                            "手机号",
                            "短信内容(UTF8编码)",
                            "时间戳").stream().map(item -> {
                        return new SmsNonstandardArg(item);
                    }).collect(Collectors.toList()));
                    String smsContentTemplate = "uid={0}&pw={1}&mb={2}&ms={3}&tm={4}&ex=&dm=";
                    if (targetObj.getSmsSendType() ==SmsSendTypeEnum.MARKETING_SMS) {
                        smsNonstandard.setMobileSpit(",");
                        smsNonstandard.setMaxMobiles(2000);
                    }
                    smsNonstandard.setSmsContentTemplate("【{sign}】{0}".replace("{sign}", request.getSign()));
                    smsNonstandard.setTrueResultContain("0,");
                    smsNonstandard.setWebServiceTemplate(smsContentTemplate);
                    smsNonstandard.setSmsInterfaceType(SMSInterfaceType.HTTP_POST);
                    smsNonstandard.setContentType("application/x-www-form-urlencoded");
                    targetObj.setSmsNonstandard(smsNonstandard);
                }
            }
        });
    }

    /**
     * 东方易信
     * @param request
     * @return
     */
    private SmsSetting createEastYiXinTemplate(UpdateShortcutSmsSettingRequest request) {
        return ModelConverterUtil.toVo(request,SmsSetting.class,(source, target)->{
            if(target!=null&&source!=null){
                var targetObj=(SmsSetting)target;
                var sourceObj=(UpdateShortcutSmsSettingRequest)source;
                targetObj.setSmsType(CommonEnum.getEnum(sourceObj.getSmsType(), SmsType.class));
                targetObj.setSmsSendType(CommonEnum.getEnum(sourceObj.getSmsSendType(), SmsSendTypeEnum.class));
                targetObj.setOwner(CommonEnum.getEnum(sourceObj.getOwner(),Owner.class));
                targetObj.setBaseUrl("http://123.57.239.210:8090/groupSend");
                SmsNonstandard smsNonstandard = new SmsNonstandard();
                smsNonstandard.setSmsNonstandardArgs(Arrays.asList(
                        "帐号",
                        "密码(MD5加密)",
                        "短信内容",
                        "mobileList",
                        "时间戳1",
                        "DFYXSign").stream().map(item -> {
                    return new SmsNonstandardArg(item);
                }).collect(Collectors.toList()));
                String smsContentTemplate = "{\"spId\":\"{0}\",\"password\":\"{1}\",\"content\":\"{2}\",\"phones\":{3},\"timestamp\":\"{4}\",\"sign\":\"{5}\",\"atTime\": \"\",\"extend\": \"\"}";
                smsNonstandard.setMobileSpit(",");
                smsNonstandard.setSmsContentTemplate("【{sign}】{0}".replace("{sign}", targetObj.getSign()));
                smsNonstandard.setResultPath("json|status");
                smsNonstandard.setTrueResult("0");
                smsNonstandard.setExceptionPath("json|msg");
                smsNonstandard.setWebServiceTemplate(smsContentTemplate);
                smsNonstandard.setSmsInterfaceType(SMSInterfaceType.HTTP_POST);
                smsNonstandard.setContentType("application/json;charset=utf-8");

                if (targetObj.getSmsSendType() == SmsSendTypeEnum.MARKETING_SMS) {
                    smsNonstandard.setMobileSpit(",");
                    smsNonstandard.setMaxMobiles(10000);
                }
                targetObj.setSmsNonstandard(smsNonstandard);
            }
        });
    }

    /**
     * 创蓝
     * @param request
     * @return
     */
    private SmsSetting createChuangLanTemplate(UpdateShortcutSmsSettingRequest request) {
        return ModelConverterUtil.toVo(request,SmsSetting.class,(source, target)->{
            if(target!=null&&source!=null){
                var targetObj=(SmsSetting)target;
                var sourceObj=(UpdateShortcutSmsSettingRequest)source;
                targetObj.setSmsType(CommonEnum.getEnum(sourceObj.getSmsType(), SmsType.class));
                targetObj.setSmsSendType(CommonEnum.getEnum(sourceObj.getSmsSendType(), SmsSendTypeEnum.class));
                targetObj.setOwner(CommonEnum.getEnum(sourceObj.getOwner(),Owner.class));
                if(targetObj.getSmsSendType()==SmsSendTypeEnum.VIDEO_MMS_SMS){
                    targetObj.setBaseUrl("https://rcs.253.com/rcs/api/v2/msg/submitVideoTemplate");
                    SmsNonstandard smsNonstandard = new SmsNonstandard();
                    smsNonstandard.setSmsNonstandardArgs(Arrays.asList(
                            new SmsNonstandardArg("Add_MMS_Template_Url","https://rcs.253.com/rcs/api/v2/template/addVideo"),
                            new SmsNonstandardArg("Find_MMS_Template_Url","https://rcs.253.com/rcs/api/v2/template/findTemplate")));
                    smsNonstandard.setSmsContentTemplate("{0}【" + request.getSign() + "】");
                    smsNonstandard.setContentType("application/json");
                    smsNonstandard.setResultPath("json|code");
                    smsNonstandard.setTrueResult("102000");
                    smsNonstandard.setExceptionPath("json|message");
                    smsNonstandard.setWebServiceTemplate("{0}");
                    smsNonstandard.setSmsInterfaceType(SMSInterfaceType.HTTP_POST);
                    targetObj.setSmsNonstandard(smsNonstandard);
                }else if(targetObj.getSmsType()==SmsType.Home){
                    targetObj.setBaseUrl("http://smssh1.253.com/msg/send/json");
                    SmsNonstandard smsNonstandard = new SmsNonstandard();
                    smsNonstandard.setSmsNonstandardArgs(Arrays.asList( "帐号",
                            "密码",
                            "手机号",
                            "短信内容").stream().map(item -> {
                        return new SmsNonstandardArg(item);
                    }).collect(Collectors.toList()));
                    smsNonstandard.setSmsInterfaceType(SMSInterfaceType.HTTP_POST);
                    Map<String, String> templateJson = new LinkedHashMap<>();
                    templateJson.put("account", "{0}");
                    templateJson.put("password", "{1}");
                    templateJson.put("phone", "{2}");
                    templateJson.put("msg", "{3}");
                    templateJson.put("sendtime", "");
                    templateJson.put("report", "");
                    templateJson.put("extend", "");
                    templateJson.put("uid", "");
                    smsNonstandard.setSmsContentTemplate("【{sign}】{0}".replace("{sign}", request.getSign()));
                    smsNonstandard.setContentType("text/xml; charset=utf-8");
                    smsNonstandard.setResultPath("json|code");
                    smsNonstandard.setTrueResult("0");
                    smsNonstandard.setExceptionPath("json|errorMsg");
                    smsNonstandard.setWebServiceTemplate(JSON.toJSONString(templateJson));
                    if (targetObj.getSmsSendType() == SmsSendTypeEnum.MARKETING_SMS)
                    {
                        smsNonstandard.setMobileSpit(",") ;
                        smsNonstandard.setMaxMobiles(5000);
                        if (targetObj.getSmsType() == SmsType.Home)
                        {
                            smsNonstandard.setContentEncoding("utf-8");
                        }
                    }
                    targetObj.setSmsNonstandard(smsNonstandard);
                }else if(targetObj.getSmsType()==SmsType.International){
                    targetObj.setBaseUrl("https://intapi.253.com/send/sms");
                    Map<String, String> templateJson = new LinkedHashMap<>();
                    templateJson.put("account", "{0}");
                    templateJson.put("mobile", "{1}");
                    templateJson.put("msg", "{2}");
                    templateJson.put("senderId", "");
                    templateJson.put("uid", "");
                    templateJson.put("tdFlag", "");
                    SmsNonstandard smsNonstandard = new SmsNonstandard();
                    smsNonstandard.setSmsInterfaceType(SMSInterfaceType.HTTP_POST);
                    smsNonstandard.setSmsNonstandardArgs(Arrays.asList( "帐号",
                            "手机号",
                            "短信内容").stream().map(item -> {
                        return new SmsNonstandardArg(item);
                    }).collect(Collectors.toList()));
                    smsNonstandard.setWebServiceTemplate(JSON.toJSONString(templateJson));
                    smsNonstandard.setContentType("application/json");
                    smsNonstandard.setResultPath("json|code");
                    smsNonstandard.setTrueResult("0");
                    smsNonstandard.setExceptionPath("json|message");
                    smsNonstandard.setSmsContentTemplate("【{sign}】{0}".replace("{sign}", request.getSign()));
                    targetObj.setSmsNonstandard(smsNonstandard);
                }

            }
        });
    }

    /**
     * 漫道
     * @param request
     * @return
     * @throws NoSuchAlgorithmException
     */
    public SmsSetting createManDaoTemplate(UpdateShortcutSmsSettingRequest request) throws NoSuchAlgorithmException {
        var md5 = Md5Helper.StrToMd5AllToUpper(StringUtil.TrimEnd(request.getUserId()," ") + StringUtil.TrimEnd(request.getPassword()," "));
        return ModelConverterUtil.toVo(request,SmsSetting.class,(source, target)->{
            if(target!=null&&source!=null){
                var targetObj=(SmsSetting)target;
                var sourceObj=(UpdateShortcutSmsSettingRequest)source;
                targetObj.setBaseUrl("http://sdk.entinfo.cn:8061/mdsmssend.ashx?sn={0}&pwd={md5}&mobile={1}&content={2}&ext=&stime=&rrid=&msgfmt".replace("{md5}", md5));
                targetObj.setSmsType(CommonEnum.getEnum(sourceObj.getSmsType(), SmsType.class));
                targetObj.setSmsSendType(CommonEnum.getEnum(sourceObj.getSmsSendType(), SmsSendTypeEnum.class));
                targetObj.setOwner(CommonEnum.getEnum(sourceObj.getOwner(),Owner.class));
                SmsNonstandard smsNonstandard = new SmsNonstandard();
                smsNonstandard.setSmsContentTemplate( "{0}【{sign}】".replace("{sign}", request.getSign()));
                smsNonstandard.setWebServiceTemplate("");
                smsNonstandard.setSmsInterfaceType(SMSInterfaceType.HTTP_GET);
                if (targetObj.getSmsSendType() == SmsSendTypeEnum.MARKETING_SMS)
                {
                    smsNonstandard.setMobileSpit(",") ;
                    smsNonstandard.setMaxMobiles(1000);
                }
                smsNonstandard.setSmsNonstandardArgs(Arrays.asList("帐号",
                        "手机号",
                        "短信内容").stream().map(item -> {
                    return new SmsNonstandardArg(item);
                }).collect(Collectors.toList()));
                List<SmsNonstandardArg> smsNonstandardArgs = new ArrayList<>();
                smsNonstandardArgs.add(new SmsNonstandardArg("-2", "帐号/密码不正确"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-4", "余额不足支持本次发送,余额不足"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-5", "数据格式错误"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-6", "参数有误"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-7", "权限受限"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-8", "流量控制错误"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-9", "扩展码权限错误"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-10", "内容长度长"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-11", "内部数据库错误"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-12", "序列号状态错误"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-14", "服务器写文件失败"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-17", "没有权限"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-19", "禁止同时使用多个接口地址"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-20", "相同手机号，相同内容重复提交"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-22", "Ip鉴权失败"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-23", "缓存无此序列号信息"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-601", "序列号为空，参数错误"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-602", "序列号格式错误，参数错误"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-603", "密码为空，参数错误"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-604", "手机号码为空，参数错误"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-605", "内容为空，参数错误"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-606", "ext长度大于9，参数错误"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-607", "参数错误 扩展码非数字"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-608", "参数错误 定时时间非日期格式"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-609", "rrid长度大于18,参数错误"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-610", "参数错误 rrid非数字"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-611", "参数错误 内容编码不符合规范"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-623", "手机个数与内容个数不匹配"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-624", "扩展个数与手机个数数"));
                smsNonstandardArgs.add(new SmsNonstandardArg("-644", "Rrid个数与手机号个数不一致"));
                smsNonstandard.setWsExceptions(smsNonstandardArgs);
                targetObj.setSmsNonstandard(smsNonstandard);
            }
        });
    }

    public SmsSetting createYouXinTongTemplate(UpdateShortcutSmsSettingRequest request) throws NoSuchAlgorithmException {
        var md5 = Md5Helper.StrToMd5AllToLower(StringUtil.TrimEnd(request.getPassword(), " "));
        var entity = ModelConverterUtil.toVo(request, SmsSetting.class, (source, target) -> {
            if (target != null && source != null) {
                var targetObj = (SmsSetting) target;
                var sourceObj = (UpdateShortcutSmsSettingRequest) source;
                targetObj.setSmsType(CommonEnum.getEnum(sourceObj.getSmsType(), SmsType.class));
                targetObj.setSmsSendType(CommonEnum.getEnum(sourceObj.getSmsSendType(), SmsSendTypeEnum.class));
                targetObj.setOwner(CommonEnum.getEnum(sourceObj.getOwner(), Owner.class));
                SmsNonstandard smsNonstandard = new SmsNonstandard();
                smsNonstandard.setSmsInterfaceType(SMSInterfaceType.HTTP_POST);
                if (targetObj.getSmsType() == SmsType.International) {
                    targetObj.setBaseUrl("http://ap.lxt.umfintech.com:8099/umpp/mt");

                    var sign = "";
                    if (StringUtils.isEmpty(request.getSign())) {
                        sign = "";
                    } else {
                        sign = "【" + sign + "】";
                    }
                    smsNonstandard.setSmsContentTemplate("{0}" + sign);
                    smsNonstandard.setTrueResultContain("\"rspcod\":0");
                    smsNonstandard.setExceptionPath("");
                    smsNonstandard.setContentType("application/json");
                    smsNonstandard.setWebServiceTemplate("{\"authCode\":\"{1}\",\"content\":\"{3}\",\"mobiles\":[\"{2}\"],\"reqId\":\"{4}\",\"serviceId\":\"\",\"spId\":\"{0}\",\"srcId\":\"\"}");
                    smsNonstandard.setWsExceptionType("Contain");
                    List<SmsNonstandardArg> wsExceptions = new ArrayList<>();
                    wsExceptions.add(new SmsNonstandardArg("401-3", "用户名密码错误"));
                    wsExceptions.add(new SmsNonstandardArg("401-7", "非法接入IP"));
                    wsExceptions.add(new SmsNonstandardArg("401-12", "消息过长"));
                    wsExceptions.add(new SmsNonstandardArg("401-15", "手机号码个数超限"));
                    wsExceptions.add(new SmsNonstandardArg("401-16", "非法短信内容、短信内容为空"));
                    wsExceptions.add(new SmsNonstandardArg("401-17", "非法请求流水、请求流水为空"));
                    smsNonstandard.setWsExceptions(wsExceptions);
                    if (targetObj.getSmsSendType() == SmsSendTypeEnum.MARKETING_SMS) {
                        smsNonstandard.setMobileSpit("\",\"");
                        smsNonstandard.setMaxMobiles(10);
                    }
                    smsNonstandard.setSmsNonstandardArgs(Arrays.asList("帐号",
                            "密码",
                            "手机号",
                            "短信内容",
                            "时间戳(MMddHHmmss)").stream().map(item -> {
                        return new SmsNonstandardArg(item);
                    }).collect(Collectors.toList()));
                    targetObj.setSmsNonstandard(smsNonstandard);
                } else {
                    targetObj.setBaseUrl("http://new.yxuntong.com/nemmpdata/sms/Submit?v=2.0&type=json");
                    smsNonstandard.setSmsContentTemplate("{0}");
                    smsNonstandard.setExceptionPath("json|desc");
                    smsNonstandard.setResultPath("json|result");
                    smsNonstandard.setTrueResult("0");
                    smsNonstandard.setContentType("application/json;charset=utf-8");
                    smsNonstandard.setWebServiceTemplate("{\"account\":\"{0}\",\"password\":\"{md5}\",\"phones\":\"{1}\",\"content\":\"{2}\",\"sign\":\"【{sign}】\",\"subcode\":\"\",\"sendtime\":\"\"}"
                            .replace("{md5}", md5)
                            .replace("{sign}", request.getSign()));
                    if (targetObj.getSmsSendType() == SmsSendTypeEnum.MARKETING_SMS) {
                        smsNonstandard.setMobileSpit(",");
                        smsNonstandard.setMaxMobiles(1000);
                    }
                    smsNonstandard.setSmsNonstandardArgs(Arrays.asList("帐号",
                            "手机号",
                            "短信内容").stream().map(item -> {
                        return new SmsNonstandardArg(item);
                    }).collect(Collectors.toList()));
                    targetObj.setSmsNonstandard(smsNonstandard);
                }
            }
        });
        return entity;
    }

    /**
     * 玖伍二七
     * @param request
     * @return
     */
    public static SmsSetting createJiuWuErQiTemplate(UpdateShortcutSmsSettingRequest request)
    {
        var entity=ModelConverterUtil.toVo(request,SmsSetting.class,(source, target)->{
            if(target!=null&&source!=null){
                var targetObj=(SmsSetting)target;
                var sourceObj=(UpdateShortcutSmsSettingRequest)source;
                targetObj.setBaseUrl("http://120.76.228.10:8088/sms.aspx");
                targetObj.setSmsType(CommonEnum.getEnum(sourceObj.getSmsType(), SmsType.class));
                targetObj.setSmsSendType(CommonEnum.getEnum(sourceObj.getSmsSendType(), SmsSendTypeEnum.class));
                targetObj.setOwner(CommonEnum.getEnum(sourceObj.getOwner(),Owner.class));
                SmsNonstandard smsNonstandard = new SmsNonstandard();
                smsNonstandard.setSmsInterfaceType(SMSInterfaceType.HTTP_POST);
                smsNonstandard.setSmsContentTemplate("【{sign}】{0}".replace("{sign}", request.getSign()));
                smsNonstandard.setResultPath("returnstatus");
                smsNonstandard.setWebServiceTemplate("action=send&userid={0}&account={1}&password={2}&mobile={3}&content={4}&sendTime=&extno=");
                if (targetObj.getSmsSendType() == SmsSendTypeEnum.MARKETING_SMS)
                {
                    smsNonstandard.setMobileSpit(",") ;
                    smsNonstandard.setMaxMobiles(1000);
                }
                smsNonstandard.setSmsNonstandardArgs(Arrays.asList( "企业ID",
                        "帐号",
                        "密码",
                        "手机号",
                        "短信内容").stream().map(item -> {
                    return new SmsNonstandardArg(item);
                }).collect(Collectors.toList()));
                List<SmsNonstandardArg> wsExceptions = new ArrayList<>();
                wsExceptions.add(new SmsNonstandardArg("Faild", "发送失败"));
                smsNonstandard.setWsExceptions(wsExceptions);
                targetObj.setSmsNonstandard(smsNonstandard);
            }
        });
        return entity;
    }
    //endregion

    //region  批量刷数据
    public  SmsSetting brushingData(@RequestBody BrushingDataRequest request){
        Map<String, Object> according = new LinkedHashMap<>();
        Map<String, Object> updateMap= new LinkedHashMap<>();
        for (Map.Entry<String, Object> entry : request.getQuery().entrySet()) {
            according.put(entry.getKey(),entry.getValue());
        }
        for (Map.Entry<String, Object> entry : request.getUpdate().entrySet()) {
            if((entry.getKey().equals("CreateTime")||entry.getKey().equals("UpdateTime"))&&entry.getValue()!=null){
                updateMap.put(entry.getKey(), LocalDateTime.parse(String.valueOf(entry.getValue()),  DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            }else{
                updateMap.put(entry.getKey(),entry.getValue());
            }

        }
        return smsSettingRepo.findOneAndUpdate(according,updateMap,request.isHasUpsert());
    }
    //endregion

    //region 清理redis
    public  void  removeRedis(SmsSetting smsSetting){
        try {
            //获取redis的key
            List<String> redisKeys=new ArrayList<>();
            redisKeys.add(SmsRedisKeyUtils.GetKey(smsSetting.getMallId(),
                    smsSetting.getSmsSendType().getCode(), smsSetting.getSmsType().getCode(),
                    smsSetting.getMmsType()==null?-1:smsSetting.getMmsType().getCode()));
            if(smsSetting.getSmsSendType()== SmsSendTypeEnum.MARKETING_SMS){
                redisKeys.add(SmsRedisKeyUtils.GetKey(smsSetting.getMallId(),
                        SmsSendTypeEnum.SINGLE_MARKETING_SMS.getCode(), smsSetting.getSmsType().getCode(),
                        smsSetting.getMmsType()==null?-1:smsSetting.getMmsType().getCode()));
            }
            redisKeys.add(SmsRedisKeyUtils.GetNoticeKey(smsSetting.getMallId(),
                    smsSetting.getSmsSendType().getCode(), smsSetting.getUserId()));
            redisKeys.add(SmsRedisKeyUtils.GetNoticeKey(smsSetting.getMallId(),
                    smsSetting.getSmsSendType().getCode(), smsSetting.getId()));
            for (var key: redisKeys) {
                redisClient.remove(key);
            }
        }  catch (Exception ex){

        }

    }
    //endregion
}
