package com.jd.mallcoo.service.core.service.custom;

import com.jd.mallcoo.common.utils.Tuple;
import com.jd.mallcoo.pojo.basic.PutInChannel;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.rule.CouponRule;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.custom.entity.GetCouponListByRule_Out;
import com.jd.mallcoo.service.contract.dto.v1.custom.model.GetCouponListByRuleModel;
import com.jd.mallcoo.service.contract.dto.v1.custom.param.GetCouponListByRuleRequest;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.coupon.CardVoucherInfo_ESRepository;
import com.jd.mallcoo.service.core.repository.rule.PutInChannelRepository;
import com.jd.mallcoo.service.core.service.rule.GetRuleInfoService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 定制查券信息Service
 */
@Service
public class CustomCouponInfoService {

    /**
     * 查询券模板信息service
     */
    @Autowired
    private GetRuleInfoService getRuleInfoService;

    /**
     * 券 - es仓储
     */
    @Autowired
    private CardVoucherInfo_ESRepository couponESRepo;

    /**
     * 投放渠道表 - 仓储
     */
    @Autowired
    private PutInChannelRepository picRep;

    /**
     * 根据指定券模板分页获取其所有的指定使用状态的券信息
     * @param request
     * @return
     */
    public APIResponse<GetCouponListByRuleModel> getCouponListByRule(GetCouponListByRuleRequest request) {
        APIResponse<GetCouponListByRuleModel> response = new APIResponse<>();

        // 基础入参校验
        if (request == null || request.getMallID() <= 0 || request.getPageID() < 0 || request.getPageSize() <= 0
                || (request.getRuleNo() == null || request.getRuleNo().trim().isEmpty()) && request.getRuleID() <= 0) {
            return response.setResponse(APIClientCode.ParamError);
        }
        if (request.getPageSize() > 300) {
            return response.setResponse(APIClientCode.ParamError, "每页条数超过最大限制（最大限制：300）");
        }

        // 获取对应券模板基础信息
        CouponRule rule = getRuleInfoService.getRuleByIDOrNo(request.getMallID(), request.getRuleID(), request.getRuleNo());
        if (rule == null) {
            return response.setResponse(APIClientCode.DataError, "未找到对应券模板");
        }
        request.setRuleID(rule.getId());
        request.setRuleNo(rule.getRuleNo());

        // 分页获取券数据
        Tuple<Long, List<CardVoucherInfo>> couponMap = couponESRepo.getListByRule(request);

        // 拼接结果集
        GetCouponListByRuleModel data = new GetCouponListByRuleModel();
        data.setTotalCount(couponMap.getItem1());
        data.setPageID(request.getPageID());
        data.setCouponList(handleCouponList(couponMap.getItem2(), rule));
        if (!data.getCouponList().isEmpty()) {
            data.setPageID(data.getCouponList().stream().mapToLong(GetCouponListByRule_Out::getCouponID).min().getAsLong());
        }
        response.setData(data);

        return response;
    }

    /**
     * 结果集处理
     * @param couponList
     * @param rule
     * @return
     */
    private List<GetCouponListByRule_Out> handleCouponList(List<CardVoucherInfo> couponList, CouponRule rule) {
        if (couponList == null || couponList.isEmpty()) {
            return List.of();
        }

        // 渠道
        List<PutInChannel> picList = picRep.getListByIDs(couponList.stream().map(CardVoucherInfo::getPutInChannelID).collect(Collectors.toList()));

        return couponList.stream().map(coupon -> {
            GetCouponListByRule_Out outModel = CouponMapping.INSTANCE.toGetCouponListByRule_Out(coupon);

            outModel.setRuleNo(rule.getRuleNo());

            // 渠道
            PutInChannel pic = picList.stream().filter(x -> x.getId() == coupon.getPutInChannelID()).findFirst().orElse(null);
            if (pic != null) {
                outModel.setSendChannel(pic.getChannelEnumValue());
            }

            return outModel;
        }).collect(Collectors.toList());
    }
}
