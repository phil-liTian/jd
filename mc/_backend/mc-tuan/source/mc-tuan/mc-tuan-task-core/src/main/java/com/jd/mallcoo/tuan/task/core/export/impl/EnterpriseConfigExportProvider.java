package com.jd.mallcoo.tuan.task.core.export.impl;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import com.jd.mallcoo.tuan.common.enums.ExportEnum;
import com.jd.mallcoo.tuan.common.enums.PeriodType;
import com.jd.mallcoo.tuan.common.upload.FileService;
import com.jd.mallcoo.tuan.common.utils.EnumUtil;
import com.jd.mallcoo.tuan.pojo.mongo.EnterpriseConfig;
import com.jd.mallcoo.tuan.service.contract.dto.DesensitizationModel;
import com.jd.mallcoo.tuan.service.contract.dto.EnterpriseConfigExport;
import com.jd.mallcoo.tuan.service.contract.dto.EnterpriseConfigQueryModel;
import com.jd.mallcoo.tuan.task.core.export.ExportProvider;
import com.jd.mallcoo.tuan.task.core.repository.mongo.EnterpriseConfigRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

@Service
public class EnterpriseConfigExportProvider extends ExportProvider<EnterpriseConfigExport> {

    @Autowired
    private FileService fileService;
    @Autowired
    private EnterpriseConfigRepository enterpriseConfigRepository;

    @Override
    protected List<EnterpriseConfigExport> getList(String param, int page, int limit, DesensitizationModel desensitizationModel) {
        List<EnterpriseConfigExport> result = new ArrayList<>();
        EnterpriseConfigQueryModel request = JsonUtil.parseObject(param, EnterpriseConfigQueryModel.class);
        var listPage = enterpriseConfigRepository.getListPage(request.getMallId(), request.getName(), request.getStatus(), page, limit);
        for (EnterpriseConfig item : listPage) {
            EnterpriseConfigExport export = new EnterpriseConfigExport();
            export.setId(String.valueOf(item.getId()));
            export.setName(item.getName());
            export.setUpdator(item.getUpdator());
            export.setUpdateTime(item.getUpdateTime() == null ? "--" : item.getUpdateTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm")));

            export.setStatusDesc(EnumUtil.getDesc(item.getStatus(), BizStatusEnum.class));
            export.setShowBeginTimeDesc(Objects.equals(item.getPeriodType(), PeriodType.LongTerm.getCode()) ? "长期有效" : item.getShowBeginTime() == null ? "--" : item.getShowBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm")));
            export.setShowEndTimeDesc(Objects.equals(item.getPeriodType(), PeriodType.LongTerm.getCode()) ? "长期有效" : item.getShowEndTime() == null ? "--" : item.getShowEndTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm")));
            result.add(export);
        }
        return result;
    }

    @Override
    protected String upload(List<EnterpriseConfigExport> data) {
        return fileService.generateExcel(data, EnterpriseConfigExport.class, ExportEnum.EnterpriseConfig.getDesc());
    }

    @Override
    public boolean needDesensitization() {
        return false;
    }


    @Override
    public ExportEnum getExportType() {
        return ExportEnum.EnterpriseConfig;
    }
}
