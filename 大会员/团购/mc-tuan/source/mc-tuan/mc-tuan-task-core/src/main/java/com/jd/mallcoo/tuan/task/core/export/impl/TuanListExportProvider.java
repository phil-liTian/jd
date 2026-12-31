package com.jd.mallcoo.tuan.task.core.export.impl;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.tuan.common.enums.ExportEnum;
import com.jd.mallcoo.tuan.common.enums.TuanType;
import com.jd.mallcoo.tuan.common.upload.FileService;
import com.jd.mallcoo.tuan.common.utils.EnumUtil;
import com.jd.mallcoo.tuan.pojo.mongo.Category;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mongo.model.Remark;
import com.jd.mallcoo.tuan.service.contract.dto.*;
import com.jd.mallcoo.tuan.task.core.export.ExportProvider;
import com.jd.mallcoo.tuan.task.core.repository.mongo.CategoryRepository;
import com.jd.mallcoo.tuan.task.core.repository.mongo.TuanRepository;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

@Service
public class TuanListExportProvider extends ExportProvider<TuanListExport> {

    @Autowired
    private FileService fileService;
    @Autowired
    private TuanRepository tuanRep;
    @Autowired
    private CategoryRepository categoryRep;

    @Override
    protected List<TuanListExport> getList(String param, int page, int limit, DesensitizationModel desensitizationModel) {
        List<TuanListExport> result = new ArrayList<>();
        GetTuanListRequest request = JsonUtil.parseObject(param, GetTuanListRequest.class);
        var listPage = tuanRep.getTuanListByModel(request, page, limit);
        setList(listPage, result);
        return result;
    }

    private void setList(List<TuanOffer> tuanlist, List<TuanListExport> result) {
        if (tuanlist != null && !tuanlist.isEmpty()) {
            List<Long> categoryIdList = tuanlist.stream()
                    .map(TuanOffer::getCategoryId)
                    .distinct()
                    .collect(Collectors.toList());
            if (!categoryIdList.isEmpty()) {
                List<Category> tuanCategories = categoryRep.getByIds(categoryIdList);
                for (TuanOffer item : tuanlist) {
                    TuanListExport export = new TuanListExport();
                    export.setTuanID(item.getId() + "");
                    export.setTuanName(item.getName());
                    export.setWeight(item.getWeight() + "");
                    export.setTuanType(EnumUtil.getDesc(item.getType(), TuanType.class));
                    export.setPrice(item.getPrice() != null && item.getPrice().compareTo(BigDecimal.ZERO) > 0 ? String.valueOf(item.getPrice()) : "");
                    export.setGroupPrice(item.getGroupPrice() != null && item.getGroupPrice().compareTo(BigDecimal.ZERO) > 0 ? String.valueOf(item.getGroupPrice()) : "");
                    export.setIsAllowScoreDeduct(item.getIsAllowScoreDeduct() ? "是" : "否");
                    export.setEnableShareProfit((item.getEnableShareProfit() != null && item.getEnableShareProfit()) ? "是" : "否");
                    export.setCanRefund(item.getCanRefund() ? "是" : "否");
                    export.setStock(item.getStock() + "");
                    export.setShowBeginTime(item.getShowBeginTime()== null ? "--" : item.getShowBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                    export.setShowEndTime(item.getShowEndTime()== null ? "--" : item.getShowEndTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                    export.setBeginTime(item.getBeginTime()== null ? "--" : item.getBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                    export.setEndTime(item.getEndTime()== null ? "--" : item.getEndTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                    export.setGroupExpire(item.getGroupExpire() > 0 ? String.valueOf(item.getGroupExpire()) : "");
                    export.setRemarks(getRemarks(item.getRemarks()));

                    Category tuanCategory = tuanCategories.stream()
                            .filter(x -> x.getId() == (item.getCategoryId()))
                            .findFirst()
                            .orElse(null);
                    if (tuanCategory != null && tuanCategory.getId() > 0) {
                        export.setCategoryName(tuanCategory.getName());
                    }
                    result.add(export);
                }
            }
        }
    }

    @Override
    protected String upload(List<TuanListExport> data) {
        return fileService.generateExcel(data, TuanListExport.class, ExportEnum.TuanList.getDesc());
    }

    @Override
    public boolean needDesensitization() {
        return false;
    }

    @Override
    public ExportEnum getExportType() {
        return ExportEnum.TuanList;
    }

    private String getRemarks(List<Remark> remarks) {
        if (CollectionUtils.isEmpty(remarks)) {
            return "";
        }

        return remarks.stream()
                .filter(Objects::nonNull)
                .sorted(Comparator.comparing(Remark::getOrder,
                        Comparator.nullsLast(Integer::compareTo)))
                .map(Remark::getText)
                .filter(StringUtils::isNotBlank)
                .collect(Collectors.joining(","));
    }
}
