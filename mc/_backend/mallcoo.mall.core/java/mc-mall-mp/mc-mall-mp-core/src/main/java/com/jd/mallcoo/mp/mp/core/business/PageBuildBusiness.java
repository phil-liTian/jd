package com.jd.mallcoo.mp.mp.core.business;

import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.AppTempleteRepo;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.AppTemplete;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.Attribute;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Block;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Variable;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.ImgConstraint;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Content;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.RowDraft;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.pojo.entity.picks.TempleteActivity;
import com.jd.mallcoo.mp.pojo.entity.picks.ItemActivityInfo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

@Service
public class PageBuildBusiness {

    @Autowired
    private TemplateHelper templateHelper;

    @Autowired
    private RowHelper rowHelper;

    @Autowired
    private PhotoHelper photoHelper;

    @Autowired
    private AppTempleteRepo appTempleteRepo;

    @Autowired
    private SysfuncBusiness sysfuncBusiness;

    public AppTemplete addNewTemplate() {
        return templateHelper.addNewTemplate();
    }

    public AppTemplete addNewTemplate(Long ID, String name, String templateID, String photo,
                                      String htmlCode, String tmplClass, List<Integer> tmplTypeList,
                                      int blockCount, int type, List<ImgConstraint> imgCons,
                                      int dyBlockCount, int dyType, Integer dyBlockType,
                                      List<Integer> exTypes) {
        return templateHelper.addNewTemplate(ID, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, dyBlockCount, dyType, dyBlockType, exTypes);
    }

