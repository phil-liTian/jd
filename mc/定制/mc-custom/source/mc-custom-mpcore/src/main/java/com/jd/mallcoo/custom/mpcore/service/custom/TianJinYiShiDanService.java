package com.jd.mallcoo.custom.mpcore.service.custom;


import cn.hutool.core.date.DateTime;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.yishidan.MemberLevelBenefitDTO;
import com.jd.mallcoo.custom.mp.contract.request.yishidan.GetMemberUsageRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.yishidan.SaveParkingBenefitConfigRequest;
import com.jd.mallcoo.custom.mp.contract.response.yishidan.MemberBenefitUsageRes;
import com.jd.mallcoo.custom.mp.contract.response.yishidan.ParkingBenefitConfigDTO;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.MemberCardConfigModel;
import com.jd.mallcoo.custom.mpcore.repository.mongo.yishidan.MemberBenefitUsageRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.yishidan.ParkBenefitConfigRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.mpcore.utils.ExcelUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.TJYiShiDan.MemberLevelBenefit;
import com.jd.mallcoo.custom.pojo.mongo.custom.TJYiShiDan.TJYSDParkingBenefitConfig;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class TianJinYiShiDanService extends ServiceBase {

    @Autowired
    private ParkBenefitConfigRepository parkPromotionConfigRepository;
    @Autowired
    private MemberBenefitUsageRepository memberBenefitUsageRepository;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private CommonUploadUtil commonUploadUtil;

    public ParkingBenefitConfigDTO getParkPromotionConfig(BaseMallIDRequest request){

        List<MemberCardConfigModel> cardList = new ArrayList<>();
        try{
            var cardData = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
            if (cardData.getCode() == 1) {
                cardList = cardData.getData();
            }
        }catch (Exception e){    }

        Criteria carConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.IS_DEL).is(false);
        var baseConfig = parkPromotionConfigRepository.queryOneSortId(carConfigWhere);
        if(baseConfig != null){
            var result = ModelConverterUtil.toVo(baseConfig, ParkingBenefitConfigDTO.class);;
            //处理 卡级
            if(!CollectionUtils.isEmpty(cardList)){
                if(CollectionUtils.isEmpty(result.getMemberLevelBenefitList())){
                    List<MemberLevelBenefitDTO> benefitDto = cardList.stream().map(item -> {
                        MemberLevelBenefitDTO cardBenefitDto = new MemberLevelBenefitDTO();
                        cardBenefitDto.setCardTypeID(item.getId());
                        cardBenefitDto.setCardLevel(item.getCardLevel());
                        cardBenefitDto.setCardTitle(item.getTitle());
                        cardBenefitDto.setEnabled(false);
                        return cardBenefitDto;
                    }).collect(Collectors.toList());
                    result.setMemberLevelBenefitList(benefitDto);
                }else{
                    result.setMemberLevelBenefitList(new ArrayList<>());
                    for (MemberCardConfigModel cardModel : cardList) {
                        // 卡级 ID
                        MemberLevelBenefit cardRule = baseConfig.getMemberLevelBenefitList().stream().filter(x -> x.getCardTypeID() == cardModel.getId()).findFirst().orElse(null);
                        MemberLevelBenefitDTO cardRuleDto = getMemberLevelBenefitDTO(cardModel, cardRule);
                        result.getMemberLevelBenefitList().add(cardRuleDto);
                    }
                }
            }
            return result;
        }

        //新活动
        if(!CollectionUtils.isEmpty(cardList)){
            ParkingBenefitConfigDTO result = new ParkingBenefitConfigDTO();
            result.setPartTimeList(new ArrayList<>());
            List<MemberLevelBenefitDTO> rules = cardList.stream().map(item -> {
                MemberLevelBenefitDTO cardRuleDto = new MemberLevelBenefitDTO();
                cardRuleDto.setCardTypeID(item.getId());
                cardRuleDto.setCardLevel(item.getCardLevel());
                cardRuleDto.setCardTitle(item.getTitle());
                cardRuleDto.setEnabled(false);
                return cardRuleDto;
            }).collect(Collectors.toList());
            result.setMemberLevelBenefitList(rules);
            result.setId(0L);
            return result;
        }

        return null;
    }

    private static MemberLevelBenefitDTO getMemberLevelBenefitDTO(MemberCardConfigModel cardModel, MemberLevelBenefit cardRule) {
        MemberLevelBenefitDTO cardRuleDto = new MemberLevelBenefitDTO();
        cardRuleDto.setCardTypeID(cardModel.getId());
        cardRuleDto.setCardLevel(cardModel.getCardLevel());
        cardRuleDto.setCardTitle(cardModel.getTitle());
        if(cardRule != null){
            cardRuleDto.setDiscountAmount(cardRule.getDiscountAmount());
            cardRuleDto.setEnabled(cardRule.getEnabled());
            cardRuleDto.setDailyQuota(cardRule.getDailyQuota());
        }
        return cardRuleDto;
    }

    public Boolean updateParkPromotionConfig(SaveParkingBenefitConfigRequest request){

        //实体构建
        TJYSDParkingBenefitConfig entity = ModelConverterUtil.toVo(request, TJYSDParkingBenefitConfig.class);
        entity = entity.CreateEntity(true);
        entity.setMallid(request.getMallID());

        Criteria carConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = parkPromotionConfigRepository.queryOneSortId(carConfigWhere);
        if(baseConfig != null){
            entity.setId(baseConfig.getId());
            entity.setIsDel(baseConfig.getIsDel());
        }
        defaualVal(entity);

        //修改或新增
        TJYSDParkingBenefitConfig globalConfigSaveOrUpdate = parkPromotionConfigRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        return true;
    }

    /* 获取 权益使用记录 列表*/
    public BizResult<Pager<MemberBenefitUsageRes>> getMemberUsageRecordList(GetMemberUsageRecordRequest request, boolean isExport) {
        Pager<MemberBenefitUsageRes> pageInfo = memberBenefitUsageRepository.qryMemberBenefitUsagePage(request);
        if(!CollectionUtils.isEmpty(pageInfo.getData())){
            pageInfo.getData().forEach(item -> {

                if(isExport){
                    if (isDataPermissionSensitiveFieldExport()) {
                        if(isDataPermissionSensitiveFieldForMobile()){
                            item.setMobile(replaceWithSpecialChars(item.getMobile()));
                        }
                        if(isDataPermissionSensitiveFieldForName() && StringUtils.isNotEmpty(item.getUserName())){
                            item.setUserName(replaceWithSpecialChars(item.getUserName(), 1, 0, '*', true));
                        }
                        if(isDataPermissionSensitiveFieldForStr("MembershipNumber")){
                            item.setCardNo(replaceWithSpecialChars(item.getCardNo(), 1));
                        }
                        if(isDataPermissionSensitiveFieldForStr("UserID")){
                            item.setUserId(replaceWithSpecialChars(item.getUserId().toString(), 1));
                        }
                    }
                }else{
                    if (isDataPermissionSensitiveFieldQuery()) {
                        if(isDataPermissionSensitiveFieldForMobile()){
                            item.setMobile(replaceWithSpecialChars(item.getMobile()));
                        }
                        if(isDataPermissionSensitiveFieldForName() && StringUtils.isNotEmpty(item.getUserName())){
                            item.setUserName(replaceWithSpecialChars(item.getUserName(), 1, 0, '*', true));
                        }
                        if(isDataPermissionSensitiveFieldForStr("MembershipNumber")){
                            item.setCardNo(replaceWithSpecialChars(item.getCardNo(), 1));
                        }
                        if(isDataPermissionSensitiveFieldForStr("UserID")){
                            item.setUserId(replaceWithSpecialChars(item.getUserId().toString(), 1));
                        }
                    }
                }

            });
        }
        return new BizResult<>(pageInfo);
    }


    /* 获取 权益使用记录 列表*/
    public BizResult<String> exportMemberUsageRecordList(GetMemberUsageRecordRequest request){
        // 全量查询
        request.setPageSize(0);
        Pager<MemberBenefitUsageRes> pageInfo = memberBenefitUsageRepository.qryMemberBenefitUsagePage(request);
        List<MemberBenefitUsageRes> exDatas = pageInfo.getData();
        if (exDatas == null && exDatas.size() == 0) {
            throw new BizException(0, "导出数据为空");
        }
        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setFilterExp("20128"); //伊势丹权益使用记录导出
        addExportRequest.setGroupID(0L);

        commonUploadUtil.exportExcel(exDatas, addExportRequest,
                "权益使用记录" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx",
                ExcelUtil.XLSX, MemberBenefitUsageRes.class);

        return new BizResult<>("");

    }

}
