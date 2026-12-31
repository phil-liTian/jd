package com.jdd.mallcoo.risk.control.rest.controller;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.crm.risk.control.contract.request.RiskCheckRequest;
import com.jdd.mallcoo.crm.risk.control.contract.request.RiskCheckResultDTO;
import com.jdd.mallcoo.crm.risk.control.contract.request.RiskSettingResultDTO;
import com.jdd.mallcoo.crm.risk.control.entity.RiskSetting;
import com.jdd.mallcoo.crm.risk.control.objmapping.RiskCheckResultMapping;
import com.jdd.mallcoo.crm.risk.control.service.RiskBonusCheckService;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import java.text.MessageFormat;

/**
 * @author yuanchengman
 * @date 2020-12-11
 */
@Api(tags = "异常检查")
@RestController
public class RiskCheckController {

    private static final Logger LOGGER = LoggerFactory.getLogger(RiskCheckController.class);

    @Autowired
    private RiskBonusCheckService riskBonusCheckService;

    @PostMapping("/riskcheck")
    @ApiOperation("异常检查")
    public BizResult<RiskCheckResultDTO> check(@RequestBody @Validated RiskCheckRequest request) {
        RiskCheckResult result = riskBonusCheckService.check(request);
        RiskCheckResultDTO dto = RiskCheckResultMapping.INSTANCE.toDTO(result);

        LOGGER.info(MessageFormat.format("riskcheck request: {0}, result: {1}", JsonUtil.serialize(request), JsonUtil.serialize(dto)));

        return new BizResult<>(dto);
    }

    @GetMapping("/getrisksetting")
    @ApiOperation("查询风控基础设置-集团层")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团Id", required = true)
    })
    public BizResult<RiskSettingResultDTO> getRiskSetting(@RequestParam Long groupId) {
        RiskSetting riskSetting = riskBonusCheckService.getRiskSetting(groupId);
        if (riskSetting == null) {
            return new BizResult<>();
        }
        RiskSettingResultDTO riskSettingDTO = RiskCheckResultMapping.INSTANCE.toRiskSettingDTO(riskSetting);
        return new BizResult<>(riskSettingDTO);
    }
}
