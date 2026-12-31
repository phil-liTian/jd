package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.date.DateTime;
import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.metadata.CellData;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.itextpdf.text.Document;
import com.itextpdf.text.Font;
import com.itextpdf.text.PageSize;
import com.itextpdf.text.Phrase;
import com.itextpdf.text.pdf.BaseFont;
import com.itextpdf.text.pdf.PdfPCell;
import com.itextpdf.text.pdf.PdfPTable;
import com.itextpdf.text.pdf.PdfWriter;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.FileUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.*;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.thePoint.ExchangeConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.thePoint.ExchangeRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.xhj.*;
import com.jd.mallcoo.custom.mp.contract.request.xhj.thePoint.ExchangeRecordPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.xhj.thePoint.UpdateExchangeConfigRequest;
import com.jd.mallcoo.custom.mp.contract.response.xhj.ConsumptionDeductionResponse;
import com.jd.mallcoo.custom.mp.contract.response.xhj.GetInfoByCardNoResponse;
import com.jd.mallcoo.custom.mp.contract.response.xhj.UpdateIntegralDeductionRuleResponse;
import com.jd.mallcoo.custom.mpcore.client.bi.ClientBI;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.UserTagResponseModel;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.UserTagsRequest;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.mpcore.client.mpMallClient.MpServiceClient;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xhj.*;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.RedisUtils;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.*;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.*;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mall.contract.service.GetExportRequest;
import com.jd.mallcoo.mall.contract.service.UpdateExportRequest;
import com.jd.mallcoo.mall.contract.service.dto.ExportDTO;
import com.jd.mallcoo.mall.contract.service.dto.ExportSimDTO;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.apache.poi.ss.usermodel.HorizontalAlignment;
import org.apache.poi.ss.usermodel.VerticalAlignment;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;


@Service
public class XHJService extends ServiceBase {

    @Autowired
    private ScrollMessageConfigRepository scrollMessageConfigRepository;
    @Autowired
    private IntegralDeductionRuleRepository integralDeductionRuleRepository;
    @Autowired
    private IntegralDeductionRecordRepository integralDeductionRecordRepository;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Value("${upload.service.url}")
    private String uploadServiceUrl;
    @Autowired
    private MallClient mallServiceClient;
    @Autowired
    private RedisUtils redisUtils;

    //region 组件配置 MP 接口

    /**
     * 获取组件配置
     *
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

    /**
     * 更新组件内容
     *
     * @param request
     * @return
     */
    public BizResult updateScrollMessageConfig(UpdateScrollMessageConfigRequest request) {
        ScrollMessageConfig config = ModelConverterUtil.toVo(request, ScrollMessageConfig.class);
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var oldConfig = scrollMessageConfigRepository.getConfigByMallId(request.getMallID());
        if (oldConfig == null) {
            //新增
            config.setMallid(request.getMallID());
            config.setCreateTime(LocalDateTime.now());
            config.setCreator(currentUser.getName());
            config.setCreatorId(currentUser.getId());
            config.setUpdateTime(LocalDateTime.now());
            config.setUpdator(currentUser.getName());
            config.setUpdatorId(currentUser.getId());
            config = scrollMessageConfigRepository.saveEntity(config);
            if (config.getId() <= 0) {
                return new BizResult(0, "操作失败");
            }
        } else {
            config.setId(oldConfig.getId());
            config = scrollMessageConfigRepository.UpdateConfig(config);
            if (config == null) {
                return new BizResult(0, "操作失败");
            }
        }
        return new BizResult();
    }
    //endregion 组件配置


    //region 积分抵现 mp 接口

    /**
     * 获取配置列表
     *
     * @param request
     * @return
     */
    public Pager<IntegralDeductionRuleDto> getIntegralDeductionRuleList(IntegralDeductionRuleRequest request) {
        Pager<IntegralDeductionRuleDto> pageInfo = integralDeductionRuleRepository.qryIntegralDeductionRulePage(request);
        for (IntegralDeductionRuleDto ruleConfig : pageInfo.getData()) {
            //检查抵扣规则的统计数据,及清零 当日统计数据
            if (ruleConfig.getLastOrderTime() != null && ruleConfig.getLastOrderTime().toLocalDate().isBefore(LocalDate.now()) && ruleConfig.getSingeTotalAmount() != 0 && ruleConfig.getSingeTotalCount() != 0) {
                //日期变更，最后订单日期，小于当前日期
                ruleConfig.setSingeTotalAmount(0);
                ruleConfig.setSingeTotalCount(0);
            }
        }
        return pageInfo;
    }

    /**
     * 获取积分抵现活动详情
     *
     * @param request
     * @return
     */
    public IntegralDeductionRuleDto getIntegralDeductionRuleDetail(BaseIdRequest request) {
        //获取 商场会员卡级信息
        var result = new IntegralDeductionRuleDto();
        List<MemberCardConfigModel> cardList = new ArrayList<>();
        try {
            var cardData = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
            if (cardData.getCode() == 1) {
                cardList = cardData.getData();
            }
        } catch (Exception e) {
        }

        if (request.getId() > 0) {
            var rule = integralDeductionRuleRepository.getConfigById(request.getId(), request.getMallID());
            if (rule == null) {
                throw new BizException(0, "此活动信息不存在！");
            }
            result = ModelConverterUtil.toVo(rule, IntegralDeductionRuleDto.class);
            //处理 卡级
            if (!CollectionUtils.isEmpty(cardList)) {
                if (CollectionUtils.isEmpty(result.getCardRules())) {
                    List<IntegralDeductionCardRuleDto> rules = cardList.stream().map(item -> {
                        IntegralDeductionCardRuleDto cardRuleDto = new IntegralDeductionCardRuleDto();
                        cardRuleDto.setCardID(item.getId());
                        cardRuleDto.setCardLevel(item.getCardLevel());
                        cardRuleDto.setCardTitle(item.getTitle());
                        return cardRuleDto;
                    }).collect(Collectors.toList());
                    result.setCardRules(rules);
                } else {
                    result.setCardRules(new ArrayList<>());
                    for (MemberCardConfigModel cardModel : cardList) {
                        var cardRule = rule.getCardRules().stream().filter(x -> x.getCardLevel().equals(cardModel.getCardLevel())).findFirst().orElse(null);
                        if (cardRule != null) {
                            IntegralDeductionCardRuleDto cardRuleDto = ModelConverterUtil.toVo(cardRule, IntegralDeductionCardRuleDto.class);
                            cardRuleDto.setCardTitle(cardModel.getTitle());
                            result.getCardRules().add(cardRuleDto);

                        } else {
                            IntegralDeductionCardRuleDto cardRuleDto = new IntegralDeductionCardRuleDto();
                            cardRuleDto.setCardID(cardModel.getId());
                            cardRuleDto.setCardLevel(cardModel.getCardLevel());
                            cardRuleDto.setCardTitle(cardModel.getTitle());
                            result.getCardRules().add(cardRuleDto);
                        }
                    }
                }
            }
            return result;

        }
        //新活动
        if (!CollectionUtils.isEmpty(cardList)) {
            List<IntegralDeductionCardRuleDto> rules = cardList.stream().map(item -> {
                IntegralDeductionCardRuleDto cardRuleDto = new IntegralDeductionCardRuleDto();
                cardRuleDto.setCardID(item.getId());
                cardRuleDto.setCardLevel(item.getCardLevel());
                cardRuleDto.setCardTitle(item.getTitle());
                return cardRuleDto;
            }).collect(Collectors.toList());
            rules = rules.stream().sorted((x, y) -> y.getCardLevel() - x.getCardLevel()).collect(Collectors.toList());
            result.setCardRules(rules);
        }
        return result;
    }

    /**
     * 修改活动状态
     *
     * @param request
     * @return
     */
    public UpdateIntegralDeductionRuleResponse updateIntegralDeductionRuleStatus(UpdateStatusRequest request) {
        IntegralDeductionRule entity = IntegralDeductionRule.CreateEntity(IntegralDeductionRule.class);
        if (request.getStatus() == 0 || request.getStatus() == 1 || request.getStatus() == -1) {
            entity.setStatus(request.getStatus());//上、下架
            if (request.getStatus() == -1) {
                //删除
                entity.setIsDel(true);
            }
            entity.setId(request.getId());
            IntegralDeductionRule dbEntity = integralDeductionRuleRepository.queryById(request.getId());
            if (dbEntity == null) {
                throw new BizException(0, "此活动信息不存在！");
            }
            if (request.getStatus() == 1) {
                //上架操作，需要验证是否有商户冲突 //检查商户规则是否冲突
                var shopIds = dbEntity.getShops().stream().map(IntegralDeductionShop::getShopId).collect(Collectors.toList());
                if (!CollectionUtils.isEmpty(shopIds)) {
                    SaveIntegralDeductionRuleRequest ruleRequest = new SaveIntegralDeductionRuleRequest();
                    ruleRequest.setMallID(dbEntity.getMallid());
                    ruleRequest.setId(dbEntity.getId());
                    ruleRequest.setActivityBegin(dbEntity.getActivityBegin());
                    ruleRequest.setActivityEnd(dbEntity.getActivityEnd());
                    //查询同一时间内上架的有效规则
                    var ruleList = integralDeductionRuleRepository.checkRuleShop(ruleRequest);

                    if (!CollectionUtils.isEmpty(ruleList)) {
                        for (IntegralDeductionRule item : ruleList) {
                            List<String> cardTitleList = new ArrayList<>();
                            List<String> shopNameList = new ArrayList<>();
                            List<String> errorMessageList = new ArrayList<>();

                            if (!CollectionUtils.isEmpty(item.getShops())) {
                                for (IntegralDeductionCardRule cardRule : item.getCardRules()) {
                                    if (cardRule.isHasSelect()) {
                                        var card = dbEntity.getCardRules().stream().filter(x -> x.getCardID() == cardRule.getCardID() && x.isHasSelect()).findFirst().orElse(null);
                                        if (card != null) {
                                            cardTitleList.add(card.getCardTitle());
                                        }
                                    }
                                }
                                for (IntegralDeductionShop shopItem : item.getShops()) {
                                    var shop = shopIds.stream().filter(x -> x.equals(shopItem.getShopId())).findFirst().orElse(null);
                                    if (shop != null) {
                                        shopNameList.add(shopItem.getShopName());
                                    }
                                }
                                //同一卡级规则，有相同商户
                                if (!CollectionUtils.isEmpty(shopNameList) && !CollectionUtils.isEmpty(cardTitleList)) {
                                    String errorMsg = String.format("ID【%d】,名称【%s】", item.getId(), item.getActivityName());
                                    errorMessageList.add(errorMsg);
                                }
                            }

                            if (!CollectionUtils.isEmpty(errorMessageList)) {
                                var result = new UpdateIntegralDeductionRuleResponse();
                                result.setSuccess(false);
                                result.setMessage(StringUtils.join(errorMessageList));
                                result.setCardTitles(StringUtils.join(cardTitleList));
                                result.setShopNames(StringUtils.join(shopNameList));
                                return result;
                            }

                        }

                    }
                }
            }
            defaualVal(entity);
            if (integralDeductionRuleRepository.updateById(entity)) {
                var result = new UpdateIntegralDeductionRuleResponse();
                result.setSuccess(true);
                return result;
            }
            throw new BizException(0, "操作失败！");
        }
        throw new BizException(0, "此操作不存在！");
    }

