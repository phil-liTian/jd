package com.jd.mallcoo.custom.core.service.custom;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.*;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.core.client.user.dto.MemberCardConfigModel;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.*;

/**
 * @author liuxiaoqing45
 * @date 2025-04-08
 */
@Service
public class JYHService extends ServiceBase {

    /**
     * 消费积分推送
     *
     * @param request
     * @return
     */
    public BizResult MQConsumeBonus(MQConsumeBonusRequest request) {
        var cardConfig = getExtConfig(request.getMallId(), "JYH_MemberPush");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMethod("MemberTransation");
            setMallID(request.getMallId());
            setArgs(Arrays.asList(JsonUtil.obj2String(new HashMap<String, String>() {{
                put("cardNo", request.getCardNo());
                put("shopNo", request.getShopCode());
                put("biz", "1");
                put("orderNo", StringUtils.isEmpty(request.getTradeSerialNo()) ? request.getTradeId() + "_" + request.getMallId() : request.getTradeSerialNo()); // 下单时间
                put("tradeTime", DateTimeUtil.getLocalDateTimeToStr(request.TimeTradeTime(), "yyyy-MM-dd HH:mm:ss")); // 商场ID
                put("orderAmount", String.format("%.2f", request.getAmount())); // 商户ID
                put("payAmount", String.format("%.2f", request.getAmount())); // 商户名称
                put("payType", "13"); // 商户名称
                put("payment", JsonUtil.obj2String(Arrays.asList(new HashMap<String, String>() {{
                    put("code", "13");
                    put("buyer", request.getCardNo());
                    put("totalFee", String.format("%.2f", request.getAmount()));
                    put("couponFee", "0");
                    put("settleFee", String.format("%.2f", request.getAmount()));
                }}))); // 商户自定义编号
            }})));
        }});
        return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
    }

    /**
     * 退货退积分
     *
     * @param request
     * @return
     */
    public BizResult MQReturnBonus(MQReturnBonusHistoryRequest request) {
        var cardConfig = getExtConfig(request.getMallId(), "JYH_MemberPush");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMethod("MemberTransation");
            setMallID(request.getMallId());
            setArgs(Arrays.asList(JsonUtil.obj2String(new HashMap<String, String>() {{
                put("cardNo", request.getCardNo());
                put("shopNo", request.getShopCode());
                put("biz", "5");
                put("orderNo", StringUtils.isEmpty(request.getTradeSerialNo()) ? request.getTradeId() + "_" + request.getMallId() : request.getTradeSerialNo()); // 下单时间
                put("refundOrderNo", StringUtils.isEmpty(request.getReturnSerialNo()) ? request.getId() + "_" + request.getMallId() : request.getReturnSerialNo());
                put("tradeTime", DateTimeUtil.getLocalDateTimeToStr(request.TimeCreateTime(), "yyyy-MM-dd HH:mm:ss")); // 商场ID
                put("orderAmount", String.format("%.2f", -request.getReturnAmount())); // 商户ID
                put("payAmount", String.format("%.2f", -request.getReturnAmount())); // 商户名称
                put("payType", "13"); // 商户名称
                put("payment", JsonUtil.obj2String(Arrays.asList(new HashMap<String, String>() {{
                    put("code", "13");
                    put("buyer", request.getCardNo());
                    put("totalFee", String.format("%.2f", -request.getReturnAmount()));
                    put("couponFee", "0");
                    put("settleFee", String.format("%.2f", -request.getReturnAmount()));
                }}))); // 商户自定义编号
            }})));
        }});
        return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
    }

    /**
     * 开绑卡事件
     *
     * @param request
     * @return
     */

    public BizResult MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request) {
        var cardConfig = getExtConfig(request.getMallId(), "JYH_MemberPush");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        var mallCard = getMallcard(new BaseUserIdRequest(request.getUserId(), request.getMallId()));
        Map<String, String> pushData = new HashMap() {{
            put("cardNo", request.getCardNo());
            put("mobile", request.getMobile());
            put("status", "0");
            put("type", "1");
        }};
        //region 获取卡等级Code
        var mallSettingRes=clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallId()));
        List<MemberCardConfigModel> mallSetting= new ArrayList<>();
        if(mallSettingRes.getCode()==1&& !CollectionUtils.isEmpty(mallSettingRes.getData())){
            mallSetting=mallSettingRes.getData();
        }
        var cardGrade=mallSetting.stream().filter(x->x.getId()==mallCard.getCardTypeID()).findFirst().orElse(null);
        if(cardGrade!=null){
            pushData.put("cardGrade",cardGrade.getCode());
        }
        //endregion
        return pushMemberInfo(pushData,request.getUserId(),request.getMallId());
    }

    /**
     * 完善资料
     *
     * @param request
     * @return
     */

    public BizResult MQPerfectUserInfo(MQPerfectUserInfoRequest request) {
        var cardConfig = getExtConfig(request.getMallId(), "JYH_MemberPush");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        var mallCard = getMallcard(new BaseUserIdRequest(request.getUserId(), request.getMallId()));
        Map<String, String> pushData = new HashMap() {{
            put("cardNo", mallCard.getCardNo());
            put("mobile", mallCard.getMobile());
            put("status", "0");
            put("type", "2");
        }};
        //region 获取卡等级Code
        var mallSettingRes=clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallId()));
        List<MemberCardConfigModel> mallSetting= new ArrayList<>();
        if(mallSettingRes.getCode()==1&& !CollectionUtils.isEmpty(mallSettingRes.getData())){
            mallSetting=mallSettingRes.getData();
        }
        var cardGrade=mallSetting.stream().filter(x->x.getId()==mallCard.getCardTypeID()).findFirst().orElse(null);
        if(cardGrade!=null){
            pushData.put("cardGrade",cardGrade.getCode());
        }
        //endregion
        return pushMemberInfo(pushData,request.getUserId(),request.getMallId());
    }

    /**
     * 等级变更事件
     *
     * @param request
     * @return
     */

    public BizResult MQGradeChange(MQGradeChangeRequest request) {
        var cardConfig = getExtConfig(request.getMallId(), "JYH_MemberPush");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        var mallCard = getMallcard(new BaseUserIdRequest(request.getUserId(), request.getMallId()));
        Map<String, String> pushData = new HashMap() {{
            put("cardNo", mallCard.getCardNo());
            put("mobile", mallCard.getMobile());
            //put("cardGrade", String.valueOf(mallCard.getCardTypeID()));
            //put("beforeCardGrade",String.valueOf(request.getCardTypeBeforeID()));
            put("status", "0");
            put("type", "3");
        }};
        //region 获取卡等级Code
        var mallSettingRes=clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallId()));
        List<MemberCardConfigModel> mallSetting= new ArrayList<>();
        if(mallSettingRes.getCode()==1&& !CollectionUtils.isEmpty(mallSettingRes.getData())){
            mallSetting=mallSettingRes.getData();
        }
        var cardGrade=mallSetting.stream().filter(x->x.getId()==mallCard.getCardTypeID()).findFirst().orElse(null);
        if(cardGrade!=null){
            pushData.put("cardGrade",cardGrade.getCode());
        }
        var beforeCardGrade=mallSetting.stream().filter(x->x.getId()==request.getCardTypeBeforeID()).findFirst().orElse(null);
        if(beforeCardGrade!=null){
            pushData.put("beforeCardGrade",beforeCardGrade.getCode());
        }
        //endregion
        return pushMemberInfo(pushData,request.getUserId(),request.getMallId());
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
        var cardConfig = getExtConfig(request.getMallId(), "JYH_MemberPush");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        Map<String, String> pushData = new HashMap() {{
            put("cardNo", request.getCardNo());
            put("mobile", request.getMobile());
            put("status",request.getUpdateStatus().equals(1)?"0":"2");
            put("type", "4");
        }};
        if(request.getUpdateStatus().equals(1)){
            var mallCard = getMallcard(new BaseUserIdRequest(request.getUserId(), request.getMallId()));
            //region 获取卡等级Code
            var mallSettingRes=clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallId()));
            List<MemberCardConfigModel> mallSetting= new ArrayList<>();
            if(mallSettingRes.getCode()==1&& !CollectionUtils.isEmpty(mallSettingRes.getData())){
                mallSetting=mallSettingRes.getData();
            }
            var cardGrade=mallSetting.stream().filter(x->x.getId()==mallCard.getCardTypeID()).findFirst().orElse(null);
            if(cardGrade!=null){
                pushData.put("cardGrade",cardGrade.getCode());
            }
            //endregion
        }
        return pushMemberInfo(pushData,request.getUserId(),request.getMallId());
    }

    /**
     * 会员注销
     * @param request
     * @return
     */
    public BizResult MQMallCardLogOff(MQMallCardLogOffRequest request){
        Map<String, String> pushData = new HashMap() {{
            put("cardNo", request.getCardNo());
            put("mobile", request.getMobile());
            put("status","4");
            put("type", "4");
        }};
        return pushMemberInfo(pushData,request.getUserId(),request.getMallId());
    }


    /**
     * 数据推送
     * @param pushData
     * @param userId
     * @param mallId
     * @return
     */
    public BizResult pushMemberInfo(Map<String, String> pushData, long userId, long mallId) {
        var user = getCurrUser(new BaseUserIdRequest(userId, mallId), false);
        Map<String,String> memberMap=new HashMap<>();
        memberMap.put("updateTime", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), "yyyy-MM-dd HH:mm:ss"));
        if (user != null) {
            memberMap.put("validated","0");
            if(!StringUtils.isEmpty(user.getUserName())){
                memberMap.put("name",user.getUserName());
            }
            if(!StringUtils.isEmpty(user.getNickName())){
                memberMap.put("nickname",user.getNickName());
            }
            if(user.getBirthday()!=null){
                memberMap.put("birthday", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), "yyyy-MM-dd"));
            }
            if(user.Gender_New==1||user.Gender_New==2){
                memberMap.put("sex", user.Gender_New==1?"M":"F");
            }
            memberMap.put("createTime",  DateTimeUtil.getLocalDateTimeToStr(user.getCreateTime(),"yyyy-MM-dd HH:mm:ss"));
            if(!StringUtils.isEmpty(user.ProvincialAreas)){
                try {
                    // 创建 ObjectMapper 实例
                    ObjectMapper objectMapper = new ObjectMapper();
                    Map<String, String> map = objectMapper.readValue(user.ProvincialAreas, Map.class);
                    var address="";
                    if(map.containsKey("Province")){
                        address+=map.get("Province");
                    }
                    if(map.containsKey("City")){
                        address+=map.get("City");
                    }
                    if(map.containsKey("Districts")){
                        address+=map.get("Districts");
                    }
                    memberMap.put("address", address);
                }catch (Exception ex){}
            }
        }
        pushData.put("member", JsonUtil.obj2String(memberMap));
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMethod("memberInfo");
            setMallID(mallId);
            setArgs(Arrays.asList(JsonUtil.obj2String(pushData)));
        }});
        return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
    }
}
