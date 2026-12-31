package com.jd.mallcoo.task.controller;

import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.task.contract.response.HangFireTaskResponse;
import com.jd.mallcoo.task.service.InferenceWorker;
import jakarta.annotation.Resource;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

/** 供 Hangfire 同步调度的候选推理任务。 */
@RestController
@RequestMapping("task")
public class InferenceController {
    @Resource
    private InferenceWorker inferenceWorker;

    @PostMapping("inference")
    public HangFireTaskResponse inference(
            @RequestParam(value = "taskId", required = false) Long taskId) {
        inferenceWorker.execute(taskId);
        return HangFireTaskResponse.build(CodeEnum.SUCCESS);
    }
}