    /**
     * 新增，编辑积分抵现规则
     *
     * @param request
     * @return
     */
    public UpdateIntegralDeductionRuleResponse updateIntegralDeductionRule(SaveIntegralDeductionRuleRequest request) {
        //检查商户规则是否冲突
        if (CollectionUtils.isEmpty(request.getShops())) {
            throw new BizException(0, "规则适用商户不能为空");
        }
        try {
            var shopIds = request.getShops().stream().map(IntegralDeductionShopDto::getShopId).collect(Collectors.toList());
            if (!CollectionUtils.isEmpty(shopIds)) {
                var ruleList = integralDeductionRuleRepository.checkRuleShop(request);
                List<String> cardTitleList = new ArrayList<>();
                List<String> shopNameList = new ArrayList<>();
                List<String> errorMessageList = new ArrayList<>();
                if (!CollectionUtils.isEmpty(ruleList)) {
                    for (IntegralDeductionRule item : ruleList) {
                        if (!CollectionUtils.isEmpty(item.getShops())) {
                            for (IntegralDeductionCardRule cardRule : item.getCardRules()) {
                                var card = request.getCardRules().stream().filter(x -> x.getCardID() == cardRule.getCardID() && x.isHasSelect()).findFirst().orElse(null);
                                if (card != null) {
                                    cardTitleList.add(card.getCardTitle());
                                }
                            }
                            for (IntegralDeductionShop shopItem : item.getShops()) {
                                var shop = shopIds.stream().filter(x -> x.equals(shopItem.getShopId())).findFirst().orElse(null);
                                if (shop != null) {
                                    shopNameList.add(shopItem.getShopName());
                                }
                            }
                            if (!CollectionUtils.isEmpty(shopNameList)) {
                                String errorMsg = String.format("编号【%d】,名称【%s】", item.getId(), item.getActivityName());
                                errorMessageList.add(errorMsg);
                            }

                        }
                    }
                    if (!CollectionUtils.isEmpty(errorMessageList)) {
                        var result = new UpdateIntegralDeductionRuleResponse();
                        result.setSuccess(false);
                        result.setMessage(StringUtils.join(errorMessageList));
                        result.setCardTitles(StringUtils.join(cardTitleList));
                        result.setShopNames(StringUtils.join(shopNameList));
                        return result;
                    }
                }
            }

            //没有 重复shopId
            IntegralDeductionRule entity = IntegralDeductionRule.CreateEntity(IntegralDeductionRule.class);
            BeanUtils.copyProperties(request, entity);
            entity.setMallid(request.getMallID());
            entity.setCardRules(new ArrayList<>());
            if (!CollectionUtils.isEmpty(request.getCardRules())) {
                entity.setCardRules(ModelConverterUtil.toVos(request.getCardRules(), IntegralDeductionCardRule.class));
            }
            entity.setShops(new ArrayList<>());
            if (!CollectionUtils.isEmpty(request.getShops())) {
                entity.setShops(ModelConverterUtil.toVos(request.getShops(), IntegralDeductionShop.class));
            }
            defaualVal(entity);

            if (request.getId() > 0) {
                var dbEntity = integralDeductionRuleRepository.queryById(request.getId());
                if (dbEntity == null) {
                    throw new BizException(0, "未找到当前活动信息");

                }
                //统计值不更新
                entity.setOrderTotalAmount(dbEntity.getOrderTotalAmount());
                entity.setOrderTotalCount(dbEntity.getOrderTotalCount());
                entity.setSingeTotalAmount(dbEntity.getSingeTotalAmount());
                entity.setSingeTotalCount(dbEntity.getSingeTotalCount());
            }

            var nEntity = integralDeductionRuleRepository.saveEntity(entity);
            //修改操作
            if (nEntity == null) {
                throw new BizException(0, "操作失败，请稍后重试！");
            }

            var result = new UpdateIntegralDeductionRuleResponse();
            result.setSuccess(true);
            return result;
        } catch (Exception ex) {
            throw new BizException(0, ex.getMessage());
        }
    }


    /**
     * 获取积分抵现记录列表
     *
     * @param request
     * @return
     */
    public Pager<IntegralDeductionRecordDto> getIntegralDeductionRecordList(IntegralDeductionRecordRequest request) {
        Pager<IntegralDeductionRecordDto> pageInfo = integralDeductionRecordRepository.qryIntegralDeductionRecordPage(request);
        if (pageInfo != null && pageInfo.getData() != null) {
            for (IntegralDeductionRecordDto recordDto : pageInfo.getData()) {
                if (!CollectionUtils.isEmpty(recordDto.getImageList())) {
                    List<String> imgStrs = new ArrayList<>();
                    for (String imgPath : recordDto.getImageList()) {
                        imgStrs.add(formatImgUrl(imgPath));
                    }
                    recordDto.setImageListStr(imgStrs);
                }
            }
        }
        return pageInfo;
    }

