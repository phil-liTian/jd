package com.jd.mallcoo.custom.core.service.custom;


import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.custom.common.enums.xhj.UnbindMemberSource;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQMallCardChangeStatusRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQMallCardLogOffRequest;
import com.jd.mallcoo.custom.contract.base.mq.UserMobileChangeRequest;
import com.jd.mallcoo.custom.contract.dto.xhj.*;
import com.jd.mallcoo.custom.contract.request.xhj.*;
import com.jd.mallcoo.custom.core.client.bi.BIOpenService;
import com.jd.mallcoo.custom.core.client.bi.dto.UserTagsRequest;
import com.jd.mallcoo.custom.core.client.custom.CustomExtConfigClient;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xhj.BindThePointMemberRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xhj.ExchangeThePointConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xhj.ExchangeThePointRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xhj.ScrollMessageConfigRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.ExchangeThePointConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.ExchangeThePointRecord;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuple3;
import reactor.util.function.Tuples;

import javax.crypto.BadPaddingException;
import javax.crypto.Cipher;
import javax.crypto.IllegalBlockSizeException;
import javax.crypto.NoSuchPaddingException;
import javax.crypto.spec.SecretKeySpec;
import java.nio.charset.StandardCharsets;
import java.security.InvalidKeyException;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.time.temporal.TemporalAdjusters;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class XHJService extends ServiceBase {
    @Autowired
    private ScrollMessageConfigRepository scrollMessageConfigRepository;

    @Autowired
    private UserService userService;

    @Autowired
    private CustomExtConfigClient customExtConfigClient;

    @Autowired
    private ThirdApi thirdApi;

    /**
     * 获取组件配置
     * @param request
     * @return
     */
    public BizResult<ScrollMessageConfigDto> getScrollMessageConfig(BaseMallIDRequest request) {
        var config = scrollMessageConfigRepository.getConfigByMallId(request.getMallID());
        if (config == null) {
            return new BizResult();
        } else {
            return new BizResult(ModelConverterUtil.toVo(config, ScrollMessageConfigDto.class));
        }
    }

    //region 获取清零积分

    /**
     * 获取清零积分
     * @param request
     * @return
     */
     public BizResult<UsableBonusDto>  getUsableBonus(BaseMallIDRequest request) {
         var extConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(request.getMallID(), "XHJ_ClearTime"));
         if (extConfig.getCode() != 1 || extConfig.getData() == null || StringUtils.isEmpty(extConfig.getData().getConfigValue())) {
             return new BizResult<>(0, "未查询到清零积分配置");
         }
         String[] dateList = extConfig.getData().getConfigValue().split(",");
         List<LocalDateTime> dateTimeList = new ArrayList<>();
         var now = LocalDateTime.now();
         for (String dateItem : dateList) {
             var dateTimes = dateItem.split("-");
             if (dateTimes.length == 2) {
                 try {
                     dateTimeList.add(LocalDateTime.of(now.getYear(), Integer.parseInt(dateTimes[0]), Integer.parseInt(dateTimes[1]), 0, 0, 0));
                 } catch (Exception ex) {
                   var str=ex.getMessage();
                 }
             }
         }
         if (CollectionUtils.isEmpty(dateTimeList)) {
             return new BizResult<>(0, "清零积分配置错误");
         }
         dateTimeList = dateTimeList.stream().sorted().collect(Collectors.toList());
         var index=-1;
         for (var i = 0; i < dateTimeList.size(); i++) {
           if(now.isBefore(dateTimeList.get(i))){
               index=i;
               break;
           }
         }
         var result=new UsableBonusDto();
         LocalDateTime clearTime=null;
         if(index>=0){
             clearTime=dateTimeList.get(index);
         }else{
             clearTime=LocalDateTime.of(now.getYear()+1,dateTimeList.get(0).getMonth(),dateTimeList.get(0).getDayOfMonth(),0,0,0);
         }
         result.setBonus(userService.getUsableBonus(request.getMallID(), LoginUtil.getUserId(),clearTime,0));
         result.setClearTime(clearTime);
         return new BizResult<>(result);
     }

    //endregion

    //region 兑换第三方积分
    @Autowired
    private BindThePointMemberRepository bindThePointMemberRepository;

    @Autowired
    private ExchangeThePointConfigRepository exchangeThePointConfigRepository;

    @Autowired
    private ExchangeThePointRecordRepository exchangeThePointRecordRepository;

    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private BIOpenService biOpenService;

    @Autowired
    private MessageCenterClient messageCenterClient;

    /**
     * 获取配置
     * @return
     */
    public Map<String,String> getThePointConfig(String mallId){
        var extConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(10000l, "XHJ_ThePointExchange"));
        if (extConfig.getCode() != 1 || extConfig.getData() == null || StringUtils.isEmpty(extConfig.getData().getConfigValue())) {
           throw new BizException(0,"未查询到活动配置");
        }
        ObjectMapper objectMapper = new ObjectMapper();
        try {
            // 转换为List<Map<String, String>>
            List<Map<String, String>> list = objectMapper.readValue(extConfig.getData().getConfigValue(), new TypeReference<List<Map<String, String>>>() {});
            // 遍历列表，查找MallID为10232的那条数据
            for (Map<String, String> map : list) {
                if (mallId.equals(map.get("MallID"))) {
                   return  map;
                }
            }
        } catch (Exception e) {
            e.printStackTrace();
        }
        throw new BizException(0,"未查询到活动配置");
    }
    /**
     * 获取Ticket
     * @param request
     * @return
     * @throws NoSuchPaddingException
     * @throws NoSuchAlgorithmException
     * @throws InvalidKeyException
     * @throws IllegalBlockSizeException
     * @throws BadPaddingException
     */
    public BizResult<TicketDto> getTicket(BaseMallIDRequest request) throws Exception {
        var extConfig = getThePointConfig(String.valueOf(request.getMallID()));
        var card=getCurrUserCard(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        var user =getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        byte[] key =extConfig.get("ApiSecret").getBytes(StandardCharsets.UTF_8);
        SecretKeySpec secretKey = new SecretKeySpec(key, "AES");
        Cipher cipher = Cipher.getInstance("AES/ECB/PKCS5Padding");
        long timestampInSeconds = System.currentTimeMillis() / 1000;
        var phoneArray = card.getMobile().split("-");
        var phonePrefix = phoneArray.length > 1 ? phoneArray[0] : "86";
        var phone = phoneArray.length > 1 ? phoneArray[1] : phoneArray[0];
        // 构造 JSON 字符串
        Map<String, Object> map = new HashMap<>();
        map.put("phone", phone);
        map.put("phone_prefix", phonePrefix);
        map.put("timestamp", timestampInSeconds);
        map.put("channel","WECHAT");
        if(!StringUtils.isEmpty(user.getEmail())){
            map.put("email",user.getEmail());
        }
        if(user.getBirthday()!=null){
            map.put("birthMonth",user.getBirthday().getMonthValue());
        }
        if(user.getAge_New()>0){
            map.put("age",user.getAge_New());
        }
        if(!StringUtils.isEmpty(user.getUserName())){
            map.put("firstNameLang2",user.getUserName());
        }
        if(user.Gender_New==1){//男
            map.put("title","1");
        }else if(user.Gender_New==2){//女
            map.put("title","2");
        }
        if(!StringUtils.isEmpty(user.ProvincialAreas)){
            try {
                // 创建 ObjectMapper 实例
                ObjectMapper objectMapper = new ObjectMapper();
                Map<String, String> provincialAreasMap = objectMapper.readValue(user.ProvincialAreas, Map.class);
                if(provincialAreasMap.containsKey("DistrictsID")&&ThePointDistrict.DistrictList.containsKey(String.valueOf(provincialAreasMap.get("DistrictsID")))){
                    var valueStr=ThePointDistrict.DistrictList.get(String.valueOf(provincialAreasMap.get("DistrictsID")));
                    var valueArray=valueStr.split(",");
                    map.put("country",valueArray[0]);
                    map.put("city",valueArray[1]);
                    map.put("district",valueArray[2]);
                    map.put("subDistrict",valueArray[3]);
                }else if(provincialAreasMap.containsKey("CityID")&&ThePointDistrict.DistrictList.containsKey(String.valueOf(provincialAreasMap.get("CityID")))){
                    var valueStr=ThePointDistrict.DistrictList.get(String.valueOf(provincialAreasMap.get("CityID")));
                    var valueArray=valueStr.split(",");
                    map.put("country",valueArray[0]);
                    map.put("city",valueArray[1]);
                    map.put("district",valueArray[2]);
                    map.put("subDistrict",valueArray[3]);
                }
                else if(provincialAreasMap.containsKey("ProvinceID")&&ThePointDistrict.DistrictList.containsKey(String.valueOf(provincialAreasMap.get("ProvinceID")))){
                    var valueStr=ThePointDistrict.DistrictList.get(String.valueOf(provincialAreasMap.get("ProvinceID")));
                    var valueArray=valueStr.split(",");
                    map.put("country",valueArray[0]);
                    map.put("city",valueArray[1]);
                    map.put("district",valueArray[2]);
                    map.put("subDistrict",valueArray[3]);
                }
            }catch (Exception ex){}
        }
        cipher.init(Cipher.ENCRYPT_MODE, secretKey);
        // 加密
        byte[] ciphertext1 = cipher.doFinal(JsonUtil.obj2String(map).getBytes(StandardCharsets.UTF_8));
        String ciphertextBase641 = Base64.getEncoder().encodeToString(ciphertext1);
        TicketDto ticketDto=new TicketDto();
        ticketDto.setAdditionalInfo(base64ToBase64Url(ciphertextBase641));
        ticketDto.setPartnerId(extConfig.get("PartnerId"));
        //region signToken
        String sha256Hash = sha256(JsonUtil.obj2String(map));
        ticketDto.setSignToken(base64ToBase64Url(Base64.getEncoder().encodeToString(cipher.doFinal(sha256Hash.getBytes(StandardCharsets.UTF_8)))));
        //endregion
        return new BizResult<>(ticketDto);
    }

    /**
     * 计算字符串的SHA256哈希值
     */
    public static String sha256(String input) throws Exception {
        MessageDigest digest = MessageDigest.getInstance("SHA-256");
        byte[] hashBytes = digest.digest(input.getBytes(StandardCharsets.UTF_8));
        return bytesToHex(hashBytes);
    }

    /**
     * 字节数组转十六进制字符串
     */
    public static String bytesToHex(byte[] bytes) {
        StringBuilder sb = new StringBuilder();
        for (byte b : bytes) {
            sb.append(String.format("%02x", b));
        }
        return sb.toString();
    }
    /**
     * base64字符串转化为Base64Url字符串
     * @param base64String
     * @return
     */
    public static String base64ToBase64Url(String base64String) {
        // 替换特殊字符
        String base64UrlString = base64String.replace('+', '-').replace('/', '_');

        // 去掉尾部的 '=' 填充字符
        while (base64UrlString.endsWith("=")) {
            base64UrlString = base64UrlString.substring(0, base64UrlString.length() - 1);
        }

        return base64UrlString;
    }

    /**
     * 绑定用户
     * @param request
     * @return
     */
    public BizResult bindMember(BindMemberRequest request){
        //region 判断是否绑定thePoint会员
        var thePointMember = bindThePointMemberRepository.getBindThePointMember(request.getMallID(), LoginUtil.getUserId());
        if (thePointMember != null) {
            return new BizResult(0, "已绑定The Point会员");
        }
        //endregion
        var extConfig = getThePointConfig(String.valueOf(request.getMallID()));
        var card=getCurrUserCard(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        var res=thirdApi.AnyMallCard(new AnyRequest(){
            {
                setMallID(request.getMallID());
                setMethod("BindMember");
                setArgs(Arrays.asList(extConfig.get("PartnerId"),extConfig.get("AppKey"),extConfig.get("ApiSecret"),request.getAuthCode(),request.getRedirectUri(),card.getMobile()));
            }
        });
        if(res.getCode()==1){
            bindThePointMemberRepository.bindMember(request.getMallID(),card.getUID(),card.getMobile() );
        }
        return  new BizResult(res.getCode(),res.getMessage());
    }

    /**
     * 绑定用户
     * @param request
     * @return
     */
    public BizResult unBindMember(BaseMallIDRequest request){
        //region 判断是否绑定thePoint会员
        var thePointMember = bindThePointMemberRepository.getBindThePointMember(request.getMallID(), LoginUtil.getUserId());
        if (thePointMember == null) {
            return new BizResult(0, "未绑定The Point会员");
        }
        //endregion
        var extConfig = getThePointConfig(String.valueOf(request.getMallID()));
        var card=getCurrUserCard(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        var res=thirdApi.AnyMallCard(new AnyRequest(){
            {
                setMallID(request.getMallID());
                setMethod("UnBindMember");
                setArgs(Arrays.asList(extConfig.get("PartnerId"),extConfig.get("AppKey"),extConfig.get("ApiSecret"),card.getMobile(), String.valueOf(System.currentTimeMillis())));
            }
        });
        if(res.getCode()==1){
            bindThePointMemberRepository.unBindMember(request.getMallID(),card.getUID(),card.getMobile(), UnbindMemberSource.user);
        }
        return  new BizResult(res.getCode(),res.getMessage(),res.getData());
    }

    /**
     * 兑换
     * @param request
     * @return
     */
    public BizResult exchangeThePoint(ExchangeThePointRequest request)
    {
        //region 判断该商场是否支持这个功能
        var extConfig = getThePointConfig(String.valueOf(request.getMallID()));
        var config = exchangeThePointConfigRepository.getConfig(request.getMallID());
        if (config.getStartTime().isAfter(LocalDateTime.now())) {
            return new BizResult(0, "活动未开始");
        }
        if (config.getEndTime().isBefore(LocalDateTime.now())) {
            return new BizResult(0, "活动已结束");
        }
        //endregion
        //region 判断是否绑定thePoint会员
        var thePointMember = bindThePointMemberRepository.getBindThePointMember(request.getMallID(), LoginUtil.getUserId());
        if (thePointMember == null) {
            return new BizResult(0, "未绑定The Point会员");
        }
        //endregion
        //region 获取会员,判断积分是否冲突
        var card=getCurrUserCard(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        if(card.getBonus()<request.getBonus()){
            return new BizResult(0,"积分不足");
        }
        //endregion
        //region 获取用户
        var user=getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        //endregion
        //region 判断是否含有BI标签不让兑换
        if(StringUtils.isNotEmpty(config.getExcludeBiTag())){
             var userRes=biOpenService.GetUserTags(new UserTagsRequest(){
                 {
                    setMallID(request.getMallID());
                    setUid(LoginUtil.getUserId());
                 }
             });
             if(userRes.getStatus()==1&&!CollectionUtils.isEmpty(userRes.getTags())){
                 if(userRes.getTags().stream().anyMatch(x-> MessageFormat.format("{0}-{1}",StringUtils.isNotEmpty(x.getTag_group())?x.getTag_group():"",x.getTag_name()).equals(config.getExcludeBiTag()))){
                     return new BizResult(0,"兑换失败，您不符合兑换条件\\n可联系客服咨询");
                 }
             }
        }
        //endregion
        //region 单次兑换是否达上限
        var checkSingleExchangeLimitRes=checkSingleExchangeLimit(config,request);
        if(!checkSingleExchangeLimitRes.getT1()){
            return new BizResult(0, checkSingleExchangeLimitRes.getT2());
        }
        request.setThePoint(checkSingleExchangeLimitRes.getT3());
        //endregion
        //region 验证是否达上限
        var checkExchangeLimitRes=checkExchangeLimit(config, request);
        if(!checkExchangeLimitRes.getT1()) {
            return new BizResult(0, checkExchangeLimitRes.getT2());
        }
        //endregion
        ExchangeThePointRecord record=new ExchangeThePointRecord();
        record.setCardNo(card.getCardNo());
        record.setMallid(request.getMallID());
        record.setUserId(LoginUtil.getUserId());
        record.setMobile(card.getMobile());
        record.setBonus(request.getBonus());
        record.setThePoint(request.getThePoint());
        record.setStatus(0);
        record.setCreateTime(LocalDateTime.now());
        record.setIsDel(false);
        record.setNickName(user.getNickName());
        record.setUserName(card.getUserName());
        record.setOrderNo(autoIncrementedStringRepository.getNextCode("TP", request.getMallID(),
                ExchangeThePointRecord.class.getName(),
                "OrderNo", "00000000"));
        record.setLogs(new ArrayList<>(){
            {
                add(new ConciseOperateLog(card.getUID(),card.getUserName(),LocalDateTime.now(),"初始化订单"));
            }
        });
        exchangeThePointRecordRepository.saveEntity(record);
        if(record.getId()<=0){
            return new BizResult(0,"系统异常");
        }
        //region 扣减积分
        try {
            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(-record.getBonus());
            bonusPost.setBonusAction(1007);
            bonusPost.setBonusTime(LocalDateTime.now());
            bonusPost.setCreatorID(record.getUserId());
            bonusPost.setMallID(record.getMallid());
            bonusPost.setReason("The Point积分兑换");
            bonusPost.setUserID(record.getUserId());
            bonusPost.setCost(0);
            bonusPost.setPwd("");
            bonusPost.setRefID(String.format("%d_%d_%s", record.getMallid(), record.getId(), record.getOrderNo()));
            var modifyVipBonusRes= clientUser.ModifyVipBonus(bonusPost) ;
            exchangeThePointRecordRepository.updateStatus(
                    record.getId(),
                    modifyVipBonusRes.getCode()!=1?1:null,
                    modifyVipBonusRes.getMessage(),
                    new ConciseOperateLog(card.getUID(),card.getUserName(),LocalDateTime.now(),
                    "扣减积分："+modifyVipBonusRes.getMessage()));
            if(modifyVipBonusRes.getCode()!=1){
               return new BizResult<>(0,modifyVipBonusRes.getMessage());
            }
        }catch (Exception ex){
            exchangeThePointRecordRepository.updateStatus(
                    record.getId(),
                    1,
                    "扣减积分异常",
                    new ConciseOperateLog(card.getUID(),card.getUserName(),LocalDateTime.now(),
                            "扣减积分异常："+ex.getMessage()));
            return new BizResult<>(0,"扣减积分异常");
        }
        //endregion
        //region 新增第三方thePoint积分
        try {
            var res=thirdApi.AnyMallCard(new AnyRequest(){
                {
                    setMallID(request.getMallID());
                    setMethod("AddPoint");
                    setArgs(Arrays.asList(
                            extConfig.get("PartnerId"),extConfig.get("AppKey"),extConfig.get("ApiSecret"),
                            card.getMobile(),
                            String.valueOf(System.currentTimeMillis()),
                            String.valueOf(record.getThePoint()),
                            record.getOrderNo(),
                            extConfig.get("CampaignId"),
                            "积分兑换"
                    ));
                }
            });
            exchangeThePointRecordRepository.updateStatus(
                    record.getId(),
                    res.getCode()!=1?1:2,
                    res.getMessage(),
                    new ConciseOperateLog(card.getUID(),card.getUserName(),LocalDateTime.now(),
                            "增加the point积分："+res.getMessage()));
            //region 失败回滚积分
            if(res.getCode()!=1){//回滚积分
                try {
                    BonusPostRequest bonusPost = new BonusPostRequest();
                    bonusPost.setBonus(record.getBonus());
                    bonusPost.setBonusAction(1007);
                    bonusPost.setBonusTime(LocalDateTime.now());
                    bonusPost.setCreatorID(record.getUserId());
                    bonusPost.setMallID(record.getMallid());
                    bonusPost.setReason("The Point积分兑换回滚");
                    bonusPost.setUserID(record.getUserId());
                    bonusPost.setCost(0);
                    bonusPost.setPwd("");
                    bonusPost.setRefID(String.format("%d_%d_%s_Revoke", record.getMallid(), record.getId(),record.getOrderNo()));
                    var revokeResult= clientUser.ModifyVipBonus(bonusPost) ;
                    //ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest = new ModifyVipBonusRevokeRequest();
                    //modifyVipBonusRevokeRequest.setMallID(record.getMallid());
                    //modifyVipBonusRevokeRequest.setUserID(record.getUserId());
                    //modifyVipBonusRevokeRequest.setBonusAction(1007);
                    //modifyVipBonusRevokeRequest.setBonus(record.getBonus());
                    //modifyVipBonusRevokeRequest.setRollBackRefID(String.format("%d_%d_%s_Revoke", record.getMallid(), record.getId(),record.getOrderNo()));
                    //modifyVipBonusRevokeRequest.setRefID(String.format("%d_%d_%s", record.getMallid(), record.getId(),record.getOrderNo()));
                    //var revokeResult = clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                    exchangeThePointRecordRepository.updateStatus(
                            record.getId(),
                            null,
                            "",
                            new ConciseOperateLog(card.getUID(),card.getUserName(),LocalDateTime.now(),
                                    "回滚积分："+revokeResult.getMessage()));
                }catch (Exception ex){
                    exchangeThePointRecordRepository.updateStatus(
                            record.getId(),
                            null,
                            "",
                            new ConciseOperateLog(card.getUID(),card.getUserName(),LocalDateTime.now(),
                                    "回滚积分异常："+ex.getMessage()));
                }
                return new BizResult(res.getCode(),res.getMessage());
            }else{
                bindThePointMemberRepository.updateThePoint(thePointMember.getId(),record.getThePoint(),record.getBonus());
                exchangeThePointRecordRepository.updateStatus(
                        record.getId(),
                        null,
                        "",
                        new ConciseOperateLog(card.getUID(),card.getUserName(),LocalDateTime.now(),
                                "更新累计积分"));
                //region 发送通知
                asyncService.asyncDo(()->{
                    try {
                        var sendRequest = new SendMessageRequest();
                        sendRequest.Module = "custombusiness";
                        sendRequest.Event = "ThePointsExchange";//排队中，进度通知
                        Map<String, String> parameters = new HashMap<>();
                        parameters.put("CardNo", record.getCardNo());
                        parameters.put("Mobile", record.getMobile());
                        parameters.put("NickName", record.getNickName());
                        parameters.put("UserName",record.getUserName());//还需等待xx 号
                        parameters.put("ExchangeTime", DateTimeUtil.getLocalDateTimeToStr(record.getCreateTime(),"yyyy-MM-dd HH:mm:ss"));
                        parameters.put("Bonus", String.valueOf(record.getBonus()));
                        parameters.put("ThePoint", String.valueOf(record.getThePoint()));
                        sendRequest.Parameters = parameters;
                        sendRequest.MallId = record.getMallid();
                        var userAuth = new UserAuth();
                        userAuth.UserId = record.getUserId();
                        userAuth.Mobile = record.getMobile();
                        userAuth.UserType = 0;
                        sendRequest.UserAuth = userAuth;
                        var sendRes=messageCenterClient.sendMessage(sendRequest);
                        exchangeThePointRecordRepository.updateStatus(
                                record.getId(),
                                null,
                                "",
                                new ConciseOperateLog(card.getUID(),card.getUserName(),LocalDateTime.now(),
                                        "发送消息："+"【"+sendRes.getCode()+"】"+sendRes.getMessage()));
                    }catch (Exception ex){
                        exchangeThePointRecordRepository.updateStatus(
                                record.getId(),
                                null,
                                "",
                                new ConciseOperateLog(card.getUID(),card.getUserName(),LocalDateTime.now(),
                                        "发送消息异常："+ex.getMessage()));
                    }

                });
                //endregion
            }
            //endregion
        }catch (Exception ex){
            exchangeThePointRecordRepository.updateStatus(
                    record.getId(),
                    1,
                    "增加the point积分异常",
                    new ConciseOperateLog(card.getUID(),card.getUserName(),LocalDateTime.now(),
                            "增加the point积分异常："+ex.getMessage()));
        }
        //endregion
        return new BizResult();
    }

    /**
     * 获取兑换配置
     * @param request
     * @return
     */
    public BizResult<ExchangeConfigDto> getExchangeConfig(BaseMallIDRequest request) {
        var config = exchangeThePointConfigRepository.getConfig(request.getMallID());
        if (config.getStartTime().isAfter(LocalDateTime.now())) {
            return new BizResult(0, "活动未开始");
        }
        if (config.getEndTime().isBefore(LocalDateTime.now())) {
            return new BizResult(0, "活动已结束");
        }
        ExchangeConfigDto result=ModelConverterUtil.toVo(config,ExchangeConfigDto.class);
        result.setHasBind(bindThePointMemberRepository.existsByMobile(request.getMallID(),LoginUtil.getUserId()));
        result.setHasLimit(!(checkExchangeLimit(config,new ExchangeThePointRequest(){
            {
                setMallID(request.getMallID());
                setBonus(0l);
            }
        }).getT1()));
        return new BizResult<>(result);
    }

    /**
     *获取兑换记录
     * @return
     */
    public  BizResult<ExchangeRecordDto> getExchangeRecord(ExchangeRecordRequest request) {
        var where = Criteria.where("MallID").is(request.getMallID())
                .and("UserId").is(LoginUtil.getUserId())
                .and("Status").is(2);
        if (request.getLastId() <= 0) {
            where = where.and(DBConsts.ID).gt(request.getLastId());
        } else {
            where = where.and(DBConsts.ID).lt(request.getLastId());
        }
        Query query = new Query(where);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        query.limit(request.getPageSize());
        var exchangeRecords = exchangeThePointRecordRepository.query(query);
        ExchangeRecordDto result = new ExchangeRecordDto();
        result.setRecords(ModelConverterUtil.toVos(exchangeRecords, ExchangeRecordInfoDto.class));
        //region 获取兑换积分
        var thePointMember = bindThePointMemberRepository.getBindThePointMember(request.getMallID(), LoginUtil.getUserId());
        if (thePointMember != null) {
            result.setThePoint(thePointMember.getThePoint());
        }
        //endregion
        return new BizResult<>(result);
    }
    //region 验证是否可兑换
    /**
     * 验证兑换上限
     * @param request
     * @return
     */
    public Tuple2<Boolean,String> checkExchangeLimit(ExchangeThePointConfig exchangeThePointConfig, ExchangeThePointRequest request) {
        var dayTimeInterval = getTimeInterval(1);
        var monthTimeInterval = getTimeInterval(3);
        var quarterTimeInterval = getTimeInterval(4);
        var timeInterval=getTime(Arrays.asList(dayTimeInterval,monthTimeInterval,quarterTimeInterval));
        var where = Criteria.where("MallID").is(request.getMallID())
                .and("UserId").is(LoginUtil.getUserId())
                .and("Status").is(2).and(DBConsts.CREATE_TIME).gte(timeInterval.getT1()).lt(timeInterval.getT2());
        var record=exchangeThePointRecordRepository.query(new Query(where));
        if(exchangeThePointConfig.getLimitDay()!=null){
            var dayRecord=record.stream().filter(x->!x.getCreateTime().isBefore(dayTimeInterval.getT1())&&x.getCreateTime().isBefore(dayTimeInterval.getT2())).collect(Collectors.toList());
            if(!CollectionUtils.isEmpty(dayRecord)){
                if(exchangeThePointConfig.getLimitDay().getNumber()!=null&&exchangeThePointConfig.getLimitDay().getNumber()>0){//判断是否超上限
                    if(dayRecord.size()>=exchangeThePointConfig.getLimitDay().getNumber()){
                        return Tuples.of(false,"每人每天可兑换次数已达上限");
                    }
                }
                if(exchangeThePointConfig.getLimitDay().getBonus()!=null&&exchangeThePointConfig.getLimitDay().getBonus()>0){//判断是否超上限
                    if(request.getBonus()>0){
                        if(dayRecord.stream().mapToLong(x->x.getBonus()).sum()+request.getBonus()>exchangeThePointConfig.getLimitDay().getBonus()){
                            return Tuples.of(false,"每人每天可兑换积分已达上限");
                        }
                    }else{
                        if(dayRecord.stream().mapToLong(x->x.getBonus()).sum()>=exchangeThePointConfig.getLimitDay().getBonus()){
                            return Tuples.of(false,"每人每天可兑换积分已达上限");
                        }
                    }

                }


            }
        }
        if(exchangeThePointConfig.getLimitMonth()!=null){
            var monthRecord=record.stream().filter(x->!x.getCreateTime().isBefore(monthTimeInterval.getT1())&&x.getCreateTime().isBefore(monthTimeInterval.getT2())).collect(Collectors.toList());
            if(!CollectionUtils.isEmpty(monthRecord)){
                if(exchangeThePointConfig.getLimitMonth().getNumber()!=null&&exchangeThePointConfig.getLimitMonth().getNumber()>0){//判断是否超上限
                    if(monthRecord.size()>=exchangeThePointConfig.getLimitMonth().getNumber()){
                        return Tuples.of(false,"每人每月可兑换次数已达上限");
                    }
                }
                if(exchangeThePointConfig.getLimitMonth().getBonus()!=null&&exchangeThePointConfig.getLimitMonth().getBonus()>0){//判断是否超上限
                    if(request.getBonus()>0) {
                        if (monthRecord.stream().mapToLong(x -> x.getBonus()).sum() + request.getBonus() > exchangeThePointConfig.getLimitMonth().getBonus()) {
                            return Tuples.of(false, "每人每月可兑换积分已达上限");
                        }
                    }else{
                        if (monthRecord.stream().mapToLong(x -> x.getBonus()).sum()  >= exchangeThePointConfig.getLimitMonth().getBonus()) {
                            return Tuples.of(false, "每人每月可兑换积分已达上限");
                        }
                    }
                }
            }
        }
        if(exchangeThePointConfig.getLimitQuarter()!=null) {
            var quarterRecord = record.stream().filter(x -> !x.getCreateTime().isBefore(quarterTimeInterval.getT1()) && x.getCreateTime().isBefore(quarterTimeInterval.getT2())).collect(Collectors.toList());
            if (!CollectionUtils.isEmpty(quarterRecord)) {
                if (exchangeThePointConfig.getLimitQuarter().getNumber() != null && exchangeThePointConfig.getLimitQuarter().getNumber() > 0) {//判断是否超上限
                    if (quarterRecord.size() >= exchangeThePointConfig.getLimitQuarter().getNumber()) {
                        return Tuples.of(false, "每人每季可兑换次数已达上限");
                    }
                }
                if (exchangeThePointConfig.getLimitQuarter().getBonus() != null && exchangeThePointConfig.getLimitQuarter().getBonus() > 0) {//判断是否超上限
                    if(request.getBonus()>0) {
                        if (quarterRecord.stream().mapToLong(x -> x.getBonus()).sum() + request.getBonus() > exchangeThePointConfig.getLimitQuarter().getBonus()) {
                            return Tuples.of(false, "每人每季可兑换积分已达上限");
                        }
                    }else{
                        if (quarterRecord.stream().mapToLong(x -> x.getBonus()).sum() >=exchangeThePointConfig.getLimitQuarter().getBonus()) {
                            return Tuples.of(false, "每人每季可兑换积分已达上限");
                        }
                    }
                }
            }
        }
        return Tuples.of(true,"");
    }

    /**
     * 验证单次兑换上限
     * @param exchangeThePointConfig
     * @param request
     * @return
     */
    public Tuple3<Boolean,String,Long> checkSingleExchangeLimit(ExchangeThePointConfig exchangeThePointConfig, ExchangeThePointRequest request){
        if(request.getBonus()<=0||request.getThePoint()<=0){
            return Tuples.of(false,"参数异常",0l);
        }
        if(request.getBonus()<exchangeThePointConfig.getMinBonus()){
            return  Tuples.of(false,"单次最低起兑值"+exchangeThePointConfig.getMinBonus(),0l);
        }
        if(request.getBonus()>exchangeThePointConfig.getMaxBonus()){
            return  Tuples.of(false,"单次最高兑换值"+exchangeThePointConfig.getMaxBonus(),0l);
        }
        if(request.getBonus() % exchangeThePointConfig.getBonus() != 0){
            return  Tuples.of(false,"请输入"+exchangeThePointConfig.getBonus()+"的整倍数",0l);
        }
        return  Tuples.of(true,"",(request.getBonus() / exchangeThePointConfig.getBonus())*exchangeThePointConfig.getThePoint());
    }
    public Tuple2<LocalDateTime,LocalDateTime> getTime(List<Tuple2<LocalDateTime,LocalDateTime>> timeInterval){
// 使用Stream API找到最小的开始时间和最大的结束时间
        Optional<LocalDateTime> minStart = timeInterval.stream()
                .map(Tuple2::getT1)
                .min(LocalDateTime::compareTo);

        Optional<LocalDateTime> maxEnd = timeInterval.stream()
                .map(Tuple2::getT2)
                .max(LocalDateTime::compareTo);

        // 检查是否找到最小值和最大值
        if (minStart.isPresent() && maxEnd.isPresent()) {
            // 创建一个新的Tuple2
            return  Tuples.of(minStart.get(), maxEnd.get());
        } else {
            throw  new BizException(0,"参数异常");
        }
    }
    public Tuple2<LocalDateTime,LocalDateTime> getTimeInterval(Integer type){
        var now=LocalDateTime.now();
        if(type.equals(1)){ //每日
            LocalDateTime startOfDay = now.toLocalDate().atStartOfDay();
            LocalDateTime endOfDay = startOfDay.plusDays(1);
            return Tuples.of(startOfDay,endOfDay);
        }
        if(type.equals(2)){//每周
            LocalDateTime startOfWeek = now.with(TemporalAdjusters.previousOrSame(java.time.DayOfWeek.MONDAY)).toLocalDate().atStartOfDay();
            LocalDateTime endOfWeek = startOfWeek.plusDays(7);
            return Tuples.of(startOfWeek,endOfWeek);
        }
        if(type.equals(3)){//每月
            LocalDateTime startOfMonth = now.with(TemporalAdjusters.firstDayOfMonth()).toLocalDate().atStartOfDay();
            LocalDateTime endOfMonth = now.with(TemporalAdjusters.lastDayOfMonth()).toLocalDate().plusDays(1).atStartOfDay();
            return Tuples.of(startOfMonth,endOfMonth);
        }
        if(type.equals(4)){//每季
            // 每季
            int month = now.getMonthValue();
            int firstMonthOfQuarter = (month - 1) / 3 * 3 + 1;
            int lastMonthOfQuarter = firstMonthOfQuarter + 2;

            LocalDateTime startOfQuarter = now.withMonth(firstMonthOfQuarter).with(TemporalAdjusters.firstDayOfMonth()).toLocalDate().atStartOfDay();
            LocalDateTime endOfQuarter = now.withMonth(lastMonthOfQuarter).with(TemporalAdjusters.lastDayOfMonth()).toLocalDate().plusDays(1).atStartOfDay();
            return Tuples.of(startOfQuarter,endOfQuarter);
        }
        if(type.equals(5)){//每年
            LocalDateTime startOfYear = now.with(TemporalAdjusters.firstDayOfYear()).toLocalDate().atStartOfDay();
            LocalDateTime endOfYear = now.with(TemporalAdjusters.lastDayOfYear()).toLocalDate().plusDays(1).atStartOfDay();
            return Tuples.of(startOfYear,endOfYear);
        }
        throw  new BizException(0,"参数异常");
    }
    //endregion

    //region 第三方推送

    /**
     * 解绑
     * @param request
     * @return
     */
    public BizResult unbindMemberNotice(UnbindMemberNoticeRequest request){
        //region 获取thePoint会员
        var thePointMember = bindThePointMemberRepository.getBindThePointMember(request.getMallID(), request.getMobile());
        if (thePointMember == null) {
            return new BizResult(0, "未绑定The Point会员");
        }
        thePointMember= bindThePointMemberRepository.unBindMember(request.getMallID(),request.getMobile(), UnbindMemberSource.ThePoint);
        if (thePointMember == null) {
            return new BizResult(0, "解绑失败");
        }
        //endregion
        return new BizResult();
    }

    /**
     * 更新会员信息
     * @param request
     * @return
     */
    public BizResult updateMemberStatusNotice(UpdateMemberStatusNoticeRequest request){
        var extConfig = getThePointConfig(String.valueOf(request.getMallID()));
        //region 获取thePoint会员
        var thePointMember = bindThePointMemberRepository.getBindThePointMember(request.getMallID(), request.getMobile());
        if (thePointMember == null) {
            return new BizResult(0, "未绑定The Point会员");
        }
        //endregion
        if(!request.getStatus().equals("A")&&!request.getStatus().equals("L")){//不是正常状态都解绑  A和L不处理
            var res=thirdApi.AnyMallCard(new AnyRequest(){
                {
                    setMallID(request.getMallID());
                    setMethod("UnBindMember");
                    setArgs(Arrays.asList(extConfig.get("PartnerId"),extConfig.get("AppKey"),extConfig.get("ApiSecret"),request.getMobile(), String.valueOf(System.currentTimeMillis())));
                }
            });
            if(res.getCode()==1){
                bindThePointMemberRepository.unBindMember(request.getMallID(),thePointMember.getUserId(),thePointMember.getMobile(), UnbindMemberSource.ThePoint_UpdateStatus);
            }
            return new BizResult(res.getCode(),res.getMessage(),JsonUtil.obj2String(request));
        }
        return new BizResult(JsonUtil.obj2String(request));
    }

    /**
     *状态变更
     * @param request
     * @return
     */
    public BizResult MQMallCardChangeStatus(MQMallCardChangeStatusRequest request){
        if(request.getUpdateStatus()==null){
            return new BizResult(0, "状态不存在");
        }
        var extConfig = getThePointConfig(String.valueOf(request.getMallId()));
        if(!request.getUpdateStatus().equals(1)){//解绑
            //region 判断是否绑定thePoint会员
            var thePointMember = bindThePointMemberRepository.getBindThePointMember(request.getMallId(), request.getUserId());
            if (thePointMember == null) {
                return new BizResult(0, "未绑定The Point会员");
            }
            //endregion
            var res=thirdApi.AnyMallCard(new AnyRequest(){
                {
                    setMallID(request.getMallId());
                    setMethod("UnBindMember");
                    setArgs(Arrays.asList(extConfig.get("PartnerId"),extConfig.get("AppKey"),extConfig.get("ApiSecret"),request.getMobile(), String.valueOf(System.currentTimeMillis())));
                }
            });
            if(res.getCode()==1){
                bindThePointMemberRepository.unBindMember(request.getMallId(),request.getUserId(),request.getMobile(), UnbindMemberSource.UserStatusChange);
            }
        }
        return  new BizResult();
    }

    /**
     * 会员注销
     * @param request
     * @return
     */
    public BizResult MQMallCardLogOff(MQMallCardLogOffRequest request){
        var extConfig = getThePointConfig(String.valueOf(request.getMallId()));
        //region 判断是否绑定thePoint会员
        var thePointMember = bindThePointMemberRepository.getBindThePointMember(request.getMallId(), request.getUserId());
        if (thePointMember == null) {
            return new BizResult(0, "未绑定The Point会员");
        }
        //endregion
        var res=thirdApi.AnyMallCard(new AnyRequest(){
            {
                setMallID(request.getMallId());
                setMethod("UnBindMember");
                setArgs(Arrays.asList(extConfig.get("PartnerId"),extConfig.get("AppKey"),extConfig.get("ApiSecret"),request.getMobile(), String.valueOf(System.currentTimeMillis())));
            }
        });
        if(res.getCode()==1){
            bindThePointMemberRepository.unBindMember(request.getMallId(),request.getUserId(),request.getMobile(), UnbindMemberSource.UserLogout);
        }
        return new BizResult(res.getCode(),res.getMessage(),res.getData());
    }

    /**
     *手机号变更
     * @param request
     * @return
     */
    public BizResult<Boolean> MQMobileChange(UserMobileChangeRequest request){
        var extConfig = getThePointConfig(String.valueOf(request.getMallID()));
        //region 判断是否绑定thePoint会员
        var thePointMember = bindThePointMemberRepository.getBindThePointMember(request.getMallID(), request.getUserID());
        if (thePointMember == null) {
            return new BizResult(0, "未绑定The Point会员");
        }
        //endregion
        var res=thirdApi.AnyMallCard(new AnyRequest(){
            {
                setMallID(request.getMallID());
                setMethod("UnBindMember");
                setArgs(Arrays.asList(extConfig.get("PartnerId"),extConfig.get("AppKey"),extConfig.get("ApiSecret"),request.getOldMobile(), String.valueOf(System.currentTimeMillis())));
            }
        });
        if(res.getCode()==1){
            bindThePointMemberRepository.unBindMember(request.getMallID(),request.getUserID(),request.getOldMobile(), UnbindMemberSource.MobileChange);
        }
        return new BizResult(res.getCode(),res.getMessage(),res.getData());
    }
    //endregion
    //endregion
}
