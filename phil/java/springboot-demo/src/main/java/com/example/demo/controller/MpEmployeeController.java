package com.example.demo.controller;

import com.baomidou.mybatisplus.core.metadata.IPage;
import com.example.demo.common.Result;
import com.example.demo.dto.MpEmployeeQuery;
import com.example.demo.entity.MpEmployee;
import com.example.demo.mapstruct.MpEmployeeMapper;
import com.example.demo.service.MpEmployeeService;
import com.example.demo.vo.MpEmployeeVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

@Tag(name = "员工管理（MyBatis-Plus）", description = "演示 LambdaQueryWrapper、分页插件、@TableLogic 逻辑删除")
@RestController
@RequestMapping("/api/mp-employee")
public class MpEmployeeController {

    @Autowired
    private MpEmployeeService mpEmployeeService;

    @Autowired
    private MpEmployeeMapper mpEmployeeMapper;

    @Operation(summary = "分页查询员工（LambdaQueryWrapper + 分页插件，@TableLogic 自动过滤已删除）")
    @GetMapping("/page")
    public Result<IPage<MpEmployeeVO>> page(MpEmployeeQuery query) {
        IPage<MpEmployee> page = mpEmployeeService.page(query);
        IPage<MpEmployeeVO> voPage = page.convert(mpEmployeeMapper::toVO);
        return Result.success(voPage);
    }

    @Operation(summary = "逻辑删除员工（@TableLogic：UPDATE status=0）")
    @DeleteMapping("/{id}")
    public Result<Integer> logicDelete(
            @Parameter(description = "员工 ID", example = "1") @PathVariable Long id) {
        return Result.success(mpEmployeeService.logicDelete(id));
    }

    @Operation(summary = "新增员工")
    @PostMapping
    public Result<Integer> insert(@RequestBody MpEmployee employee) {
        return Result.success(mpEmployeeService.insert(employee));
    }
}