    /**
     * 查询抵扣记录操作日志
     *
     * @param request
     * @return
     */
    public List<OperateLogDto> getIntegralDeductionRecordLogs(IdRequest request) {
        var record = integralDeductionRecordRepository.queryById(request.getId());
        if (record == null) {
            throw new BizException(0, "订单不存在");
        }
        return ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class);
    }


    /**
     * 管理员发起撤销操作回滚积分
     *
     * @param request
     * @return
     */
    public Boolean rollbackIntegralByAdmin(RollbackIntegralByAdminRequest request) {
        if (request.getRefundType() == null || request.getRefundAmount() == null || request.getRefundAmount() <= 0) {
            throw new BizException(0, "参数异常");
        }
        var record = integralDeductionRecordRepository.queryById(request.getId());
        if (record == null) {
            throw new BizException(0, "订单不存在");
        }
        if (record.getStatus() == 0 || record.getStatus() == 2) {
            throw new BizException(0, "订单不可撤销");
        }
        //计算撤销积分
        double rBonus = request.getRefundAmount().doubleValue() * record.getCashInRatio();
        request.setRefundBonus(rBonus);
        if (record.getUseBonus() < request.getRefundBonus().doubleValue()) {
            throw new BizException(0, "撤销使用积分大于已抵扣积分");
        }
        if (record.getUseBonus() == request.getRefundBonus()) {
            //剩余 已使用积分 等于 撤销积分，默认为整单退
            request.setRefundType(2);
        }

        integralDeductionRecordRepository.updateLogs(record.getId(),
                new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "管理员-撤销积分: " + request.getRefundBonus() + "; 撤销金额: " + request.getRefundAmount()));

        //region 回滚积分
        try {
            ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest = new ModifyVipBonusRevokeRequest();
            modifyVipBonusRevokeRequest.setMallID(request.getMallID());
            modifyVipBonusRevokeRequest.setUserID(record.getUserID());
            modifyVipBonusRevokeRequest.setBonusAction(1025);//积分抵线下消费
            modifyVipBonusRevokeRequest.setBonus(request.getRefundBonus());
            var rollRefID = record.getModifyBonusRefID() + "_Revoke_0";//记录进 record 表
            if (!CollectionUtils.isEmpty(record.getRollBackRefIDList())) {
                long refCount = record.getRollBackRefIDList().stream().count();
                rollRefID = record.getModifyBonusRefID() + "_Revoke_" + refCount;
            }
            modifyVipBonusRevokeRequest.setRollBackRefID(rollRefID);
            modifyVipBonusRevokeRequest.setRefID(record.getModifyBonusRefID());
            var revokeResult = clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
            if (revokeResult.getCode() == 1) {
                //积分回滚 成功，修改 各项累计金额
                integralDeductionRecordRepository.updateDeductionAmount(record.getId(), request.getRefundAmount(), request.getRefundBonus());
                integralDeductionRecordRepository.updateLogs(record.getId(),
                        new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "管理员撤销抵扣积分成功")
                        , request.getRefundType(), rollRefID);
            } else {
                //积分回滚失败，进日志
//                integralDeductionRecordRepository.updateLogs(record.getId(), new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
//                        StringUtils.join("uid:",record.getUserID(),";name:",record.getNickName(),";回滚积分失败;请求参数：".concat(JSONArray.toJSON(modifyVipBonusRevokeRequest).toString()).concat(";返回值:")
//                                .concat(JSONArray.toJSON(revokeResult).toString()).concat(";"))));
                throw new BizException(0, revokeResult.getMessage());
            }
        } catch (Exception ex) {
            //积分回滚失败，进日志
            integralDeductionRecordRepository.updateLogs(record.getId(), new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "管理员撤销抵扣积分失败:".concat(ex.getMessage())));

            throw new BizException(0, "撤销积分失败:".concat(ex.getMessage()));
        }
        //endregion

        //修改积分规则，统计值
        var rule = integralDeductionRuleRepository.getConfigById(record.getRuleID(), record.getMallid());
        if (rule == null) {
            integralDeductionRecordRepository.updateLogs(record.getId(), new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "抵现活动规则异常"));
            return true;
        }
        //判断是否是当日订单
        var now = LocalDateTime.now();
        var startTime = LocalDateTime.of(now.getYear(), now.getMonth(), now.getDayOfMonth(), 0, 0, 0);
        var endTime = startTime.plusDays(1).minusSeconds(1);
        boolean isToday = false;
        if (record.getCreateTime().isAfter(startTime) && record.getCreateTime().isBefore(endTime)) {
            //当日订单
            isToday = true;
        }
        //更新统计值
        integralDeductionRuleRepository.updateActivityRule(record.getRuleID(), request.getRefundAmount(), request.getRefundType(), isToday);
        return true;
    }

    //endregion mp 接口

    //region 积分抵现 oa 接口

    /**
     * 查询会员及抵扣规则信息
     *
     * @param request
     * @return
     */
    public GetInfoByCardNoResponse getInfoByCardNo(GetUserInfoRequest request) {
        //查询登录 商户信息
        var oaUser = getCurrUser();
        if (oaUser == null || StringUtils.isEmpty(request.getCardNo()) || CollectionUtils.isEmpty(oaUser.getMallIdList()) || CollectionUtils.isEmpty(oaUser.getShopIDList())) {
            throw new BizException(0, "当前商户未查询到信息");
        }
        Long mallId = oaUser.getMallIdList().stream().findFirst().orElse(null);
        Long shopId = oaUser.getShopIDList().stream().findFirst().orElse(null);
        if (mallId == null || mallId == 0 || shopId == null || shopId == 0) {
            throw new BizException(0, "当前商户未查询到活动信息");
        }
        request.setMallID(mallId);
        request.setShopID(shopId);

        //查询会员信息
        var mallCardInfo = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, request.getCardNo(), ""));
        if (mallCardInfo.getCode() != 1 || mallCardInfo.getData() == null) {
            throw new BizException(0, "未查询到当前会员信息");
        }

        //查询用户信息
        var userInfo = clientUser.getUser(new GetUserRequest(request.getMallID(), null, mallCardInfo.getData().getUID()));
        if (userInfo.getCode() != 1 || userInfo.getData() == null) {
            throw new BizException(0, "未查询到当前用户信息");
        }

        //根据登录信息mallId 以及shopId 和 会员卡级 查询当前会员可用抵扣规则
        var rulesConfig = integralDeductionRuleRepository.getConfig(request.getMallID(), request.getShopID(), mallCardInfo.getData().getCardLevel());
        if (CollectionUtils.isEmpty(rulesConfig)) {
            throw new BizException(0, "很抱歉，今日抵现活动已结束。");
        }
//        List<IntegralDeductionCardRule> cardRules = rulesConfig.stream().flatMap(a -> a.getCardRules().stream())
//                .filter(b -> b.getCardLevel().equals(mallCardInfo.getData().getCardLevel())).collect(Collectors.toList());
//        if(CollectionUtils.isEmpty(cardRules)){
//            throw new BizException(0, "很抱歉，当前会员等级未满足抵现条件。");
//        }
        IntegralDeductionRule ruleConfig = null;
        for (IntegralDeductionRule rConfig : rulesConfig) {
            var cardRule = rConfig.getCardRules().stream().filter(x -> x.getCardLevel().equals(mallCardInfo.getData().getCardLevel()) && x.isHasSelect()).findFirst().orElse(null);
            if (cardRule != null) {
                ruleConfig = rConfig;
            }
        }
        if (ruleConfig == null) {
            throw new BizException(0, "很抱歉，当前会员等级未满足抵现条件。");
        }

        var result = new GetInfoByCardNoResponse();
        //记录用户信息
        result.setNickName(userInfo.getData().getNickName());
        result.setUserName(userInfo.getData().getUserName());
        result.setAvatar(userInfo.getData().getAvatar());
//        result.setMobile(userInfo.getData().getMobile());
//        result.setUID(userInfo.getData().getId());
        result.setCardTypeID(mallCardInfo.getData().getCardTypeID());
        result.setCardLevel(mallCardInfo.getData().getCardLevel());
        result.setCardTitle(mallCardInfo.getData().getCardTitle());
        result.setCardNo(mallCardInfo.getData().getCardNo());
        result.setBonus(mallCardInfo.getData().getBonus());
        result.setCacheBonus(mallCardInfo.getData().getCacheBonus());
        result.setTotalBonus(mallCardInfo.getData().getTotalBonus());
        result.setRuleID(ruleConfig.getId());
        result.setActivityName(ruleConfig.getActivityName());
        result.setActivityDescription(ruleConfig.getActivityDescription());
        result.setActivityBegin(ruleConfig.getActivityBegin());
        result.setActivityEnd(ruleConfig.getActivityEnd());
        result.setOrderDeductionRatio(ruleConfig.getOrderDeductionRatio());
        result.setHasUploadImage(ruleConfig.getHasUploadImage());
