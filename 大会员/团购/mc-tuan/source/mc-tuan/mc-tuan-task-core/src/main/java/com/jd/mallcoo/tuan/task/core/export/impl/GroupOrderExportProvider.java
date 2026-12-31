package com.jd.mallcoo.tuan.task.core.export.impl;

import cn.hutool.core.util.DesensitizedUtil;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.upload.FileService;
import com.jd.mallcoo.tuan.common.utils.DesensitizationUtil;
import com.jd.mallcoo.tuan.common.utils.EnumUtil;
import com.jd.mallcoo.tuan.common.utils.TimeUtil;
import com.jd.mallcoo.tuan.pojo.mongo.EnterpriseConfig;
import com.jd.mallcoo.tuan.pojo.mongo.GroupFound;
import com.jd.mallcoo.tuan.service.contract.dto.*;
import com.jd.mallcoo.tuan.task.core.export.ExportProvider;
import com.jd.mallcoo.tuan.task.core.repository.mongo.GroupFoundRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

@Service
public class GroupOrderExportProvider extends ExportProvider<GroupFoundExport> {

    @Autowired
    private FileService fileService;
    @Autowired
    private GroupFoundRepository groupFoundRepository;

    @Override
    protected List<GroupFoundExport> getList(String param, int page, int limit, DesensitizationModel desensitizationModel) {
        List<GroupFoundExport> result = new ArrayList<>();
        GroupOrderQueryModel request = JsonUtil.parseObject(param, GroupOrderQueryModel.class);
        var listPage = groupFoundRepository.getGroupOrderList(request, page, limit);
        for (GroupFound item : listPage) {
            GroupFoundExport export = new GroupFoundExport();
            export.setTuanId(item.getTuanId() + "");
            export.setTuanName(item.getTuanName());
            export.setGroupPeopleNumber(item.getGroupPeopleNumber() + "");
            export.setOfferedNumber(item.getOfferedNumber() + "");

            export.setGroupOrderId("PT" + String.format("%08d", item.getId()));
            export.setGroupStatusDesc(EnumUtil.getDesc(item.getGroupStatus(), GroupStatus.class));
            export.setOpenGroupTimeDesc(item.getOpenGroupTime() != null && item.getOpenGroupTime().equals(TimeUtil.MinValue) ? "--" : item.getOpenGroupTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            export.setFoundGroupSuccessTimeDesc(item.getFormSuccessTime() != null && item.getFormSuccessTime().equals(TimeUtil.MinValue) ? "--" : item.getFormSuccessTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            export.setHasMasterPriceDesc(item.getHasMasterPriceType() != null ? EnumUtil.getDesc(item.getHasMasterPriceType(), GroupMasterPriceType.class) : "--");
            export.setFoundGroupWayDesc(item.getFoundGroupWay() != null ? EnumUtil.getDesc(item.getFoundGroupWay(), FoundGroupWayType.class) : "--");

            export.setNickName(DesensitizationUtil.desensitized(item.getNickName(), DesensitizedUtil.DesensitizedType.USER_ID, desensitizationModel.getIsNickName()));
            export.setMobile(DesensitizationUtil.desensitized(item.getMobile(), DesensitizedUtil.DesensitizedType.MOBILE_PHONE, desensitizationModel.getIsSMobile()));
            result.add(export);
        }
        return result;
    }

    @Override
    protected String upload(List<GroupFoundExport> data) {
        return fileService.generateExcel(data, GroupFoundExport.class, ExportEnum.GroupOrder.getDesc());
    }

    @Override
    public boolean needDesensitization() {
        return true;
    }

    @Override
    public ExportEnum getExportType() {
        return ExportEnum.GroupOrder;
    }
}
