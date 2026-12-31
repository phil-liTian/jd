package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.api.RiskCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.sequence.AutoIncrementBiz;
import com.jd.mallcoo.crm.common.sequence.IdTypeEnum;
import com.jd.mallcoo.crm.contract.request.consume.ConsumeRequest;
import com.jd.mallcoo.crm.contract.response.dto.ConsumeDTO;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.message.api.UserInfoUpdateApiEvent;
import com.jd.mallcoo.crm.mp.client.CrmServiceApi;
import com.jd.mallcoo.crm.mp.contract.request.MemberUpRemindRuleRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.ConsumePayDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.CsTicketBonusDetailDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeCheckUtils;
import com.jd.mallcoo.crm.mp.domain.CsTicketBonusInsertParam;
import com.jd.mallcoo.crm.mp.domain.CsTicketBonusPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.MemberSimple;
import com.jd.mallcoo.crm.mp.objmapping.CsTicketBonusMapping;
import com.jd.mallcoo.crm.mp.objmapping.MemberMapping;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Optional;

/**
 * 客服台积分服务
 *
 * @author YUANCHENGMAN
 * @date 2020-09-21
 */
@Service
public class CsTicketBonusService {

    private static final String TABLE_NAME = "CsTicketBonus";
    private static final String FIELD_NAME = "CsTicketBonusIncNo";

    @Resource
    private CsTicketBonusRepository csTicketBonusRepository;

    @Resource
    private UserRepository userRepository;

    @Resource
    private MemberRepository memberRepository;

    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private ShopRepository shopRepository;

    @Resource
    private BonusConfigRepository bonusConfigRepository;

    @Resource
    private AutoIncrementBiz autoIncrementBiz;

    @Resource
    private BonusRepository bonusRepository;

    @Resource
    private CrmServiceApi crmServiceApi;
    @Resource
    private OrganizeRepository organizeRepository;
    @Resource
    private ExportTaskMpRepository exportTaskMpRepository;

    /**
     * 分页查询客服台积分列表
     *
     * @param param 查询参数
     * @return
     */
    public Page<CsTicketBonus> getPage(CsTicketBonusPageQueryParam param) {
        List<CsTicketBonus> list = new ArrayList<>();
        long totalCount = csTicketBonusRepository.selectCountByCondition(param);
        if (totalCount > 0) {
            list = csTicketBonusRepository.selectListByCondition(param);
        }
        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    /**
     * 新增或更新客服台积分
     *
     * @param param 参数
     * @return
     */
    public BizResult insertOrUpdateCsTicketBonus(CsTicketBonusInsertParam param) {

        //支付方式校验
        if(param.getConsumePay()!=null && param.getConsumePay().size()>0)
        {
            var invalid=param.getConsumePay().stream().filter(x->x.getAmount()==null || x.getAmount().compareTo(BigDecimal.ZERO)<1).findFirst().orElse(null);
            if(invalid!=null)
            {
                throw new BizException(MpBizCodeEnum.PAYTYPE_AMOUNT_INVALID);
            }

            invalid=param.getConsumePay().stream().filter(x->x.getPayType()==null || x.getPayType()==0).findFirst().orElse(null);
            if(invalid!=null)
            {
                throw new BizException(MpBizCodeEnum.PAYTYPE_ENUM_INVALID);
            }
        }

        User user = userRepository.selectById(param.getUserId());
        if (user == null || user.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.USER_NOT_EXISTS);
        }

        Member member = memberRepository.selectById(param.getMemberId());
        if (member == null || member.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.MEMBER_NOT_EXISTS);
        }

