package com.jd.mallcoo.crm.rest.controllers;

import com.jd.mallcoo.crm.client.vo.RiskSettingResult;
import com.jd.mallcoo.crm.contract.request.ExportTaskSaveRequest;
import com.jd.mallcoo.crm.contract.request.GetGroupsRequest;
import com.jd.mallcoo.crm.contract.request.UserSimpleListRequest;
import com.jd.mallcoo.crm.contract.response.dto.GroupDTO;
import com.jd.mallcoo.crm.contract.response.dto.RiskSettingResultDTO;
import com.jd.mallcoo.crm.contract.response.dto.UserSimple2DTO;
import com.jd.mallcoo.crm.objmapping.GroupMapping;
import com.jd.mallcoo.crm.service.GroupService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping
@Api(tags = "集团api")
public class GroupController {
    @Autowired
    private GroupService groupService;

    @PostMapping("/getGroups")
    public BizResult<List<GroupDTO>> getGroups(@RequestBody GetGroupsRequest request) {
        BizResult<List<GroupDTO>> res = new BizResult<>();
        res.data = groupService.getGroupList();
        return res;
    }

    @PostMapping("/exportTaskInsert")
    @ApiOperation("插入导出任务")
    public BizResult exportTaskInsert(@RequestBody ExportTaskSaveRequest request) {
        groupService.exportTaskInsert(request);
        return new BizResult<>();
    }


//    @GetMapping("/getrisksetting")
//    @ApiOperation("查询风控基础设置-集团层")
//    @ApiImplicitParams({
//            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团Id", required = true)
//    })
//    public BizResult<RiskSettingResultDTO> getRiskSetting(@RequestParam Long groupId) {
//        RiskSettingResult riskSetting = groupService.getRiskSetting(groupId);
//        if (riskSetting == null) {
//            return new BizResult<>();
//        }
//        RiskSettingResultDTO riskSettingDTO = GroupMapping.INSTANCE.toRiskSettingResultDTO(riskSetting);
//        return new BizResult<>(riskSettingDTO);
//    }
}
