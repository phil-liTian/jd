package com.jd.mallcoo.open.mp.web.controllers;

import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.dto.BasicDataDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.BasicDataListDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.BasicDataNodeDTO;
import com.jd.mallcoo.open.core.mp.mongo.open.service.BasicDataService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@Api(tags = "基础数据字典管理")
@RestController
@RequestMapping("/basicData")
public class BasicDataController {

    @Autowired
    private BasicDataService basicDataService;

    @ApiOperation("查询基础数据字典")
    @PostMapping("/getBasicDataList")
    public BizResult<BasicDataNodeDTO> getBasicDataList(@RequestBody @Validated GetBasicDataRequest request) {

        return basicDataService.getBasicDataList(request.getId());
    }

    @ApiOperation("更新基础数据")
    @PostMapping("/updateBasicData")
    public BizResult updateBasicData(@RequestBody @Validated UpdateBasicDataRequest request) {

        return basicDataService.updateBasicData(request);
    }

    @ApiOperation("启用/禁用")
    @PostMapping("/updateBasicDataStatus")
    public BizResult updateBasicDataStatus(@RequestBody @Validated UpdateBasicDataRequest request) {

        return basicDataService.updateBasicDataStatus(request);
    }

    @ApiOperation("新增基础数据")
    @PostMapping("/addBasicData")
    public BizResult<BasicDataDTO> addBasicData(@RequestBody @Validated AddBasicDataRequest request) {

        return basicDataService.addBasicData(request);
    }

    @ApiOperation("删除基础数据")
    @PostMapping("/deleteBasicData")
    public BizResult deleteBasicData(@RequestBody @Validated DeleteBasicDataRequest request) {

        return basicDataService.deleteBasicData(request);
    }

    @ApiOperation("查询业务类别-下拉列表")
    @PostMapping("/getBizList")
    public BizResult<List<BasicDataListDTO>> getBizList() {

        return basicDataService.getBizList();
    }

    @ApiOperation("查询多个基础数据字典-下拉列表")
    @PostMapping("/getMutilBasicDataList")
    public BizResult getMutilBasicDataList(@RequestBody @Validated GetMutilBasicDataRequest request) {

        return basicDataService.getMutilBasicDataList(request);
    }

}
