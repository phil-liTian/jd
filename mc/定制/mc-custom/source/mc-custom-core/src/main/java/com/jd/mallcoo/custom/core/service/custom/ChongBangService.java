package com.jd.mallcoo.custom.core.service.custom;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.repository.mongo.chongbang.ChongBangMemberRepository;
import com.jd.mallcoo.custom.core.service.MqSendService;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.chongbang.ChongBangMember;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.lang.reflect.Field;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.Arrays;
import java.util.HashMap;
import java.util.Map;

/**
 * @author liuxiaoqing45
 * @date 2024-06-06
 */
@Service
public class ChongBangService extends ServiceBase {

    @Autowired
    private ChongBangMemberRepository chongBangMemberRepository;

    @Autowired
    private MqSendService mqSendService;

    @Autowired
    private ThirdApi thirdApi;
    /**
     *开绑卡事件(获取第三方是否之前注销过）
     * @return
     */
    public BizResult MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request) {
        if (StringUtils.isEmpty(request.getMobile())) {
            return new BizResult(0, "手机号不存在");
        }
        ChongBangMember member = new ChongBangMember();
        member.setCardNo(request.getCardNo());
        member.setUserId(request.getUserId());
        member.setMallid(request.getMallId());
        member.setCreateTime(LocalDateTime.now());
        member.setUpdateTime(LocalDateTime.now());
        member.setMobile(request.getMobile());
        var oldMember = chongBangMemberRepository.getChongBangMember(member);
        if (oldMember != null) {
            return new BizResult(1, "已存在");
        }
        member = chongBangMemberRepository.saveEntity(member);
        if (member.getId() <= 0) {
            throw new BizException(0,"保存会员数据失败");
        }
        //region 查询会员注销时间
        AnyRequest anyRequest = new AnyRequest();
        anyRequest.setMallID(member.getMallid());
        anyRequest.setArgs(Arrays.asList(member.getMobile()));
        anyRequest.setMethod("QueryMemberInfo");
        var thirdRes = thirdApi.AnyMallCard(anyRequest);
        if (thirdRes.getCode() != 1) {
            chongBangMemberRepository.updateLogout(member.getId(), null, null, thirdRes.getMessage(),null);
            return new BizResult(1, thirdRes.getMessage());
        }
        try {
            ObjectMapper objectMapper = new ObjectMapper();
            HashMap<String, Object> map = objectMapper.readValue(thirdRes.getData(), HashMap.class);
            member = chongBangMemberRepository.updateLogout(
                    member.getId(),
                    map.containsKey("is_logout") ? map.get("is_logout").toString() : "",
                    map.containsKey("logout_time") ? map.get("logout_time").toString() : "",
                    thirdRes.getMessage(),null);
        } catch (Exception ex) {
            chongBangMemberRepository.updateLogout(member.getId(), null, null, "处理第三方数据失败",null);
            return new BizResult(1, "处理第三方数据失败:" + ex.getMessage());
        }
        //endregion

        //region 处理推送
        try {
            boolean is_logout = false;
            LocalDateTime logout_time = null;
            int logout_type = 1;
            if (!StringUtils.isEmpty(member.getHasLogout())) {
                is_logout = member.getHasLogout().toLowerCase().equals("true") ? true : false;
            }
            if (is_logout) {
                if (!StringUtils.isEmpty(member.getLogoutTime())) {
                    DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
                    logout_time = LocalDateTime.parse(member.getLogoutTime(), formatter);
                    if(logout_time.isBefore(LocalDateTime.now().plusYears(-1))){
                        logout_type=0;
                    }
                } else {
                    logout_type = 0;
                }
            }else{
                logout_type = -1;
            }
            member=chongBangMemberRepository.updateLogout(member.getId(), null, null, "",logout_type);
            var result=objectToMapWithJsonProperty(request);
            result.put("IsLogout",member.getHasLogout());
            result.put("LogoutTime",member.getLogoutTime());
            result.put("LogoutType",member.getLogoutType());
            mqSendService.sendMessage("customtopic", "custom.chongbang.member." + request.getMallId(), result);
            chongBangMemberRepository.updatePush(member.getId(), true, "推送数据"+JsonUtil.obj2String(result));
        } catch (Exception ex) {
            chongBangMemberRepository.updatePush(member.getId(), null, "处理推送数据失败");
            return new BizResult(1, "处理推送数据失败:" + ex.getMessage());
        }
        //endregion
        return new BizResult();
    }

    private  Map<String, Object> objectToMapWithJsonProperty(Object object) {
        Map<String, Object> map = new HashMap<>();
        Field[] fields = object.getClass().getDeclaredFields();

        for (Field field : fields) {
            JsonProperty jsonProperty = field.getAnnotation(JsonProperty.class);
            if (jsonProperty != null) {
                field.setAccessible(true);
                try {
                    String key = jsonProperty.value(); // 获取JsonProperty注解的value属性
                    Object value = field.get(object); // 获取字段值
                    map.put(key, value); // 将注解定义的键和值放入Map
                } catch (IllegalAccessException e) {
                    e.printStackTrace();
                }
            }
        }
        return map;
    }
}
