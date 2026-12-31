package com.jd.mallcoo.cardvoucher.mp.service.objmapping;

import com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.model.CardVoucherPageModel;
import com.jd.mallcoo.cardvoucher.contract.dto.history.CouponCardVoucherRuleModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherRuleResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.UserExportTaskModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.groupbelong.GetBelongListPageModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.RuleEditVerifyModel;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetRules_Out;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface CardVoucherRuleMapping {
    CardVoucherRuleMapping INSTANCE = getMapper(CardVoucherRuleMapping.class);

    List<CardVoucherPageModel> toModelList(List<CardVoucherRule> list);

    List<CardVoucherRuleResponse> toResponseList(List<GetRules_Out> list);

    List<CouponCardVoucherRuleModel> toRuleModelList(List<CardVoucherRule> list);

    RuleEditVerifyModel toRuleEditVerifyModel(CardVoucherRule rule);

    List<GetBelongListPageModel> toGetBelongListPageModel(List<CardVoucherRule> list);

    List<UserExportTaskModel> toUserExportTaskModelList(List<UserExportTask> item1);
}
