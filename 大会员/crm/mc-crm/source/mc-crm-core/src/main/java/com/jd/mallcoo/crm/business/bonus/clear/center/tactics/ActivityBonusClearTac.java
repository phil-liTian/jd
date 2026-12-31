package com.jd.mallcoo.crm.business.bonus.clear.center.tactics;

import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.crm.business.bonus.clear.center.BonusClearTacticSuper;
import com.jd.mallcoo.crm.common.utils.UrlUtil;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.enums.BonusOrderTaskTypeEnum;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.openapi.contract.BonusClearInformLogRequest;
import com.jd.mallcoo.crm.pojo.BonusClearRemindInform;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import com.jd.mallcoo.crm.pojo.BonusOrderTask;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.stream.Collectors;

@Component
public class ActivityBonusClearTac extends BonusClearTacticSuper {

    @Resource
    private  ActivityBonusClearTac activityBonusClearTac;

    @Override
    public BizResult handling(BonusOrderTask obj, BonusClearRemindInform bonusClearInform) {
        BizResult res = new BizResult();

        //region 参数判断
        var malllist = projectRepository.getProjectList(obj.getBonusPoolId()); //await this.GetMallList(obj.SubGroupID);
        var malllistIds = malllist.stream().map(m -> m.getId()).collect(Collectors.toList());
        if (!obj.getTaskType().equals(BonusOrderTaskTypeEnum.ACTIVITYBONUSCLEAR.getCode())) {
            res.setBizCode(-1);
            res.setMsg("参数错误，对应的类型错误");
            return res;
        }

        var mallCard = memberRepository.getMemberId(obj.getMemberId(), obj.getBonusPoolId(),obj.getUserId(),obj.getCardNo());
        //await _MallCardRepository.GetAsync(g => g.ID == obj.MallCardID);
        if (mallCard == null) {
            res.setBizCode(-1);
            res.setMsg("会员未查到");
            return res;
        }

        //endregion

        LocalDateTime currentTime = LocalDateTime.now(); //当前时间

        var activeProduceBonusClearlist = activeProduceBonusRepository.getMemberClearList(obj.getBonusPoolId(), obj.getUserId(), obj.getCalculateTime());

        if (activeProduceBonusClearlist.size() == 0) {
            res.setMsg("无需清理");
            return res;
        }
        LocalDateTime myStartTime = obj.getCalculateTime().toLocalDate().atTime(0, 0, 0);
        LocalDateTime myEndTime = myStartTime.plusDays(1).plus(-1, ChronoUnit.MILLIS);
        //查询当天是否有清零，如果当天有清零则返回
        BonusHistoryUser bonusHistoryUserClearBonus = bonusHistoryUserRepository.selectUserOneBonusClear(obj.getBonusPoolId(), obj.getUserId(), myStartTime, myEndTime);
        if (bonusHistoryUserClearBonus != null) {
            res.setMsg("已经清零，无需再清理");
            return res;
        }

        long projectIdSendMessage = activeProduceBonusClearlist.get(0).getProjectId();
        Map<Long, BigDecimal> projectClearDetail = new LinkedHashMap<>();
        BigDecimal bonusClear = new BigDecimal("0");
        if (activeProduceBonusClearlist.size() > 0) {
            var activeProduceBonusClearlistSum = activeProduceBonusClearlist.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
            bonusClear = bonusClear.add(activeProduceBonusClearlistSum);
            for (var item : activeProduceBonusClearlist) {
                if (projectClearDetail.containsKey(item.getProjectId())) {
                    var myval = projectClearDetail.get(item.getProjectId()).add(item.getSurplusBonus());
                    projectClearDetail.remove(item.getProjectId());
                    projectClearDetail.put(item.getProjectId(), myval);
                } else {
                    projectClearDetail.put(item.getProjectId(), item.getSurplusBonus());
                }
            }
        }

        //修改会员总积分
        boolean updateMemberBonus = bonusRepository.updateMemberBonus(obj.getGroupId(), obj.getBonusPoolId(), obj.getUserId(), bonusClear, currentTime);
        if (!updateMemberBonus) {
            res.setBizCode(201);
            res.setMsg("积分不够扣");
            return res;
        }

        //region bonusHistoryUserInsert赋值

        var bonusHistoryUserInsert = setBonusHistoryUser(obj, bonusClear, currentTime, mallCard,"积分清零（活动积分单独清零）");
        if (projectClearDetail.size() == 1) {
            Map.Entry<Long, BigDecimal> entry = projectClearDetail.entrySet().stream().findFirst().get();
            bonusHistoryUserInsert.setProjectId(entry.getKey());
        }
        //endregion

        //增加积分变更记录
        //bonusHistoryUserRepository.insert(bonusHistoryUserInsert);
        activityBonusClearTac.SaveBonusHistoryUser(bonusHistoryUserInsert,projectClearDetail);

        for (var mc : activeProduceBonusClearlist) {

            //region bonusOrderTaskObj赋值

            BonusOrderTask bonusOrderTaskObj = setBonusOrderTask(obj, new BigDecimal("-" + mc.getSurplusBonus().toString()), mc.getProjectId(), mc.getMemberId(), bonusHistoryUserInsert, BonusOrderTaskTypeEnum.ACTIVITYBONUSCLEAR, mc.getExpireTime());

            //endregion

            bonusOrderTaskRepository.insert(bonusOrderTaskObj);
            bonusOrderMemberTaskRepository.insertUpdateInc(obj.getBonusPoolId(), obj.getUserId(), obj.getMemberId(), 1);
//            bonusOrderLockBusiness.addUserBonusLock(obj.getGroupId(), obj.getBonusPoolId(), obj.getUserId(), obj.getMemberId(), 1);
        }

        //region 发送队列和通知Mp

//        //修改会员发布订阅
//        _MQClientPublish.MQUpdateMallCard(mallCardUpdate);
//        //发送队列
//        _MQClientPublish.MQBonuschange(mallCardUpdate.UserID, obj.GroupID, obj.SubGroupID, bonusHistoryUserInsert.mallID, 0,
//                bonusHistoryUserInsert.RefID, null, mallCardUpdate.Bonus, bonusHistoryUserInsert.Bonus, mallCardUpdate.TotalBonus,
//                bonusHistoryUserInsert.BonusAction, bonusHistoryUserInsert.BonusTime, DateTime.Now, mallCardUpdate.CardNo, mallCardUpdate.Mobile);

        mallCard = memberRepository.getMemberId(obj.getMemberId(), obj.getBonusPoolId(),obj.getUserId(),obj.getCardNo());
        if (bonusClearInform != null) {
            if (bonusClearInform.getIsOpenRemind() == 1) {
                LocalDateTime mySendMessageTime = bonusClearInform.getSendMsgTime() == null ? LocalDateTime.now() : bonusClearInform.getSendMsgTime();

                BonusClearInformLogRequest bonusClearInformLogRequest = new BonusClearInformLogRequest();
                bonusClearInformLogRequest.mobile = mallCard.getMobile();
                //bonusClearInformLogRequest.mallCardNo = mallCard.getCardNo();
                bonusClearInformLogRequest.mallCardNo = "";
                bonusClearInformLogRequest.curScore = mallCard.getBonus().intValue();
                bonusClearInformLogRequest.changeScore = bonusHistoryUserInsert.getBonus().intValue();
                bonusClearInformLogRequest.changeTime = bonusHistoryUserInsert.getBonusTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
                bonusClearInformLogRequest.scoreEvent = 1023;
                bonusClearInformLogRequest.sendTime = LocalDateTime.now().toLocalDate().atTime(mySendMessageTime.getHour(), mySendMessageTime.getMinute(), mySendMessageTime.getSecond()).format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
                bonusClearInformLogRequest.changeRemark = UrlUtil.urlEncode(bonusHistoryUserInsert.getBhuDesc());
                //apiInvokeTaskBiz.insertTask(mallCard.getGroupId(), projectIdSendMessage, MessageTypeEnum.BONUS_UPDATE_BIZ_MSG, bonusClearInformLogRequest);
                LocalDateTime mySendTime=LocalDateTime.now().toLocalDate().atTime(mySendMessageTime.getHour(), mySendMessageTime.getMinute(), mySendMessageTime.getSecond());
                messageKeeperContext.getKeeper(MessageTypeEnum.BONUS_CHANGE_BIZ_MSG)
                        .save(MessageBuilder.buildBonusChangeMsg(bonusHistoryUserInsert.getGroupId(), projectIdSendMessage,
                                bonusHistoryUserInsert.getUserId(), bonusHistoryUserInsert.getMobile(), mallCard.getCardNo(),
                                mallCard.getBonus(), bonusHistoryUserInsert.getBonus(), bonusHistoryUserInsert.getBonusTime(),
                                1023, bonusHistoryUserInsert.getBhuDesc(),
                                mySendTime));

                //BonusChangeRequest bonusChangeRequest = new BonusChangeRequest();
                //bonusChangeRequest.afterBonus = mallCard.getBonus();
                //bonusChangeRequest.bonusAction = bonusHistoryUserInsert.getBonusAction();
                //bonusChangeRequest.getBonus = bonusHistoryUserInsert.getBonus();
                //bonusChangeRequest.refID = bonusHistoryUserInsert.getRefid();
                //bonusChangeRequest.desc = UrlUtil.urlEncode(bonusHistoryUserInsert.getBhuDesc());
                //bonusChangeRequest.createTime = bonusHistoryUserInsert.getBonusTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
                //bonusChangeRequest.thirdPartyCardID = mallCard.getUserId().toString();
                //apiInvokeTaskBiz.insertTask(mallCard.getGroupId(), projectIdSendMessage, MessageTypeEnum.BONUS_UPDATE_EVENT, bonusChangeRequest);

            }
        }

        messageKeeperContext.getKeeper(MessageTypeEnum.BONUS_CHANGE_EVENT)
                .save(MessageBuilder.buildBonusChangeEvent(bonusHistoryUserInsert.getGroupId(), projectIdSendMessage,
                        bonusHistoryUserInsert.getUserId(), bonusHistoryUserInsert.getRefid(),
                        BonusActionEnum.BONUS_CLEAR_REDU.getCode(), LocalDateTime.now(), "积分清零", bonusHistoryUserInsert.getBonus(),
                        mallCard.getBonus(), bonusHistoryUserInsert.getBusinessSourceId(), bonusHistoryUserInsert.getBusinessSourceData(), bonusHistoryUserInsert.getCardTypeId()));

        //apiInvokeTaskBiz.addMemberAddOrUpdateMsg(mallCard);

        //endregion

        return res;
    }
}
