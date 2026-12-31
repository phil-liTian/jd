package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.service.LambdaDemoService;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.Map;

@Tag(name ="stream")
@RestController
@RequestMapping("/api/lambda/stream")
public class LambdaStreamController {

    @Autowired
    private LambdaDemoService lambdaDemoService;

    /** filter：按条件过滤员工 */
    @GetMapping("/filter")
    public Result<Map<String, Object>> filter() {
        return Result.success(lambdaDemoService.filterDemo());
    }

    /** map：提取字段、转换值 */
    @GetMapping("/map")
    public Result<Map<String, Object>> map() {
        return Result.success(lambdaDemoService.mapDemo());
    }

    /** groupingBy：按部门分组 */
    @GetMapping("/group")
    public Result<Map<String, Object>> group() {
        return Result.success(lambdaDemoService.groupDemo());
    }

    /** summarizingDouble / averagingDouble：薪资统计 */
    @GetMapping("/stats")
    public Result<Map<String, Object>> stats() {
        return Result.success(lambdaDemoService.statsDemo());
    }

    /** sorted + Comparator：多字段排序 */
    @GetMapping("/sort")
    public Result<Map<String, Object>> sort() {
        return Result.success(lambdaDemoService.sortDemo());
    }

    /** flatMap：展开技能标签并去重 */
    @GetMapping("/flatmap")
    public Result<Map<String, Object>> flatmap() {
        return Result.success(lambdaDemoService.flatMapDemo());
    }

    /** reduce：薪资汇总、最高薪员工 */
    @GetMapping("/reduce")
    public Result<Map<String, Object>> reduce() {
        return Result.success(lambdaDemoService.reduceDemo());
    }
}