//        var shops = ModelConverterUtil.toVos(ruleConfig.getShops(), IntegralDeductionShopDto.class);
//        result.setShops(shops);
        var shop = ruleConfig.getShops().stream().filter(s -> s.getShopId() == request.getShopID().longValue()).findFirst().orElse(null);
        IntegralDeductionShopDto shopInfo = new IntegralDeductionShopDto();
        shopInfo.setShopId(shop.getShopId());
        shopInfo.setShopName(shop.getShopName());
        result.setShop(shopInfo);

        //查询当前规则中，当前卡级对应规则信息
        IntegralDeductionCardRule cardRule = ruleConfig.getCardRules().stream().filter(c -> c.getCardLevel().equals(mallCardInfo.getData().getCardLevel())).findFirst().orElse(null);
        if (cardRule == null) {
            return result;
//            throw new BizException(0, "当前会员信息卡级没有对应抵扣优惠");
        }
        var cardRuleDto = ModelConverterUtil.toVo(cardRule, IntegralDeductionCardRuleDto.class);
        result.setCardRule(cardRuleDto);

        return result;
    }

    /**
     * 消费抵扣
     *
     * @param request
     * @return
     */
    public ConsumptionDeductionResponse consumptionDeduction(ConsumptionDeductionRequest request) {
        //region 入参校验
        if (request.getAmount() <= 0 || request.getDeductionAmount() <= 0 || request.getUseBonus() <= 0
                || StringUtils.isEmpty(request.getCardNo()) || request.getRuleID() <= 0) {
            throw new BizException(-2, "积分抵扣参数异常");
        }
        //endregion

        //region 商户校验
        //查询登录 oa用户 商户信息
        var oaUser = getCurrUser();
        if (oaUser == null || CollectionUtils.isEmpty(oaUser.getMallIdList()) || CollectionUtils.isEmpty(oaUser.getShopIDList())) {
            throw new BizException(0, "当前商户未查询到信息");
        }
        Long mallId = oaUser.getMallIdList().stream().findFirst().orElse(null);
        Long shopId = oaUser.getShopIDList().stream().findFirst().orElse(null);
        if (mallId == null || mallId == 0 || shopId == null || shopId == 0) {
            throw new BizException(0, "当前商户未查询到活动信息");
        }
        request.setMallID(mallId);
        request.setShopID(shopId);
        //endregion
        //查询当前抵扣规则
        var ruleConfig = integralDeductionRuleRepository.getConfigById(request.getRuleID(), request.getMallID());
        if (ruleConfig == null || ruleConfig.getStatus() != 1) {
            throw new BizException(0, "未查询到当前商场抵扣活动信息");
        }
        GetMallCardResponse mallCardInfoData = null;
        UserCModel userInfoData = null;
        String orderNoString = null;

        var key = "XHJ_ConsumptionDeduction:" + mallId + "_" + request.getRuleID();//  "_" + shopId + "_" + request.getCardNo();
        if (!redisUtils.getLock(key, 1, 2000L)) {
            throw new BizException(0, "当前繁忙中，请稍后重试");
        }
        try {
            //region 当前抵扣规则
            //检查抵扣规则的统计数据,及清零 当日统计数据
            if (ruleConfig.getLastOrderTime() != null && ruleConfig.getLastOrderTime().toLocalDate().isBefore(LocalDate.now()) && ruleConfig.getSingeTotalAmount() != 0 && ruleConfig.getSingeTotalCount() != 0) {
                //日期变更，最后订单日期，小于当前日期
                integralDeductionRuleRepository.updateRuleStatisticsData(ruleConfig.getId());
            }
            var shopInfo = ruleConfig.getShops().stream().filter(x -> x.getShopId() == request.getShopID().longValue()).findFirst().orElse(null);
            if (shopInfo == null) {
                throw new BizException(0, "当前抵扣活动不包含当前商户");
            }
            //校验活动有效期
            var now = LocalDateTime.now();
            if (now.isBefore(ruleConfig.getActivityBegin()) || now.isAfter(ruleConfig.getActivityEnd())) {
                throw new BizException(0, "很抱歉，今日抵现活动已结束。");//"当前抵扣活动不在有效期");
            }
            //校验活动有效时段
            if (ruleConfig.isHasAvailableWeek()) {
//            Integer week = ruleConfig.getWeekDays().stream().filter(w -> w.intValue() == now.getDayOfWeek().getValue()).findFirst().orElse(null);
                if (!ruleConfig.getWeekDays().contains(now.getDayOfWeek().getValue())) {
                    throw new BizException(0, "当前日期不在活动可用时段");
                }
            }
            if (ruleConfig.isHasAvailableTime() && StringUtils.isNotEmpty(ruleConfig.getAvailableTimeBegin()) && StringUtils.isNotEmpty(ruleConfig.getAvailableTimeEnd())) {
                LocalTime nowTime = now.toLocalTime();
                LocalTime startTime = LocalTime.parse(ruleConfig.getAvailableTimeBegin());
                LocalTime endTime = LocalTime.parse(ruleConfig.getAvailableTimeEnd());
                if (startTime.isAfter(nowTime) || endTime.isBefore(nowTime)) {
                    throw new BizException(0, "当前时间不在活动可用时段");
                }
            }
            //整单折扣比例 计算
            double dAmount = request.getAmount() * ruleConfig.getOrderDeductionRatio() / 100;
            if (dAmount < request.getDeductionAmount()) {
                throw new BizException(0, "折扣金额超过整单可用最大折扣");
            }

            //校验活动金额限制
            if (ruleConfig.getActivityTotalAmount() > 0 && ruleConfig.getActivityTotalAmount() < ruleConfig.getOrderTotalAmount() + request.getDeductionAmount()) {
                if (ruleConfig.getActivityTotalAmount() - ruleConfig.getOrderTotalAmount() <= 0) {
                    throw new BizException(0, "活动抵扣额度已用完,活动结束");
                }
                throw new BizException(-1, String.format("活动剩余额度[%.2f元],本次抵扣超出额度抵扣失败", ruleConfig.getActivityTotalAmount() - ruleConfig.getOrderTotalAmount()));
            }
            //校验单日金额限制
            if (ruleConfig.isHasSingeTotalAmountLimit() && ruleConfig.getSingeTotalAmountLimit() > 0 && ruleConfig.getSingeTotalAmountLimit() < ruleConfig.getSingeTotalAmount() + request.getDeductionAmount()) {
                if (ruleConfig.getActivityTotalAmount() - ruleConfig.getOrderTotalAmount() <= 0) {
                    throw new BizException(0, "活动今日抵扣额度已用完,活动结束");
                }
                throw new BizException(-1, String.format("活动今日剩余额度[%.2f元],本次抵扣超出额度抵扣失败", ruleConfig.getSingeTotalAmountLimit() - ruleConfig.getSingeTotalAmount()));
            }
            //校验活动笔数限制
            if (ruleConfig.getActivitiesTotalNumber() > 0 && ruleConfig.getActivitiesTotalNumber() < ruleConfig.getOrderTotalCount() + 1) {
                throw new BizException(0, "活动笔数已用完,活动结束");
            }
            //校验单日活动笔数
            if (ruleConfig.isHasSingeTotalNumberLimit() && ruleConfig.getSingeTotalNumberLimit() > 0 && ruleConfig.getSingeTotalNumberLimit() < ruleConfig.getSingeTotalCount() + 1) {
                throw new BizException(0, "活动今日笔数已用完,活动结束");
            }
            //endregion

            //region 卡级抵扣校验
            //查询会员信息
            var mallCardInfo = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, request.getCardNo(), ""));
            if (mallCardInfo.getCode() != 1 || mallCardInfo.getData() == null) {
                throw new BizException(0, "未查询到当前会员信息");
            }
            mallCardInfoData = mallCardInfo.getData();
            //查询用户信息
            var userInfo = clientUser.getUser(new GetUserRequest(request.getMallID(), "", mallCardInfo.getData().getUID()));
            if (userInfo.getCode() != 1 || userInfo.getData() == null) {
                throw new BizException(0, "未查询到当前用户信息");
            }
            userInfoData = userInfo.getData();

            //校验积分
            if (request.getUseBonus() > mallCardInfo.getData().getBonus()) {
                throw new BizException(0, "当前会员可用积分不足");
            }
            //校验当前会员卡级是否符合
            IntegralDeductionCardRule cardRule = ruleConfig.getCardRules().stream().filter(c -> c.getCardLevel().equals(mallCardInfo.getData().getCardLevel()) && c.isHasSelect()).findFirst().orElse(null);
            if (cardRule == null) {
                throw new BizException(0, "当前会员卡级没有对应抵扣优惠");
            }
            //校验积分 抵扣金额 比例
            if (request.getUseBonus() != request.getDeductionAmount() * cardRule.getCashInRatio()) {
                throw new BizException(0, "当前会员积分抵扣金额异常");
            }
            //校验 单笔最低抵扣金额，单笔最高抵扣金额
            if (cardRule.getSingleMinDeductionAmount() > 0) {
                if (request.getDeductionAmount() < cardRule.getSingleMinDeductionAmount()) {
                    throw new BizException(0, "当前抵扣金额不符合当前卡级单笔最低抵扣额度限制");
                }
            }
            if (cardRule.getSingleMaxDeductionAmount() > 0) {
                if (request.getDeductionAmount() > cardRule.getSingleMaxDeductionAmount()) {
                    throw new BizException(0, "当前抵扣金额不符合当前卡级单笔最高抵扣额度限制");
                }
            }

            //校验 卡级规则 剩余次数,/ 剩余金额
            if (cardRule.getCashNumberLimit() > 0 || cardRule.getCreditLimit() > 0) {
                var records = integralDeductionRecordRepository.deductionAmountCount(request.getMallID(), ruleConfig.getId(), mallCardInfo.getData().getCardTypeID(), mallCardInfo.getData().getUID(), null);
                if (!CollectionUtils.isEmpty(records)) {
                    var count = records.stream().count();
                    if (cardRule.getCashNumberLimit() > 0 && count >= cardRule.getCashNumberLimit()) {
                        throw new BizException(0, "抵扣次数已达到最大抵扣上限");
                    }
                    var amount = records.stream().mapToDouble(o -> o.getDeductionAmount()).sum();
                    if (cardRule.getCreditLimit() > 0) {
                        if (amount >= cardRule.getCreditLimit()) {
                            throw new BizException(0, "抵扣金额已达到最大抵扣上限");
                        }
                        if (amount + request.getDeductionAmount() > cardRule.getCreditLimit()) {
                            throw new BizException(-1, String.format("卡级今日剩余额度[%.2f元],本次抵扣超出额度抵扣失败", cardRule.getCreditLimit() - amount));
                        }
                    }
                } else {
                    if (request.getDeductionAmount() > cardRule.getCreditLimit() && cardRule.getCreditLimit() > 0) {
                        throw new BizException(-1, String.format("卡级今日剩余额度[%.2f元],本次抵扣超出额度抵扣失败", cardRule.getCreditLimit()));
                    }
                }
            }
            //校验 卡级规则  单店剩余次数 / 单店剩余金额
            if (cardRule.getSingleShopNumberLimit() > 0 || cardRule.getSingleShopCreditLimit() > 0) {
                var records = integralDeductionRecordRepository.deductionAmountCount(request.getMallID(), ruleConfig.getId(), mallCardInfo.getData().getCardTypeID(), mallCardInfo.getData().getUID(), request.getShopID());
                if (!CollectionUtils.isEmpty(records)) {
                    var count = records.stream().count();
                    if (cardRule.getSingleShopNumberLimit() > 0 && count >= cardRule.getSingleShopNumberLimit()) {
                        throw new BizException(0, "该店抵扣次数已达到最大抵扣上限");
                    }
                    var amount = records.stream().mapToDouble(o -> o.getDeductionAmount()).sum();//入表 已抵扣金额
                    if (cardRule.getSingleShopCreditLimit() > 0) {
                        if (amount >= cardRule.getSingleShopCreditLimit()) {
                            throw new BizException(0, "该店抵扣金额已达到最大抵扣上限");
                        }
                        if (amount + request.getDeductionAmount() > cardRule.getSingleShopCreditLimit()) {
                            throw new BizException(-1, String.format("该店今日剩余额度[%.2f元],本次抵扣超出额度抵扣失败", cardRule.getSingleShopCreditLimit() - amount));
                        }
                    }
                } else {
                    if (request.getDeductionAmount() > cardRule.getSingleShopCreditLimit() && cardRule.getSingleShopCreditLimit() > 0) {
                        throw new BizException(-1, String.format("该店今日剩余额度[%.2f元],本次抵扣超出额度抵扣失败", cardRule.getSingleShopCreditLimit()));
                    }
                }
            }
            //endregion

            //扣减库存
            var dbRule = integralDeductionRuleRepository.changeRuleStatisticsData(request.getRuleID(), request.getDeductionAmount(), 1);
            if (dbRule == null) {
                throw new BizException(0, "抵扣失败，活动结束");
            }
            //region 扣减库存后校验 总金额 总次数
            //校验活动金额限制
            if (dbRule.getActivityTotalAmount() > 0 && dbRule.getActivityTotalAmount() < dbRule.getOrderTotalAmount()) {
                //还原库存
                integralDeductionRuleRepository.changeRuleStatisticsData(request.getRuleID(), -request.getDeductionAmount(), -1);

                if (dbRule.getActivityTotalAmount() - dbRule.getOrderTotalAmount() <= 0) {
                    throw new BizException(0, "活动抵扣额度已用完,活动结束");
                }
                throw new BizException(-1, String.format("活动剩余额度[%.2f元],本次抵扣超出额度抵扣失败", dbRule.getActivityTotalAmount() - dbRule.getOrderTotalAmount()));
            }
            //校验单日金额限制
            if (dbRule.isHasSingeTotalAmountLimit() && dbRule.getSingeTotalAmountLimit() > 0 && dbRule.getSingeTotalAmountLimit() < dbRule.getSingeTotalAmount()) {
                //还原库存
                integralDeductionRuleRepository.changeRuleStatisticsData(request.getRuleID(), -request.getDeductionAmount(), -1);

                if (dbRule.getActivityTotalAmount() - dbRule.getOrderTotalAmount() <= 0) {
                    throw new BizException(0, "活动今日抵扣额度已用完,活动结束");
                }
                throw new BizException(-1, String.format("活动今日剩余额度[%.2f元],本次抵扣超出额度抵扣失败", dbRule.getSingeTotalAmountLimit() - dbRule.getSingeTotalAmount()));
            }
            //校验活动笔数限制
            if (dbRule.getActivitiesTotalNumber() > 0 && dbRule.getActivitiesTotalNumber() < dbRule.getOrderTotalCount()) {
                //还原库存
                integralDeductionRuleRepository.changeRuleStatisticsData(request.getRuleID(), -request.getDeductionAmount(), -1);
                throw new BizException(0, "活动笔数已用完,活动结束");
            }
            //校验单日活动笔数
            if (dbRule.isHasSingeTotalNumberLimit() && dbRule.getSingeTotalNumberLimit() > 0 && dbRule.getSingeTotalNumberLimit() < dbRule.getSingeTotalCount()) {
                //还原库存
                integralDeductionRuleRepository.changeRuleStatisticsData(request.getRuleID(), -request.getDeductionAmount(), -1);
                throw new BizException(0, "活动今日笔数已用完,活动结束");
            }
            //endregion

            //region 创建抵扣单
            IntegralDeductionRecord order = IntegralDeductionRecord.CreateEntity(IntegralDeductionRecord.class);
            var orderNo = autoIncrementedStringRepository.getNextCode("" + request.getMallID(), request.getMallID(), "IntegralDeductionRecord", "OrderNo", 0L, "0000000000");
            List<OperateLog> logs = new ArrayList<>();
            logs.add(new OperateLog(oaUser.getId(), oaUser.getName(), LocalDateTime.now(), "猫管家用户创建抵扣"));
            order.setMallid(request.getMallID());
            order.setOrderNo(orderNo);
            order.setShopID(request.getShopID());
            order.setShopName(shopInfo.getShopName());
            order.setUserID(mallCardInfo.getData().getUID());
            order.setNickName(userInfo.getData().getNickName());
            order.setMobile(userInfo.getData().getMobile());
            order.setCardNo(mallCardInfo.getData().getCardNo());
            order.setMallCardTypeID(mallCardInfo.getData().getCardTypeID());
            order.setMallCardTitle(mallCardInfo.getData().getCardTitle());
            order.setRuleID(request.getRuleID());
            order.setRuleName(ruleConfig.getActivityName());
            order.setAmount(request.getAmount());
            order.setDeductionAmount(request.getDeductionAmount());
            order.setUseBonus(request.getUseBonus());
            order.setCashInRatio(cardRule.getCashInRatio());
            order.setRefundType(0);
            order.setHasReturn(false);
            // 下单 接口 Logs 给默认值 refIDList 给默认值
            order.setRollBackRefIDList(new ArrayList<>());
            order.setImageList(new ArrayList<>());
            order.setStatus(1);//默认成功
            order.setLogs(logs);
            integralDeductionRecordRepository.saveEntity(order);
            orderNoString = orderNo;
            //endregion

        } finally {
            redisUtils.releaseLock(key);
        }

        //region 扣减积分
        ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
        String reduceFeeMsg = "";
        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setBonus(-request.getUseBonus());
        bonusPost.setBonusAction(1025);
        bonusPost.setBonusTime(LocalDateTime.now());
        bonusPost.setCreatorID(oaUser.getId());
        bonusPost.setCreator(oaUser.getName());
        bonusPost.setMallID(request.getMallID());
        bonusPost.setReason("积分抵现-".concat(ruleConfig.getActivityName()));
        bonusPost.setUserID(mallCardInfoData.getUID());
        bonusPost.setCost(0);
        bonusPost.setPwd("");
        String refID = request.getMallID() + "_" + ruleConfig.getId() + "_" + mallCardInfoData.getUID() + "_" + orderNoString;
        bonusPost.setRefID(refID);
        try {
            var bonusResult = clientUser.ModifyVipBonus(bonusPost);
            if (bonusResult.getCode() != 1) {
                reduceFeeStatus = ReduceFeeStatusEnum.Failed;
                reduceFeeMsg = bonusResult.getMessage();
            }
        } catch (Exception ex) {
            reduceFeeStatus = ReduceFeeStatusEnum.Timeout;
            reduceFeeMsg = ex.getMessage();
        }

        //后续操作 更新订单
        var orderModel = integralDeductionRecordRepository.getRecordByOrderNo(request.getMallID(), orderNoString);
        if (orderModel == null) {
            //还原库存
            integralDeductionRuleRepository.changeRuleStatisticsData(request.getRuleID(), -request.getDeductionAmount(), -1);
            throw new BizException(10001, "积分抵现下单失败");
//                throw new BizException(0, "抵扣订单创建异常");
        }
        IntegralDeductionRecord dbOrder = orderModel.CreateEntity();
        dbOrder.setModifyBonusRefID(refID);
        var dbLogs = orderModel.getLogs();

        if (reduceFeeStatus == ReduceFeeStatusEnum.Failed || reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
            //扣减积分异常
            dbLogs.add(new OperateLog(oaUser.getId(), oaUser.getName(), LocalDateTime.now(),
                    StringUtils.join("uid:", mallCardInfoData.getUID(), ";name:", userInfoData.getNickName(), ";积分扣减失败:", reduceFeeMsg)));
            //还原库存
            integralDeductionRuleRepository.changeRuleStatisticsData(request.getRuleID(), -request.getDeductionAmount(), -1);

            dbOrder.setStatus(0);//失败
            dbOrder.setLogs(dbLogs);
            integralDeductionRecordRepository.saveEntity(dbOrder);
            throw new BizException(0, "积分抵现失败" + reduceFeeMsg);

        } else {
            dbOrder.setStatus(1);//成功
            dbLogs.add(new OperateLog(oaUser.getId(), oaUser.getName(), LocalDateTime.now(),
                    StringUtils.join("uid:", mallCardInfoData.getUID(), ";name:", userInfoData.getNickName(), ";积分扣减成功:", String.valueOf(request.getUseBonus()))));
        }
        //endregion
        dbOrder.setLogs(dbLogs);
        var newOrder = integralDeductionRecordRepository.saveEntity(dbOrder);
        if (newOrder == null) {
            //还原库存
            integralDeductionRuleRepository.changeRuleStatisticsData(request.getRuleID(), -request.getDeductionAmount(), -1);
            throw new BizException(10001, "积分抵现下单失败");
        }
        var result = new ConsumptionDeductionResponse();
        result.setOrderNo(newOrder.getOrderNo());
        result.setOrderID(dbOrder.getId());
        result.setMallID(request.getMallID());
        //验证规则剩余
        return result;

    }

    /**
     * 上传小票
     *
     * @param request
     * @return
     */
    public Boolean updateOrderByImageUrl(UpdateOrderByImageUrlRequest request) {
        if (integralDeductionRecordRepository.updateImage(request.getMallID(), request.getOrderID(), request.getOrderNo(), request.getImageUrl())) {
            return true;
        }
        throw new BizException(0, "上传小票失败");
    }


    /**
     * 获取积分抵现记录列表
     *
     * @param request
     * @return
     */
    public Pager<OAIntegralDeductionRecordDto> getDeductionRecord(IntegralDeductionRecordRequest request) {
        //查询登录 oa用户 商户信息
        var oaUser = getCurrUser();
        if (oaUser == null || CollectionUtils.isEmpty(oaUser.getMallIdList()) || CollectionUtils.isEmpty(oaUser.getShopIDList())) {
            throw new BizException(0, "当前商户未查询到抵现记录");
        }
        Long mallId = oaUser.getMallIdList().stream().findFirst().orElse(null);
        Long shopId = oaUser.getShopIDList().stream().findFirst().orElse(null);
        if (mallId == null || mallId == 0 || shopId == null || shopId == 0) {
            throw new BizException(0, "当前商户未查询到抵现记录");
        }
        request.setMallID(mallId);
        request.setShopID(shopId);

        Pager<OAIntegralDeductionRecordDto> pageInfo = integralDeductionRecordRepository.qryOAIntegralDeductionRecordPage(request);
        if (pageInfo != null && pageInfo.getData() != null) {
            //查规则
            List<Long> ruleIDList = pageInfo.getData().stream().map(x -> x.getRuleID()).collect(Collectors.toList());
            if (!CollectionUtils.isEmpty(ruleIDList)) {
                Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and(DBConsts.ID).in(ruleIDList);
                List<IntegralDeductionRule> ruleList = integralDeductionRuleRepository.query(criteria);

                for (OAIntegralDeductionRecordDto recordDto : pageInfo.getData()) {
                    if (!CollectionUtils.isEmpty(recordDto.getImageList())) {
                        List<String> imgStrs = new ArrayList<>();
                        for (String imgPath : recordDto.getImageList()) {
                            imgStrs.add(formatImgUrl(imgPath));
                        }
                        recordDto.setImageListStr(imgStrs);
                    }
                    var ruleModel = ruleList.stream().filter(x -> x.getId() == recordDto.getRuleID()).findFirst().orElse(null);
                    if (ruleModel != null) {
                        recordDto.setActivityBegin(ruleModel.getActivityBegin());
                        recordDto.setActivityEnd(ruleModel.getActivityEnd());
                        recordDto.setHasUploadImage(ruleModel.getHasUploadImage());
                    }
                }
            }
        }
        return pageInfo;
    }


    public String downloadPDF(IntegralDeductionRecordRequest request) {

        try {
            String fileName = "积分抵现记录-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".pdf";
            String localFilePath = "/tmp/point/" + fileName;
            File file = new File(localFilePath);

            if (!file.getParentFile().exists()) {
                file.getParentFile().mkdirs(); // 如果路径不存在，则创建路径
            }

            var oaUser = getCurrUser();
            if (oaUser == null || CollectionUtils.isEmpty(oaUser.getMallIdList()) || CollectionUtils.isEmpty(oaUser.getShopIDList())) {
                throw new BizException(0, "当前商户未查询到抵现记录");
            }
            Long mallId = oaUser.getMallIdList().stream().findFirst().orElse(null);
            Long shopId = oaUser.getShopIDList().stream().findFirst().orElse(null);
            if (mallId == null || mallId == 0 || shopId == null || shopId == 0) {
                throw new BizException(0, "当前商户未查询到抵现记录");
            }
            request.setMallID(mallId);
            request.setShopID(shopId);

            request.setPageIndex(0);
            Pager<OAIntegralDeductionRecordDto> pageInfo = integralDeductionRecordRepository.qryOAIntegralDeductionRecordPage(request);
            var data = pageInfo.getData();

            // 创建Document对象并将其与输出文件关联
            Document document = new Document();
            // 创建一个PDF写入器
            PdfWriter writer = PdfWriter.getInstance(document, new FileOutputStream(file));
            document.setMargins(36, 36, 36, 36);
            document.setPageSize(PageSize.A4.rotate());
            // 打开文档
            document.open();
            BaseFont bfChinese = BaseFont.createFont("STSong-Light", "UniGB-UCS2-H", BaseFont.NOT_EMBEDDED);
            Font font = new Font(bfChinese, 12, Font.NORMAL);
            // 创建表格对象并设置列数和列宽
            PdfPTable table = new PdfPTable(11);
            table.setWidths(new float[]{12, 12, 12, 11, 10, 12, 11, 11, 11, 11, 13});


//            // 创建一个表头单元格
//            PdfPCell cell = new PdfPCell(new Phrase("表头", new Font(bfChinese, 12, Font.BOLD)));
//            // 设置单元格样式
//            cell.setHorizontalAlignment(Element.ALIGN_CENTER);
//            cell.setVerticalAlignment(Element.ALIGN_MIDDLE);
//            cell.setBackgroundColor(BaseColor.LIGHT_GRAY);
//            // 添加单元格到表格中
//            table.addCell(cell);
//            // 创建一个内容单元格
//            cell = new PdfPCell(new Phrase("内容", new Font(bfChinese, 10)));
//            // 设置单元格样式
//            cell.setHorizontalAlignment(Element.ALIGN_CENTER);
//            cell.setVerticalAlignment(Element.ALIGN_MIDDLE);
//            // 添加单元格到表格中
//            table.addCell(cell);


            // 添加表头行
            table.addCell(new PdfPCell(new Phrase("抵扣编号", font)));
            table.addCell(new PdfPCell(new Phrase("抵扣规则名称", font)));
//            table.addCell(new PdfPCell(new Phrase("抵扣规则ID")));
            table.addCell(new PdfPCell(new Phrase("会员卡名称", font)));
            table.addCell(new PdfPCell(new Phrase("用户昵称", font)));
            table.addCell(new PdfPCell(new Phrase("手机号", font)));
            table.addCell(new PdfPCell(new Phrase("店铺名称", font)));
            table.addCell(new PdfPCell(new Phrase("消费金额", font)));
            table.addCell(new PdfPCell(new Phrase("抵扣金额", font)));
            table.addCell(new PdfPCell(new Phrase("消耗积分", font)));
            table.addCell(new PdfPCell(new Phrase("抵扣状态", font)));
            table.addCell(new PdfPCell(new Phrase("抵扣时间", font)));
//            table.addCell(new PdfPCell(new Phrase("消费小票")));

            // 添加数据行
            for (OAIntegralDeductionRecordDto obj : data) {
                table.addCell(new PdfPCell(new Phrase(obj.getOrderNo(), font)));
                table.addCell(new PdfPCell(new Phrase(obj.getRuleName(), font)));
//                table.addCell(new PdfPCell(new Phrase(obj.getRuleID())));
                table.addCell(new PdfPCell(new Phrase(obj.getMallCardTitle(), font)));
                table.addCell(new PdfPCell(new Phrase(obj.getNickName(), font)));
                table.addCell(new PdfPCell(new Phrase(obj.getMobile(), font)));
                table.addCell(new PdfPCell(new Phrase(obj.getShopName(), font)));
                table.addCell(new PdfPCell(new Phrase(String.valueOf(obj.getAmount()), font)));
                table.addCell(new PdfPCell(new Phrase(String.valueOf(obj.getDeductionAmount()), font)));
                table.addCell(new PdfPCell(new Phrase(String.valueOf(obj.getUseBonus()), font)));
                table.addCell(new PdfPCell(new Phrase(obj.getStatusStr(), font)));
                table.addCell(new PdfPCell(new Phrase(obj.getCreateTimeStr(), font)));
//                table.addCell(new PdfPCell(new Phrase(String.valueOf(obj.getImageList()))));
            }
            // 将表格添加到Document对象中
            document.add(table);
            // 关闭Document对象
            document.close();

            UpdateExportRequest updateExportRequest = new UpdateExportRequest();
            String downLoadUrl = "";
            try {
                com.jd.mallcoo.multimedia.upload.client.UploadUtil uploadUtil = new com.jd.mallcoo.multimedia.upload.client.UploadUtil();
                FileRes fileRes = uploadUtil.uploadFile(uploadServiceUrl, "public", localFilePath, AuthTypeEnum.SECRET);
                if (!StringUtils.isEmpty(fileRes.getErr())) {
                    throw new BizException(0, fileRes.getErr());
                } else {
                    downLoadUrl = fileRes.getFullPath() + "?alias=" + new File(localFilePath).getName();
                }
            } catch (Exception ex) {
                throw new BizException(0, ex.getMessage());
            } finally {
                FileUtil.deleteDir(new File(localFilePath));
            }

            return downLoadUrl;

        } catch (Exception e) {
            e.printStackTrace();
            throw new BizException(0, "下载文件-上传失败：" + e.getMessage());
        }

    }

    public String downloadEasyExcel(IntegralDeductionRecordRequest request) {

        try {
            var oaUser = getCurrUser();
            if (oaUser == null || CollectionUtils.isEmpty(oaUser.getMallIdList()) || CollectionUtils.isEmpty(oaUser.getShopIDList())) {
                throw new BizException(0, "当前商户未查询到抵现记录");
            }
            Long mallId = oaUser.getMallIdList().stream().findFirst().orElse(null);
            Long shopId = oaUser.getShopIDList().stream().findFirst().orElse(null);
            if (mallId == null || mallId == 0 || shopId == null || shopId == 0) {
                throw new BizException(0, "当前商户未查询到抵现记录");
            }
            request.setMallID(mallId);
            request.setShopID(shopId);

            var mallRequest = new GetMallInfoRequest();
            mallRequest.setMallid(request.getMallID());
            var mallInfo = mallServiceClient.GetMallInfo(mallRequest);

            request.setPageIndex(0);
            Pager<OAIntegralDeductionRecordDto> pageInfo = integralDeductionRecordRepository.qryOAIntegralDeductionRecordPage(request);
            var dataList = pageInfo.getData();

            List<CellData> headerList = new ArrayList<>();
            headerList.add(new CellData("抵扣编号"));
            headerList.add(new CellData("抵扣规则名称"));
            headerList.add(new CellData("抵扣规则ID"));
            headerList.add(new CellData("会员卡名称"));
            headerList.add(new CellData("用户昵称"));
            headerList.add(new CellData("手机号"));
            headerList.add(new CellData("店铺名称"));
            headerList.add(new CellData("消费金额"));
            headerList.add(new CellData("抵扣金额"));
            headerList.add(new CellData("消耗积分"));
            headerList.add(new CellData("抵扣状态"));
            headerList.add(new CellData("抵扣时间"));

            List<List<CellData>> dataList2D = dataList.stream()
                    .map(data -> Arrays.asList(
                            new CellData(data.getOrderNo()),
                            new CellData(data.getRuleName()),
                            new CellData(data.getRuleID()),
                            new CellData(data.getMallCardTitle()),
                            new CellData(data.getNickName()),
                            new CellData(data.getMobile()),
                            new CellData(data.getShopName()),
                            new CellData(data.getAmount()),
                            new CellData(data.getDeductionAmount()),
                            new CellData(data.getUseBonus()),
                            new CellData(data.getStatusStr()),
                            new CellData(data.getCreateTimeStr())
                    ))
                    .collect(Collectors.toList());

            List<List<CellData>> metaList = new ArrayList<>();

            CellStyleData style = new CellStyleData(HorizontalAlignment.LEFT, VerticalAlignment.BOTTOM);
            metaList.add(new ArrayList<>()); // 空行
            metaList.add(Arrays.asList(
                    new CellData(String.format("商户名称及店号：%s", oaUser.getShopName())),
                    new CellData("")
            ));
            metaList.add(Arrays.asList(
                    new CellData("商户联系人及头衔："),
                    new CellData("")
            ));
            metaList.add(Arrays.asList(
                    new CellData("办公室电话："),
                    new CellData("")
            ));
            metaList.add(Arrays.asList(
                    new CellData("电邮："),
                    new CellData("")
            ));
            metaList.add(Arrays.asList(
                    new CellData("#------------------------------------------顾客消费详情-----------------------------------------------------------#"),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData("")
            ));
            metaList.add(headerList);
            metaList.addAll(dataList2D);
            metaList.add(Arrays.asList(
                    new CellData("#-----------------------------------------顾客消费详情结束-----------------------------------------------------------#"),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData("")
            ));
            double deductionAmountSum = dataList.stream().mapToDouble(OAIntegralDeductionRecordDto::getDeductionAmount).sum();
            double useBonusSum = dataList.stream().mapToDouble(OAIntegralDeductionRecordDto::getUseBonus).sum();
            double amountSum = dataList.stream().mapToDouble(OAIntegralDeductionRecordDto::getAmount).sum();
            metaList.add(Arrays.asList(
                    new CellData(String.format("#抵扣总金额：%.2f", deductionAmountSum)),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData("")
            ));
            metaList.add(Arrays.asList(
                    new CellData(String.format("#消费总积分：%.2f", useBonusSum)),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData("")
            ));
            metaList.add(Arrays.asList(
                    new CellData(String.format("#消费总金额：%.2f", amountSum)),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData("")
            ));
            metaList.add(new ArrayList<>()); // 空行 11
            metaList.add(Arrays.asList(
                    new CellData("签收及核实"),
                    new CellData(""),
                    new CellData(""),
                    new CellData("确认签署及盖章"),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData("")
            ));
            metaList.add(new ArrayList<>()); // 空行 13
            metaList.add(new ArrayList<>()); // 空行 14
            metaList.add(Arrays.asList(
                    new CellData("_______________"),
                    new CellData(""),
                    new CellData(""),
                    new CellData("_______________"),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData("")
            ));
            metaList.add(Arrays.asList(
                    new CellData(String.format("%s商场推广部", mallInfo.getData().MallName)),
                    new CellData(""),
                    new CellData(""),
                    new CellData("参与商户负责职员名称"),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData(""),
                    new CellData("")
            ));

            String fileName = "积分抵现记录-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xls";
            String localFilePath = "/tmp/point/" + fileName;
            File file = new File(localFilePath);
            if (!file.getParentFile().exists()) {
                file.getParentFile().mkdirs(); // 如果路径不存在，则创建路径
            }
            try {
                // 定义要合并的单元格 我们使用了0、1、4作为起始行，0、1、1作为起始列，2、3、1作为结束列，以便实现单元格合并。
                List<com.alibaba.excel.metadata.CellRange> cellRanges = new ArrayList<>();
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(0, 0, 0, 7));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(1, 1, 0, 7));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(2, 2, 0, 7));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(3, 3, 0, 7));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(4, 4, 0, 7));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(5, 5, 0, 11));
                var dataSize = dataList.size();
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(dataSize + 7, dataSize + 7, 0, 11));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(dataSize + 8, dataSize + 8, 0, 7));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(dataSize + 9, dataSize + 9, 0, 7));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(dataSize + 10, dataSize + 10, 0, 7));
//                cellRanges.add(new com.alibaba.excel.metadata.CellRange(dataSize + 11, dataSize + 11, 0, 7));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(dataSize + 12, dataSize + 12, 0, 2));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(dataSize + 12, dataSize + 12, 3, 7));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(dataSize + 13, dataSize + 13, 0, 7));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(dataSize + 14, dataSize + 14, 0, 7));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(dataSize + 15, dataSize + 15, 0, 2));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(dataSize + 15, dataSize + 15, 3, 7));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(dataSize + 16, dataSize + 16, 0, 2));
                cellRanges.add(new com.alibaba.excel.metadata.CellRange(dataSize + 16, dataSize + 16, 3, 7));

                EasyExcel.write(file).registerWriteHandler(new EasyCellWriteHandler(cellRanges)).sheet("sheet1").doWrite(metaList);
            } catch (Exception e) {
                e.printStackTrace();
            }
            UpdateExportRequest updateExportRequest = new UpdateExportRequest();
            String downLoadUrl = "";
            try {
                com.jd.mallcoo.multimedia.upload.client.UploadUtil uploadUtil = new com.jd.mallcoo.multimedia.upload.client.UploadUtil();
                FileRes fileRes = uploadUtil.uploadFile(uploadServiceUrl, "public", localFilePath, AuthTypeEnum.SECRET);
                if (!StringUtils.isEmpty(fileRes.getErr())) {
                    throw new BizException(0, fileRes.getErr());
                } else {
                    downLoadUrl = fileRes.getFullPath() + "?alias=" + new File(localFilePath).getName();
                }
            } catch (Exception ex) {
                throw new BizException(0, ex.getMessage());
            } finally {
                FileUtil.deleteDir(new File(localFilePath));
            }

            return downLoadUrl;

        } catch (Exception e) {
            e.printStackTrace();
            throw new BizException(0, "下载文件-上传失败：" + e.getMessage());
        }

    }


    public String downloadExcel(IntegralDeductionRecordRequest request) {
        FileOutputStream outputStream = null;
        InputStream inputStream = null;
        try {
            var mallRequest = new GetMallInfoRequest();
            mallRequest.setMallid(request.getMallID());
            var mallInfo = mallServiceClient.GetMallInfo(mallRequest);

            //查询登录 oa用户 商户信息
            var oaUser = getCurrUser();
            if (oaUser == null || CollectionUtils.isEmpty(oaUser.getMallIdList()) || CollectionUtils.isEmpty(oaUser.getShopIDList())) {
                throw new BizException(0, "当前商户未查询到抵现记录");
            }

            request.setPageIndex(0);
            var data = getIntegralDeductionRecordList(request);
            var metaList = ExcelUtil.initCellMetas(data.getData(), IntegralDeductionRecordDto.class, 6);
            CellStyleData style = new CellStyleData(HorizontalAlignment.LEFT, VerticalAlignment.BOTTOM);
            metaList.add(new CellMeta(new CellRange(0, 7), style, 0, 0, "\n \n \n", 5).setHeight(1000));
            metaList.add(new CellMeta(new CellRange(0, 7), style, 2, 0, "商户联系人及头衔：", 0));
            metaList.add(new CellMeta(new CellRange(0, 7), style, 3, 0, "办公室电话：", 0));
            metaList.add(new CellMeta(new CellRange(0, 7), style, 4, 0, "电邮：", 0));
            metaList.add(new CellMeta(new CellRange(0, 7), style, 5, 0, "#-------------------------------------------------------------------------------------------------顾客消费详情-------------------------------------------------------------------------------------------------#", 0));
            var datasize = data.getData().size();
            metaList.add(new CellMeta(new CellRange(0, 7), style, datasize + 7, 0, "#----------------------------------------------------------------------------------------------顾客消费详情结束----------------------------------------------------------------------------------------------#", 0));
            metaList.add(new CellMeta(new CellRange(0, 7), style, datasize + 8, 0, String.format("#抵扣总金额：%.2f", data.getData().stream().mapToDouble(IntegralDeductionRecordDto::getDeductionAmount).sum()), 0));
            metaList.add(new CellMeta(new CellRange(0, 7), style, datasize + 9, 0, String.format("#消费总积分：%.2f", data.getData().stream().mapToDouble(IntegralDeductionRecordDto::getUseBonus).sum()), 0));
            var sumOp = data.getData().stream().map(IntegralDeductionRecordDto::getAmount).reduce(Double::sum);
            Double sum = 0D;
            if (sumOp.isPresent()) {
                sum = sumOp.get();
            }
            metaList.add(new CellMeta(new CellRange(0, 7), style, datasize + 10, 0, String.format("#消费总金额：%.2f", sum), 0));
            metaList.add(new CellMeta(new CellRange(0, 7), style, datasize + 11, 0, "", 0).setHeight(500));
            metaList.add(new CellMeta(new CellRange(0, 3), style, datasize + 12, 0, "签收及核实", 0));
            metaList.add(new CellMeta(new CellRange(0, 4), style, datasize + 12, 3, "确认签署及盖章", 0));


            metaList.add(new CellMeta(new CellRange(0, 3), style, datasize + 15, 0, "_______________", 0));
            metaList.add(new CellMeta(new CellRange(0, 4), style, datasize + 15, 3, "_______________", 0));
            metaList.add(new CellMeta(new CellRange(0, 3), style, datasize + 16, 0, String.format("%s商场推广部", mallInfo.getData().MallName), 0));
            metaList.add(new CellMeta(new CellRange(0, 4), style, datasize + 16, 3, "参与商户负责职员名称", 0));
            metaList.add(new CellMeta(new CellRange(0, 7), style, 1, 0, String.format("商户名称及店号：%s", oaUser.getShopName()), 0));


            String fileName = "积分抵现记录-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xls";
            String localFilePath = "/tmp/point/" + fileName;
            File file = new File(localFilePath);
            if (!file.getParentFile().exists()) {
                file.getParentFile().mkdirs(); // 如果路径不存在，则创建路径
            }
            inputStream = ExcelUtil.ExportV3(metaList);
            outputStream = new FileOutputStream(localFilePath);
            byte[] buffer = new byte[2 * 1024];
            int length;
            while ((length = inputStream.read(buffer)) > 0) {
                outputStream.write(buffer, 0, length);
            }


            UpdateExportRequest updateExportRequest = new UpdateExportRequest();
            String downLoadUrl = "";
            try {
                com.jd.mallcoo.multimedia.upload.client.UploadUtil uploadUtil = new com.jd.mallcoo.multimedia.upload.client.UploadUtil();
                FileRes fileRes = uploadUtil.uploadFile(uploadServiceUrl, "public", localFilePath, AuthTypeEnum.SECRET);
                if (!StringUtils.isEmpty(fileRes.getErr())) {
                    throw new BizException(0, fileRes.getErr());
                } else {
                    downLoadUrl = fileRes.getFullPath() + "?alias=" + new File(localFilePath).getName();
                }
            } catch (Exception ex) {
                throw new BizException(0, ex.getMessage());
            } finally {
                FileUtil.deleteDir(new File(localFilePath));
            }

            return downLoadUrl;

        } catch (Exception e) {
            e.printStackTrace();
            throw new BizException(0, "下载文件-上传失败：" + e.getMessage());
        } finally {
            try {
                if (inputStream != null)
                    inputStream.close();
                if (outputStream != null)
                    outputStream.close();
            } catch (IOException e) {
                e.printStackTrace();
            }
        }
    }
    //endregion oa 接口

