package com.jd.mallcoo.cardvoucher.mp.website.api.controller;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetRules_Out;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model.GetRulesModel;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetRulesParam;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.mp.service.common.RuleHandle;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 券模板API控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/api/RuleInfo/")
@Tag(name = "券模板规则")
@Deprecated
public class RuleInfoController extends BaseController {


    @Autowired
    private CouponClient couponClient;

    /**
     * 分页获取可用券模板
     *
     * @return 券模板列表
     */
    @PostMapping("GetRules")
    @Operation(summary = "分页获取可用券模板")
    public Result<List<GetRules_Out>> getRules(@RequestBody GetRulesParam request) {
        // 入参处理
        request.setType(RuleHandle.selViewGetType(CardVoucherType.None, request.getType()));

        CouponResult<GetRulesModel> res = couponClient.getRules(request);

        if(res.getData()==null){
            res.setData(new GetRulesModel());
        }

        return new Result<List<GetRules_Out>>(res.getCode(),res.getMessage(),res.getData().getGetRulesList(),res.getData().getCount());
    }
}
