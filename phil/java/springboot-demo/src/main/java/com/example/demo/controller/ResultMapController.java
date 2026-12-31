package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.mapstruct.ResultMapMapper;
import com.example.demo.service.ResultMapService;
import com.example.demo.vo.EmployeeWithProjectsVO;
import com.example.demo.vo.EmployeeWithResumeVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@Tag(name = "ResultMap 演示", description = "演示 MyBatis <association> 一对一 和 <collection> 一对多")
@RestController
@RequestMapping("/api/result-map")
public class ResultMapController {

    @Autowired
    private ResultMapService resultMapService;

    @Autowired
    private ResultMapMapper resultMapMapper;

    @Operation(summary = "查询所有员工及其简历（<association> 一对一）")
    @GetMapping("/with-resume")
    public Result<List<EmployeeWithResumeVO>> findAllWithResume() {
        return Result.success(resultMapMapper.toResumeVOList(resultMapService.findAllWithResume()));
    }

    @Operation(summary = "查询单个员工及其简历")
    @GetMapping("/with-resume/{id}")
    public Result<EmployeeWithResumeVO> findWithResumeById(
            @Parameter(description = "员工 ID", example = "1") @PathVariable Long id) {
        return Result.success(resultMapMapper.toResumeVO(resultMapService.findWithResumeById(id)));
    }

    @Operation(summary = "查询所有员工及其项目列表（<collection> 一对多）")
    @GetMapping("/with-projects")
    public Result<List<EmployeeWithProjectsVO>> findAllWithProjects() {
        return Result.success(resultMapMapper.toProjectsVOList(resultMapService.findAllWithProjects()));
    }

    @Operation(summary = "查询单个员工及其项目列表")
    @GetMapping("/with-projects/{id}")
    public Result<EmployeeWithProjectsVO> findWithProjectsById(
            @Parameter(description = "员工 ID", example = "1") @PathVariable Long id) {
        return Result.success(resultMapMapper.toProjectsVO(resultMapService.findWithProjectsById(id)));
    }
}