//    //region
//    private String dynamicImagePath;
//
//    public String getDynamicImagePath() {
//        return this.dynamicImagePath;
//    }
//
//    @Value("${dynamicImagePath:}")
//    public void setDynamicImagePath(String dynamicImagePath) {
//        this.dynamicImagePath = dynamicImagePath;
//    }
//
//    /**
//     * 格式化图片Url
//     * @param value 图片地址
//     */
//    private String formatImgUrl(String value) {
//        if(StringUtils.isEmpty(value)){
//            return value;
//        }
//        if(value.indexOf("http") == 0 || value.indexOf("https") == 0){
//            return value;
//        }
//        var $DynamicImagePath = getDynamicImagePath();
//        var _imgUrl = "";
//        var arr = (value+"").toString().split("/");
//        var folders = StringUtils.split(arr[arr.length - 1],'.');
//        var _folder = folders[folders.length - 1];
//        folders= Arrays.copyOf(folders, folders.length - 1);
//        arr[arr.length - 1] = StringUtils.join(folders,"");
//
//        for (var i = arr.length - 1; i >= 0; i--) {
//            if (i >= arr.length - 4) {
//                _imgUrl = arr[i] + _imgUrl;
//            } else {
//                _imgUrl = arr[i] + "/" + _imgUrl;
//            }
//        }
//        _imgUrl=String.format("%s%s.%s", $DynamicImagePath ,_imgUrl, _folder);
//        return _imgUrl;
//    }
//    //endregion

    //region 兑换thePoint积分
    @Autowired
    private ExchangeThePointConfigRepository exchangeThePointConfigRepository;

    @Autowired
    private ExchangeThePointRecordRepository exchangeThePointRecordRepository;

    @Autowired
    private MpServiceClient mpServiceClient;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private CommonUploadUtil commonUploadUtil;

    @Autowired
    private ClientBI clientBI;

    /**
     * 获取兑换配置
     *
     * @return
     */
    public BizResult<ExchangeConfigDto> getExchangeConfig(BaseMallIDRequest request) {
        var config = exchangeThePointConfigRepository.getConfigByMallId(request.getMallID());
        return new BizResult<>(ModelConverterUtil.toVo(config, ExchangeConfigDto.class));
    }

    /**
     * 更新配置
     *
     * @param request
     * @return
     */
    public BizResult<ExchangeConfigDto> updateExchangeConfig(UpdateExchangeConfigRequest request) {
        var newConfig = ModelConverterUtil.toVo(request, ExchangeThePointConfig.class);
        defaualVal(newConfig);
        newConfig.setMallId(request.getMallID());
        newConfig.setIsDel(false);
        var config = exchangeThePointConfigRepository.getConfigByMallId(request.getMallID());
        if (config != null) {//新增
            newConfig.setId(config.getId());
            newConfig = exchangeThePointConfigRepository.update(newConfig);
        } else {
            newConfig = exchangeThePointConfigRepository.saveEntity(newConfig);
        }
        if (newConfig == null || newConfig.getId() <= 0) {
            return new BizResult<>(0, "操作失败");
        }
        return new BizResult<>(ModelConverterUtil.toVo(config, ExchangeConfigDto.class));
    }

    /**
     * 分页获取兑换记录
     *
     * @param request
     * @return
     */
    public BizResult<Pager<ExchangeRecordDto>> getExchangeRecordPage(ExchangeRecordPageRequest request) {
        //Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        //List<Criteria> criteriaList = new ArrayList<>();
        //if (request.getStatus() != null) {
        //    criteriaList.add(Criteria.where("Status").is(request.getStatus()));
        //}
        //if (!StringUtils.isEmpty(request.getMobile())) {
        //    criteriaList.add(Criteria.where("Mobile").is(request.getMobile()));
        //}
        //if (request.getUserId() != null) {
        //    criteriaList.add(Criteria.where("UserId").is(request.getUserId()));
        //}
        //if (!StringUtils.isEmpty(request.getCardNo())) {
        //    criteriaList.add(Criteria.where("CardNo").is(request.getCardNo()));
        //}
        //if (!StringUtils.isEmpty(request.getOrderNo())) {
        //    criteriaList.add(Criteria.where("OrderNo").is(request.getOrderNo()));
        //}
        //if (request.getStartTime() != null && request.getEndTime() != null) {
        //    criteriaList.add(Criteria.where("CreateTime").gte(request.getStartTime()).lt(request.getEndTime()));
        //} else if (request.getStartTime() != null) {
        //    criteriaList.add(Criteria.where("CreateTime").gte(request.getStartTime()));
        //} else if (request.getEndTime() != null) {
        //    criteriaList.add(Criteria.where("CreateTime").lt(request.getEndTime()));
        //}
        //if (!CollectionUtils.isEmpty(criteriaList)) {
        //    criteria = criteria.andOperator(criteriaList);
        //}
        return new BizResult<>(exchangeThePointRecordRepository.getPage(request.getPageIndex(), request.getPageSize(), exchangeThePointRecordRepository.getCriteria(request), ExchangeRecordDto.class));
    }

    final  int exportType=20120;
    /**
     * 导出
     *
     * @return
     */
    public BizResult exchangeRecordExport(ExchangeRecordPageRequest request) {
        //region
        GetExportRequest getExportRequest = new GetExportRequest();
        getExportRequest.setExportType(exportType);
        ResultVO<BizResult<ExportDTO>> export = mpServiceClient.getExport(getExportRequest);
        long downloadId = 0;
        if (export.code == 1 && export.data.bizCode == 1 && export.data.getData() != null) {
            downloadId = export.data.getData().getId();
        } else {
            AddExportRequest addExportRequest = new AddExportRequest();
            addExportRequest.setUserID(getCurrUser().getId());
            addExportRequest.setUserName(getCurrUser().getName());
            addExportRequest.setMallID(request.getMallID());
            addExportRequest.setExportType(exportType);
            addExportRequest.setFilterExp(JsonUtil.obj2String(new HashMap<String, Object>() {{
                put("OrderNo", request.getOrderNo());
                put("UserId", request.getUserId());
                put("CardNo", request.getCardNo());
                put("Mobile", request.getMobile());
                put("StartTime", request.getStartTime());
                put("EndTime", request.getEndTime());
                put("Status", request.getStatus());
                put("MallID", request.getMallID());
            }}));
            addExportRequest.setGroupID(0L);
            ResultVO<BizResult<ExportSimDTO>> bizResultResultVO = mpServiceClient.addExport(addExportRequest);
            if (bizResultResultVO.code == 0 || bizResultResultVO.data.bizCode == 0 || bizResultResultVO.data.getData() == null) {
                throw new BizException(0, bizResultResultVO.data.getMsg());
            }
            downloadId = bizResultResultVO.data.getData().getId();
            if (downloadId == 0) {
                throw new BizException(0, bizResultResultVO.data.getData().getMsg());
            }
        }
        long finalDownloadId = downloadId;
        asyncService.asyncDo(() -> {
            try {
                var data = exchangeThePointRecordRepository.getExportList(request);
                List<String> exportField = new ArrayList() {
                    {
                        add("orderNo");
                        add("userId");
                        add("cardNo");
                        add("mobile");
                        add("bonus");
                        add("thePointStr");
                        add("createTimeStr");
                        add("statusName");
                        add("remarks");
                    }
                };
                commonUploadUtil.exportExcel(ModelConverterUtil.toVos(data, ExchangeRecordDto.class), finalDownloadId, exportField,
                        "兑换订单导出" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx", ExchangeRecordDto.class);
            } catch (Exception ex) {
                UpdateExportRequest updateExportRequest = new UpdateExportRequest();
                updateExportRequest.setId(finalDownloadId);
                updateExportRequest.setStatus(4);
                updateExportRequest.setDesc("导出失败：" + ex.getMessage());
            }
        });
        return new BizResult();

    }

    /**
     * 获取商场的BI标签
     * @return
     */
    public BizResult getMallBITag(BaseMallIDRequest request){
        var extConfig = getThePointConfig(String.valueOf(request.getMallID()));
        var biTagRes=clientBI.GetMallTags(new UserTagsRequest(){{
            setMallID(request.getMallID());
        }});

        if(biTagRes.getCode()!=1||CollectionUtils.isEmpty(biTagRes.getTags())){
            return new BizResult(new ArrayList<>());
        }
        UserTagResponseModel.TagModel biTag=null;
        if(extConfig.containsKey("BIProjectID")){
            biTag = biTagRes.getTags().stream().filter(x->String.valueOf(x.getProjectID()).equals(extConfig.get("BIProjectID"))).findFirst().orElse(null);
        }else{
            biTag=biTagRes.getTags().get(0);
        }
        if(biTag!=null){
            return new BizResult(biTag.getCustomTags());
        }
        return new BizResult(new ArrayList<>());
    }

    /**
     * 获取配置
     * @return
     */
    public Map<String,String> getThePointConfig(String mallId){
        var extConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest( "XHJ_ThePointExchange",10000l));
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
    //endregion
}

