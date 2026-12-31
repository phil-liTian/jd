package com.jd.mallcoo.mp.mp.core.business;

import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.AppTempleteRepo;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.AppTemplete;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.Attribute;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Block;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.ImgConstraint;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;

@Component
public class TemplateHelper {

    @Autowired
    private AppTempleteRepo appTempleteRepo;

    public AppTemplete addNewTemplate() {
        Row row = new Row();
        row.setAttributes(new ArrayList<>());
        row.getAttributes().add(createAttribute("margin-top", "1"));
        row.getAttributes().add(createAttribute("margin-left", ""));
        row.getAttributes().add(createAttribute("margin-between", "10"));

        row.setBlocks(new ArrayList<>());
        Block block1 = new Block();
        block1.setVariables(new ArrayList<>());
        block1.getVariables().add(PageBuildBusiness.PageBuildSetter.createVariable(4, new ArrayList<>()));
        block1.getVariables().add(PageBuildBusiness.PageBuildSetter.createVariable(5, null));
        List<Attribute> titleAttrs = new ArrayList<>();
        titleAttrs.add(createAttribute("font-size", "14px"));
        titleAttrs.add(createAttribute("color", "#FFF"));
        titleAttrs.add(createAttribute("text-align", ""));
        block1.getVariables().add(PageBuildBusiness.PageBuildSetter.createVariable(1, titleAttrs));
        block1.getVariables().add(PageBuildBusiness.PageBuildSetter.createVariable(2, null));
        block1.getVariables().add(PageBuildBusiness.PageBuildSetter.createVariable(3, null));
        block1.getVariables().add(PageBuildBusiness.PageBuildSetter.createVariable(11, null));
        block1.getVariables().add(PageBuildBusiness.PageBuildSetter.createVariable(12, null));
        row.getBlocks().add(block1);

        AppTemplete template = new AppTemplete();
        template.setMallID(0L);
        template.setRowConfig(row);
        template.setTemplateID("AppTemplete_Index_Product");
        template.setPhoto("sp_mall/e3/f2/1d/eb-d641-4c18-85c3-39f1cd31eeb0.jpg");
        template.setHtmlCode("");
        appTempleteRepo.insert(template);
        return template;
    }

    public AppTemplete addNewTemplate(Long ID, String name, String templateID, String photo,
                                      String htmlCode, String tmplClass, List<Integer> tmplTypeList,
                                      int blockCount, int type, List<ImgConstraint> imgCons,
                                      int dyBlockCount, int dyType, Integer dyBlockType,
                                      List<Integer> exTypes) {
        AppTemplete template = null;
        if (ID != null && ID > 0) {
            template = appTempleteRepo.findById(ID);
            if (template == null) {
                return template;
            }
        } else {
            template = new AppTemplete();
        }

        template.setName(name);
        template.setTemplateID(templateID);
        template.setPhoto(photo);
        template.setHtmlCode(htmlCode);
        template.setTmplClass(tmplClass);
        template.setTypeList(tmplTypeList);

        Row rowConfig = new Row();
        rowConfig.setBlocks(new ArrayList<>());

        for (int i = 0; i < blockCount; i++) {
            Block block = PageBuildBusiness.PageBuildSetter.getBlock(type);
            rowConfig.getBlocks().add(block);
        }

        for (int i = 0; i < dyBlockCount; i++) {
            Block block = PageBuildBusiness.PageBuildSetter.getBlock(dyType);
            block.setBlockType(dyBlockType);
            rowConfig.getBlocks().add(block);
        }

        if (exTypes != null) {
            for (Integer exType : exTypes) {
                Block block = PageBuildBusiness.PageBuildSetter.getBlock(exType);
                rowConfig.getBlocks().add(block);
            }
        }

        boolean hasMarginBetween = blockCount > 1;
        rowConfig.setAttributes(PageBuildBusiness.PageBuildSetter.getRowAttrs(hasMarginBetween));

        PageBuildBusiness.PageBuildSetter.setImgConstraints(rowConfig.getBlocks(), imgCons);

        template.setRowConfig(rowConfig);
        appTempleteRepo.insert(template);
        return template;
    }

