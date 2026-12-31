package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Block;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 行页面项
 */
@Component
public class VRow extends VPageItemV2 {

    public VRow() {
    }

    public VRow(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
                Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
    }

    @Override
    protected void convertPubModel() {
        Row original = (Row) pageItem;
        Row cloned = convertToObject(convertToJson(original), Row.class);
        pageItem = cloned;
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        Row originModel = (Row) orgPageItem;
        Row model = (Row) pageItem;

        originModel.setTemplateID(model.getTemplateID());
        originModel.setTmplClass(model.getTmplClass());
        originModel.setIsTextFloat(model.getIsTextFloat());
        originModel.setAttributes(model.getAttributes());
        originModel.setBlocks(model.getBlocks());
        originModel.setAlignType(model.getAlignType());
        originModel.setPublishState(model.getPublishState());
        originModel.setTempHeight(model.getTempHeight());

        return originModel;
    }

    @Override
    protected List<ISysfunctionRes> getResList() {
        Row model = (Row) pageItem;
        List<ISysfunctionRes> iResList = new ArrayList<>();
        for (Block block : model.getBlocks()) {
            if (block.getContents() == null) {
                continue;
            }
            List<ISysfunctionRes> iContents = block.getContents().stream()
                    .map(t -> (ISysfunctionRes) t)
                    .collect(Collectors.toList());
            iResList.addAll(iContents);
        }
        return iResList;
    }

    @Override
    protected List<Long> getOrgResIDList(IPageItem orgPageItem) {
        Row model = (Row) orgPageItem;
        if (model == null) {
            return null;
        }

        List<Long> originResIDList = new ArrayList<>();
        if (model.getBlocks() != null) {
            for (Block block : model.getBlocks()) {
                if (block == null || block.getContents() == null) {
                    continue;
                }
                List<Long> contentResIDs = block.getContents().stream()
                        .map(t -> t.getSysfunctionResID())
                        .collect(Collectors.toList());
                originResIDList.addAll(contentResIDs);
            }
        }
        return originResIDList;
    }

    private String convertToJson(Object obj) {
        try {
            return new com.fasterxml.jackson.databind.ObjectMapper().writeValueAsString(obj);
        } catch (Exception e) {
            return "{}";
        }
    }

    private <T> T convertToObject(String json, Class<T> clazz) {
        try {
            return new com.fasterxml.jackson.databind.ObjectMapper().readValue(json, clazz);
        } catch (Exception e) {
            return null;
        }
    }
}