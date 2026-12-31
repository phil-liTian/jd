package com.jd.mallcoo.crm.business.bonus.center;


import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.api.BonusBizCodeEnum;
import com.jd.mallcoo.crm.code.api.RiskCodeEnum;
import com.jd.mallcoo.crm.contract.response.dto.ModifyMemberBonusDTO;
import com.jd.mallcoo.crm.domain.BonusCenterEntity;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.enums.UpDeTaskTypeEnum;
import com.jd.mallcoo.crm.message.model.ConsumeBonusEvent;
import com.jd.mallcoo.crm.objmapping.EventMapping;
import com.jd.mallcoo.crm.pojo.MemberUpdeTask;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.repository.ProjectRepository;
import com.jd.mallcoo.crm.repository.dao.MemberUpdeTaskMapper;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.BooleanUtils;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Scope;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;


@Component
@Scope("prototype")
public class BonusTacticContext {
    private Logger logger = LoggerFactory.getLogger(getClass());

    @Resource
    private MemberUpdeTaskMapper memberUpdeTaskMapper;
    @Autowired
    private ProjectRepository projectRepository;

    @Autowired
    private MessageKeeperContext messageKeeperContext;

    BonusTacticSuper bonusTacticSuper;

    /**
     * 初始化
     *
     * @param bSuper
     */
    public void initTacticSuper(BonusTacticSuper bSuper) {
        this.bonusTacticSuper = bSuper;
    }

    public BizResult<ModifyMemberBonusDTO> bonusTactic(BonusCenterEntity entity) {
        //BizResult<ModifyMemberBonusDTO> res = new BizResult<>();
        if (bonusTacticSuper != null) {
            try {

                try{
                    //creator来源于CMS用户或者C端用户的昵称，会存入bonus_history_user表中的creator(32)和updator(32)字段，可能存在过长的问题，需要进行裁剪
                    String creator=entity.getCreator()==null?"": entity.getCreator().substring(0,entity.getCreator().length()>32?32: entity.getCreator().length());
                    entity.setCreator(creator);
                }catch (Exception exception){
                    //处理失败，不影响流程的进行，但是需要记录日志用以分析
                    logger.error("creator处理异常："+exception);
                }

                var result = bonusTacticSuper.Handling(entity);
                //不走后续逻辑
                if (result.bizCode == BonusBizCodeEnum.NOT_GOON.getCode()) {
                    return result;
                }

                if (result.bizCode == BizCodeEnum.SUCCESS.getCode() || result.bizCode == RiskCodeEnum.RISK_REVIEW.getCode()) {
                    //消费积分成功，且不被风控拦截，则发送“消费积分事件”，该业务不发“积分变更事件”
                    if (result.bizCode == BizCodeEnum.SUCCESS.getCode()
                            && BonusActionEnum.COST.equals(entity.getBonusAction())
                            && BooleanUtils.isNotTrue(entity.isOnlyCheck())
                            && StringUtils.isBlank(entity.getRollBackRefID())) {
                        // 退货退积分时，积分动作也是COST
                        ConsumeBonusEvent event = EventMapping.INSTANCE.toConsumeBonusEvent(entity, result.data.getGetBonus(), result.data.getBonus(), result.data.getBasicConsumeBonus(), result.data.getBonusActivityRuleInfoList());
                        messageKeeperContext.getKeeper(MessageTypeEnum.CONSUME_BONUS_EVENT).save(event);
                    }

                    //region 触发升降级
                    if (result.data.getGetBonus().compareTo(BigDecimal.ZERO) == 1 || entity.getBonusAction() == BonusActionEnum.COST) {
                        //消费在消费中触发升级
                        if (entity.getBonusAction() == BonusActionEnum.COST) {

                        } else {
                            if (result.bizCode != BonusBizCodeEnum.ABOVE_LIMIT.getCode()) {
                                Project project = projectRepository.selectById(entity.getProjectID());
                                if (project != null) {
                                    var pudt = new MemberUpdeTask();
                                    pudt.setGroupId(project.getGroupId());
                                    pudt.setMemberPoolId(project.getMemberPoolId());
                                    pudt.setProjectId(project.getId());
                                    pudt.setUserId(entity.getUserID());
                                    pudt.setUpdeTaskType(UpDeTaskTypeEnum.NORMAL.getCode());
                                    pudt.setOrderTime(LocalDateTime.now());
                                    pudt.setCalculateTime(LocalDateTime.now());
                                    pudt.setIsUpLimit(result.data == null ? false : result.data.isUpLimit());
                                    pudt.setBonusAction(entity.getBonusAction().getCode());
                                    pudt.setRefid(entity.getRefId());
                                    memberUpdeTaskMapper.insert(pudt);
                                }
                            }
                        }
                    }

                    //endregion

                    //region 队列推送
                    //BonusChangeMessage bonusChangeMessage = new BonusChangeMessage();
                    //bonusChangeMessage.setAmount(entity.getCost());
                    //bonusChangeMessage.setBonus(result.data.getBonus());
                    //bonusChangeMessage.setGetBonus(result.data.getGetBonus());
                    //bonusChangeMessage.setTotalBonus(result.data.getTotalBonus());
                    //bonusChangeMessage.setBonusAction(entity.getBonusAction().getCode());
                    //bonusChangeMessage.setCardNO(result.data.getCardNO());
                    //bonusChangeMessage.setBonusTime(entity.getBonusTime());
                    //bonusChangeMessage.setGroupId(entity.getGroupID());
                    //bonusChangeMessage.setMobile(result.data.getMobile());
                    //bonusChangeMessage.setProjectId(entity.getProjectID());
                    //bonusChangeMessage.setRefID(entity.getRefId());
                    //bonusChangeMessage.setShopID(entity.getShopID());
                    //bonusChangeMessage.setUserID(entity.getUserID());
                    //bonusChangeMessage.setUpdateTime(LocalDateTime.now());
                    //
                    //apiInvokeBiz.pointChangeNotify(bonusChangeMessage);

                    //endregion

                } else {

                }

                return result;
            } catch (Exception ex) {
                logger.error("消费积分异常", ex);
                return new BizResult(BizCodeEnum.FAIL.getCode(), ex.getMessage());
            }
        }
        return new BizResult(BonusBizCodeEnum.NO_BONUS_TACTIC.getCode(), BonusBizCodeEnum.NO_BONUS_TACTIC.getDesc());
    }
}