    public AppTemplete updateTemplate(Long ID, String name, List<Integer> tmplTypeList,
                                      int blockCount, int type, List<ImgConstraint> imgCons) {
        AppTemplete template = appTempleteRepo.findById(ID);
        if (template == null) {
            return template;
        }
        template.setName(name);
        template.setTypeList(tmplTypeList);

        Row rowConfig = new Row();
        rowConfig.setBlocks(new ArrayList<>());
        for (int i = 0; i < blockCount; i++) {
            Block block = PageBuildBusiness.PageBuildSetter.getBlock(type);
            rowConfig.getBlocks().add(block);
        }
        boolean hasMarginBetween = blockCount > 1;
        rowConfig.setAttributes(PageBuildBusiness.PageBuildSetter.getRowAttrs(hasMarginBetween));

        PageBuildBusiness.PageBuildSetter.setImgConstraints(rowConfig.getBlocks(), imgCons);

        template.setRowConfig(rowConfig);
        appTempleteRepo.update(template.getId(),template);
        return template;
    }

    public AppTemplete updateTemplateEx(Long ID, String name, List<Integer> tmplTypeList,
                                        int imgBlockCount, int richTextBlockCount, List<ImgConstraint> imgCons) {
        AppTemplete template = appTempleteRepo.findById(ID);
        if (template == null) {
            return template;
        }
        template.setName(name);
        template.setTypeList(tmplTypeList);

        Row rowConfig = new Row();
        rowConfig.setBlocks(new ArrayList<>());
        for (int i = 0; i < imgBlockCount; i++) {
            Block block = PageBuildBusiness.PageBuildSetter.getBlock(1);
            rowConfig.getBlocks().add(block);
        }
        for (int i = 0; i < richTextBlockCount; i++) {
            Block block = PageBuildBusiness.PageBuildSetter.getBlock(2);
            rowConfig.getBlocks().add(block);
        }

        PageBuildBusiness.PageBuildSetter.setImgConstraints(rowConfig.getBlocks(), imgCons);

        template.setRowConfig(rowConfig);
        appTempleteRepo.update(template.getId(),template);
        return template;
    }

    public void copyTemplateFromOld() {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(45L));
        query.addCriteria(Criteria.where("_id").gt(2L));
        query.with(Sort.by(Sort.Direction.ASC, "_id"));
        List<AppTemplete> list = appTempleteRepo.getList(query);

