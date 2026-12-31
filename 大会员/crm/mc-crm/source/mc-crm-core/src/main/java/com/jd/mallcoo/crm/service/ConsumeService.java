package com.jd.mallcoo.crm.service;

import com.google.common.collect.ImmutableMap;
import com.jd.mallcoo.bizlock.aop.annotation.BizLock;
import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.business.ConsumeBiz;
import com.jd.mallcoo.crm.business.ReturnConsumeBiz;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticContext;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticFactory;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticSuper;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.api.BonusBizCodeEnum;
import com.jd.mallcoo.crm.code.api.ConsumeCodeEnum;
import com.jd.mallcoo.crm.code.api.MemberCodeEnum;
import com.jd.mallcoo.crm.code.api.RiskCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.sequence.AutoIncrementBiz;
import com.jd.mallcoo.crm.contract.request.*;
import com.jd.mallcoo.crm.contract.request.consume.ConsumeRequest;
import com.jd.mallcoo.crm.contract.request.consume.SerialNumberStrong;
import com.jd.mallcoo.crm.contract.request.consume.SerialNumberWeak;
import com.jd.mallcoo.crm.contract.response.dto.*;
import com.jd.mallcoo.crm.domain.BonusCenterEntity;
import com.jd.mallcoo.crm.domain.GetConsumeBonusEntity;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.domain.ReturnConsumeBonusModel;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.objmapping.*;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.pojo.json.BonusActivityRuleInfo;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class ConsumeService {

    //region 注入
    @Autowired
    private ConsumeService self;
    /**
     * 项目仓储
     */
    @Autowired
    private ProjectRepository projectRepository;
    @Autowired
    private ConsBonusHistoryRepository consBonusHistoryRepository;
    @Autowired
    private ReturnBonusHistoryRepository returnBonusHistoryRepository;
    @Autowired
    private ReturnBonusRuleRepository returnBonusRuleRepository;
    @Autowired
    private MemberUpDeTaskRepository memberUpDeTaskRepository;
    @Autowired
    private ReturnConsumeBiz returnConsumeBiz;
    @Autowired
    private ConsumeBiz consumeBiz;
    @Autowired
    private ShopRepository shopRepository;
    @Autowired
    private UserRepository userRepository;
    @Autowired
    private BonusRepository bonusRepository;
    @Autowired
    private AutoIncrementBiz autoIncrementBiz;
    @Autowired
    private BonusTacticFactory bonusTacticFactory;
    @Autowired
    private BonusTacticContext bonusTacticContext;
    @Autowired
    private MemberRepository memberRepository;
    @Autowired
    private ConsumeRepository consumeRepository;
    @Autowired
    private ConsumeSkuRepository consumeSkuRepository;
    @Autowired
    private ConsumePromotionRepository consumePromotionRepo;
    @Autowired
    private ConsumePayRepository consumePayRepository;
    @Autowired
    private ReturnConsumePayRepository returnConsumePayRepository;
    @Autowired
    private MessageKeeperContext messageKeeperContext;
    @Autowired
    private MemberCardConfigRepository memberCardConfigRepository;
    @Autowired
    private BonusHistoryUserRepository bonusHistoryUserRepository;
    @Autowired
    private MemberPreDeTaskRepository memberPreDeTaskRepository;
    @Autowired
    private GradeRecordRepository gradeRecordRepository;
    @Autowired
    private BonusConfigRepository bonusConfigRepository;

    //endregion

    private Map<Integer, String> channelMap = new ImmutableMap.Builder<Integer, String>()
            .put(ReturnChannelTypeEnum.ALI_PAY.getCode(), "口碑")
            .put(ReturnChannelTypeEnum.OPEN_INTERFACE.getCode(), "开放平台")
            .put(ReturnChannelTypeEnum.BONUS_MALL.getCode(), "积分商城")
            .put(ReturnChannelTypeEnum.T_MALL_CLOUD_MALL.getCode(), "天猫云Mall")
            .put(ReturnChannelTypeEnum.WEI_XIN_MALL.getCode(), "微信商圈")
            .put(ReturnChannelTypeEnum.PAY_BILL.getCode(), "买单")
            .put(ReturnChannelTypeEnum.YUNSHANFU.getCode(), "云闪付商圈")
            .put(ReturnChannelTypeEnum.AIPHOTOBONUS.getCode(), "AI识别拍照积分")
            .put(ReturnChannelTypeEnum.MTSHOP.getCode(), "美团支付即积分(团单)")
            .put(ReturnChannelTypeEnum.DPSHOP.getCode(), "点评支付即积分(团单)")
            .build();

    /**
     * 消费接口
     *
     * @param request
     * @return
     */
    //@StopDuplicateSubmitAop(prefix = "consume", keys = {"projectId", "userId", "shopID", "amount", "tradeTime"})
    @BizLock(nameTemplate = {"request.projectId", "request.userId", "request.shopID", "request.amount", "request.tradeTime"})
    public BizResult<ConsumeDTO> consume(ConsumeRequest request) {
        BizResult<ConsumeDTO> result = new BizResult<>();
        //region 参数判断
        if (request.getShopID() == null) {
            request.setShopID(0L);
        }
        if (request.getProjectId().equals(0L) || request.getUserId() == null || request.getUserId().equals(0L) || request.getTradeTime() == null || (request.getShopID() == 0L && StringUtils.isEmpty(request.getShopCode()))) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        if (request.getTradeTime().isAfter(LocalDateTime.now().plusDays(2))) {
            return new BizResult(BizCodeEnum.FAIL.getCode(), "消费时间有误");
        }
        //endregion
        Consume consume = null;
        SerialNumberStrong serialNumberStrong = null;
        SerialNumberWeak serialNumberWeak = null;
        Project project = projectRepository.selectById(request.getProjectId());
        if (project != null && project.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            return new BizResult(BizCodeEnum.PROJECT_NOT_NORMAL.getCode(), BizCodeEnum.PROJECT_NOT_NORMAL.getDesc());
        }
        Member member = memberRepository.getNormalMember(project.getGroupId(), project.getMemberPoolId(), request.getUserId());
        if (member == null) {
            return new BizResult(MemberCodeEnum.MEMBER_NOT_NORMAL.getCode(), MemberCodeEnum.MEMBER_NOT_NORMAL.getDesc());
        }

        //消费时间校验(默认)
        int limitDays = 7;
        BonusConfig bonusConfig = bonusConfigRepository.GetBonusConfig(project.getBonusPoolId());
        if (bonusConfig != null && bonusConfig.getBizStatus().equals(BizStatusEnum.NORMAL.getCode()) && bonusConfig.getBonusExDeadline() != null && bonusConfig.getBonusExDeadline() > 0) {
            limitDays = bonusConfig.getBonusExDeadline();
        }
        LocalDateTime submitTime=request.getSubmitTime()!=null? request.getSubmitTime():LocalDateTime.now();
        if (request.getTradeTime().plusDays(limitDays).isBefore(submitTime)) {
            return new BizResult(BizCodeEnum.FAIL.getCode(), "消费时间超出有效期" + limitDays + "天");
        }
        //#region serialNumberStrong和serialNumberWeak判断赋值根据request.TradeNO为空判断

        if (!StringUtils.isEmpty(request.getTradeNO())) {

            serialNumberStrong = new SerialNumberStrong();
            serialNumberStrong.setProjectId(request.getProjectId());
            serialNumberStrong.setShopId(request.getShopID());
            serialNumberStrong.setShopCode(request.getShopCode());
            serialNumberStrong.setTradeNo(request.getTradeNO());

        } else {
            serialNumberWeak = new SerialNumberWeak();
            serialNumberWeak.setProjectId(request.getProjectId());
            serialNumberWeak.setShopId(request.getShopID());
            serialNumberWeak.setShopCode(request.getShopCode());
            serialNumberWeak.setAmount(request.getAmount());
            serialNumberWeak.setTradeTime(request.getTradeTime());
            serialNumberWeak.setDeviceId(request.getDeviceID());
            serialNumberWeak.setTradeSerialNo(request.getTradeSerialNo());
            serialNumberWeak.setAmount(request.getAmount());
        }

        //#endregion

        //region  request.ShopCode和request.ShopID判断赋值
        //判重需要
        if (!request.getShopID().equals(0L)) {
            var shop = shopRepository.getOne(request.getProjectId(), request.getShopID());
            if (shop == null) {
                return new BizResult(BizCodeEnum.SHOP_NOT_NORMAL.getCode(), BizCodeEnum.SHOP_NOT_NORMAL.getDesc());
            }
            request.setShopCode(shop.getShopCode());
        } else if (!StringUtils.isEmpty(request.getShopCode())) {
            var shop = shopRepository.GetOneByCode(request.getProjectId(), request.getShopCode());
            if (shop != null) {
                request.setShopID(shop.getId());
            }
        }
        //endregion

        //region consume查询赋值

        if (!StringUtils.isEmpty(request.getRefID())) {
            consume = consumeRepository.GetOneByShopIdRefID(request.getProjectId(), request.getShopID(), request.getRefID());
        }

        if (consume == null) {
            consume = consumeBiz.GetConsumeHistory(serialNumberStrong, serialNumberWeak, request.getUserId(), request.getConsBonusOrigin(), request.getAppChannelID());
        }
        //endregion
        if (consume != null) {
            if (!consume.getUserId().equals(0L) && !request.getUserId().equals(0L) && !consume.getUserId().equals(request.getUserId())) {
                return new BizResult(ConsumeCodeEnum.ORDER_USED_OTHER.getCode(), ConsumeCodeEnum.ORDER_USED_OTHER.getDesc());
            } else {
                if (!StringUtils.isEmpty(request.getRefID())) {
                    if (request.getRefID().equals(consume.getRefId())) {
                        //进入积分任务执行幂等积分
                    } else {
                        return new BizResult(BizCodeEnum.REPEAT_SUBMIT.getCode(), BizCodeEnum.REPEAT_SUBMIT.getDesc());
                    }
                }

            }
            boolean isUseNewPara = true;
            //验证消费是否完成
            if (consume != null && consume.getIsComplate().equals(0)) {
                isUseNewPara = false;
            }
            if (isUseNewPara) {
                if (!StringUtils.isEmpty(request.getTradeSerialNo())) {
                    consume.setTradeSerialNo(request.getTradeSerialNo());
                }

                if (!StringUtils.isEmpty(request.getTradeNO())) {
                    consume.setTradeNo(request.getTradeNO());
                }

                if (!StringUtils.isEmpty(request.getDeviceID())) {
                    consume.setDeviceId(request.getDeviceID());
                }

                if (!request.getAmount().equals(BigDecimal.ZERO)) {
                    consume.setAmount(request.getAmount());
                }

                if (!StringUtils.isEmpty(request.getDesc())) {
                    consume.setcDesc(request.getDesc());
                }

                if (!request.getShopID().equals(0L)) {
                    consume.setShopId(request.getShopID());
                }

                if (!StringUtils.isEmpty(request.getShopCode())) {
                    consume.setShopCode(request.getShopCode());
                }

                if (request.getTradeTime() != null) {
                    consume.setTradeTime(request.getTradeTime());
                }
                if (!CollectionUtils.isEmpty(request.getConsumePhotoList())) {
                    consume.setConsumePhotoList(request.getConsumePhotoList());
                }
            }

        } else {
            //region consume new 赋值
            consume = new Consume();
            consume.setProjectId(request.getProjectId());
            consume.setShopId(request.getShopID());
            consume.setShopCode(request.getShopCode());
            consume.setUserId(request.getUserId());
            consume.setAmount(request.getAmount());
            consume.setTradeNo(request.getTradeNO());
            consume.setTradeSerialNo(request.getTradeSerialNo());
            consume.setRefId(request.getRefID());
            consume.setTradeTime(request.getTradeTime());
            consume.setDeviceId(request.getDeviceID());
            consume.setcDesc(request.getDesc());
            consume.setIsComplate(1);
            consume.setOther(request.getOther());
            consume.setConsBonusorigin(request.getConsBonusOrigin());
            consume.setChannel1(request.getChannel1());
            consume.setChannel2(request.getChannel2());
            consume.setChannel3(request.getChannel3());
            consume.setGroupId(project.getGroupId());
            consume.setMemberId(project.getMemberPoolId());
            consume.setTotalAmount(request.getTotalAmount());
            consume.setPromotionAmount(request.getPromotionAmount());
            consume.setBusinessSourceId(request.getBusinessSourceID());
            consume.setBusinessSourceData(request.getBusinessSourceData());
            consume.setAppChannelID(request.getAppChannelID());
            consume.setAppChannelName(request.getAppChannelName());
            consume.setConsumePhotoList(request.getConsumePhotoList());
            //endregion
        }
        if (consume == null) {
            return result;
        }

        consume.setCreater(request.getOpreateUserName());
        consume.setCreaterId(request.getOpreateUserID());
        consume.setUpdater(request.getOpreateUserName());
        consume.setUpdaterId(request.getOpreateUserID());

        //#region consume数据操作（Insert,Update）

        if (consume.getId() != null && consume.getId().compareTo(Long.valueOf(0)) == 1) {

            consume.setUpdateTime(LocalDateTime.now());
            consumeRepository.updateOne(consume);
        } else {
            String tradeid = "comsume_";
            tradeid += autoIncrementBiz.getTradeID(request.getProjectId()).toString();
            consume.setTradeId(tradeid);
            consumeRepository.insertOne(consume);

            //#region 消费商品信息添加

            if (!CollectionUtils.isEmpty(request.getConsumeSku())) {
                List<ConsumeSku> listInsertConsumeSkus = new ArrayList<>();

                //#region listInsertConsumeSkus赋值

                for (var consumeSkuRequest : request.getConsumeSku()) {
                    ConsumeSku objConsumeSkuAdd = new ConsumeSku();

                    objConsumeSkuAdd.setProjectId(consume.getProjectId());
                    objConsumeSkuAdd.setGroupId(consume.getGroupId());
                    objConsumeSkuAdd.setBizStatus(BizStatusEnum.NORMAL.getCode());
                    objConsumeSkuAdd.setCreater(consume.getCreater());
                    objConsumeSkuAdd.setCreaterId(consume.getCreaterId());
                    objConsumeSkuAdd.setTradeId(consume.getTradeId());
                    objConsumeSkuAdd.setUpdater(consume.getUpdater());
                    objConsumeSkuAdd.setUpdaterId(consume.getUpdaterId());
                    objConsumeSkuAdd.setCreateTime(consume.getCreateTime());
                    objConsumeSkuAdd.setUpdateTime(consume.getUpdateTime());
                    objConsumeSkuAdd.setDealWithAmount(consumeSkuRequest.getDealWithAmount());
                    objConsumeSkuAdd.setDiscountsAmount(consumeSkuRequest.getDiscountsAmount());
                    objConsumeSkuAdd.setBizRemark(consumeSkuRequest.getRemark());
                    objConsumeSkuAdd.setGoodsName(consumeSkuRequest.getGoodsName());
                    objConsumeSkuAdd.setGoodsNumber(consumeSkuRequest.getGoodsTotalPrice());
                    objConsumeSkuAdd.setGoodsTotalPrice(consumeSkuRequest.goodsTotalPrice);
                    objConsumeSkuAdd.setGoodsType(consumeSkuRequest.getGoodsType());
                    objConsumeSkuAdd.setGoodsUnitCost(consumeSkuRequest.getGoodsUnitCost());
                    objConsumeSkuAdd.setSkuNumber(consumeSkuRequest.getSkuNumber());

                    listInsertConsumeSkus.add(objConsumeSkuAdd);
                }

                //#endregion
                consumeSkuRepository.insertBatch(listInsertConsumeSkus);
            }

            //#endregion

            //#region 消费优惠表添加

            if (!CollectionUtils.isEmpty(request.getConsumePromotion())) {
                List<ConsumePromotion> listInsertConsumePromotion = new ArrayList<>();
                for (var cp_model : request.getConsumePromotion()) {
                    ConsumePromotion objConsumePromotionAdd = new ConsumePromotion();
                    {
                        objConsumePromotionAdd.setProjectId(consume.getProjectId());
                        objConsumePromotionAdd.setMemberId(consume.getMemberId());
                        objConsumePromotionAdd.setGroupId(consume.getGroupId());

                        objConsumePromotionAdd.setBizStatus(BizStatusEnum.NORMAL.getCode());
                        objConsumePromotionAdd.setCreaterId(consume.getCreaterId());
                        objConsumePromotionAdd.setCreater(consume.getcDesc());
                        objConsumePromotionAdd.setTradeId(consume.getTradeId());
                        objConsumePromotionAdd.setUpdater(consume.getUpdater());
                        objConsumePromotionAdd.setUpdaterId(consume.getUpdaterId());

                        objConsumePromotionAdd.setCreateTime(consume.getCreateTime());
                        objConsumePromotionAdd.setUpdateTime(consume.getUpdateTime());
                        objConsumePromotionAdd.setTradeNo(consume.getTradeNo());
                        objConsumePromotionAdd.setTradeSerialNo(consume.getTradeSerialNo());
                        objConsumePromotionAdd.setConsumeId(consume.getId());
                        objConsumePromotionAdd.setAmount(cp_model.getAmount());
                        objConsumePromotionAdd.setCpDesc(cp_model.getDesc());
                        objConsumePromotionAdd.setNo(cp_model.getNo());
                        objConsumePromotionAdd.setPromotionType(cp_model.getPromotionType());
                        objConsumePromotionAdd.setRuleNo(cp_model.getRuleNo());
                    }
                    ;
                    listInsertConsumePromotion.add(objConsumePromotionAdd);
                }

                consumePromotionRepo.insertBatch(listInsertConsumePromotion);
            }


            //#endregion

            //#region 消费支付表添加

            if (!CollectionUtils.isEmpty(request.getConsumePay())) {
                List<ConsumePay> listInsertConsumePromotion = new ArrayList<>();
                for (var cp_model : request.getConsumePay()) {
                    ConsumePay objConsumePromotionAdd = new ConsumePay();

                    objConsumePromotionAdd.setProjectId(consume.getProjectId());
                    objConsumePromotionAdd.setMemberId(consume.getMemberId());
                    objConsumePromotionAdd.setGroupId(consume.getGroupId());

                    objConsumePromotionAdd.setBizStatus(BizStatusEnum.NORMAL.getCode());
                    objConsumePromotionAdd.setCreaterId(consume.getCreaterId());
                    objConsumePromotionAdd.setCreater(consume.getCreater());
                    objConsumePromotionAdd.setTradeId(consume.getTradeId());
                    objConsumePromotionAdd.setUpdater(consume.getUpdater());
                    objConsumePromotionAdd.setUpdaterId(consume.getUpdaterId());
                    objConsumePromotionAdd.setCreateTime(consume.getCreateTime());
                    objConsumePromotionAdd.setUpdateTime(consume.getUpdateTime());
                    objConsumePromotionAdd.setTradeNo(consume.getTradeNo());
                    objConsumePromotionAdd.setTradeSerialNo(consume.getTradeSerialNo());
                    objConsumePromotionAdd.setConsumeId(consume.getId());
                    objConsumePromotionAdd.setAmount(cp_model.getAmount());
                    objConsumePromotionAdd.setPayNo(cp_model.getPayNo());
                    objConsumePromotionAdd.setPayType(cp_model.getPayType());

                    listInsertConsumePromotion.add(objConsumePromotionAdd);
                }

                consumePayRepository.insertBatch(listInsertConsumePromotion);
            }

            //#endregion
        }

        //#endregion

        //region 积分操作
        if (consume.getIsComplate().equals(1) && consume.getAmount().compareTo(BigDecimal.ZERO) == 1 && consume.getTradeTime() != null && consume.getUserId().compareTo(Long.valueOf(0)) == 1 && (consume.getShopId().compareTo(Long.valueOf(0)) == 1 || StringUtils.isEmpty(consume.getShopCode()))) {
            if (!consume.getUserId().equals(0) && !request.getUserId().equals(0) && !consume.getUserId().equals(request.getUserId())) {
                return new BizResult(ConsumeCodeEnum.ORDER_USED_OTHER.getCode(), ConsumeCodeEnum.ORDER_USED_OTHER.getDesc());
            }

            //region 其他条件集合
            Map<Integer, List<String>> dicExternalSystemType = null;
            if (!CollectionUtils.isEmpty(request.getExternalSystemDetailList())) {
                dicExternalSystemType = new HashMap<>();

                for (var item : request.getExternalSystemDetailList()) {
                    if (!CollectionUtils.isEmpty(item.getExternalTag())) {
                        if (dicExternalSystemType.containsKey(item.getExternalsystemtype())) {
                            List<String> list = dicExternalSystemType.get(item.getExternalsystemtype());
                            list.addAll(item.getExternalTag());

                        } else {
                            dicExternalSystemType.put(item.getExternalsystemtype(), item.getExternalTag());
                        }
                    }
                }
            }
            //endregion

            //#region consRequest赋值

            GetConsumeBonusEntity consRequest = new GetConsumeBonusEntity();
            consRequest.setProjectID(consume.getProjectId());
            consRequest.setShopID(consume.getShopId());
            consRequest.setShopCode(consume.getShopCode());
            consRequest.setUserID(consume.getUserId());
            consRequest.setAmount(consume.getAmount());
            consRequest.setTradeID(consume.getTradeId());
            consRequest.setRefId(request.getRefID());
            consRequest.setTradeNo(consume.getTradeNo());
            consRequest.setTradeSerialNo(consume.getTradeSerialNo());
            consRequest.setDeviceID(consume.getDeviceId());
            consRequest.setTradeTime(consume.getTradeTime());
            consRequest.setDesc(consume.getcDesc());
            consRequest.setOther(consume.getOther());
            consRequest.setOpreateUserID(request.getOpreateUserID());
            consRequest.setOpreateUserName(request.getOpreateUserName());
            consRequest.setBonusAction(BonusActionEnum.COST.getCode());
            consRequest.setConsBonusOrigin(request.getConsBonusOrigin());
            consRequest.setDicExternalSystemType(dicExternalSystemType);
            consRequest.setBusinessSourceData(request.getBusinessSourceData());
            consRequest.setBusinessSourceID(request.getBusinessSourceID());
            consRequest.setAppChannelId(request.getAppChannelID());
            consRequest.setAppChannelName(request.getAppChannelName());
            consRequest.setConsumePhotoList(consume.getConsumePhotoList());
            consRequest.setConsumePay(request.getConsumePay());

            //#endregion

            var consBonusRes = consumeBiz.GetConsumeBonus(consRequest);
            if (consBonusRes.getBizCode() == 1 || consBonusRes.getBizCode() == RiskCodeEnum.RISK_REVIEW.getCode()) {
                result.setBizCode(consBonusRes.bizCode);
                result.setMsg(consBonusRes.msg);

                result.data = GetConsumeBonusREntityMapping.INSTANCE.toDTO(consBonusRes.data);
            } else {
                result.setBizCode(consBonusRes.bizCode);
                result.setMsg(consBonusRes.msg);
            }
        } else {
            result.data = new ConsumeDTO();
            result.data.setTradeID(consume.getTradeId());
        }
        //endregion

        //region写入消息队列
//        if (consume.getIsComplate().equals(1)) {
//            //数据写入消息队列
//            var mqConsume = ConsumeMapping.INSTANCE.toDO(consume);
//            mqConsume.setUpdateTime(LocalDateTime.now());
//            mqConsume.setBonus(result.data.bonus);
//            mqConsume.setCardTypeID(member.getMemberCardConfigId());
//            mqConsume.setCardTitle(member.getTitle());
//            mqConsume.setCardLevel(member.getCardLevel());
//            mqConsume.setCardNO(member.getCardNo());
//            mqConsume.setMobile(member.getMobile());
//            apiInvokeTaskBiz.insertTask(project.getGroupId(), project.getId(), BizAsyncTaskEnum.CRM_CONSUME, mqConsume);
//        }
        //endregion

        return result;
    }

    /**
     * 消费积分预计算接口
     *
     * @param request
     * @return
     */
    public BizResult<ConsumeDTO> consumeBonusCheck(ConsumeRequest request) {
        BizResult<ConsumeDTO> result = new BizResult<>();
        result.data = new ConsumeDTO();
        result.data.setProjectID(request.getProjectId());
        result.data.setShopID(request.getShopID());
        if (request.getShopID() == null) {
            request.setShopID(0L);
        }
        if (request.getProjectId().equals(0L) || request.getUserId().equals(0L) || request.getTradeTime() == null || (request.getShopID().equals(0L) && StringUtils.isEmpty(request.getShopCode()))) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        var project = projectRepository.selectById(request.getProjectId());
        if (project != null && project.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            return new BizResult(BizCodeEnum.PROJECT_NOT_NORMAL.getCode(), BizCodeEnum.PROJECT_NOT_NORMAL.getDesc());
        }
        if (!request.getShopID().equals(0L)) {
            var shop = shopRepository.getOne(request.getProjectId(), request.getShopID());
            if (shop == null) {
                return new BizResult(BizCodeEnum.SHOP_NOT_NORMAL.getCode(), BizCodeEnum.SHOP_NOT_NORMAL.getDesc());
            }
            request.setShopCode(shop.getShopCode());
        } else if (!StringUtils.isEmpty(request.getShopCode())) {
            var shop = shopRepository.GetOneByCode(request.getProjectId(), request.getShopCode());
            if (shop != null) {
                request.setShopID(shop.getId());
            }
        }
        var user = userRepository.selectNormalUserByGroupIdAndUserID(project.getGroupId(), request.getUserId());
        if (user == null) {
            return new BizResult(BizCodeEnum.USER_NOT_NORMAL.getCode(), BizCodeEnum.USER_NOT_NORMAL.getDesc());
        }
        //重复积分判断
        var con = consumeBiz.ConsumeValidate(request.getProjectId(), request.getShopID(), request.getShopCode(), request.getAmount(), request.getTradeTime(), request.getDeviceID(), request.getTradeSerialNo());
        if (con != null) {
            result.data.setCreateTime(con.getCreateTime());
            if (con.getUserId().equals(request.getUserId())) {
                result.data.bonus = con.getRealBonus();
                result.data.tradeID = con.getTradeId();
                var memberBonus = bonusRepository.getBonus(project.getGroupId(), project.getBonusPoolId(), request.getUserId());
                if (memberBonus == null) {
                    return new BizResult(BonusBizCodeEnum.Bonus_NOT_NORMAL.getCode(), BonusBizCodeEnum.Bonus_NOT_NORMAL.getDesc());
                }
                result.data.setCurBonus(memberBonus.getBonus());
                result.data.setTotalBonus(memberBonus.getTotalBonus());
            } else {
                return new BizResult(ConsumeCodeEnum.ConsumeHasBonusByOther.getCode(), ConsumeCodeEnum.ConsumeHasBonusByOther.getDesc());
            }
        }
        //交易编号
        String tradeid = "comsume_";
        tradeid += autoIncrementBiz.getTradeID(request.getProjectId()).toString();
        if (StringUtils.isEmpty(request.getTradeSerialNo())) {
            request.setTradeSerialNo(tradeid);
        }

        //region 其他条件集合
        Map<Integer, List<String>> dicExternalSystemType = null;
        if (!CollectionUtils.isEmpty(request.getExternalSystemDetailList())) {
            dicExternalSystemType = new HashMap<>();

            for (var item : request.getExternalSystemDetailList()) {
                if (!CollectionUtils.isEmpty(item.getExternalTag())) {
                    if (dicExternalSystemType.containsKey(item.getExternalsystemtype())) {
                        List<String> list = dicExternalSystemType.get(item.getExternalsystemtype());
                        list.addAll(item.getExternalTag());

                    } else {
                        dicExternalSystemType.put(item.getExternalsystemtype(), item.getExternalTag());
                    }
                }
            }
        }
        //endregion

        //积分计算
        var superTac = bonusTacticFactory.handlerFactory(request.getProjectId(), BonusActionEnum.COST, false, false);
        bonusTacticContext.initTacticSuper(superTac);
        BonusCenterEntity entity = new BonusCenterEntity();
        entity.setBonus(BigDecimal.ZERO);
        entity.setBonusAction(BonusActionEnum.COST);
        entity.setGroupID(project.getGroupId());
        entity.setMemberPoolID(project.getMemberPoolId());
        entity.setRefId(tradeid);
        entity.setUserID(request.getUserId());
        entity.setProjectID(request.getProjectId());
        entity.setBonusPoolID(project.getBonusPoolId());
        entity.setBusinessSourceData(request.getBusinessSourceData());
        entity.setBusinessSourceID(request.getBusinessSourceID());
        entity.setChannel1(request.getChannel1());
        entity.setChannel2(request.getChannel2());
        entity.setChannel3(request.getChannel3());
        entity.setCost(request.getAmount());
        entity.setCreator("");
        entity.setCreatorID(Long.valueOf(0));
        entity.setDeviceID(request.getDeviceID());
        entity.setDicExternalSystemType(dicExternalSystemType);
        entity.setOnlyCheck(true);
        entity.setOther(request.getOther());
        entity.setReason(request.getDesc());
        entity.setShopCode(request.getShopCode());
        entity.setShopID(request.getShopID());
        entity.setTradeSerialNo(request.getTradeSerialNo());
        entity.setRollBackRefID("");
        entity.setBonusTime(request.getTradeTime());
        entity.setConsBonusOrigin(request.getConsBonusOrigin());
        entity.setConsumePay(request.getConsumePay());

        var res = bonusTacticContext.bonusTactic(entity);
        result.data.curBonus = res.data.bonus;
        result.data.totalBonus = res.data.totalBonus;
        result.data.bonus = res.bizCode == BonusBizCodeEnum.ABOVE_LIMIT.getCode() ? BigDecimal.ZERO : res.data.getGetBonus();
        result.data.tradeID = tradeid;
        result.bizCode = res.bizCode;
        result.data.setBasicConsumeBonus(res.data.getBasicConsumeBonus());
        result.setMsg(res.getMsg());

        return result;
    }

    /**
     * 消费退积分接口（提供给开放平台）
     *
     * @param request
     * @return
     */
    public BizResult<ReturnConsumeDTO> returnConsumeForOpen(ReturnConsumeForOpenRequest request) {
        if (request.serialNumberStrong == null && request.serialNumberWeak == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        ConsBonusHistory cbh = consumeBiz.getConsBonusHistory(request.serialNumberStrong, request.serialNumberWeak);
        if (cbh == null) {
            throw new BizException(ConsumeCodeEnum.BONUS_LOG_NOT_EXIST.getCode(), ConsumeCodeEnum.BONUS_LOG_NOT_EXIST.getDesc());
        }
        if (cbh.getIsJoinReturn() != null && cbh.getIsJoinReturn() == 1) {
            throw new BizException(ConsumeCodeEnum.BONUS_EXIST_FULL_GIFT.getCode(), ConsumeCodeEnum.BONUS_EXIST_FULL_GIFT.getDesc());
        }
        request.userId = cbh.getUserId();
        request.consumeBonusHistoryId = cbh.getId();

        //退款渠道若为后台时，操作人展示实际的后台账号，其余退款渠道的逻辑不变，和退货退积分记录的展示逻辑保持一致
        if (request.channel != ReturnChannelTypeEnum.BACKSTAGE.getCode()) {
            request.updator = channelMap.getOrDefault(request.channel, "第三方");
        }

        ReturnConsumeRequest returnConsumeRequest = ReturnConsumeRequestMapping.INSTANCE.toRequest(request);
        returnConsumeRequest.tradeId = cbh.getTradeId();
        if (request.serialNumberStrong != null) {
            returnConsumeRequest.projectId = request.serialNumberStrong.getProjectId();
        } else if (request.serialNumberWeak != null) {
            returnConsumeRequest.projectId = request.serialNumberWeak.getProjectId();
        }
        returnConsumeRequest.isDifferenceReturn = request.isDifferenceReturn;
        BizResult<ReturnConsumeDTO> result = returnConsume(returnConsumeRequest);
        return result;
    }

    /**
     * 消费退接口
     *
     * @param request
     * @return
     */
    public BizResult<ReturnConsumeDTO> returnConsume(ReturnConsumeRequest request) {
        BizResult<ReturnConsumeDTO> res = new BizResult<>();
        res.data = new ReturnConsumeDTO();

        ReturnBonusHistory returnBonusHistory = new ReturnBonusHistory();

        boolean isLock = false;
        long returnBonusHistoryId = 0;

        Project project = projectRepository.selectById(request.projectId);
        project = Optional.ofNullable(project).filter(p -> p != null && p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).orElseThrow();

        if (request.currentReturnId > 0 && request.returnAmount.compareTo(BigDecimal.ZERO) < 0) {
            throw new BizException(0, "");
        }

        ConsBonusHistory cbh = consBonusHistoryRepository.getByProjectAndUserIdAndId(request.projectId, request.userId, request.consumeBonusHistoryId);
        if (cbh == null) {
            throw new BizException(ConsumeCodeEnum.BONUS_LOG_NOT_EXIST.getCode(), ConsumeCodeEnum.BONUS_LOG_NOT_EXIST.getDesc());
        }
        if (cbh.getConsRefundType() == ConsRefundTypeEnum.Refunded.getCode()) {
            throw new BizException(ConsumeCodeEnum.CONSUME_ORDER_SUCCESS.getCode(), ConsumeCodeEnum.CONSUME_ORDER_SUCCESS.getDesc());
        }
        if (cbh.getAuditStatus() == AuditStatusEnum.UNAUDIT.getCode()) {
            throw new BizException(ConsumeCodeEnum.UNAUDITED.getCode(), ConsumeCodeEnum.UNAUDITED.getDesc());
        }

        //返回当前卡级Id，先于退货退积分操作之前赋值
        Member member = memberRepository.getById(cbh.getMemberId());
        res.data.setCardTypeId(member.getMemberCardConfigId());

        isLock = cbh.getReturnLock().equals(1);

        if (cbh.getAmount().subtract(cbh.getReturnAmount()).compareTo(request.returnAmount) == -1) {
            throw new BizException(ConsumeCodeEnum.OVER_RETURN_AMOUNT.getCode(), ConsumeCodeEnum.OVER_RETURN_AMOUNT.getDesc());
        }

        returnBonusHistoryId = autoIncrementBiz.getReturnBonusHistoryId(request.projectId);

        initReturnBonusHistory(returnBonusHistoryId, request, cbh, returnBonusHistory);

        ReturnBonusRule returnBonusRule = returnBonusRuleRepository.getByProjectId(returnBonusHistory.getProjectId());
        if (returnBonusRule != null && cbh.getTradeTime() != null) {
            LocalDate canReturnDate = cbh.getTradeTime().toLocalDate().plusDays(returnBonusRule.getDayLimit() - 1);
            if (canReturnDate.isBefore(LocalDate.now())) {
                String msg = String.format("可退积分有效时间%s天，消费单已超出有效时间", returnBonusRule.getDayLimit());
                res.bizCode = ConsumeCodeEnum.BONUS_EXPIRE.getCode();
                res.msg = msg;
                res.data.setBonusSyncState(SyncStateEnum.FAIL.getCode());
                res.data.setBonusErrMsg(msg);
                return res;
            }
        }

        if (request.onlyCheck) {
            if (request.currentReturnId > 0) {
                res.data.setBonusDifference(BigDecimal.ZERO);
                returnBonusHistory.setBonusAmountDifference(request.bonusAmountDifference);
                returnBonusHistory.setIsAmountDifference(0);
            }
        } else {
            if (request.currentReturnId > 0) {
                ReturnBonusHistory entity = returnBonusHistoryRepository.findReturnBonusHistory(request.projectId,
                        request.userId, request.consumeBonusHistoryId, request.currentReturnId);
                if (entity != null && entity.getSyncState() == SyncStateEnum.SUCCESS.getCode()) {
                    res.data.setBonusDifference(entity.getBonusDifference());
                    res.data.setBonusSyncState(entity.getBonusSyncState());
                    res.data.setSyncState(entity.getSyncState());
                    res.data.setRealBonus(entity.getRealBonus());
                    res.data.setCurrentReturnId(entity.getCurrentReturnId());
                    return res;
                }
            }

            ConsBonusHistory queryParam = new ConsBonusHistory();
            queryParam.setProjectId(request.projectId);
            queryParam.setUserId(request.userId);
            queryParam.setId(request.consumeBonusHistoryId);
            ConsBonusHistory updateParam = new ConsBonusHistory();
            updateParam.setCurrentReturnId(returnBonusHistory.getCurrentReturnId());
            updateParam.setUpdaterId(request.updatorId);
            updateParam.setUpdater(request.updator);
            updateParam.setConsRefundType(ConsRefundTypeEnum.Refunding.getCode());
            ConsBonusHistory cbhLock = consBonusHistoryRepository.lockAndGet(queryParam, updateParam);
            if (cbhLock == null) {
                ConsBonusHistory current = consBonusHistoryRepository.getByProjectAndUserIdAndId(request.projectId, request.userId, request.consumeBonusHistoryId);
                if (request.channel == ReturnChannelTypeEnum.BACKSTAGE.getCode()) {
                    if (current.getCurrentReturnId().longValue() != request.currentReturnId
                            || current.getUpdaterId().longValue() != returnBonusHistory.getUpdaterId()) {
                        res.bizCode = ConsumeCodeEnum.HAS_UNFINISHED_RETURN_ORDER.getCode();
                        res.msg = "当前消费单已经被" + current.getUpdater() + "锁定";
                        return res;
                    }
                } else {
                    if (current.getCurrentReturnId().longValue() != request.currentReturnId) {
                        res.bizCode = ConsumeCodeEnum.HAS_UNFINISHED_RETURN_ORDER.getCode();
                        res.msg = ConsumeCodeEnum.HAS_UNFINISHED_RETURN_ORDER.getDesc();
                        return res;
                    } else {
                        ReturnBonusHistory rbh = returnBonusHistoryRepository.findReturnBonusHistory(request.projectId, request.userId, request.consumeBonusHistoryId, request.currentReturnId);
                        if (rbh == null) {
                            throw new BizException(ConsumeCodeEnum.EXCEPTION.getCode(), ConsumeCodeEnum.EXCEPTION.getDesc());
                        } else {
//                        isLock = true;
                            returnBonusHistory = rbh;
                            if (request.isAmountDifference) {
                                returnBonusHistory.setBonusAmountDifference(request.bonusAmountDifference);
                                returnBonusHistory.setIsAmountDifference(request.isAmountDifference ? 1 : 0);
                            }
                        }
                    }
                }
            } else {
                cbh = cbhLock;
            }
        }

        BizResult<ReturnConsumeBonusModel> rcbResult = returnConsumeBiz.returnConsumeBonus(project, returnBonusHistory, returnBonusRule, cbh, returnBonusHistory.getCurrentReturnId(), request);
        ReturnConsumeBonusModel rcbModel = rcbResult.data;
        returnBonusHistory.setBonusDifference(rcbModel.bonusDifference);
        returnBonusHistory.setBonusSyncState(rcbModel.bonusSyncState.getCode());
        returnBonusHistory.setComsumeBonus(rcbModel.consumeBonus);
        returnBonusHistory.setRealBonus(rcbModel.realBonus);
        returnBonusHistory.setBonusErrCode(rcbResult.bizCode);
        returnBonusHistory.setBonusErrMsg(rcbResult.msg);
        returnBonusHistory.setRemark(request.remark);

        //Set<Integer> returnChannelSet = Set.of(ReturnChannelTypeEnum.ALI_PAY.getCode(), ReturnChannelTypeEnum.T_MALL_CLOUD_MALL.getCode(), ReturnChannelTypeEnum.WEI_XIN_MALL.getCode(),
        //        ReturnChannelTypeEnum.PAY_BILL.getCode(), ReturnChannelTypeEnum.YUNSHANFU.getCode());
        if (rcbResult.bizCode == 1) {
            if (rcbModel.bonusDifference.compareTo(BigDecimal.ZERO) == 1 && request.isDifferenceReturn) {
                returnBonusHistory.setIsBonusNeedDifference(1);
            }
            res.data.setConsumeBonus(rcbModel.consumeBonus);
            res.data.setRealBonus(rcbModel.realBonus);
            res.data.setBonusSyncState(rcbModel.bonusSyncState.getCode());
        } else if (rcbResult.bizCode == ConsumeCodeEnum.NEED_DIFFERENCE.getCode()) {
            if (request.isDifferenceReturn) {
                res.data.setConsumeBonus(rcbModel.consumeBonus);
                res.data.setRealBonus(rcbModel.realBonus);
                res.data.setBonusSyncState(rcbModel.bonusSyncState.getCode());
            } else {
                res.bizCode = ConsumeCodeEnum.NEED_DIFFERENCE.getCode();
                res.msg = ConsumeCodeEnum.NEED_DIFFERENCE.getDesc();
                res.data.setBonusErrMsg(rcbModel.bonusErrMsg);
                res.data.setBonusDifference(rcbModel.bonusDifference);
                res.data.setBonusSyncState(rcbModel.bonusSyncState.getCode());
                res.data.setSyncState(res.data.getBonusSyncState());
            }
        } else {
            res.bizCode = rcbResult.bizCode;
            res.msg = rcbResult.msg;
        }

        if (returnBonusHistory.getBonusSyncState() == SyncStateEnum.SUCCESS.getCode()) {
            returnBonusHistory.setSyncState(SyncStateEnum.SUCCESS.getCode());
            cbh.setReturnLock(0);
            cbh.setCurrentReturnId(0L);
            if (cbh.getRealAmount().equals(BigDecimal.ZERO)) {
                cbh.setConsRefundType(ConsRefundTypeEnum.Refunded.getCode());
            } else {
                cbh.setConsRefundType(ConsRefundTypeEnum.UnRefund.getCode());
            }
        }

        if (!request.onlyCheck) {
            if (!isLock) {
                returnBonusHistory.setCreaterId(request.updatorId);
                returnBonusHistory.setCreater(request.updator);
                returnBonusHistory.setUpdaterId(request.updatorId);
                returnBonusHistory.setUpdater(request.updator);
                returnBonusHistory.setCardTypeId(member.getMemberCardConfigId());
                returnBonusHistoryRepository.insert(returnBonusHistory);
            } else {
                returnBonusHistory.setUpdaterId(request.updatorId);
                returnBonusHistory.setUpdater(request.updator);
                returnBonusHistoryRepository.update(returnBonusHistory);
            }
            res.data.setCurrentReturnId(returnBonusHistory.getCurrentReturnId());
            consBonusHistoryRepository.update(cbh);
            if (returnBonusHistory.getBonusSyncState() == SyncStateEnum.SUCCESS.getCode()) {
                addMemberUpDeTask(project, request.userId, cbh);
            }

            //#region 退货退积分支付表添加
            if (!CollectionUtils.isEmpty(request.consumePay)) {
                List<ReturnConsumePay> returnConsumePayList = new ArrayList<>();
                for (var cp_model : request.consumePay) {
                    ReturnConsumePay returnConsumePay = new ReturnConsumePay();

                    returnConsumePay.setProjectId(returnBonusHistory.getProjectId());
                    returnConsumePay.setMemberId(cbh.getMemberId());
                    returnConsumePay.setGroupId(returnBonusHistory.getGroupId());

                    returnConsumePay.setBizStatus(BizStatusEnum.NORMAL.getCode());
                    returnConsumePay.setCreaterId(returnBonusHistory.getCreaterId());
                    returnConsumePay.setCreater(returnBonusHistory.getCreater());
                    returnConsumePay.setTradeId(returnBonusHistory.getTradeId());
                    returnConsumePay.setUpdater(returnBonusHistory.getUpdater());
                    returnConsumePay.setUpdaterId(returnBonusHistory.getUpdaterId());
                    returnConsumePay.setCreateTime(returnBonusHistory.getCreateTime());
                    returnConsumePay.setUpdateTime(returnBonusHistory.getUpdateTime());
                    returnConsumePay.setTradeNo(cbh.getTradeNo());
                    returnConsumePay.setTradeSerialNo(returnBonusHistory.getTradeSerialNo());
                    returnConsumePay.setReturnBonusHisId(returnBonusHistory.getId());
                    returnConsumePay.setAmount(cp_model.getAmount());
                    returnConsumePay.setPayNo(cp_model.getPayNo());
                    returnConsumePay.setPayType(cp_model.getPayType());

                    returnConsumePayList.add(returnConsumePay);
                }

                returnConsumePayRepository.insertBatch(returnConsumePayList);
            }
            //#endregion
        }

        return res;
    }

    /**
     * 释放处理中的退货退积分记录
     */
    @Transactional(rollbackFor = Exception.class)
    public void unlockReturnBonus() {
        LocalDateTime updateTime = LocalDateTime.now().minusMinutes(10);
        List<ConsBonusHistory> list = consBonusHistoryRepository.getReturnLockList(updateTime);
        if (CollectionUtils.isEmpty(list)) {
            return;
        }

        for (ConsBonusHistory consBonusHistory : list) {
            ReturnBonusHistory returnBonusHistory = returnBonusHistoryRepository.findReturnBonusHistory(consBonusHistory.getProjectId(),
                    consBonusHistory.getUserId(), consBonusHistory.getId(), consBonusHistory.getCurrentReturnId());
            if (returnBonusHistory != null) {
                returnBonusHistory.setBizStatus(BizStatusEnum.DELETED.getCode());
                returnBonusHistoryRepository.updateById(returnBonusHistory);
            }

            consBonusHistory.setReturnLock(0);
            consBonusHistory.setCurrentReturnId(0L);
            consBonusHistory.setConsRefundType(ConsRefundTypeEnum.UnRefund.getCode());
            consBonusHistoryRepository.updateById(consBonusHistory);
        }
    }

    private void addMemberUpDeTask(Project project, Long userId, ConsBonusHistory cbh) {
        MemberUpdeTask task = new MemberUpdeTask();
        task.setMemberPoolId(project.getMemberPoolId());
        task.setUserId(userId);
        task.setGroupId(project.getGroupId());
        task.setProjectId(project.getId());
        task.setUpdeTaskType(UpDeTaskTypeEnum.RECALCULATE.getCode());
        task.setConsumeBonusId(cbh.getId());
        task.setCalculateTime(cbh.getTradeTime());
        task.setOrderTime(cbh.getCreateTime());
        task.setBonusAction(BonusActionEnum.COST_RETURN.getCode());
        task.setRefid(cbh.getTradeId());
        memberUpDeTaskRepository.insert(task);
    }

    private void initReturnBonusHistory(long returnBonusHistoryId, ReturnConsumeRequest request, ConsBonusHistory cbh,
                                        ReturnBonusHistory returnBonusHistory) {
        if (request.currentReturnId == 0) {
            returnBonusHistory.setCurrentReturnId(returnBonusHistoryId);
        } else {
            returnBonusHistory.setCurrentReturnId(request.currentReturnId);
        }
//        returnBonusHistory.setId(returnBonusHistoryId);
        returnBonusHistory.setUserId(request.userId);
        returnBonusHistory.setGroupId(cbh.getGroupId());
        returnBonusHistory.setProjectId(request.projectId);
        returnBonusHistory.setBonusPoolId(cbh.getBonusPoolId());
        returnBonusHistory.setReturnAmount(request.returnAmount);
        returnBonusHistory.setIsAmountDifference(request.isAmountDifference ? 1 : 0);
        returnBonusHistory.setTradeId(cbh.getTradeId());
        returnBonusHistory.setTradeSerialNo(cbh.getTradeSerialNo());
        returnBonusHistory.setShopId(cbh.getShopId());
        returnBonusHistory.setShopName(cbh.getShopName());
        returnBonusHistory.setShopCode(cbh.getShopCode());
        returnBonusHistory.setCardNo(cbh.getCardNo());
        returnBonusHistory.setMobile(cbh.getMobile());
        returnBonusHistory.setCommercialTypeId(cbh.getCommericalTypeId());
        returnBonusHistory.setCommercialTypeName(cbh.getCommericalTypeName());
        returnBonusHistory.setConsumeAmount(cbh.getAmount());
        returnBonusHistory.setTradeTime(cbh.getTradeTime());
        returnBonusHistory.setBonusAmountDifference(request.bonusAmountDifference);
        returnBonusHistory.setConsBonusHistoryId(cbh.getId());
        returnBonusHistory.setReturnSerialNo(request.returnSerialNo);
        returnBonusHistory.setChannel(request.channel);
        returnBonusHistory.setThirdPartyId(request.thirdPartyId);
        returnBonusHistory.setThirdPartyName(request.thirdPartyName);
        returnBonusHistory.setUpdaterId(request.updatorId);
        returnBonusHistory.setUpdater(request.updator);
    }

    /**
     * 获取消费活动积分的其他条件集合
     *
     * @param request
     * @return
     */
    public BizResult<List<ConsumeActivityBonusOtherConditionDTO>> getConsumeActivityBonusOtherCondition(ConsumeActivityBonusOtherConditionRequest request) {
        return consumeBiz.getConsumeActivityBonusOtherCondition(request);
    }

    public BizResult<List<Consume2DTO>> getConsumeList(ConsumeQueryRequest request) {
        List<Consume> list = consumeRepository.getConsumeList(request.getShopId(), request.getAmount(), request.getConsBonusOrigin(), request.getTradeStartTime(), request.getTradeEndTime());
        return new BizResult<>(ConsumeMapping.INSTANCE.toDTO(list));
    }

    /**
     * 消费积分作废
     *
     * @param request
     * @return
     */
    public BizResult consumeBonusDiscard(DiscardConsBonusHistoryRequest request) {
        ConsBonusHistory consBonusHistory = consBonusHistoryRepository.selectById(request.getId());
        if (consBonusHistory == null || consBonusHistory.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            throw new BizException(MpBizCodeEnum.CONS_BONUS_HISTORY_NOT_EXISTS);
        }
        if (consBonusHistory.getDiscardStatus() == DiscardStatusEnum.DISCARD.getCode()) {
            throw new BizException(MpBizCodeEnum.CONSUME_BONUS_DISCARD);
        }

        Member member = memberRepository.getById(consBonusHistory.getMemberId());
        if (member == null || member.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            throw new BizException(MpBizCodeEnum.MEMBER_NOT_EXISTS);
        }

        MemberCardConfig memberCardConfig = null;
        if (request.getMemberCardConfigId() != null) {
            memberCardConfig = memberCardConfigRepository.getById(request.getMemberCardConfigId());
            if (memberCardConfig == null || memberCardConfig.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
                throw new BizException(MpBizCodeEnum.CONS_BONUS_HISTORY_NOT_EXISTS);
            }
        }

        String refId = self.discardCore(request, consBonusHistory, member, memberCardConfig);

        messageKeeperContext.getKeeper(MessageTypeEnum.CONSUME_BONUS_DISCARD_EVENT)
                .save(MessageBuilder.buildConsumeBonusDiscardEvent(member, refId, BonusActionEnum.COST, request.getDiscardRemark(),consBonusHistory.getProjectId()));

        return new BizResult();
    }

    /**
     * 消费积分作废【提供对外】
     * @param request
     * @return
     */
    public BizResult consumeBonusDiscardForOpen(DiscardConsForOpenRequest request) {
        if (request.getSerialNumberStrong() == null && request.getSerialNumberWeak() == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        if(request.getProjectId()!=null && request.getProjectId()>0){
            //以外层projectID为准，解决私有化发布时获取不到projectidd的情况
            if(request.getSerialNumberStrong()!=null){
                request.getSerialNumberStrong().setProjectId(request.getProjectId());
            }
            if(request.getSerialNumberWeak()!=null){
                request.getSerialNumberWeak().setProjectId(request.getProjectId());
            }
        }

        ConsBonusHistory cbh = consumeBiz.getConsBonusHistory(request.getSerialNumberStrong(), request.getSerialNumberWeak());
        if (cbh == null) {
            throw new BizException(ConsumeCodeEnum.BONUS_LOG_NOT_EXIST.getCode(), ConsumeCodeEnum.BONUS_LOG_NOT_EXIST.getDesc());
        }
        if (cbh.getIsJoinReturn() != null && cbh.getIsJoinReturn() == 1) {
            throw new BizException(ConsumeCodeEnum.BONUS_EXIST_FULL_GIFT.getCode(), ConsumeCodeEnum.BONUS_EXIST_FULL_GIFT.getDesc());
        }
        request.setUserId(cbh.getUserId());
        request.setId(cbh.getId());

        //退款渠道若为后台时，操作人展示实际的后台账号，其余退款渠道的逻辑不变，和退货退积分记录的展示逻辑保持一致
        if (request.getOperatorId()==null) {
            request.setOperatorId(0L);
        }
        if(StringUtils.isBlank(request.getOperatorName())){
            request.setOperatorName("第三方");
        }

        DiscardConsBonusHistoryRequest discardConsBonusHistoryRequest = ConsumeMapping.INSTANCE.toRequest(request);

        BizResult result = consumeBonusDiscard(discardConsBonusHistoryRequest);
        return result;
    }

    //region 查询消费积分变更记录接口(根据会员池查询)

    /**
     * 查询消费积分变更记录接口(根据会员池查询)
     *
     * @param request
     * @return
     */
    public BizResult<List<GetMemberMemberPoolBonusHistoryDTO>> getMemberMemberPoolBonusHistoryList(GetMemberMemberPoolBonusHistoryRequest request) {
        BizResult<List<GetMemberMemberPoolBonusHistoryDTO>> result = new BizResult<>();

        Project projectItem = projectRepository.getMallById(request.getProjectId());
        if (projectItem == null || !projectItem.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            result.setBizCode(BizCodeEnum.PROJECT_NOT_NORMAL.getCode());
            result.setMsg(BizCodeEnum.PROJECT_NOT_NORMAL.getDesc());
            return result;
        }

        MemberEntity mallCard = memberRepository.getMemberEntityPoolIdAndUserIdNormal(projectItem.getMemberPoolId(), request.getUserId(), 0);
        if (mallCard == null) {
            result.setBizCode(MemberCodeEnum.MEMBER_NOT_NORMAL.getCode());
            result.setMsg(MemberCodeEnum.MEMBER_NOT_NORMAL.getDesc());
            return result;
        }

        List<ConsBonusHistory> upgradeBonusHistoryList = consBonusHistoryRepository.getMemberMemberPoolBonusHistoryList(projectItem.getMemberPoolId(), request.getUserId(), request.getStartTime(), request.getEndTime());
        List<GetMemberMemberPoolBonusHistoryDTO> listDto = ConsBonusHistoryMapping.INSTANCE.toDTO(upgradeBonusHistoryList);
        result.setData(listDto);
        return result;
    }
    //endregion


    //@Transactional(rollbackFor = Exception.class)
    public String discardCore(@NotNull DiscardConsBonusHistoryRequest request,
                              @NotNull ConsBonusHistory consBonusHistory,
                              @NotNull Member member,
                              MemberCardConfig memberCardConfig) {
        LocalDateTime now = LocalDateTime.now();

        //更新消费记录状态
        Consume consume = consumeRepository.selectByProjectIdTradeId(
                consBonusHistory.getGroupId(), consBonusHistory.getProjectId(), consBonusHistory.getTradeId());
        if (consume == null) {
            throw new BizException(MpBizCodeEnum.CONSUME_NOT_EXIST);
        }
        consume.setDiscardStatus(DiscardStatusEnum.DISCARD.getCode());
        consume.setDiscardTime(now);
        consume.setUpdaterId(request.getOperatorId());
        consume.setUpdater(request.getOperatorName());
        consumeRepository.updateById(consume);

        //如果有退货退积分记录，则更新状态。
        //处理中的退货退积分记录直接删除，并修改消费积分记录的 return_lock=0，cons_refund_type=1，current_return_id=0
        List<ReturnBonusHistory> returnBonusHistories = returnBonusHistoryRepository.selectListByConsBonusHistoryId(
                consBonusHistory.getGroupId(), consBonusHistory.getId());
        returnBonusHistories = returnBonusHistories.stream()
                .filter(t -> t.getDiscardStatus() != DiscardStatusEnum.DISCARD.getCode())
                .collect(Collectors.toList());

        boolean hasProcessingReturn = false;
        if (!CollectionUtils.isEmpty(returnBonusHistories)) {
            hasProcessingReturn = returnBonusHistories.stream().anyMatch(t -> t.getSyncState().equals(SyncStateEnum.PROCESSING.getCode()));
            updateReturnBonusHistory(request, now, returnBonusHistories);
            returnBonusHistoryRepository.updateBatchById(returnBonusHistories);
        }

        //更新消费积分记录状态
        consBonusHistory.setDiscardStatus(DiscardStatusEnum.DISCARD.getCode());
        consBonusHistory.setDiscardTime(now);
        consBonusHistory.setDiscardRemark(request.getDiscardRemark());
        consBonusHistory.setUpdaterId(request.getOperatorId());
        consBonusHistory.setUpdater(request.getOperatorName());
        if (hasProcessingReturn) {
            consBonusHistory.setReturnLock(0);
            consBonusHistory.setConsRefundType(ConsRefundTypeEnum.UnRefund.getCode());
            consBonusHistory.setCurrentReturnId(0L);
        }
        consBonusHistoryRepository.updateById(consBonusHistory);

        //扣除用户上的作废积分值
        Bonus bonus = bonusRepository.selectBonusByUserIdBonusPoolId(
                consBonusHistory.getGroupId(), consBonusHistory.getBonusPoolId(), consBonusHistory.getUserId());
        //可退积分，用于扣除用户剩余积分和生成逆向的积分变更记录
        BigDecimal discardBonus = BigDecimal.ZERO;
        //实际用户可以作废的积分，用于生成逆向的积分变更记录
        BigDecimal discardBonusReal = discardBonus;
        if (bonus != null) {
            List<ReturnBonusHistory> finishedList = returnBonusHistories.stream()
                    .filter(t -> t.getSyncState().equals(SyncStateEnum.SUCCESS.getCode()))
                    .collect(Collectors.toList());
            //如果消费积分发生了退货退积分，扣减剩余可退积分
            discardBonusReal = discardBonus = CollectionUtils.isEmpty(finishedList)
                    ? consBonusHistory.getBonus()
                    : consBonusHistory.getBonus().subtract(finishedList.stream().map(ReturnBonusHistory::getComsumeBonus).reduce(BigDecimal::add).get());
            BigDecimal subtractBonus = bonus.getBonus().subtract(discardBonus);
            if (subtractBonus.compareTo(BigDecimal.ZERO) < 0) {
                discardBonusReal = bonus.getBonus();
                bonus.setBonus(BigDecimal.ZERO);
            } else {
                bonus.setBonus(subtractBonus);
            }
            bonus.setUpdaterId(request.getOperatorId());
            bonus.setUpdater(request.getOperatorName());
            bonusRepository.updateById(bonus);
        }

        Long preCardTypeId = member.getMemberCardConfigId();
        //调整会员等级
        if (memberCardConfig != null) {
            //生成会员等级变更记录
            GradeRecord gradeRecord = buildGradeRecord(request, consBonusHistory, member, memberCardConfig, bonus);
            gradeRecordRepository.insert(gradeRecord,gradeRecord.getRemark());

            member.setMemberCardConfigId(request.getMemberCardConfigId());
            member.setCardLevel(memberCardConfig.getCardLevel());
            member.setTitle(memberCardConfig.getTitle());
            member.setUpdaterId(request.getOperatorId());
            member.setUpdater(request.getOperatorName());
            memberRepository.updateById(member);

            messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_GRADE_CHANGE_EVENT)
                    .save(MessageBuilder.buildGradeChangeEvent(member.getUserId(), gradeRecord));
        }

        //调整积分变更记录，添加一笔反向积分记录，并将原积分变更记录作废
        BonusHistoryUser bonusHistoryUser = bonusHistoryUserRepository.selectOneByRefId(
                consBonusHistory.getProjectId(), consBonusHistory.getTradeId());
        if (bonusHistoryUser != null && bonusHistoryUser.getDiscardStatus() != DiscardStatusEnum.DISCARD.getCode()) {
            BonusHistoryUser bonusHistoryUser2 = JsonUtil.parseObject(JsonUtil.serialize(bonusHistoryUser), BonusHistoryUser.class);
            bonusHistoryUser2.setDiscardStatus(DiscardStatusEnum.DISCARD.getCode());
            bonusHistoryUser2.setDiscardTime(now);
            bonusHistoryUser2.setDiscardRemark(request.getDiscardRemark());
            bonusHistoryUser2.setUpdaterId(request.getOperatorId());
            bonusHistoryUser2.setUpdater(request.getOperatorName());
            bonusHistoryUserRepository.updateById(bonusHistoryUser2);

            if (discardBonusReal.compareTo(BigDecimal.ZERO) > 0) {
                buildInsertBonusHistoryUser(request, bonus, discardBonusReal, bonusHistoryUser, bonusHistoryUser2.getId(), preCardTypeId);

                bonusHistoryUserRepository.save(bonusHistoryUser);
            }
        }

        //会员降级预计算任务
        MemberEntity memberEntity = MemberMapping.INSTANCE.toMemberEntity(member);

        memberPreDeTaskRepository.insertMallCardPreDeTask(consBonusHistory.getMemberPoolId(), memberEntity, now, now);
        BonusTacticSuper bonusTacticSuper = bonusTacticFactory.handlerFactory(consBonusHistory.getProjectId(), BonusActionEnum.COST, false, false);

        if (consBonusHistory.getRealBonus().compareTo(BigDecimal.ZERO) == 1) {
            // 释放积分上限历史
            BigDecimal limitBonus = discardBonus.multiply(BigDecimal.valueOf(-1));
            bonusTacticSuper.updateBonusHistoryLimit(consBonusHistory.getBonusPoolId(), consBonusHistory.getGroupId(),
                    consBonusHistory.getProjectId(), consBonusHistory.getUserId(), BonusActionEnum.COST,
                    limitBonus,
                    consBonusHistory.getTradeTime(), consBonusHistory.getShopId(), true, true);

            // 消费活动规则 参与次数限制判断减除 （触发条件：未全部退货退积分）
            if (consBonusHistory.getRealBonus().compareTo(BigDecimal.ZERO) == 1 &&
                    !CollectionUtils.isEmpty(bonusHistoryUser.getBonusActivityRuleInfoList())) {
                LocalDate date = consBonusHistory != null && consBonusHistory.getTradeTime() != null ? consBonusHistory.getTradeTime().toLocalDate() : bonusHistoryUser.getBonusTime().toLocalDate();
                List<BonusActivityRuleInfo> rules = bonusHistoryUser.getBonusActivityRuleInfoList();
                for (BonusActivityRuleInfo rule : rules) {
                    consumeBiz.removeLimit(bonusHistoryUser.getGroupId(), bonusHistoryUser.getBonusPoolId(), bonusHistoryUser.getUserId(), rule.getmBonusActivityRuleId(), rule.getBonus(), date, rule.getAdditionalBonus(), 1);
                }
            }
        }

        if (consBonusHistory != null) {
            if (consBonusHistory.getRealAmount().compareTo(BigDecimal.ZERO) == 1) {
                var shopItem = shopRepository.getShopById(consBonusHistory.getShopId());
                bonusTacticSuper.updateConsBonusLimit_return(consBonusHistory.getProjectId(), consBonusHistory.getUserId(), discardBonus.multiply(BigDecimal.valueOf(-1)), consBonusHistory.getRealAmount().multiply(new BigDecimal(-1)), consBonusHistory.getTradeTime(), shopItem, true);
            }
        }

        return consume.getRefId();
    }

    private MemberUpdeTask buildMemberUpdeTask(BonusHistoryUser bonusHistoryUser2) {
        MemberUpdeTask memberUpdeTaskInsert = new MemberUpdeTask();
        memberUpdeTaskInsert.setGroupId(bonusHistoryUser2.getGroupId());
        memberUpdeTaskInsert.setMemberPoolId(bonusHistoryUser2.getMemberPoolId());
        memberUpdeTaskInsert.setProjectId(bonusHistoryUser2.getProjectId());
        memberUpdeTaskInsert.setUserId(bonusHistoryUser2.getUserId());
        memberUpdeTaskInsert.setUpdeTaskType(UpDeTaskTypeEnum.NORMAL.getCode());
        memberUpdeTaskInsert.setOrderTime(LocalDateTime.now());
        memberUpdeTaskInsert.setCalculateTime(bonusHistoryUser2.getCalculateTime());
        memberUpdeTaskInsert.setIsUpdeRetry(true);
        memberUpdeTaskInsert.setIsUpLimit(false);
        memberUpdeTaskInsert.setBonusAction(bonusHistoryUser2.getBonusAction());
        memberUpdeTaskInsert.setCreateTime(LocalDateTime.now());
        memberUpdeTaskInsert.setUpdateTime(LocalDateTime.now());
        memberUpdeTaskInsert.setBizStatus(BizStatusEnum.NORMAL.getCode());
        memberUpdeTaskInsert.setRefid(bonusHistoryUser2.getRefid());
        return memberUpdeTaskInsert;
    }

    private void buildInsertBonusHistoryUser(DiscardConsBonusHistoryRequest request,
                                             Bonus bonus,
                                             BigDecimal discardBonus,
                                             BonusHistoryUser bonusHistoryUser,
                                             Long returnBonusHistoryUserId,
                                             Long preCardTypeId) {
        bonusHistoryUser.setId(null);
        bonusHistoryUser.setBonusAction(BonusActionEnum.CONSUME_BONUS_DISCARD.getCode());
        bonusHistoryUser.setActionName(BonusActionEnum.CONSUME_BONUS_DISCARD.getDesc());
        bonusHistoryUser.setBhuDesc(request.getDiscardRemark());
        bonusHistoryUser.setIsReturnBonus(1);
        bonusHistoryUser.setBonus(discardBonus.multiply(BigDecimal.valueOf(-1)));
        bonusHistoryUser.setDesiredBonus(discardBonus.multiply(BigDecimal.valueOf(-1)));
        bonusHistoryUser.setRealBonus(discardBonus.multiply(BigDecimal.valueOf(-1)));
        bonusHistoryUser.setUseableBonus(bonus.getBonus());
        bonusHistoryUser.setReturnBonusHistoryUserId(returnBonusHistoryUserId);
        bonusHistoryUser.setCreaterId(request.getOperatorId());
        bonusHistoryUser.setCreater(request.getOperatorName());
        bonusHistoryUser.setUpdaterId(request.getOperatorId());
        bonusHistoryUser.setUpdater(request.getOperatorName());
        bonusHistoryUser.setAuditor("");
        bonusHistoryUser.setAuditRemark("");
        bonusHistoryUser.setAuditorId(0L);
        bonusHistoryUser.setAuditTime(null);
        bonusHistoryUser.setExceedLimitReason("");
        bonusHistoryUser.setAuditStatus(AuditStatusEnum.NONE.getCode());
        bonusHistoryUser.setAuditIndex(null);
        bonusHistoryUser.setDiscardStatus(DiscardStatusEnum.NONE.getCode());
        bonusHistoryUser.setDiscardTime(null);
        bonusHistoryUser.setDiscardRemark("");
        bonusHistoryUser.setRefid(autoIncrementBiz.getRefId(bonusHistoryUser.getProjectId()).toString());
        bonusHistoryUser.setCardTypeId(preCardTypeId);
        bonusHistoryUser.setCreateTime(LocalDateTime.now());
        bonusHistoryUser.setUpdateTime(LocalDateTime.now());
        bonusHistoryUser.setBonusTime(LocalDateTime.now());
    }

    private void updateReturnBonusHistory(DiscardConsBonusHistoryRequest request, LocalDateTime now, List<ReturnBonusHistory> returnBonusHistories) {
        returnBonusHistories.forEach(t -> {
            if (t.getSyncState().equals(SyncStateEnum.SUCCESS.getCode())) {
                t.setDiscardStatus(DiscardStatusEnum.DISCARD.getCode());
                t.setDiscardTime(now);
            } else if (t.getSyncState().equals(SyncStateEnum.PROCESSING.getCode())) {
                t.setBizStatus(BizStatusEnum.DELETED.getCode());
            }
            t.setUpdaterId(request.getOperatorId());
            t.setUpdater(request.getOperatorName());
        });
    }

    private GradeRecord buildGradeRecord(DiscardConsBonusHistoryRequest request, ConsBonusHistory consBonusHistory, Member member, MemberCardConfig memberCardConfig, Bonus bonus) {
        int gradeType = GradeTypeEnum.GRADING.getCode();
        if (memberCardConfig.getCardLevel() > member.getCardLevel()) {
            gradeType = GradeTypeEnum.UPGRADE.getCode();
        } else if (memberCardConfig.getCardLevel() < member.getCardLevel()) {
            gradeType = GradeTypeEnum.DEGRADE.getCode();
        }

        GradeRecord gradeRecord = new GradeRecord();
        gradeRecord.setGroupId(consBonusHistory.getGroupId());
        gradeRecord.setProjectId(consBonusHistory.getProjectId());
        gradeRecord.setMemberPoolId(consBonusHistory.getMemberPoolId());
        gradeRecord.setGradeType(gradeType);
        gradeRecord.setCardNo(member.getCardNo());
        gradeRecord.setUserId(member.getUserId());
        gradeRecord.setMemberId(member.getId());
        gradeRecord.setConsumeBonusId(0L);
        gradeRecord.setMobile(member.getMobile());
        gradeRecord.setIsCreateCard(0);
        gradeRecord.setTitleAfter(memberCardConfig.getTitle());
        gradeRecord.setCardTypeAfterId(memberCardConfig.getId());
        gradeRecord.setTitleBefore(member.getTitle());
        gradeRecord.setCardTypeBeforeId(member.getMemberCardConfigId());
        gradeRecord.setIsHandAdjustment(1);
        gradeRecord.setBonus(bonus.getBonus());
        gradeRecord.setIsRecalculateCreate(0);
        gradeRecord.setIsInvalid(0);
        gradeRecord.setRemark("消费积分作废手动调整");
        gradeRecord.setGradeChangeRuleId(0L);
        gradeRecord.setGradeChangeType(GradeChangeTypeEnum.MANUAL_ADJUST.getCode());
        gradeRecord.setStartTime(null);
        gradeRecord.setEndTime(null);
        gradeRecord.setCreaterId(request.getOperatorId());
        gradeRecord.setCreater(request.getOperatorName());
        gradeRecord.setUpdaterId(request.getOperatorId());
        gradeRecord.setUpdater(request.getOperatorName());
        gradeRecord.setBusinessName("消费");
        gradeRecord.setBusinessParameter(consBonusHistory.getTradeId());
        gradeRecord.setBusinessType(7);
        return gradeRecord;
    }
}
