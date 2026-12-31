package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.dto.EmployeeQuery;
import com.example.demo.entity.Employee;
import com.example.demo.mapstruct.EmployeeMapper;
import com.example.demo.service.EmployeeService;
import com.example.demo.vo.EmployeeVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@Tag(name = "员工管理（MyBatis 动态 SQL）", description = "演示 where/if/foreach/set/trim 动态 SQL")
@RestController
@RequestMapping("/api/employee")
public class EmployeeController {

    @Autowired
    private EmployeeService employeeService;

    @Autowired
    private EmployeeMapper employeeMapper;

    @Operation(summary = "多条件搜索员工（<where> + <if>）")
    @GetMapping("/search")
    public Result<List<EmployeeVO>> search(EmployeeQuery query) {
        return Result.success(employeeMapper.toVOList(employeeService.search(query)));
    }

    @Operation(summary = "批量按 ID 查询（<foreach> IN）")
    @GetMapping("/batch")
    public Result<List<EmployeeVO>> findByIds(
            @Parameter(description = "员工 ID 列表，逗号分隔", example = "1,2,3") @RequestParam List<Long> ids) {
        if (ids == null || ids.isEmpty()) {
            return Result.error(400, "ids 不能为空");
        }
        return Result.success(employeeMapper.toVOList(employeeService.findByIds(ids)));
    }

    @Operation(summary = "批量插入员工（<foreach> VALUES）")
    @PostMapping("/batch")
    public Result<Integer> batchInsert(@RequestBody List<Employee> employees) {
        if (employees == null || employees.isEmpty()) {
            return Result.error(400, "员工列表不能为空");
        }
        return Result.success(employeeService.batchInsert(employees));
    }

    @Operation(summary = "按需更新字段（<set> + <if>）")
    @PutMapping("/{id}")
    public Result<Integer> updateSelective(
            @Parameter(description = "员工 ID", example = "1") @PathVariable Long id,
            @RequestBody Employee employee) {
        employee.setId(id);
        return Result.success(employeeService.updateSelective(employee));
    }

    @Operation(summary = "批量删除（<foreach> IN）")
    @DeleteMapping("/batch")
    public Result<Integer> deleteByIds(
            @Parameter(description = "员工 ID 列表，逗号分隔", example = "1,2,3") @RequestParam List<Long> ids) {
        if (ids == null || ids.isEmpty()) {
            return Result.error(400, "ids 不能为空");
        }
        return Result.success(employeeService.deleteByIds(ids));
    }

    @Operation(summary = "统计员工数量（<trim>）")
    @GetMapping("/count")
    public Result<Long> count(EmployeeQuery query) {
        return Result.success(employeeService.countByCondition(query));
    }
}
