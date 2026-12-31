package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.dto.zhonghai.*;
import com.jd.mallcoo.custom.contract.request.zhonghai.*;
import com.jd.mallcoo.custom.core.client.thirdapi.SmsClinet;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.SendSMSCodeRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.VerSMSCodeRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.AddMemberTagRequest;
import com.jd.mallcoo.custom.core.repository.mongo.zhonghai.OwnerRewardRecordRepository;
import com.jd.mallcoo.custom.core.service.MqSendService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhonghai.OwnerRewardRecord;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 中海中心
 * @author liupeng
 * @date 2022/1/7, 0007 16:05
 */
@Service
public class ZhongHaiService extends ServiceBase {
    @Resource
    private ThirdApi thirdApi;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private MqSendService mqSendService;

    public GetMemberCodeResponse getMemberCode(BaseUserIdRequest request) {

        var userInfo = getCurrUser(request, true);
        var userSNSInfo = getUserSNSInfo(request, 3, true);

        if (!StrUtil.isEmpty(userSNSInfo.WxMiniOpenID)) {
            var resp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("MemberQuery");
                setArgs(new ArrayList<>() {{
                    add(userInfo.getMobile());
                    add(userSNSInfo.WxMiniOpenID);
                    add(String.valueOf(request.getUserId()));
                    add(userSNSInfo.OpenID);
                }});
            }});
            if (resp.getCode() != 1 || resp.getData() == null) {
                throw new BizException(0, resp.getMessage());
            }
            var cardRes = resp.getFormatData(QPayDataRes.class);
            var response = new GetMemberCodeResponse();
            if (cardRes != null) {
                if (cardRes.getCode() == 0 && StrUtil.isNotEmpty(cardRes.getData())) {
                    var cardDataRes = JsonUtil.string2Obj(cardRes.getData(), MemberQueryRes.class);
                    if (cardDataRes.getStatus() != null && cardDataRes.getStatus() == 0) {
                        //签约成功
                        response.setQrCode(cardDataRes.getQrcode());
                        response.setQrcodeExpireTime(cardDataRes.getQrcodeExpireTime());
                        response.setStatus(cardDataRes.getStatus());
                        response.setSystemTime(LocalDateTime.now());
                        return response;
                    }
                }
            }
            throw new BizException(10001, "查询签约信息异常");
        }
        throw new BizException(320, "用户登录异常，请重新登录");

    }


    public String signInAsMember(SignInAsMemberRequest request) {

        if (StrUtil.isEmpty(request.getRegisteredIDNo()) || StrUtil.isEmpty(request.getRegisteredName()) || StrUtil.isEmpty(request.getReturnUrl())) {
            throw new BizException(0, "参数异常");
        }

        var userInfo = getCurrUser(request, true);
        var userSNSInfo = getUserSNSInfo(request, 3, true);

        if (!StrUtil.isEmpty(userSNSInfo.WxMiniOpenID)) {
            var resp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("QPayApplyH5");
                setArgs(new ArrayList<>() {{
                    add(userInfo.getMobile());
                    add(userSNSInfo.WxMiniOpenID);
                    add(String.valueOf(request.getUserId()));
                    add(request.getRegisteredName());
                    add(request.getRegisteredIDNo());
                    add(request.getReturnUrl());
                }});
            }});
            if (resp.getCode() != 1 || resp.getData() == null) {
                throw new BizException(0, resp.getMessage());
            }
            var applyRes = resp.getFormatData(QPayDataRes.class);

            if (applyRes != null) {
                if (applyRes.getCode() == 0 && StrUtil.isNotEmpty(applyRes.getData())) {
                    var applyUrl = JsonUtil.string2Obj(applyRes.getData(), QPayH5Res.class);
                    if (applyUrl != null && StrUtil.isNotEmpty(applyUrl.getUrl())) {
                        return applyUrl.getUrl();
                    }
                }
                if (StrUtil.isNotEmpty(applyRes.getMsg())) {
                    throw new BizException(10002, applyRes.getMsg());
                }
            }

            throw new BizException(10002, "发起签约异常");
        }
        throw new BizException(320, "用户登录异常，请重新登录");

    }


    public String ticketCollection(TicketCollectionRequest request) {
        if (StrUtil.isEmpty(request.getReturnUrl())) {
            throw new BizException(0, "参数异常");
        }

        var userInfo = getCurrUser(request, true);
        var userSNSInfo = getUserSNSInfo(request, 3, true);

        if (!StrUtil.isEmpty(userSNSInfo.WxMiniOpenID)) {
            var resp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("QPayTicketH5");
                setArgs(new ArrayList<>() {{
                    add(userInfo.getMobile());
                    add(userSNSInfo.WxMiniOpenID);
                    add(String.valueOf(request.getUserId()));
                    add(request.getReturnUrl());
                }});
            }});
            if (resp.getCode() != 1 || resp.getData() == null) {
                throw new BizException(0, resp.getMessage());
            }
            var applyRes = resp.getFormatData(QPayDataRes.class);

            if (applyRes != null) {
                if (applyRes.getCode() == 0 && StrUtil.isNotEmpty(applyRes.getData())) {
                    var applyUrl = JsonUtil.string2Obj(applyRes.getData(), QPayH5Res.class);
                    if (applyUrl != null && StrUtil.isNotEmpty(applyUrl.getUrl())) {
                        return applyUrl.getUrl();
                    }
                }
                if (StrUtil.isNotEmpty(applyRes.getMsg())) {
                    throw new BizException(10003, applyRes.getMsg());
                }
            }

            throw new BizException(10003, "领券异常");
        }
        throw new BizException(320, "用户登录异常，请重新登录");

    }

    public String getAgreement(BaseMallIDRequest request) {
        var extConfig = getExtConfig(request.getMallID(), "ZhongHaiZhongXin_QRCode_Agreement_Config");
        if (StringUtils.isEmpty(extConfig)) {
            throw new BizException(0, "该商场未配置协议");
        }
        return extConfig;
    }

    public String getOrderUrl(BaseMallIDRequest request) {
        var extConfig = getExtConfig(request.getMallID(), "ZhongHaiZhongXin_Order_url");
        if (StringUtils.isEmpty(extConfig)) {
            throw new BizException(0, "商场配置不存在");
        }
        BaseUserIdRequest baseUserIdRequest = new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID());
        var userInfo = getCurrUser(baseUserIdRequest);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("MemberUnionLogin");
            setArgs(new ArrayList<>() {{
                add(userInfo.getMobile());
            }});
        }});
        if (resp.getCode() != 1 || resp.getData() == null) {
            throw new BizException(0, resp.getMessage());
        }
        var memberUnionLoginRes = resp.getFormatData(MemberUnionLoginRes.class);

        if (memberUnionLoginRes != null) {
            if (memberUnionLoginRes.getData() != null) {
                var data=JsonUtil.string2Obj(memberUnionLoginRes.getData(),MemberUnionLoginRes.MemberUnionLoginInfo.class);
                return MessageFormat.format(extConfig, data.getOrgId(), data.getAuthToken());
            }else{
                throw new BizException(0,memberUnionLoginRes.getMsg());
            }
        } else
        {
            throw new BizException(0,"注册登录失败");
        }
    }

    //region 中海业主
    @Autowired
    private RedisUtils redisTemplate;

    @Autowired
    private SmsClinet smsClinet;

    @Autowired
    private OwnerRewardRecordRepository  ownerRewardRecordRepository;
    /**
     * 发送短信验证码
     * @return
     */
    public ResultVO sendSmSOwnerCode(OwnerCodeRequest request){
        var redisKey = String.format("ZhongHaiVerifyOwnerMobile:%d_%d",request.getMallID(), LoginUtil.getUserId());
        if(!redisTemplate.getLock(redisKey,LoginUtil.getUserId(), 60000L)){
            throw new BizException(0, "操作频繁，稍后再试");
        }
        SendSMSCodeRequest smsCodeRequest=new SendSMSCodeRequest();
        smsCodeRequest.setMallId(request.getMallID());
        smsCodeRequest.setMobile(request.getMobile());
        smsCodeRequest.setBusinessType("ZhongHai-Owner-VerifyMobile");
        return smsClinet.sendSMSCode(smsCodeRequest);
    }

    /**
     * 验证业主
     * @return
     */
    public BizResult  verifyOwner(VerifyOwnerRequest request) {
        var extConfig = getExtConfig(request.getMallID(), "ZhongHai_Owner_Config");
        if(StringUtils.isEmpty(extConfig)){
            return new BizResult(-1, "未开通此功能");
        }
        var extConfigArray = extConfig.split(",");
        if (!StringUtils.isEmpty(request.getMobile()) && StringUtils.isEmpty(request.getCode())) {
            return new BizResult(0, "参数异常");
        }
        BaseUserIdRequest baseUserIdRequest = new BaseUserIdRequest();
        baseUserIdRequest.setUserId(LoginUtil.getUserId());
        baseUserIdRequest.setMallID(request.getMallID());
        //获取手机号
        var cardRes = getMallcard(baseUserIdRequest);
        //region 验证手机号
        if (!StringUtils.isEmpty(request.getMobile())) {//验证手机号
            VerSMSCodeRequest verSMSCodeRequest = new VerSMSCodeRequest();
            verSMSCodeRequest.setMallId(request.getMallID());
            verSMSCodeRequest.setMobile(request.getMobile());
            verSMSCodeRequest.setBusinessType("ZhongHai-Owner-VerifyMobile");
            verSMSCodeRequest.setCode(request.getCode());
            var verSMSCodeRes = smsClinet.verSMSCode(verSMSCodeRequest);
            if (verSMSCodeRes.code != 1 || verSMSCodeRes.data == null) {
                return new BizResult<>(0, "网络异常，请稍后重试");
            }
            if (verSMSCodeRes.data.getBizCode() != 1) {
                return new BizResult<>(0, StringUtils.isEmpty(verSMSCodeRes.data.getMsg()) ? "网络异常，请稍后重试" : verSMSCodeRes.data.getMsg());
            }
        } else {

            request.setMobile(cardRes.getMobile());
        }
        //endregion
        //region 查询业主
        var res = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("QueryOwnerByPhone_ZhongHai");
            setArgs(new ArrayList<>() {{
                add(request.getMobile());
            }});
        }});
        if (res.getCode() != 1) {
            return new BizResult(10001, "无领取资格");
        }
        try {
            var now = LocalDateTime.now();
            var roomList = JsonUtil.json2ObjectList(res.getData(), OwnerRoomDto.class);
            List<OwnerRoomDto> filteredAndSorted =new ArrayList<>();
            if(extConfigArray.length>2){
                filteredAndSorted = roomList.stream()
                        .filter(dto ->!StringUtils.isEmpty(dto.getRoomId()) &&
                                !StringUtils.isEmpty(dto.getSignDate())&&dto.getSignDateTime().isAfter(LocalDateTime.parse(extConfigArray[2], DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))))
                        .sorted(Comparator.comparing(OwnerRoomDto::getSignDateTime))
                        .collect(Collectors.toList());
            }else{
                filteredAndSorted = roomList.stream()
                        .filter(dto ->!StringUtils.isEmpty(dto.getRoomId()) &&
                                !StringUtils.isEmpty(dto.getSignDate())&&dto.getSignDateTime().plusMonths(Long.valueOf(extConfigArray[0])).isAfter(now))
                        .sorted(Comparator.comparing(OwnerRoomDto::getSignDateTime))
                        .collect(Collectors.toList());
            }
            if (CollectionUtils.isEmpty(filteredAndSorted)) {
                return new BizResult(10001, "无领取资格");
            }
            var ownerRewardRecords=ownerRewardRecordRepository.getOwnerRewardRecords(
                    filteredAndSorted.stream().map(x->x.getRoomId()).collect(Collectors.toList()),1);
            OwnerRoomDto room =null;
            if(CollectionUtils.isEmpty(ownerRewardRecords)){
                room=filteredAndSorted.get(0);
            }else{
                var rooms=filteredAndSorted.stream().filter(x->!ownerRewardRecords.stream().anyMatch(a->a.getRoomId().equals(x.getRoomId()))).collect(Collectors.toList());
                if(!CollectionUtils.isEmpty(rooms)){
                    room=rooms.get(0);
                }
            }
            if(room==null){
                return new BizResult(10002, "已领取");
            }
            OwnerRewardRecord record=new OwnerRewardRecord();
            record.setMallid(request.getMallID());
            record.setCreateTime(LocalDateTime.now());
            record.setStatus(0);
            record.setUpdateTime(LocalDateTime.now());
            record.setRoomId(room.getRoomId());
            record.setProjectName(room.getProjectName());
            record.setSignDate(room.getSignDate());
            record.setMobile(request.getMobile());
            record.setUserMobile(cardRes.getMobile());
            record.setUserId(LoginUtil.getUserId());
            record.setStatus(0);
            ownerRewardRecordRepository.saveEntity(record);
            return new BizResult(room);

        } catch (Exception ex) {
            return new BizResult(10001, "无领取资格");
        }
        //endregion
    }

    /**
     * 领取业主奖励
     * @param request
     * @return
     */
    public BizResult  receiveOwnerReward(ReceiveOwnerRewardRequest request) {
        var extConfig = getExtConfig(request.getMallID(), "ZhongHai_Owner_Config");
        if(StringUtils.isEmpty(extConfig)){
            return new BizResult(-1, "未开通此功能");
        }
        var extConfigArray = extConfig.split(",");
        var hasDeal = redisTemplate.
                getLock("ZhongHaiReceiveOwnerReward:" + request.getRoomId(), request.getRoomId(), 1000 * 60 * 1L);
        if (!hasDeal) {
            return new BizResult(0, "操作频繁，请稍后再试");
        }
        try {
            if (ownerRewardRecordRepository.exists(request.getRoomId(), 1)) {
                return new BizResult(10002, "已领取");
            }
            var record = ownerRewardRecordRepository.getOwnerRewardRecord(request.getRoomId(), 0);
            if (record == null) {
                return new BizResult(0, "未认证");
            }
            if (!LoginUtil.getUserId().equals(record.getUserId())) {
                return new BizResult(10001, "无领取资格");
            }
            //region 推送ims
            Map<String, String> result = new HashMap<>();
            result.put("MallID", String.valueOf(record.getMallid()));
            result.put("UserID", String.valueOf(record.getUserId()));
            result.put("Mobile", String.valueOf(record.getMobile()));
            result.put("Time", DateTimeUtil.getLocalDateTimeToStr(record.getCreateTime(), "yyyy-MM-dd HH:mm:ss"));
            try {
                mqSendService.sendMessage("customtopic", "custom.zhonghai.owner." + request.getMallID(), result);
                record = ownerRewardRecordRepository.updateStatus(record.getId(), 1, "推送数据成功：" + JsonUtil.obj2String(result));
            } catch (Exception ex) {
                record = ownerRewardRecordRepository.updateStatus(record.getId(), 0, "推送数据失败：" + JsonUtil.obj2String(result) + ",报错信息：" + ex.getMessage());
            }
            //endregion
            if (record.getStatus() == 1) {
                try {
                    if(extConfigArray.length>1){
                        OwnerRewardRecord finalRecord = record;
                        var addTag = clientuser.addMemberTag(new AddMemberTagRequest() {{
                            setMallID(finalRecord.getMallid());
                            setMobile(finalRecord.getUserMobile());
                            setMemberTagIDList(new ArrayList<>() {{
                                add(Long.valueOf(extConfigArray[1]));
                            }});
                            setRemark("业主认证");
                        }});
                        ownerRewardRecordRepository.updateTagStatus(record.getId(), extConfigArray[1],  JsonUtil.obj2String(addTag));
                    }else{
                        ownerRewardRecordRepository.updateTagStatus(record.getId(), "", "无需打标签");
                    }
                }catch (Exception ex){
                    ownerRewardRecordRepository.updateTagStatus(record.getId(), "", "打标签失败");
                }
                return new BizResult();
            } else {
                return new BizResult(0, "领取失败");
            }
        }catch (Exception ex){
            return new BizResult(0, "领取失败");
        }finally {
            redisTemplate.remove("ZhongHaiReceiveOwnerReward:" + request.getRoomId());
        }
    }
    //endregion
}
