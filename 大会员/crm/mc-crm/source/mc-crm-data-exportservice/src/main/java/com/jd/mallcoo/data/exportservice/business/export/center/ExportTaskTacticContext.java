package com.jd.mallcoo.data.exportservice.business.export.center;

import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.crm.pojo.ExportTask;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;

@Component
public class ExportTaskTacticContext {
    @Resource
    private ExportTaskTacticFactary exportTaskTacticFactary;

    public void execExport(ExportTask obj) {
        var tacticFactary = exportTaskTacticFactary.handlerFactory(ExportTaskTypeEnum.getEnum(obj.getTaskType()));
        if (tacticFactary != null) {
            tacticFactary.handling(obj);
        }
    }
}