        Project project = projectRepository.selectById(param.getProjectId());
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS);
        }

        Shop shop = shopRepository.getById(param.getShopId());
        if (shop == null || !shop.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            throw new BizException(MpBizCodeEnum.SHOP_NOT_EXISTS);
        }

        int limitDays = 7;
        BonusConfig bonusConfig = bonusConfigRepository.selectByPoolOrProject(member.getGroupId(), param.getProjectId(), null);
        if (bonusConfig != null && bonusConfig.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            limitDays = bonusConfig.getBonusExDeadline();
        }

        LocalDateTime compareTime = LocalDateTime.now();
        CsTicketBonus csTicketBonus = null;
        if (param.getId() != null) {
            csTicketBonus = csTicketBonusRepository.selectById(param.getId());
            if (csTicketBonus != null && csTicketBonus.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
                compareTime = csTicketBonus.getCreateTime();
            } else {
                throw new BizException(MpBizCodeEnum.CS_TICKET_BONUS_NOT_EXISTS);
            }
        }

        if (param.getTradeTime().plusDays(limitDays).isBefore(compareTime)) {
            return new BizResult(MpBizCodeEnum.CS_TICKET_BONUS_OUTOF_LIMIT_DAYS.getCode(), "消费时间超出有效期" + limitDays + "天");
        }

        Long csTicketBonusIncNo = autoIncrementBiz.getMaxIdFromDB(TABLE_NAME, FIELD_NAME, param.getProjectId(), IdTypeEnum.PROJECT);
        String refId = "crm_" + csTicketBonusIncNo;

        // 调用 openapi 接口
        ConsumeRequest consumeRequest = buildConsumeRequest(param, refId);
        ResultVO<BizResult<ConsumeDTO>> consumeResult = crmServiceApi.consume(consumeRequest);
        if (consumeResult.code != 1) {
            return new BizResult(consumeResult.code, consumeResult.msg);
        }
        if (consumeResult.data.getBizCode() != 1 && consumeResult.data.getBizCode() != RiskCodeEnum.RISK_REVIEW.getCode()) {
            return new BizResult(consumeResult.data.getBizCode(), "积分操作失败," + consumeResult.data.getMsg());
        }

        if (csTicketBonus != null) {
            update(param, shop, csTicketBonus);
        } else {
            ConsumeDTO consumeDTO = Optional.ofNullable(consumeResult.data.getData()).orElse(new ConsumeDTO());
            insert(param, member, project, shop, refId, consumeDTO.getBonus());
        }

        if (consumeResult.data.getBizCode() == RiskCodeEnum.RISK_REVIEW.getCode()) {
            return new BizResult(consumeResult.data.getBizCode(), "操作成功," + consumeResult.data.getMsg());
        }

        return new BizResult();
    }

    /**
     * 查询客服台积分详情
     *
     * @param id 客服台积分id
     * @return
     */
    public CsTicketBonusDetailDTO getDetail(Long id) {
        CsTicketBonus csTicketBonus = csTicketBonusRepository.selectById(id);
        if (csTicketBonus == null || !csTicketBonus.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            return null;
        }

        CsTicketBonusDetailDTO dto = CsTicketBonusMapping.INSTANCE.toDetailDTO(csTicketBonus);
        Project project = projectRepository.selectById(csTicketBonus.getProjectId());
        dto.setProjectName(project == null ? null : project.getPjName());
        Member member = memberRepository.selectById(csTicketBonus.getMemberId());
        if (member != null) {
            Bonus bonus = bonusRepository.selectBonusByUserIdBonusPoolId(project.getGroupId(), project.getBonusPoolId(), member.getUserId());
            MemberSimple simple = MemberMapping.INSTANCE.toSimple(member);
            simple.setBonus(bonus == null ? null : bonus.getBonus());
            dto.setMember(MemberMapping.INSTANCE.toSimpleDTO(simple));
        }

        //客服台录入的支付方式
        if(StringUtils.isNotEmpty(csTicketBonus.getPayTypes()))
        {
            List<ConsumePayDTO>  consumePayDTOS = JsonUtil.json2List(csTicketBonus.getPayTypes(), ConsumePayDTO.class);
            dto.setConsumePays(consumePayDTOS);
        }

        return dto;
    }

    private ConsumeRequest buildConsumeRequest(CsTicketBonusInsertParam param, String refId) {
        ConsumeRequest consumeRequest = new ConsumeRequest();
        consumeRequest.setRefID(refId);
        consumeRequest.setProjectId(param.getProjectId());
        consumeRequest.setShopID(param.getShopId());
        consumeRequest.setAmount(param.getAmount());
        consumeRequest.setTotalAmount(param.getAmount());
        consumeRequest.setTradeSerialNo(param.getTradeSerialNo());
        consumeRequest.setTradeTime(param.getTradeTime());
        consumeRequest.setUserId(param.getUserId());
        consumeRequest.setDeviceID(param.getDeviceId());
        consumeRequest.setConsBonusOrigin(ConsBonusOriginEnum.CRM_RECORD.getCode());
        consumeRequest.setDesc(param.getRemark());
        consumeRequest.setBusinessSourceID("204"); //后台录入时，固定传204

        if(param.getConsumePay()!=null && param.getConsumePay().size()>0)
        {
            var consumePayList=CsTicketBonusMapping.INSTANCE.toConsumePayList(param.getConsumePay());
            consumeRequest.setConsumePay(consumePayList);
        }

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        consumeRequest.setOpreateUserID(currentUser.getId());
        consumeRequest.setOpreateUserName(currentUser.getName());
        return consumeRequest;
    }

    private void insert(CsTicketBonusInsertParam param, Member member, Project project, Shop shop, String refId, BigDecimal bonus) {
        CsTicketBonus csTicketBonus = new CsTicketBonus();
        csTicketBonus.setGroupId(project.getGroupId());
        csTicketBonus.setProjectId(project.getId());
        csTicketBonus.setMemberPoolId(member.getMemberPoolId());
        csTicketBonus.setBonusPoolId(project.getBonusPoolId());
        csTicketBonus.setShopId(param.getShopId());
        csTicketBonus.setShopName(shop.getName());
        csTicketBonus.setUserId(member.getUserId());
        csTicketBonus.setUserName("");
        csTicketBonus.setMemberId(member.getId());
        csTicketBonus.setMobile(member.getMobile());
        csTicketBonus.setCardNo(member.getCardNo());
        csTicketBonus.setCsTicketBonusIncNo(refId);
        csTicketBonus.setCsTicketPhoto("");
        csTicketBonus.setDeviceId(param.getDeviceId());
        csTicketBonus.setSerialNo(param.getTradeSerialNo());
        csTicketBonus.setAmount(param.getAmount());
        csTicketBonus.setBonus(bonus);
//        csTicketBonus.setPosTicketBonusStatus(PosTicketBonusStatusEnum.APPROVED.getCode());
        csTicketBonus.setApprovedTime(LocalDateTime.now());
        csTicketBonus.setVerifyTime(LocalDateTime.now());
        csTicketBonus.setApprovedId(0L);
        csTicketBonus.setApprover("");
        csTicketBonus.setVerifyMsg("");
        csTicketBonus.setVerifyErrCode(0);
        csTicketBonus.setRemark(param.getRemark());
        csTicketBonus.setBonusAction(BonusActionEnum.COST.getCode());
        csTicketBonus.setTradeTime(param.getTradeTime());

        if(param.getConsumePay()!=null && param.getConsumePay().size()>0) {
            String payTypes = JsonUtil.serialize(param.getConsumePay());
            csTicketBonus.setPayTypes(payTypes);
        }
        else
        {
            csTicketBonus.setPayTypes("");
        }

        csTicketBonusRepository.insert(csTicketBonus);
    }

    private void update(CsTicketBonusInsertParam param, Shop shop, CsTicketBonus csTicketBonus) {
        csTicketBonus.setShopId(param.getShopId());
        csTicketBonus.setShopName(shop.getName());
        csTicketBonus.setDeviceId(param.getDeviceId());
        csTicketBonus.setSerialNo(param.getTradeSerialNo());
        csTicketBonus.setAmount(param.getAmount());
        //csTicketBonus.setBonus(new BigDecimal("0"));
        csTicketBonus.setRemark(param.getRemark());
        csTicketBonus.setTradeTime(param.getTradeTime());

        if(param.getConsumePay()!=null && param.getConsumePay().size()>0) {
            String payTypes = JsonUtil.serialize(param.getConsumePay());
            csTicketBonus.setPayTypes(payTypes);
        }
        else
        {
            csTicketBonus.setPayTypes("");
        }

        csTicketBonusRepository.updateById(csTicketBonus);
    }

    public boolean ExportCsTicketBonusList(CsTicketBonusPageQueryParam param) {
        Organize organize = organizeRepository.selectById(param.getGroupId());
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getCode(), MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getDesc());
        }
        Project project = projectRepository.selectById(param.getProjectId());
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
        }
        StringBuilder sqlBuilder = new StringBuilder();
        if (StringUtils.isNotEmpty(param.getMobile())) {
            sqlBuilder.append(MessageFormat.format(" and cb.mobile=''{0}''", param.getMobile()));
        }
        if (StringUtils.isNotEmpty(param.getCardNo())) {
            sqlBuilder.append(MessageFormat.format(" and cb.card_no=''{0}''", param.getCardNo()));
        }
        if (param.getApprovedTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and cb.approved_time>=''{0}''", param.getApprovedTimeStart()));
        }
        if (param.getApprovedTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and cb.approved_time<''{0}''", param.getApprovedTimeEnd()));
        }
        if (param.getTradeTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and cb.trade_time>=''{0}''", param.getTradeTimeStart()));
        }
        if (param.getTradeTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and cb.trade_time<''{0}''", param.getTradeTimeEnd()));
        }
        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(param.getGroupId());
        task.setProjectId(param.getProjectId());
        task.setTaskType(ExportTaskTypeEnum.CSTICKETBONUSLIST.getCode());
        task.setTaskName(ExportTaskTypeEnum.CSTICKETBONUSLIST.getDesc());
        task.setExportDataSource(MessageFormat.format("{0}-{1}", organize.getName(), project.getPjName()));
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(DesensitizeCheckUtils.getDataControl());
        return exportTaskMpRepository.insert(task);
    }
}