    public AppTemplete updateTemplate(Long ID, String name, List<Integer> tmplTypeList,
                                      int blockCount, int type, List<ImgConstraint> imgCons) {
        return templateHelper.updateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);
    }

    public AppTemplete updateTemplateEx(Long ID, String name, List<Integer> tmplTypeList,
                                        int imgBlockCount, int richTextBlockCount, List<ImgConstraint> imgCons) {
        return templateHelper.updateTemplateEx(ID, name, tmplTypeList, imgBlockCount, richTextBlockCount, imgCons);
    }

    public void copyTemplateFromOld() {
        templateHelper.copyTemplateFromOld();
    }

    public AppTemplete updateImgConstraints(Long ID, List<ImgConstraint> imgCons) {
        return templateHelper.updateImgConstraints(ID, imgCons);
    }

    public AppTemplete updateTemplateRowAttr(Long ID) {
        return templateHelper.updateTemplateRowAttr(ID);
    }

    public void updateTemplateRowAttrAll() {
        templateHelper.updateTemplateRowAttrAll();
    }

    public Row getRow(Long ID) {
        return rowHelper.getRow(ID);
    }

    public void updateRow(RowDraft model, List<SysfunctionRes> sysResList, Long userID, String userName, int isPublish) {
        rowHelper.updateRow(model, sysResList, userID, userName, isPublish);
    }

    public void updateRowList(List<RowDraft> rowList, List<SysfunctionRes> rowResList, Long userID, String userName, int isPublish) {
        rowHelper.updateRowList(rowList, rowResList, userID, userName, isPublish);
    }

    public List<Row> publishRowList(List<RowDraft> rowDraftList, List<String> rowHtmlCodeList,
                                    Integer pageType, Integer platForm, Long mallID,
                                    Long userID, String userName, String remark, boolean needLog) {
        return rowHelper.publishRowList(rowDraftList, rowHtmlCodeList, pageType, platForm, mallID, userID, userName, remark, needLog);
    }

    public Row publishRow(RowDraft model, Row originRow, String htmlCode, Long userID, String userName, String remark, boolean needLog) {
        return rowHelper.publishRow(model, originRow, htmlCode, userID, userName, remark, needLog);
    }

    public void publishRowHtml(Row model, String htmlCode, Long userID, String userName) {
        rowHelper.publishRowHtml(model, htmlCode, userID, userName);
    }

    public void addNewTemplateQuick() {
        templateHelper.addNewTemplateQuick();
    }

    public void updateTemplateQuick() {
        templateHelper.updateTemplateQuick();
    }

    public void updateTemplateData() {
        templateHelper.updateTemplateData();
    }

    public int getPhotoDisplayWidth(AppTemplete template, int blockIndex, int[] displayHeight) {
        return photoHelper.getPhotoDisplayWidth(template, blockIndex, displayHeight);
    }

    public List<RowDraft> getRows(Long mallID, TempleteActivity tmplAct, Long userID, String userName) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(0L));
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        List<AppTemplete> tmplList = appTempleteRepo.getList(query);

        List<RowDraft> rows = new ArrayList<>();
        RowDraft row1 = getTitleRow(mallID, tmplAct, tmplList, userID, userName);
        RowDraft row2 = getContentRow(mallID, tmplAct, tmplList, userID, userName);
        if (row1 != null) {
            rows.add(row1);
        }
        if (row2 != null) {
            rows.add(row2);
        }

        if (!rows.isEmpty()) {
            if (rows.get(0).getAttributes() == null) {
                rows.get(0).setAttributes(new ArrayList<>());
            }
            rows.get(0).getAttributes().add(createAttribute("margin-top", "10px"));
        }

        return rows;
    }

    private RowDraft getTitleRow(Long mallID, TempleteActivity tmplAct, List<AppTemplete> tmplList, Long userID, String userName) {
        RowDraft row = new RowDraft();
        row.setBlocks(new ArrayList<>());
        row.setMallID(mallID);
        row.setTempleteActivityID(tmplAct.getId());
        row.setTemplateID(122L);
        row.setTmplClass("temp_title1");

        AppTemplete template = null;
        for (AppTemplete t : tmplList) {
            if (t.getId().equals(row.getTemplateID())) {
                template = t;
                break;
            }
        }

        if (tmplAct.getIsDisplayTitle() != null && tmplAct.getIsDisplayTitle()) {
            Block block = getTitleBlock(mallID, tmplAct, template, userID, userName);
            if (block != null) {
                row.getBlocks().add(block);
            }
            Block moreBlock = getMoreBlock(mallID, tmplAct, template, userID, userName);
            if (moreBlock != null) {
                row.getBlocks().add(moreBlock);
            }
        }

        if (row.getBlocks().isEmpty()) {
            return null;
        }

        return row;
    }

    private Block getTitleBlock(Long mallID, TempleteActivity tmplAct, AppTemplete template, Long userID, String userName) {
        Block block = new Block();
        block.setContents(new ArrayList<>());
        block.setBlockType(1);

        Content content = new Content();
        block.getContents().add(content);

        content.setTitle(tmplAct.getName());
        content.setPhoto(tmplAct.getIcon());
        content.setWidth(tmplAct.getWidth());
        content.setHeight(tmplAct.getHeight());

        int[] displayHeight = new int[1];
        content.setDisplayWidth(getPhotoDisplayWidth(template, 0, displayHeight));
        content.setDisplayHeight(displayHeight[0]);

        String color = tmplAct.getFontColor();
        block.setVariables(getVars(2));
        if (block.getVariables().size() > 1 && block.getVariables().get(1).getAttributes() != null) {
            block.getVariables().get(1).getAttributes().add(createAttribute("color", color != null ? color : ""));
            block.getVariables().get(1).getAttributes().add(createAttribute("font-size", ""));
        }

        return block;
    }

    private List<Variable> getVars(int type) {
        List<Variable> attrs = new ArrayList<>();
        if (type == 1) {
            attrs.add(PageBuildSetter.createVariable(4, new ArrayList<>()));
            attrs.add(PageBuildSetter.createVariable(5, null));
            attrs.add(PageBuildSetter.createVariable(1, new ArrayList<>()));
        } else if (type == 2) {
            attrs.add(PageBuildSetter.createVariable(4, new ArrayList<>()));
            attrs.add(PageBuildSetter.createVariable(1, new ArrayList<>()));
        }
        return attrs;
    }

    private Block getMoreBlock(Long mallID, TempleteActivity tmplAct, AppTemplete template, Long userID, String userName) {
        Block block = new Block();
        block.setContents(new ArrayList<>());
        block.setBlockType(1);

        Content content = new Content();
        block.getContents().add(content);

        content.setTitle(tmplAct.getNameMore());
        content.setPhoto(tmplAct.getIconMore());
        content.setWidth(tmplAct.getWidth());
        content.setHeight(tmplAct.getHeight());

        int[] displayHeight = new int[1];
        content.setDisplayWidth(getPhotoDisplayWidth(template, 1, displayHeight));
        content.setDisplayHeight(displayHeight[0]);

        block.setVariables(getVars(1));
        if (block.getVariables().size() > 2 && block.getVariables().get(2).getAttributes() != null) {
            block.getVariables().get(2).getAttributes().add(createAttribute("color", ""));
            block.getVariables().get(2).getAttributes().add(createAttribute("font-size", ""));
        }

        SysfunctionRes sysRes = sysfuncBusiness.getNewSysfunctionRes(mallID, tmplAct);
        if (sysRes != null) {
            sysfuncBusiness.updateSysfunctionRes(sysRes, userID, userName);
            content.setSysfunctionResID(sysRes.getId());
            content.setResDesc(sysRes.getResDesc());
        }

        return block;
    }

    private RowDraft getContentRow(Long mallID, TempleteActivity tmplAct, List<AppTemplete> tmplList, Long userID, String userName) {
        RowDraft row = new RowDraft();
        row.setBlocks(new ArrayList<>());
        row.setAttributes(new ArrayList<>());

        row.setMallID(mallID);
        row.setTempleteActivityID(tmplAct.getId());

        String[] tmplClass = new String[1];
        String[] marginBetween = new String[1];
        row.setTemplateID(getRowTemplateID(tmplAct.getTempleteID(), tmplClass, marginBetween));
        row.setTmplClass(tmplClass[0]);

        if (marginBetween[0] != null && !marginBetween[0].isEmpty()) {
            row.getAttributes().add(createAttribute("margin-between", marginBetween[0]));
        }

        AppTemplete template = null;
        for (AppTemplete t : tmplList) {
            if (t.getId().equals(row.getTemplateID())) {
                template = t;
                break;
            }
        }

        int blockIndex = 0;

        if ("temp9".equals(tmplClass[0]) && tmplAct.getActivityInfoList() != null && tmplAct.getActivityInfoList().size() == 4) {
            doWithRowTemp9(mallID, template, tmplClass[0], row, tmplAct.getActivityInfoList(), userID, userName);
        } else if (tmplAct.getActivityInfoList() != null) {
            for (ItemActivityInfo item : tmplAct.getActivityInfoList()) {
                Block block = getBlock(mallID, item, template, blockIndex, userID, userName);
                blockIndex++;
                if (block == null) {
                    continue;
                }
                row.getBlocks().add(block);
            }
        }

        return row;
    }

    private void doWithRowTemp9(Long mallID, AppTemplete template, String tmplClass, RowDraft row, List<ItemActivityInfo> actInfoList, Long userID, String userName) {
        Map<Integer, Integer> block2ActIndexs = new HashMap<>();
        block2ActIndexs.put(0, 1);
        block2ActIndexs.put(1, 0);
        block2ActIndexs.put(2, 2);
        block2ActIndexs.put(3, 3);

        for (int blockIndex = 0; blockIndex < actInfoList.size(); blockIndex++) {
            int actIndex = block2ActIndexs.get(blockIndex);
            ItemActivityInfo item = actInfoList.get(actIndex);
            Block block = getBlock(mallID, item, template, blockIndex, userID, userName);
            if (block == null) {
                continue;
            }
            row.getBlocks().add(block);
        }
    }

    private Block getBlock(Long mallID, ItemActivityInfo actInfo, AppTemplete template, int blockIndex, Long userID, String userName) {
        Block block = new Block();
        block.setContents(new ArrayList<>());
        block.setBlockType(0);

        Content content = new Content();
        block.getContents().add(content);

        boolean hasWh = false;
        if (template != null) {
            switch (template.getId().intValue()) {
                case 103:
                    if (blockIndex == 0) {
                        content.setWidth(375);
                        content.setHeight(440);
                    } else if (blockIndex >= 3) {
                        content.setTitle(actInfo.getActivityName());
                        content.setWidth(90);
                        content.setHeight(90);
                    }
                    hasWh = true;
                    break;

                case 108:
                    content.setTitle(actInfo.getActivityName());
                    content.setSubTitle(actInfo.getContent());
                    break;

                case 114:
                    content.setTitle(actInfo.getActivityName());
                    content.setSubTitle(actInfo.getContent());
                    content.setRemark(actInfo.getRemark());
                    break;

                default:
                    break;
            }
        }

        content.setPhoto(actInfo.getPhoto());
        if (!hasWh) {
            content.setWidth(actInfo.getWidth());
            content.setHeight(actInfo.getHeight());
        }

        int[] displayHeight = new int[1];
        content.setDisplayWidth(getPhotoDisplayWidth(template, blockIndex, displayHeight));
        content.setDisplayHeight(displayHeight[0]);

        SysfunctionRes sysRes = sysfuncBusiness.getNewSysfunctionRes(mallID, actInfo);
        if (sysRes != null) {
            sysfuncBusiness.updateSysfunctionRes(sysRes, userID, userName);
            content.setSysfunctionResID(sysRes.getId());
            content.setResDesc(sysRes.getResDesc());
        }

        return block;
    }

    private Long getRowTemplateID(Long orginTemplateID, String[] tmplClass, String[] marginBetween) {
        long templateID = -1;
        String mgThin = "1px";
        String mgThick = "10px";

        tmplClass[0] = "temp" + orginTemplateID;
        marginBetween[0] = "";

        if (orginTemplateID == null) {
            return templateID;
        }

        switch (orginTemplateID.intValue()) {
            case 1:
                templateID = 101;
                marginBetween[0] = mgThick;
                break;
            case 7:
                templateID = 107;
                break;
            case 2:
                templateID = 102;
                marginBetween[0] = mgThick;
                break;
            case 3:
                templateID = 103;
                marginBetween[0] = mgThick;
                break;
            case 5:
                templateID = 105;
                marginBetween[0] = mgThick;
                break;
            case 6:
                templateID = 106;
                marginBetween[0] = mgThick;
                break;
            case 8:
                templateID = 108;
                break;
            case 9:
                templateID = 109;
                marginBetween[0] = mgThick;
                break;
            case 12:
                templateID = 101;
                marginBetween[0] = mgThin;
                tmplClass[0] = "temp1";
                break;
            case 13:
                templateID = 111;
                marginBetween[0] = mgThin;
                break;
            case 14:
                templateID = 112;
                marginBetween[0] = mgThin;
                break;
            case 22:
                templateID = 114;
                break;
            default:
                tmplClass[0] = null;
                break;
        }

        return templateID;
    }

    private Attribute createAttribute(String name, String value) {
        Attribute attr = new Attribute();
        attr.setName(name);
        attr.setValue(value);
        return attr;
    }

    public static class PageBuildSetter {

        public static Block getBlock(int type) {
            Block model = new Block();
            model.setVariables(new ArrayList<>());

            if (type == 1 || type == 2 || type == 3 || type == 4 || type == 12) {
                Variable var2 = getAttr(4);
                model.getVariables().add(var2);
            }

            if (type > 0) {
                Variable var1 = getAttr(5);
                model.getVariables().add(var1);
            }

            if (type >= 2 && type <= 4) {
                Variable var3 = getAttr(1);
                Variable var4 = getAttr(2);
                model.getVariables().add(var3);
                model.getVariables().add(var4);
            }

            if (type == 3 && type <= 4) {
                Variable var5 = getAttr(3);
                model.getVariables().add(var5);
            }

            if (type == 4) {
                Variable var6 = getAttr(11);
                model.getVariables().add(var6);
            }

            if (type == 5) {
                Variable var = getAttr(1);
                model.getVariables().add(var);
            }

            if (type == 12) {
                model.getVariables().add(getAttr(12));
            }

            return model;
        }

        private static Variable getAttr(Integer varType) {
            Variable model = new Variable();
            model.setAttributes(new ArrayList<>());
            model.setVarType(varType);
            switch (varType) {
                case 1:
                case 2:
                case 3:
                case 11:
                    model.getAttributes().add(createAttr("font-size", ""));
                    model.getAttributes().add(createAttr("color", ""));
                    model.getAttributes().add(createAttr("text-align", ""));
                    break;
                default:
                    break;
            }

            return model;
        }

        public static List<Attribute> getRowAttrs(boolean hasMarginBetween) {
            List<Attribute> attrs = new ArrayList<>();
            Attribute attr1 = new Attribute();
            attr1.setName("margin-top");
            attr1.setValue("1px");
            attrs.add(attr1);

            if (hasMarginBetween) {
                Attribute attr3 = new Attribute();
                attr3.setName("margin-between");
                attr3.setValue("");
                attrs.add(attr3);
            }
            return attrs;
        }

        public static void setImgConstraints(List<Block> blocks, List<ImgConstraint> imgCons) {
            if (blocks == null || imgCons == null) {
                return;
            }
            int i = 0;
            for (Block block : blocks) {
                if (block != null && block.getVariables() != null) {
                    for (Variable variable : block.getVariables()) {
                        if (variable.getVarType() != null && variable.getVarType() == 4 && i < imgCons.size()) {
                            variable.setImgConstraint(imgCons.get(i));
                            break;
                        }
                    }
                }
                i++;
            }
        }

        public static Variable createVariable(Integer varType, List<Attribute> attributes) {
            Variable variable = new Variable();
            variable.setVarType(varType);
            variable.setAttributes(attributes);
            return variable;
        }

        private static Attribute createAttr(String name, String value) {
            Attribute attr = new Attribute();
            attr.setName(name);
            attr.setValue(value);
            return attr;
        }
    }
}