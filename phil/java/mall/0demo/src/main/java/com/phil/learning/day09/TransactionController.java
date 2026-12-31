package com.phil.learning.day09;

import com.phil.learning.day11.ApiResponse;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.web.bind.annotation.*;
import java.util.Map;

@Tag(name = "事务实验", description = "每次实验先重置两条示例账号与审计记录；金额单位为分")
@RestController
@RequestMapping("/api/learning/transactions")
public class TransactionController {
    private final TransactionLab lab;
    public TransactionController(TransactionLab lab) { this.lab = lab; }
    @PostMapping("/{scenario}")
    @Operation(summary = "运行事务实验：success / rollback / self-call / fixed / checked-default / checked-rollback / caught / required / requires-new")
    public ApiResponse<Map<String, Object>> run(@PathVariable String scenario) throws java.io.IOException {
        lab.reset();
        return ApiResponse.success(lab.run(scenario));
    }
}
