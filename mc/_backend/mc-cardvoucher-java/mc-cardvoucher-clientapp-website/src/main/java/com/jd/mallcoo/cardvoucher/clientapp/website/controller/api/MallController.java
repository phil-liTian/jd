package com.jd.mallcoo.cardvoucher.clientapp.website.controller.api;

import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

/**
 * 商场API控制器
 * 对应C#: Mc.CardVoucher.ClientApp.WebSite.Areas.API.Controllers.MallController
 *
 * @author mallcoo
 */
/*@RestController
@RequestMapping("api/mall/")
@Tag(name = "商场", description = "商场相关接口")
public class MallController extends BaseApiController {

    *//**
     * 获取商场是否开启口令核销功能
     * 对应C#: MallController.GetHasPasswordForVerify()
     *
     * @param mallID 商场ID
     * @return 是否开启口令核销
     *//*
    @PostMapping("getHasPasswordForVerify")
    @Operation(summary = "获取商场是否开启口令核销功能", description = "获取商场是否开启口令核销功能")
    public ResultVO<Boolean> getHasPasswordForVerify(@RequestParam("mallID") Long mallID) {
        ResultVO<Boolean> result = new ResultVO<>();
        result.code = (Code.Success.getCode());
        result.msg = (Code.Success.getDesc());

        if (mallID == null || mallID < 1) {
            result.code = (Code.ParameterError.getCode());
            result.msg = (Code.ParameterError.getDesc());
            return result;
        }
        result.data = (false);
        return result;
    }
}*/
