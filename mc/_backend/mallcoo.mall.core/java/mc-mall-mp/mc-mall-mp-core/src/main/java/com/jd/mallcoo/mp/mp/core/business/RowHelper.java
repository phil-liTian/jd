package com.jd.mallcoo.mp.mp.core.business;

import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.RowDraftRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.RowHtmlRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.RowRepo;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Block;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Content;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.RowDraft;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.RowHtml;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;

@Component
public class RowHelper {

    @Autowired
    private RowRepo rowRepo;

    @Autowired
    private RowDraftRepo rowDraftRepo;

    @Autowired
    private RowHtmlRepo rowHtmlRepo;

    @Autowired
    private SysfuncBusiness sysfuncBusiness;

    public Row getRow(Long ID) {
        return rowRepo.findById(ID);
    }

    public void updateRow(RowDraft model, List<SysfunctionRes> sysResList, Long userID, String userName, int isPublish) {
        if (model.getBlocks() != null && sysResList != null) {
            List<ISysfunctionRes> itemList = new ArrayList<>();
            for (Block block : model.getBlocks()) {
                if (block.getContents() == null) {
                    continue;
                }

                for (Content content : block.getContents()) {
                    itemList.add(new ISysfunctionResAdapter(content));
                }
            }
            sysfuncBusiness.dealRes(model.getMallID(), itemList, sysResList, userID, userName);
        }

        if (model.getId() != null && model.getId() > 0) {
            Query query = new Query();
            query.addCriteria(Criteria.where("_id").is(model.getId()));
            query.addCriteria(Criteria.where("MallID").is(model.getMallID()));
            RowDraft orginModel = rowDraftRepo.get(query);
            if (orginModel == null) {
                return;
            }

            orginModel.setTemplateID(model.getTemplateID());
            orginModel.setIsTextFloat(model.getIsTextFloat());
            orginModel.setAttributes(model.getAttributes());
            orginModel.setBlocks(model.getBlocks());
            orginModel.setPublishState(isPublish);
            orginModel.setAlignType(model.getAlignType());

            rowDraftRepo.update(orginModel.getId(),orginModel);
            model.setPublishState(orginModel.getPublishState());
        } else {
            model.setPublishState(isPublish);

            rowDraftRepo.insert(model);
        }
    }

    public void updateRowList(List<RowDraft> rowList, List<SysfunctionRes> rowResList, Long userID, String userName, int isPublish) {
        for (RowDraft row : rowList) {
            updateRow(row, rowResList, userID, userName, isPublish);
            int tRowResCount = 0;
            for (Block block : row.getBlocks()) {
                tRowResCount += block != null && block.getContents() != null ? block.getContents().size() : 0;
            }
            if (tRowResCount > 0 && rowResList != null) {
                rowResList.subList(0, tRowResCount).clear();
            }
        }
    }

    public List<Row> publishRowList(List<RowDraft> rowDraftList, List<String> rowHtmlCodeList,
                                    Integer pageType, Integer platForm, Long mallID,
                                    Long userID, String userName, String remark, boolean needLog) {
        List<Row> pubRowList = new ArrayList<>();
        if (rowDraftList == null || rowHtmlCodeList == null || rowDraftList.isEmpty()) {
            return pubRowList;
        }

        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        query.addCriteria(Criteria.where("PageType").is(pageType));
        query.addCriteria(Criteria.where("PlatForm").is(platForm));
        List<Row> originRowList = rowRepo.getList(query);
        
        int rowIndex = 0;
        for (RowDraft rowDraft : rowDraftList) {
            Row originRow = rowIndex < originRowList.size() ? originRowList.get(rowIndex) : new Row();
            String rowHtmlCode = rowHtmlCodeList != null && rowIndex < rowHtmlCodeList.size() ? rowHtmlCodeList.get(rowIndex) : "";
            Row pubRow = publishRow(rowDraft, originRow, rowHtmlCode, userID, userName, remark, needLog);
            pubRowList.add(pubRow);
            rowIndex++;
        }

        return pubRowList;
    }

