package com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Block;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Content;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VPageItem;
import lombok.extern.slf4j.Slf4j;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 行视图模型
 * TODO: 需要实现完整的业务逻辑
 */
@Slf4j
public class VRow extends VPageItem {

    public VRow(IPageItem pageItem, List<SysfunctionRes> sysResList, Object repo, 
            long mallID, long userID, String userName, boolean isPubModel) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel);
    }

    @Override
    protected void convertPubModel() {
        // TODO: 实现转换发布模型逻辑
        // pageItem = JsonUtil.parseObject(JsonUtil.toJsonString(pageItem), Row.class);
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        Row orginModel = (Row) orgPageItem;
        Row model = (Row) pageItem;

        orginModel.setTemplateID(model.getTemplateID());
        orginModel.setTmplClass(model.getTmplClass());
        orginModel.setIsTextFloat(model.getIsTextFloat());
        orginModel.setAttributes(model.getAttributes());
        orginModel.setBlocks(model.getBlocks());
        orginModel.setAlignType(model.getAlignType());
        orginModel.setPublishState(model.getPublishState());

        return orginModel;
    }

    @Override
    protected List<ISysfunctionRes> getResList() {
        Row model = (Row) pageItem;

        List<ISysfunctionRes> iResList = new ArrayList<>();
        for (Block block : model.getBlocks()) {
            List<Content> contents = block.getContents();
            if (contents == null) {
                continue;
            }

            iResList.addAll(contents.stream()
                    .map(t -> (ISysfunctionRes) t)
                    .collect(Collectors.toList()));
        }
        return iResList;
    }

    @Override
    protected List<Long> getOrgResIDList(IPageItem orgPageItem) {
        Row model = (Row) orgPageItem;
        if (model == null) {
            return null;
        }

        List<Long> orginResIDList = new ArrayList<>();
        if (model.getBlocks() != null) {
            for (Block block : model.getBlocks()) {
                if (block == null) {
                    continue;
                }
                List<Content> contents = block.getContents();
                if (contents == null) {
                    continue;
                }
                orginResIDList.addAll(contents.stream()
                        .map(t -> ((ISysfunctionRes) t).getSysfunctionResID())
                        .collect(Collectors.toList()));
            }
        }
        return orginResIDList;
    }
}
