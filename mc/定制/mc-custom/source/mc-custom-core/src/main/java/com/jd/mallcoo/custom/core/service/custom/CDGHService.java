package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQGradeChangeModel;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.contract.dto.huaxi.IsOwnerRequest;
import com.jd.mallcoo.custom.contract.dto.huaxi.IsOwnerResponse;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.mq.GradeChangeRepository;
import com.jd.mallcoo.custom.core.repository.mongo.mq.OpenOrBindingMallCardBaseRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.mq.GradeChange;
import com.jd.mallcoo.custom.pojo.mongo.mq.OpenOrBindingMallCard;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.*;
import java.util.function.Function;

/**
 * @author liuxiaoqing45
 * @date 2024-07-18
 */
@Service
public class CDGHService extends ServiceBase {

    @Autowired
    private ThirdApi  thirdApi;

    @Autowired
    private OpenOrBindingMallCardBaseRepository mqOpenOrBindingMallCardRepository;

    @Autowired
    private GradeChangeRepository mqGradeChangeRepository;

    /**
     * 开绑卡事件
     *
     * @return
     */
    public BizResult MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request) {
        if (StringUtils.isEmpty(request.getMobile())) {
            return new BizResult(0, "手机号不存在");
        }
        var cardConfig = getExtConfig(request.getMallId(), "CDGH_Owner_CardTypeId");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(1, "未开通此功能");
        }
        var OwnerAESKEY_IV = getExtConfig(request.getMallId(), "OwnerAESKEY_IV");
        if (StringUtils.isEmpty(OwnerAESKEY_IV)) {
            return new BizResult(1, "未开通此功能");
        }
        OpenOrBindingMallCard mqOpenOrBindingMallCard = new OpenOrBindingMallCard();
        mqOpenOrBindingMallCard.setMallid(request.getMallId());
        mqOpenOrBindingMallCard.setCardNo(request.getCardNo());
        mqOpenOrBindingMallCard.setUserId(request.getUserId());
        mqOpenOrBindingMallCard.setMobile(request.getMobile());
        mqOpenOrBindingMallCard.setIsDel(false);
        mqOpenOrBindingMallCard.setCreateTime(LocalDateTime.now());
        mqOpenOrBindingMallCard.setUpdateTime(LocalDateTime.now());
        mqOpenOrBindingMallCard.setLogs(Arrays.asList(new OperateLog(0, "", LocalDateTime.now(), "初始化数据")));
        mqOpenOrBindingMallCard = mqOpenOrBindingMallCardRepository.saveEntity(mqOpenOrBindingMallCard);
        if (mqOpenOrBindingMallCard == null || mqOpenOrBindingMallCard.getId() <= 0) {
            return new BizResult(0, "创建数据失败");
        }
        try {
            var resp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallId());
                setMethod("CDGH_VerifyOwner");
                setArgs(Arrays.asList(request.getMobile()));
            }});
            var isOwner = (resp.getCode() == 1 && resp.getData().equals("True"));
            mqOpenOrBindingMallCard = mqOpenOrBindingMallCardRepository.addLog(mqOpenOrBindingMallCard.getId(),
                    new OperateLog(0, "系统功能", LocalDateTime.now(), "获取是否是业主成功：" + (isOwner ? "是" : "否") + ",第三方返回值：" + resp.getData().equals("True")));
            if (!isOwner) {
                return new BizResult(1, "不是业主");
            }
        } catch (Exception ex) {
            mqOpenOrBindingMallCard = mqOpenOrBindingMallCardRepository.addLog(mqOpenOrBindingMallCard.getId(),
                    new OperateLog(0, "系统功能", LocalDateTime.now(), "获取是否是业主异常：" + ex.getMessage()));
            return new BizResult(1, "获取是否是业主异常");
        }
        var cardConfigList = cardConfig.split("\\|");
        var cardTypeId = cardConfigList[0];
        var cardTypeTitle = cardConfigList[1];
        var OwnerAESKEY_IVs = OwnerAESKEY_IV.split("\\|");
        var tagId=OwnerAESKEY_IVs[2];
        OpenOrBindingMallCard finalMqOpenOrBindingMallCard = mqOpenOrBindingMallCard;
        Function<String, Boolean> addLog = s -> {
            return  mqOpenOrBindingMallCardRepository.addLog(finalMqOpenOrBindingMallCard.getId(),
                    new OperateLog(0, "系统功能", LocalDateTime.now(), s))!=null;
        };
        updateCardType(mqOpenOrBindingMallCard.getMallid(), mqOpenOrBindingMallCard.getUserId(), Integer.parseInt(cardTypeId),tagId, request.getMobile(),addLog);
        return new BizResult();
    }

    /**
     * 卡等级变更事件
     * @param request
     * @return
     */
    public BizResult MQGradeChange(MQGradeChangeModel request) {
        var cardConfig = getExtConfig(request.MallID, "CDGH_Owner_CardTypeId");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(1, "未开通此功能");
        }
        var OwnerAESKEY_IV = getExtConfig(request.MallID, "OwnerAESKEY_IV");
        if (StringUtils.isEmpty(OwnerAESKEY_IV)) {
            return new BizResult(1, "未开通此功能");
        }
        GradeChange mqGradeChange=new GradeChange();
        mqGradeChange.setMallid(request.MallID);
        mqGradeChange.setCardNo(request.CardNo);
        mqGradeChange.setUserId(request.UserID);
        mqGradeChange.setIsDel(false);
        mqGradeChange.setCreateTime(LocalDateTime.now());
        mqGradeChange.setUpdateTime(LocalDateTime.now());
        mqGradeChange.setLogs(Arrays.asList(new OperateLog(0, "", LocalDateTime.now(), "初始化数据")));
        mqGradeChange = mqGradeChangeRepository.saveEntity(mqGradeChange);
        if (mqGradeChange == null || mqGradeChange.getId() <= 0) {
            return new BizResult(0, "创建数据失败");
        }
        UserCModel user=null;
        try {
             user=getCurrUser(new BaseUserIdRequest(request.UserID,request.MallID));
            if(user==null){
                mqGradeChangeRepository.addLog(mqGradeChange.getId(),
                        new OperateLog(0, "", LocalDateTime.now(), "未获取到用户"));
                return new BizResult(1, "未获取到用户");
            }
            mqGradeChangeRepository.addLog(mqGradeChange.getId(),
                    new OperateLog(0, "", LocalDateTime.now(), "获取用户信息成功"+user.Mobile));
            try {
                UserCModel finalUser = user;
                var resp = thirdApi.AnyMallCard(new AnyRequest() {{
                    setMallID(request.MallID);
                    setMethod("CDGH_VerifyOwner");
                    setArgs(Arrays.asList(finalUser.Mobile));
                }});
                var isOwner = (resp.getCode() == 1 && resp.getData().equals("True"));
                mqGradeChange = mqGradeChangeRepository.addLog(mqGradeChange.getId(),
                        new OperateLog(0, "系统功能", LocalDateTime.now(), "获取是否是业主成功：" + (isOwner ? "是" : "否") + ",第三方返回值：" + resp.getData().equals("True")));
                if (!isOwner) {
                    return new BizResult(1, "不是业主");
                }
            } catch (Exception ex) {
                mqGradeChange = mqGradeChangeRepository.addLog(mqGradeChange.getId(),
                        new OperateLog(0, "系统功能", LocalDateTime.now(), "获取是否是业主异常：" + ex.getMessage()));
                return new BizResult(1, "获取是否是业主异常");
            }
        }catch (Exception ex){
            mqGradeChangeRepository.addLog(mqGradeChange.getId(),
                    new OperateLog(0, "", LocalDateTime.now(), MessageFormat.format("获取用户信息异常：",ex.getMessage())));
        }
        var cardConfigList = cardConfig.split("\\|");
        var cardTypeId = cardConfigList[0];
        var cardTypeTitle = cardConfigList[1];
        var OwnerAESKEY_IVs = OwnerAESKEY_IV.split("\\|");
        var tagId=OwnerAESKEY_IVs[2];
        GradeChange finalMQGradeChange = mqGradeChange;
        Function<String, Boolean> addLog = s -> {
            return  mqOpenOrBindingMallCardRepository.addLog(finalMQGradeChange.getId(),
                    new OperateLog(0, "系统功能", LocalDateTime.now(), s))!=null;
        };
        updateCardType(finalMQGradeChange.getMallid(), finalMQGradeChange.getUserId(), Integer.parseInt(cardTypeId), tagId,user.Mobile,addLog);
        return new BizResult();
    }
    /**
     * 变更卡等级
     *
     * @return
     */
    public void updateCardType(long mallId,long userId, Integer cardTypeId, String tagId,String mobile, Function<String, Boolean> fun) {
        //region 获取会员
        GetMallCardResponse  mallCard=null;
        try {
            var cardRes = clientuser.getMallCard(new GetMallCardRequest(mallId,
                    userId, "", ""));
            if (cardRes.getCode() == 1&&cardRes.getData()!=null) {
                fun.apply(MessageFormat.format("获取会员卡等级成功:卡等级Id:{0},卡等级名称：{1},卡等级：{2}",
                        cardRes.getData().getCardTypeID(), cardRes.getData().getCardTitle(), cardRes.getData().getCardLevel()));
                mallCard=cardRes.getData();
            }else{
                fun.apply(MessageFormat.format("获取会员卡等级失败:{0}",
                        JsonUtil.obj2String(cardRes)));
                throw new BizException(0,"获取会员卡等级失败");
            }
        }catch (Exception ex){
            fun.apply(MessageFormat.format("获取会员卡等级异常:{0}",ex.getMessage()));
            throw new BizException(0,"获取会员卡等级异常");
        }
        //endregion
        //region 获取商场卡配置
        List<MemberCardConfigModel> mallCardSetting=null;
        try {
            var mallCardSettingRes = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(mallId));
            if (mallCardSettingRes.getCode() != 1||mallCardSettingRes.getData()==null) {
                fun.apply(MessageFormat.format("获取商场卡配置失败:{0}",JsonUtil.obj2String(mallCardSettingRes)));
                throw new BizException(0,"获取商场卡配置失败");
            }
            mallCardSetting=mallCardSettingRes.getData();
            fun.apply(MessageFormat.format("获取商场卡配置成功:{0}",JsonUtil.obj2String(mallCardSetting)));
        }catch (Exception ex){
            fun.apply(MessageFormat.format("获取商场卡配置异常:{0}",ex.getMessage()));
            throw new BizException(0,"获取商场卡配置异常");
        }
        //endregion
        var tagCardLevel = mallCardSetting.stream().filter(x -> x.getId() == cardTypeId).findAny();
        if (tagCardLevel.isEmpty()) {
            fun.apply(MessageFormat.format("调整卡等级失败:{0}","目标卡等级错误"));
            throw new BizException(0,"调整卡等级失败:目标卡等级错误");
        }
        if (tagCardLevel.get().getCardLevel() <= mallCard.getCardLevel()) {
            fun.apply(MessageFormat.format("调整卡等级失败:{0}","会员等级等于或高于业主卡等级"));
            throw new BizException(0,"调整卡等级失败:会员等级等于或高于业主卡等级");
        }
        //endregion
        //region 变更卡等级
        try {
            UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
            updateMallCardRequest.setMallId(mallId);
            updateMallCardRequest.setuId(userId);
            Map<String, String> map = new HashMap<>();
            map.put("MemberCardConfigID", String.valueOf(cardTypeId));
            map.put("GraderecordRemark", "定制功能：业主-手动调整卡级");
            updateMallCardRequest.setUpdateDic(map);
            var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
            if (updateCardRes.getCode() != 1) {
                fun.apply(MessageFormat.format("调整卡等级失败:{0}",updateCardRes.getMessage()));
                throw new BizException(0,MessageFormat.format("调整卡等级失败:{0}",updateCardRes.getMessage()));
            }else {
                fun.apply("调整卡等级成功");
            }
        }catch (Exception ex){
            fun.apply(MessageFormat.format("调整卡等级异常:{0}",ex.getMessage()));
            throw new BizException(0,"调整卡等级异常");
        }
        //endregion

        //region 打标签
        try {
            var userTags = clientuser.GetMemberTagByUserID(new GetMemberTagByUserIDRequest() {{
                setUserId(userId);
                setMallid(mallId);
            }});
            if (userTags.getValidateData().getMemberTagList().stream().noneMatch(x -> x.getId().equals(Long.valueOf(tagId)))) {
                var addTag = clientuser.addMemberTag(new AddMemberTagRequest() {{
                    setMallID(mallId);
                    setMobile(mobile);
                    setMemberTagIDList(new ArrayList<>() {{
                        add(Long.valueOf(tagId));
                    }});
                    setRemark("业主认证");
                }});
                if(addTag.getCode()==1){
                    fun.apply(MessageFormat.format("打标签成功:{0}",tagId));
                }else{
                    fun.apply(MessageFormat.format("打标签失败:{0}，{1}",tagId,addTag.getMessage()));
                    throw new BizException(0,"打标签失败:"+addTag.getMessage());
                }
            }else{
                fun.apply(MessageFormat.format("无需打标签:{0}",tagId));
            }
        }catch (Exception ex){
            fun.apply(MessageFormat.format("打标签异常:{0}",ex.getMessage()));
            throw new BizException(0,"打标签异常:"+ex.getMessage());
        }
        //endregion
    }
    /**
     * 是否是业主
     * @param request
     * @return
     */
    public IsOwnerResponse isOwner(IsOwnerRequest request) {
        var cardConfig = getExtConfig(request.getMallID(), "CDGH_Owner_CardTypeId");
        if (StringUtils.isEmpty(cardConfig)) {
           throw  new BizException(0,"未开通此功能");
        }
        var OwnerAESKEY_IV = getExtConfig(request.getMallID(), "OwnerAESKEY_IV");
        if (StringUtils.isEmpty(OwnerAESKEY_IV)) {
            throw  new BizException(0,"未开通此功能");
        }
        var mallCardRes = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("CDGH_VerifyOwner");
            setArgs(Arrays.asList(mallCardRes.getMobile()));
        }});
        var isOwner=(resp.getCode()==1&&resp.getData().equals("True"));
        var OwnerAESKEY_IVs = OwnerAESKEY_IV.split("\\|");
        //if (!StrUtil.isEmpty(request.getEncryMobile()) && isOwner) {
        //    try{
        //        var mobile = AESUtil.decrypt(request.getEncryMobile(), OwnerAESKEY_IVs[0], OwnerAESKEY_IVs[1]);
        //        if (!mobile.equals(mallCardRes.getMobile())) {
        //            throw new BizException(0, "手机号码不匹配");
        //        }
        //
        //    }catch (Exception ex){
        //        throw new BizException(0,"手机号格式错误");
        //    }
        //}
        if(isOwner){
            //region 调整卡等级
            var cardConfigList = cardConfig.split("\\|");
            var cardTypeId = cardConfigList[0];
           // var cardTypeTitle = cardConfigList[1];
            var tagId=OwnerAESKEY_IVs[2];
            Function<String, Boolean> addLog = s -> {
               return  false;
            };
            updateCardType(request.getMallID(), request.getUserId(), Integer.parseInt(cardTypeId), tagId,mallCardRes.getMobile(),addLog);
            //endregion
        }
        return new IsOwnerResponse() {{
            setMobile(mallCardRes.getMobile());
            setOwner(isOwner);
        }};
    }
}