        for (AppTemplete item : list) {
            copyTemplateFromOld(item);
        }
    }

    private void copyTemplateFromOld(AppTemplete oldModel) {
        AppTemplete model = new AppTemplete();
        model.setMallID(0L);
        model.setName(oldModel.getName());
        model.setHtmlCode("");
        model.setPhoto(oldModel.getPhoto());
        model.setTemplateID(oldModel.getTemplateID());
        model.setTmplClass("temp" + oldModel.getId());
        appTempleteRepo.insert(model);
    }

    public AppTemplete updateImgConstraints(Long ID, List<ImgConstraint> imgCons) {
        AppTemplete template = appTempleteRepo.findById(ID);
        if (template == null || template.getRowConfig() == null || template.getRowConfig().getBlocks() == null) {
            return template;
        }

        PageBuildBusiness.PageBuildSetter.setImgConstraints(template.getRowConfig().getBlocks(), imgCons);

        appTempleteRepo.update(template.getId(),template);

        return template;
    }

    public AppTemplete updateTemplateRowAttr(Long ID) {
        AppTemplete template = appTempleteRepo.findById(ID);
        if (template == null) {
            return template;
        }
        boolean hasMarginBetween = template.getRowConfig().getBlocks().size() > 1;
        template.getRowConfig().setAttributes(PageBuildBusiness.PageBuildSetter.getRowAttrs(hasMarginBetween));

        appTempleteRepo.update(template.getId(),template);
        return template;
    }

    public void updateTemplateRowAttrAll() {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(0L));
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        List<AppTemplete> list = appTempleteRepo.getList(query);

        for (AppTemplete item : list) {
            updateTemplateRowAttr(item.getId());
        }
    }

    public void addNewTemplateQuick() {
        String name = "双图文模板";
        String templateID = "AppTemplete_Index_jfsc";
        String tmplClass = "temp20";
        String photo = "mc/0e/ae/95/8a-d38f-48c8-9e14-87f357fc9dcc.jpg";
        String htmlCode = "";
        List<Integer> tmplTypeList = new ArrayList<>();
        tmplTypeList.add(2);
        int blockCount = 2;
        int type = 2;

        ImgConstraint imgCon1 = new ImgConstraint();
        imgCon1.setWhType(2);
        imgCon1.setWidth(375);
        imgCon1.setSugWidth(375);
        imgCon1.setSugHeight(230);
        imgCon1.setDisplayWidth(375);
        imgCon1.setDisplayHeight(230);
        imgCon1.setSize(4.0);

        List<ImgConstraint> imgCons = new ArrayList<>();
        imgCons.add(imgCon1);
        imgCons.add(imgCon1);
        addNewTemplate(0L, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, 0, 0, null, null);

        name = "四图模板1";
        templateID = "AppTemplete_Index_Buy";
        tmplClass = "temp16";
        photo = "mc/e5/fc/e3/9e-68dd-4ce3-aa68-ccda04ed1a6a.png";
        htmlCode = "";
        blockCount = 4;
        type = 1;
        tmplTypeList.clear();
        tmplTypeList.add(1);
        tmplTypeList.add(4);

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(2);
        imgCon1.setWidth(188);
        imgCon1.setSugWidth(188);
        imgCon1.setSugHeight(230);
        imgCon1.setDisplayWidth(188);
        imgCon1.setDisplayHeight(230);
        imgCon1.setSize(4.0);

        imgCons.clear();
        imgCons.add(imgCon1);
        imgCons.add(imgCon1);
        imgCons.add(imgCon1);
        imgCons.add(imgCon1);
        addNewTemplate(0L, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, 0, 0, null, null);

        name = "四图模板3";
        templateID = "AppTemplete_Index_QDWXC_item2";
        tmplClass = "temp18";
        photo = "mc/9a/a7/a4/ae-00aa-4cda-8fea-c3aed6ce3d19.jpg";
        htmlCode = "";
        blockCount = 1;
        type = 1;
        tmplTypeList.clear();
        tmplTypeList.add(1);
        tmplTypeList.add(4);

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(1);
        imgCon1.setWidth(750);
        imgCon1.setHeight(355);
        imgCon1.setDisplayWidth(750);
        imgCon1.setDisplayHeight(355);
        imgCon1.setSize(4.0);

        ImgConstraint imgCon2 = new ImgConstraint();
        imgCon2.setWhType(1);
        imgCon2.setWidth(250);
        imgCon2.setHeight(250);
        imgCon2.setDisplayWidth(250);
        imgCon2.setDisplayHeight(250);
        imgCon2.setSize(4.0);

        imgCons.clear();
        imgCons.add(imgCon1);
        imgCons.add(imgCon2);
        addNewTemplate(0L, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, 1, 1, null, null);

        name = "图文滚动模板";
        templateID = "AppTemplete_Index_WX_GongGao";
        tmplClass = "temp15";
        photo = "mc/fc/08/86/43-5f89-4191-b9a9-537165b0a9c9.png";
        htmlCode = "";
        blockCount = 1;
        type = 1;
        tmplTypeList.clear();
        tmplTypeList.add(2);
        tmplTypeList.add(3);

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(3);
        imgCon1.setHeight(40);
        imgCon1.setSugWidth(140);
        imgCon1.setSugHeight(40);
        imgCon1.setDisplayWidth(140);
        imgCon1.setDisplayHeight(40);
        imgCon1.setSize(4.0);

        imgCons.clear();
        imgCons.add(imgCon1);
        addNewTemplate(0L, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, 1, 5, 2, null);

        name = "三图滑动模板";
        templateID = "";
        tmplClass = "temp10";
        photo = "sp_mall/e3/f2/1d/eb-d641-4c18-85c3-39f1cd31eeb0.jpg";
        htmlCode = "";
        blockCount = 0;
        type = 0;
        tmplTypeList.clear();
        tmplTypeList.add(1);
        tmplTypeList.add(3);
        tmplTypeList.add(3);

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(2);
        imgCon1.setWidth(300);
        imgCon1.setSugWidth(300);
        imgCon1.setSugHeight(450);
        imgCon1.setDisplayWidth(300);
        imgCon1.setDisplayHeight(450);
        imgCon1.setSize(4.0);

        imgCons.clear();
        imgCons.add(imgCon1);
        addNewTemplate(0L, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, 1, 1, null, null);

        name = "四图滑动模板";
        templateID = "";
        tmplClass = "temp10";
        photo = "sp_mall/e3/f2/1d/eb-d641-4c18-85c3-39f1cd31eeb0.jpg";
        htmlCode = "";
        blockCount = 0;
        type = 0;
        tmplTypeList.clear();
        tmplTypeList.add(1);
        tmplTypeList.add(4);
        tmplTypeList.add(3);

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(2);
        imgCon1.setWidth(210);
        imgCon1.setSugWidth(210);
        imgCon1.setSugHeight(260);
        imgCon1.setDisplayWidth(210);
        imgCon1.setDisplayHeight(260);
        imgCon1.setSize(4.0);

        imgCons.clear();
        imgCons.add(imgCon1);
        addNewTemplate(0L, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, 1, 1, null, null);

        name = "六图滑动模板";
        templateID = "";
        tmplClass = "temp10";
        photo = "sp_mall/e3/f2/1d/eb-d641-4c18-85c3-39f1cd31eeb0.jpg";
        htmlCode = "";
        blockCount = 0;
        type = 0;
        tmplTypeList.clear();
        tmplTypeList.add(1);
        tmplTypeList.add(5);
        tmplTypeList.add(3);

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(2);
        imgCon1.setWidth(136);
        imgCon1.setSugWidth(136);
        imgCon1.setSugHeight(165);
        imgCon1.setDisplayWidth(136);
        imgCon1.setDisplayHeight(165);
        imgCon1.setSize(4.0);

        imgCons.clear();
        imgCons.add(imgCon1);
        addNewTemplate(0L, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, 1, 1, null, null);

        name = "图文标题";
        templateID = "";
        tmplClass = "temp_title1";
        photo = "mc/9a/a7/a4/ae-00aa-4cda-8fea-c3aed6ce3d19.jpg";
        htmlCode = "";
        blockCount = 2;
        type = 2;
        tmplTypeList.clear();
        tmplTypeList.add(6);

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(1);
        imgCon1.setWidth(40);
        imgCon1.setHeight(40);
        imgCon1.setDisplayWidth(40);
        imgCon1.setDisplayHeight(40);
        imgCon1.setSize(0.5);

        imgCons.clear();
        imgCons.add(imgCon1);
        imgCons.add(imgCon1);
        addNewTemplate(0L, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, 0, 0, null, null);

        name = "倒计时标题";
        templateID = "";
        tmplClass = "temp_title2";
        photo = "mc/9a/a7/a4/ae-00aa-4cda-8fea-c3aed6ce3d19.jpg";
        htmlCode = "";
        blockCount = 0;
        type = 0;
        tmplTypeList.clear();
        tmplTypeList.add(6);

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(1);
        imgCon1.setWidth(40);
        imgCon1.setHeight(40);
        imgCon1.setDisplayWidth(40);
        imgCon1.setDisplayHeight(40);
        imgCon1.setSize(0.5);

        imgCons.clear();
        imgCons.add(imgCon1);
        imgCons.add(imgCon1);

        List<Integer> exTypes = new ArrayList<>();
        exTypes.add(12);
        exTypes.add(2);
        addNewTemplate(0L, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, 0, 0, null, exTypes);

        name = "图片标题";
        templateID = "";
        tmplClass = "temp_title3";
        photo = "mc/9a/a7/a4/ae-00aa-4cda-8fea-c3aed6ce3d19.jpg";
        htmlCode = "";
        blockCount = 1;
        type = 1;
        tmplTypeList.clear();
        tmplTypeList.add(6);

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(1);
        imgCon1.setWidth(750);
        imgCon1.setHeight(90);
        imgCon1.setDisplayWidth(750);
        imgCon1.setDisplayHeight(90);
        imgCon1.setSize(4.0);

        imgCons.clear();
        imgCons.add(imgCon1);
        addNewTemplate(0L, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, 0, 0, null, null);
    }

    public void updateTemplateQuick() {
        Long ID = 0L;
        String name = "";
        List<Integer> tmplTypeList = new ArrayList<>();
        int blockCount = 0;
        int type = 0;

        ID = 103L;
        name = "七图模板";
        tmplTypeList.clear();
        tmplTypeList.add(1);
        tmplTypeList.add(5);

        ImgConstraint imgCon1 = new ImgConstraint();
        imgCon1.setWhType(1);
        imgCon1.setWidth(375);
        imgCon1.setHeight(464);
        imgCon1.setDisplayWidth(375);
        imgCon1.setDisplayHeight(464);
        imgCon1.setSize(4.0);

        ImgConstraint imgCon2 = new ImgConstraint();
        imgCon2.setWhType(1);
        imgCon2.setWidth(375);
        imgCon2.setHeight(220);
        imgCon2.setDisplayWidth(375);
        imgCon2.setDisplayHeight(220);
        imgCon2.setSize(4.0);

        ImgConstraint imgCon3 = new ImgConstraint();
        imgCon3.setWhType(3);
        imgCon3.setSugWidth(66);
        imgCon3.setSugHeight(66);
        imgCon3.setDisplayWidth(66);
        imgCon3.setDisplayHeight(66);
        imgCon3.setSize(4.0);

        List<ImgConstraint> imgCons = new ArrayList<>();
        imgCons.add(imgCon1);
        imgCons.add(imgCon2);
        imgCons.add(imgCon2);
        imgCons.add(imgCon3);
        imgCons.add(imgCon3);
        imgCons.add(imgCon3);
        imgCons.add(imgCon3);
        updateTemplateEx(ID, name, tmplTypeList, 3, 4, imgCons);

        ID = 105L;
        name = "三图模板1";
        tmplTypeList.clear();
        tmplTypeList.add(1);
        tmplTypeList.add(3);
        blockCount = 3;
        type = 1;

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(2);
        imgCon1.setWidth(250);
        imgCon1.setSugWidth(250);
        imgCon1.setSugHeight(150);
        imgCon1.setDisplayWidth(250);
        imgCon1.setDisplayHeight(270);
        imgCon1.setSize(4.0);

        imgCons.clear();
        imgCons.add(imgCon1);
        imgCons.add(imgCon1);
        imgCons.add(imgCon1);
        updateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);

        ID = 106L;
        name = "三图模板2";
        tmplTypeList.clear();
        tmplTypeList.add(1);
        tmplTypeList.add(3);
        blockCount = 3;
        type = 1;

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(1);
        imgCon1.setWidth(375);
        imgCon1.setHeight(220);
        imgCon1.setDisplayWidth(375);
        imgCon1.setDisplayHeight(220);
        imgCon1.setSize(4.0);

        imgCon3 = new ImgConstraint();
        imgCon3.setWhType(1);
        imgCon3.setWidth(750);
        imgCon3.setHeight(262);
        imgCon3.setDisplayWidth(750);
        imgCon3.setDisplayHeight(262);
        imgCon3.setSize(4.0);

        imgCons.clear();
        imgCons.add(imgCon1);
        imgCons.add(imgCon1);
        imgCons.add(imgCon3);
        updateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);

        ID = 107L;
        name = "单图模板";
        tmplTypeList.clear();
        tmplTypeList.add(1);
        tmplTypeList.add(2);
        blockCount = 1;
        type = 1;

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(2);
        imgCon1.setWidth(750);
        imgCon1.setSugWidth(750);
        imgCon1.setSugHeight(300);
        imgCon1.setDisplayWidth(750);
        imgCon1.setDisplayHeight(400);
        imgCon1.setSize(4.0);

        imgCons.clear();
        imgCons.add(imgCon1);
        updateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);

        ID = 108L;
        name = "小图文模板";
        tmplTypeList.clear();
        tmplTypeList.add(2);
        blockCount = 1;
        type = 2;

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(1);
        imgCon1.setWidth(120);
        imgCon1.setHeight(120);
        imgCon1.setDisplayWidth(120);
        imgCon1.setDisplayHeight(120);
        imgCon1.setSize(4.0);

        imgCons.clear();
        imgCons.add(imgCon1);
        updateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);

        ID = 109L;
        name = "四图模板4";
        tmplTypeList.clear();
        tmplTypeList.add(1);
        tmplTypeList.add(4);
        blockCount = 4;
        type = 1;

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(1);
        imgCon1.setWidth(375);
        imgCon1.setHeight(182);
        imgCon1.setDisplayWidth(375);
        imgCon1.setDisplayHeight(182);
        imgCon1.setSize(4.0);

        imgCon2 = new ImgConstraint();
        imgCon2.setWhType(1);
        imgCon2.setWidth(375);
        imgCon2.setHeight(388);
        imgCon2.setDisplayWidth(375);
        imgCon2.setDisplayHeight(388);
        imgCon2.setSize(4.0);

        imgCons.clear();
        imgCons.add(imgCon1);
        imgCons.add(imgCon2);
        imgCons.add(imgCon2);
        imgCons.add(imgCon1);
        updateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);

        ID = 111L;
        name = "四图模板2";
        tmplTypeList.clear();
        tmplTypeList.add(1);
        tmplTypeList.add(4);
        blockCount = 4;
        type = 1;

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(1);
        imgCon1.setWidth(375);
        imgCon1.setHeight(210);
        imgCon1.setDisplayWidth(375);
        imgCon1.setDisplayHeight(210);
        imgCon1.setSize(4.0);

        imgCons.clear();
        imgCons.add(imgCon1);
        imgCons.add(imgCon1);
        imgCons.add(imgCon1);
        imgCons.add(imgCon1);
        updateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);

        ID = 112L;
        name = "双图模板";
        tmplTypeList.clear();
        tmplTypeList.add(1);
        tmplTypeList.add(2);
        blockCount = 2;
        type = 1;

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(2);
        imgCon1.setWidth(375);
        imgCon1.setSugWidth(375);
        imgCon1.setSugHeight(200);
        imgCon1.setDisplayWidth(375);
        imgCon1.setDisplayHeight(180);
        imgCon1.setSize(4.0);

        imgCons.clear();
        imgCons.add(imgCon1);
        imgCons.add(imgCon1);
        updateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);

        ID = 114L;
        name = "大图文模板";
        tmplTypeList.clear();
        tmplTypeList.add(2);
        blockCount = 1;
        type = 4;

        imgCon1 = new ImgConstraint();
        imgCon1.setWhType(1);
        imgCon1.setWidth(750);
        imgCon1.setHeight(434);
        imgCon1.setDisplayWidth(750);
        imgCon1.setDisplayHeight(434);
        imgCon1.setSize(4.0);

        imgCons.clear();
        imgCons.add(imgCon1);
        updateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);
    }

    public void updateTemplateData() {
    }

    private Attribute createAttribute(String name, String value) {
        Attribute attr = new Attribute();
        attr.setName(name);
        attr.setValue(value);
        return attr;
    }
}