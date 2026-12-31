package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;
import com.jd.mallcoo.mp.common.utils.JsonUtil;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Block;

import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

/**
 * 行/长图组件 handler - 对应 .NET VPageItem(Row/LongGraph)
 */
public class VRow extends VPageItem {

    public VRow(IPageItem pageItem) {
        super(pageItem);
    }

    @Override
    public void convertPubModel() {
        try {
            String json = JsonUtil.obj2String(pageItem);
            pageItem = JsonUtil.string2Obj(json, Row.class);
        } catch (Exception ignored) {
        }
    }

    @Override
    public IPageItem setData(IPageItem orgPageItem) {
        Row origin = (Row) orgPageItem;
        Row model = (Row) pageItem;

        origin.setTemplateID(model.getTemplateID());
        origin.setTmplClass(model.getTmplClass());
        origin.setIsTextFloat(model.getIsTextFloat());
        origin.setAttributes(model.getAttributes());
        origin.setBlocks(model.getBlocks());
        origin.setAlignType(model.getAlignType());
        origin.setPublishState(model.getPublishState());
        origin.setTempHeight(model.getTempHeight());
        return origin;
    }

    @Override
    public List<ISysfunctionRes> getResList() {
        Row model = (Row) pageItem;
        List<ISysfunctionRes> resList = new ArrayList<>();
        if (model.getBlocks() == null) {
            return resList;
        }
        for (Block block : model.getBlocks()) {
            if (block.getContents() == null) {
                continue;
            }
            List<ISysfunctionRes> validRes = block.getContents().stream()
                    // 1. 过滤null
                    .filter(Objects::nonNull)
                    // 2. 只保留实现ISysfunctionRes接口的实体
                    .filter(t -> t instanceof ISysfunctionRes)
                    // 3. 安全强转
                    .map(t -> (ISysfunctionRes) t)
                    .collect(Collectors.toList());
            resList.addAll(validRes);
        }
        return resList;
    }

    @Override
    public List<Long> getOrgResIDList(IPageItem orgPageItem) {
        Row model = (Row) orgPageItem;
        if (model == null) return null;
        List<Long> ids = new ArrayList<>();
        if (model.getBlocks() == null) return ids;
        for (Block block : model.getBlocks()) {
            if (block == null || block.getContents() == null) continue;
            block.getContents().forEach(c -> ids.add(c.getSysfunctionResID()));
        }
        return ids;
    }
}