    public Row publishRow(RowDraft model, Row originRow, String htmlCode, Long userID, String userName, String remark, boolean needLog) {
        Row pubModel = null;
        if (originRow.getId() == null || originRow.getId() == 0) {
            pubModel = convertRowDraftToRow(model);
            pubModel.setId(null);
            pubModel.setPublishState(1);
            copySysRes(pubModel, null, userID, userName);
            rowRepo.insert(pubModel, userID, userName);
        } else {
            Long orginID = originRow.getId();
            List<Long> orginResIDList = new ArrayList<>();
            if (originRow.getBlocks() != null) {
                for (Block block : originRow.getBlocks()) {
                    if (block == null || block.getContents() == null) {
                        continue;
                    }
                    for (Content content : block.getContents()) {
                        orginResIDList.add(content.getSysfunctionResID());
                    }
                }
            }
            pubModel = convertRowDraftToRow(model);
            pubModel.setId(orginID);
            pubModel.setPublishState(1);
            copySysRes(pubModel, orginResIDList, userID, userName);

            rowRepo.update(pubModel.getId(),pubModel);
        }

        publishRowHtml(pubModel, htmlCode, userID, userName);

        return pubModel;
    }

    public void publishRowHtml(Row model, String htmlCode, Long userID, String userName) {
        Query query = new Query();
        query.addCriteria(Criteria.where("rowID").is(model.getId()));
        RowHtml rowHtml = rowHtmlRepo.get(query);

        if (rowHtml == null) {
            rowHtml = new RowHtml();
        }

        rowHtml.setPlatForm(model.getPlatForm());
        rowHtml.setMallID(model.getMallID());
        rowHtml.setRowId(model.getId());
        rowHtml.setPageAsse(model.getPageAsse());
        rowHtml.setHtmlCode(htmlCode);

        if (rowHtml.getId() == null || rowHtml.getId() <= 0) {
            rowHtmlRepo.insert(rowHtml);
        } else {
            rowHtmlRepo.update(rowHtml.getId(),rowHtml);
        }
    }

    public boolean copySysRes(Row model, List<Long> orgResIDList, Long userID, String userName) {
        if (model.getBlocks() == null) {
            return false;
        }

        List<ISysfunctionRes> itemList = new ArrayList<>();
        for (Block block : model.getBlocks()) {
            if (block.getContents() == null) {
                continue;
            }
            for (Content content : block.getContents()) {
                itemList.add(new ISysfunctionResAdapter(content));
            }
        }
        sysfuncBusiness.copyRes(itemList, orgResIDList, userID, userName);
        return false;
    }

    public Row convertRowDraftToRow(RowDraft draft) {
        Row row = new Row();
        row.setId(draft.getId());
        row.setMallID(draft.getMallID());
        row.setTemplateID(draft.getTemplateID());
        row.setTmplClass(draft.getTmplClass());
        row.setAttributes(draft.getAttributes());
        row.setBlocks(draft.getBlocks());
        row.setPublishState(draft.getPublishState());
        row.setTempleteActivityID(draft.getTempleteActivityID());
        row.setIsTextFloat(draft.getIsTextFloat());
        row.setAlignType(draft.getAlignType());
        row.setPageAsse(draft.getPageAsse());
        row.setPageAsseID(draft.getPageAsseID());
        row.setPlatForm(draft.getPlatForm());
        row.setPageType(draft.getPageType());
        row.setBgPhoto(draft.getBgPhoto());
        row.setBgColor(draft.getBgColor());
        row.setFontColor(draft.getFontColor());
        row.setMarginTop(draft.getMarginTop());
        row.setMarginLeft(draft.getMarginLeft());
        row.setMarginRight(draft.getMarginRight());
        return row;
    }

    private static class ISysfunctionResAdapter implements ISysfunctionRes {
        private final Content content;

        public ISysfunctionResAdapter(Content content) {
            this.content = content;
        }

        @Override
        public Long getSysfunctionResID() {
            return content.getSysfunctionResID();
        }

        @Override
        public void setSysfunctionResID(Long sysfunctionResID) {
            content.setSysfunctionResID(sysfunctionResID);
        }

        @Override
        public String getResDesc() {
            return content.getResDesc();
        }

        @Override
        public void setResDesc(String resDesc) {
            content.setResDesc(resDesc);
        }

        @Override
        public String getUrl() {
            return content.getUrl();
        }

        @Override
        public void setUrl(String s) {
            content.setUrl(s);
        }

        @Override
        public Integer getTarOption() {
            return content.getTarOption();
        }

        @Override
        public void setTarOption(Integer o) {
            content.setTarOption(o);
        }
    }
}