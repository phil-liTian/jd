package com.jd.mallcoo.tuan.task.core.component;

import com.jd.mallcoo.tuan.common.enums.CommonEnum;
import com.jd.mallcoo.tuan.common.enums.ExportEnum;
import com.jd.mallcoo.tuan.task.core.export.ExportProvider;
import jakarta.annotation.PostConstruct;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.HashMap;
import java.util.List;
import java.util.Map;

@Component
public class ExportProviderFactory {

    @Autowired
    private List<ExportProvider<?>> exportProviders;

    private final Map<ExportEnum, ExportProvider<?>> serviceMap = new HashMap<>();

    @PostConstruct
    public void init() {
        exportProviders.forEach(service ->
                serviceMap.put(service.getExportType(), service)
        );
    }

    public ExportProvider<?> getService(Integer exportType) {
        ExportEnum anEnum = CommonEnum.getEnum(exportType, ExportEnum.class);
        ExportProvider<?> service = serviceMap.get(anEnum);
        if (service == null) {
            throw new IllegalArgumentException("未找到对应的服务实现: " + anEnum.getDesc());
        }
        return service;
    }
}
