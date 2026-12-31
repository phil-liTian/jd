package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.service.LambdaDemoService;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.Map;

@Tag(name = "Lambda")
@RestController
@RequestMapping("/api/lambda/basic")
public class LambdaBasicController {

    @Autowired
    private LambdaDemoService lambdaDemoService;

    /** Function<T,R>：转换、andThen、compose */
    @GetMapping("/function")
    public Result<Map<String, Object>> function() {
        return Result.success(lambdaDemoService.functionDemo());
    }

    /** Predicate<T>：判断、and、or、negate */
    @GetMapping("/predicate")
    public Result<Map<String, Object>> predicate() {
        return Result.success(lambdaDemoService.predicateDemo());
    }

    /** Consumer<T>：消费、andThen 链式 */
    @GetMapping("/consumer")
    public Result<Map<String, Object>> consumer() {
        return Result.success(lambdaDemoService.consumerDemo());
    }

    /** Supplier<T>：懒加载生成值 */
    @GetMapping("/supplier")
    public Result<Map<String, Object>> supplier() {
        return Result.success(lambdaDemoService.supplierDemo());
    }

    /** BiFunction<T,U,R>：双参数转换、andThen */
    @GetMapping("/bifunction")
    public Result<Map<String, Object>> bifunction() {
        return Result.success(lambdaDemoService.bifunctionDemo());
    }

    /** Comparator<T>：多字段排序、thenComparing、reversed */
    @GetMapping("/comparator")
    public Result<Map<String, Object>> comparator() {
        return Result.success(lambdaDemoService.comparatorDemo());
    }
}
