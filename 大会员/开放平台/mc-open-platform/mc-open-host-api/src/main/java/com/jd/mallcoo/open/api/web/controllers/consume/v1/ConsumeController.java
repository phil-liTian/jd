package com.jd.mallcoo.open.api.web.controllers.consume.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.consume.param.v1.DataInformNotIncentiveParam;
import com.jd.mallcoo.open.api.web.model.consume.param.v1.DataInformParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.consume.ConsumeService;
import com.jd.mallcoo.open.api.web.service.shop.ShopService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 消费控制器 V1
 */
@Api(tags = "消费接口 V1")
@RestController
@RequestMapping("/Consume/V1")
public class ConsumeController extends BaseController {

    @Autowired
    private ConsumeService consumeService;

    @Autowired
    private ShopService shopService;

    /**
     * 消费数据通知 单日1600
     * @param param 消费参数
     * @return API响应
     */
    @ApiOperation("消费数据通知")
    @PostMapping("/Data/Inform")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<Void> dataInform(@RequestBody DataInformParam param) {

        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 验证必填参数
        if (StringUtils.isEmpty(param.getTransID()) || param.getAmount() == null || param.getAmount() <= 0 || param.getTradeTime() == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 没有传入商户时
        if (param.getMcShopID() == null && StringUtils.isEmpty(param.getCrmShopID()) && StringUtils.isEmpty(param.getDevShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        Long sid = shopService.getShopID(basicInfo.getMallID(), param.getMcShopID(), param.getCrmShopID(), param.getDevShopID(), basicInfo.getDevID());
        if (sid == 0 && StringUtils.isBlank(param.getCrmShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:未找到相关商家");
        }

        param.setMcShopID(sid);

        // 调用服务并等待结果
        APIResponse<Void> result = consumeService.dataInform(basicInfo, param).join();

        return result;
    }

    /**
     * 消费数据通知(不参与激励)
     * @param param 消费参数
     * @return API响应
     */
    @ApiOperation("消费数据通知(不参与激励)")
    @PostMapping("/Data/Inform/NotIncentive")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<Void> dataInformNotIncentive(@RequestBody DataInformNotIncentiveParam param) {

        APIResponse<Void> result = new APIResponse<>();
        // TODO: 实现业务逻辑
        // 目前C#代码中此方法被注释掉了,所以这里也只返回空结果

        return result;
    }
}
