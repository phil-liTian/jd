package com.jd.mallcoo.open.api.web.controllers.score.v3;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.enums.ScoreEvent;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.score.param.ModifyVipBonusMQParam;
import com.jd.mallcoo.open.api.web.service.score.ScoreService;
import com.jd.mallcoo.open.api.web.service.score.ScoreServiceV2;
import com.jd.mallcoo.open.api.web.service.shop.ShopService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 积分接口 V3
 */
@Api(tags = "积分接口 V3")
@RestController
@RequestMapping("/Score/V3")
public class ScoresV3Controller extends BaseController {

    @Autowired
    private ScoreServiceV2 scoreServiceV2;

    @Autowired
    private ScoreService scoreService;

    @Autowired
    private ShopService shopService;

    /**
     * CRM积分变更事件
     *
     * @param param 积分变更事件参数
     * @return 响应结果
     */
    @ApiOperation("CRM积分变更事件 V3")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/VipBonus/Change")
    public APIResponse<Void> modifyVipBonusMQ(@RequestBody ModifyVipBonusMQParam param) {
        if (param == null || StringUtils.isBlank(param.getRefID()) ||
                param.getGetBonus() == null || param.getAfterBonus() == null ||
                param.getCreateTime() == null || StringUtils.isBlank(param.getThirdPartyCardID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 验证积分事件是否存在
        if (!ScoreEvent.isDefined(param.getBonusAction())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "该积分事件不存在");
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 调用scoreService.modifyVipBonusMQ
        return scoreService.modifyVipBonusMQ(basicInfo, param);
    }
}
