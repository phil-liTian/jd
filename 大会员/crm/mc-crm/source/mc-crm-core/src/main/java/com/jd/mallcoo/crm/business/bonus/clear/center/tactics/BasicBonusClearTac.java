package com.jd.mallcoo.crm.business.bonus.clear.center.tactics;

import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.crm.business.bonus.clear.center.BonusClearTacticSuper;
import com.jd.mallcoo.crm.common.utils.UrlUtil;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.enums.BonusOrderTaskTypeEnum;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.openapi.contract.BonusClearInformLogRequest;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.BonusClearDetailsRepository;
import com.jd.mallcoo.crm.repository.BonusRepository;
import com.jd.mallcoo.crm.repository.UserRepository;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Component;
import org.springframework.transaction.annotation.Transactional;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@Component
public class BasicBonusClearTac extends BonusClearTacticSuper {

    @Resource
    private UserRepository userRepository;
    @Resource
    private BonusRepository bonusRepository;

    @Resource
    private BasicBonusClearTac basicBonusClearTac;

    @Override
    public BizResult handling(BonusOrderTask obj, BonusClearRemindInform bonusClearInform) {
        BizResult res = new BizResult();

        //region 参数判断

        List<Project> malllist = projectRepository.getProjectList(obj.getBonusPoolId());//await this.GetMallList(obj.SubGroupID);

        var malllistIds = malllist.stream().map(m -> m.getId()).collect(Collectors.toList());
        //malllist.Select(s => s.ID).ToList();

        if (!obj.getTaskType().equals(BonusOrderTaskTypeEnum.BASICBONUSCLEAR.getCode())) {
            res.setBizCode(-1);
            res.setMsg("参数错误，对应的类型错误");
            return res;
        }

        var mallCard = memberRepository.getMemberId(obj.getMemberId(), obj.getBonusPoolId(), obj.getUserId(), obj.getCardNo());
        //await _MallCardRepository.GetAsync(g => g.ID == obj.MallCardID);
        if (mallCard == null) {
            res.setBizCode(-1);
            res.setMsg("会员未查到");
            return res;
        }
        obj.setMobile(mallCard.getMobile());
        obj.setCardNo(mallCard.getCardNo());
        obj.setProjectId(mallCard.getProjectId());
        obj.setMemberId(mallCard.getId());

        //endregion

        LocalDateTime currentTime = LocalDateTime.now(); //当前时间

        List<ProjectExpireBonus> mallExpireBonusClearList = new ArrayList<>();
        List<ProjectExpireBonus> mallExpireBonusList = new ArrayList<>();

        var isBonusClearUpdateTas = bonusOrderLockBusiness.isBonusClearUpdateTas(obj.getBonusPoolId());
        if (isBonusClearUpdateTas) {
            res.setBizCode(100);
            res.setMsg("清零规则已经更改，需要等清零表计算完成方能进行清零");
            return res;

        } else {
            mallExpireBonusClearList = projectExpireBonusRepository.getMemberClearList(obj.getBonusPoolId(), obj.getUserId(), obj.getCalculateTime());
            mallExpireBonusList = mallExpireBonusClearList;
        }

        var activeProduceBonusClearlist = activeProduceBonusRepository.getMemberClearList(obj.getBonusPoolId(), obj.getUserId(), obj.getCalculateTime());
        LocalDateTime myStartTime = obj.getCalculateTime().toLocalDate().atTime(0, 0, 0);
        LocalDateTime myEndTime = myStartTime.plusDays(1).plus(-1, ChronoUnit.MILLIS);
        //查询当天是否有清零，如果当天有清零则返回
        BonusHistoryUser bonusHistoryUserClearBonus = bonusHistoryUserRepository.selectUserOneBonusClear(obj.getBonusPoolId(), obj.getUserId(), myStartTime, myEndTime);
        if (bonusHistoryUserClearBonus != null) {
            res.setMsg("已经清零，无需再清理");
            return res;
        }

        //region 事物开始

        mallExpireBonusClearList = mallExpireBonusList.stream().filter(f -> f.getExpireTime() != null && f.getExpireTime().isBefore(obj.getCalculateTime().plus(-1, ChronoUnit.MILLIS))).collect(Collectors.toList());

        if (mallExpireBonusClearList.size() == 0 && activeProduceBonusClearlist.size() == 0) {
            res.setMsg("无需清理");
            return res;
        }

        BigDecimal bonusClear = new BigDecimal("0");

        long projectIdSendMessage = 0;
        Map<Long, BigDecimal> projectClearDetail = new LinkedHashMap<>();

        //如果存在需要清除的积分

        //region 当有基础积分清零的时候
        if (mallExpireBonusClearList.size() > 0) {
            var mallExpireBonusClearListSum = mallExpireBonusClearList.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
            bonusClear = bonusClear.add(mallExpireBonusClearListSum);
            projectIdSendMessage = mallExpireBonusClearList.get(0).getProjectId();
            for (var item : mallExpireBonusClearList) {
                if (projectClearDetail.containsKey(item.getProjectId())) {
                    var myval = projectClearDetail.get(item.getProjectId()).add(item.getSurplusBonus());
                    projectClearDetail.remove(item.getProjectId());
                    projectClearDetail.put(item.getProjectId(), myval);
                } else {
                    projectClearDetail.put(item.getProjectId(), item.getSurplusBonus());
                }
            }
        }
        //endregion

        //region 当有活动积分清零的时候
        if (activeProduceBonusClearlist.size() > 0) {
            var activeProduceBonusClearlistSum = activeProduceBonusClearlist.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
            bonusClear = bonusClear.add(activeProduceBonusClearlistSum);
            if (projectIdSendMessage == 0) {
                projectIdSendMessage = activeProduceBonusClearlist.get(0).getProjectId();
            }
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
        //endregion

        //region 清楚清零数据

        //修改会员总积分
        boolean updateMemberBonus = bonusRepository.updateMemberBonus(obj.getGroupId(), obj.getBonusPoolId(), obj.getUserId(), bonusClear, currentTime);
        if (!updateMemberBonus) {
            res.setBizCode(201);
            res.setMsg("积分不够扣");
            return res;
        }
        String mybhDesc = mallExpireBonusClearList.size() > 0 ? "积分清零" : "积分清零（活动积分单独清零）";
        //region bonusHistoryUserInsert赋值
        var bonusHistoryUserInsert = setBonusHistoryUser(obj, bonusClear, currentTime, mallCard, mybhDesc);
        if (projectClearDetail.size() == 1) {
            Map.Entry<Long, BigDecimal> entry = projectClearDetail.entrySet().stream().findFirst().get();
            bonusHistoryUserInsert.setProjectId(entry.getKey());
        }

        //endregion

        //增加积分变更记录
        basicBonusClearTac.SaveBonusHistoryUser(bonusHistoryUserInsert, projectClearDetail);

        //region  加入积分订单化Task

        for (var mallExpireBonuse : mallExpireBonusClearList) {
            //region bonusOrderTaskObj赋值
            BonusOrderTask bonusOrderTaskObj = setBonusOrderTask(obj, new BigDecimal("-" + mallExpireBonuse.getSurplusBonus().toString()), mallExpireBonuse.getProjectId(), mallExpireBonuse.getMemberId(), bonusHistoryUserInsert, BonusOrderTaskTypeEnum.BASICBONUSCLEAR, obj.getBonusExpireTime());
            //endregion

            bonusOrderTaskRepository.insert(bonusOrderTaskObj);
            bonusOrderMemberTaskRepository.insertUpdateInc(obj.getBonusPoolId(), obj.getUserId(), obj.getMemberId(), 1);
//            bonusOrderLockBusiness.addUserBonusLock(obj.getGroupId(), obj.getBonusPoolId(), obj.getUserId(), obj.getMemberId(), 1);
        }

        for (var mc : activeProduceBonusClearlist) {
            //region bonusOrderTaskObj赋值
            BonusOrderTask bonusOrderTaskObj = setBonusOrderTask(obj, new BigDecimal("-" + mc.getSurplusBonus().toString()), mc.getProjectId(), mc.getMemberId(), bonusHistoryUserInsert, BonusOrderTaskTypeEnum.ACTIVITYBONUSCLEAR, mc.getExpireTime());
            //endregion
            bonusOrderTaskRepository.insert(bonusOrderTaskObj);
            bonusOrderMemberTaskRepository.insertUpdateInc(obj.getBonusPoolId(), obj.getUserId(), obj.getMemberId(), 1);
//            bonusOrderLockBusiness.addUserBonusLock(obj.getGroupId(), obj.getBonusPoolId(), obj.getUserId(), obj.getMemberId(), 1);
        }
        //endregion

        //region 发送队列和通知Mp

        mallCard = memberRepository.getMemberId(obj.getMemberId(), obj.getBonusPoolId(), obj.getUserId(), obj.getCardNo());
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
                LocalDateTime mySendTime = LocalDateTime.now().toLocalDate().atTime(mySendMessageTime.getHour(), mySendMessageTime.getMinute(), mySendMessageTime.getSecond());
                messageKeeperContext.getKeeper(MessageTypeEnum.BONUS_CHANGE_BIZ_MSG)
                        .save(MessageBuilder.buildBonusChangeMsg(bonusHistoryUserInsert.getGroupId(), projectIdSendMessage,
                                bonusHistoryUserInsert.getUserId(), bonusHistoryUserInsert.getMobile(), mallCard.getCardNo(),
                                mallCard.getBonus(), bonusHistoryUserInsert.getBonus(), bonusHistoryUserInsert.getBonusTime(),
                                1023, bonusHistoryUserInsert.getBhuDesc(),
                                mySendTime));

            }
        }

        messageKeeperContext.getKeeper(MessageTypeEnum.BONUS_CHANGE_EVENT)
                .save(MessageBuilder.buildBonusChangeEvent(bonusHistoryUserInsert.getGroupId(), projectIdSendMessage,
                        bonusHistoryUserInsert.getUserId(), bonusHistoryUserInsert.getRefid(),
                        BonusActionEnum.BONUS_CLEAR_REDU.getCode(), LocalDateTime.now(), "积分清零", bonusHistoryUserInsert.getBonus(),
                        mallCard.getBonus(), bonusHistoryUserInsert.getBusinessSourceId(), bonusHistoryUserInsert.getBusinessSourceData(), bonusHistoryUserInsert.getCardTypeId()));

        //endregion

        //endregion

        //endregion 事物结束

        return res;

    }
}
