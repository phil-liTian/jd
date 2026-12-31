package com.jd.mallcoo.sms.center.host.mp.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.sms.center.mp.contract.request.EnumConfigRequest;
import com.jd.mallcoo.sms.center.mp.core.client.mall.dto.GetAllMallListRequest;
import com.jd.mallcoo.sms.center.mp.core.service.CommonService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author lxq
 * @date 2023-05-19
 */
@RestController
@Api(tags = "全局方法")
@RequestMapping("Common")
public class CommonController {
    @Autowired
    private CommonService commonService;
    /**
     * 获取枚举配置
     * @return
     */
    @RequestMapping(value = "/GetEnumDataDict", method = RequestMethod.POST)
    @ApiOperation("获取枚举配置")
    public BizResult getEnumDataDict(@RequestBody EnumConfigRequest request){
       return commonService.getEnumDataDict(request);
    }

    /**
     *获取商场列表
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetAllMallList", method = RequestMethod.POST)
    @ApiOperation("获取商场列表")
    public ResultVO getAllMallList(@RequestBody GetAllMallListRequest request){
        return commonService.getAllMallList(request);
    }

    /**
     *获取商场列表
     * @return
     */
    @RequestMapping(value = "/GetAllMallListV2", method = RequestMethod.POST)
    @ApiOperation("获取商场列表")
    public ResultVO getAllMallList(){
        var result= commonService.getAllMallListV2();
        return new ResultVO(result.bizCode,result.msg,result.data);
    }

    @RequestMapping(value = "/GetAllGroupListV2", method = RequestMethod.POST)
    @ApiOperation("获取集团列表")
    public ResultVO getAllMallGroup(){
        var result= commonService.getAllGroupListV2();
        return new ResultVO(result.bizCode,result.msg,result.data);
    }

}
