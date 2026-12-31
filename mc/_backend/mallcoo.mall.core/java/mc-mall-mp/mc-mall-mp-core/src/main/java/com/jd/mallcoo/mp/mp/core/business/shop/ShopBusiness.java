package com.jd.mallcoo.mp.mp.core.business.shop;

import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallFloorPlanRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallCategoryRepo;
import com.jd.mallcoo.mp.pojo.entity.MallFloorPlan;
import com.jd.mallcoo.mp.pojo.entity.MallFloorPlanBak;
import com.jd.mallcoo.mp.pojo.entity.MallCategory;
import com.jd.mallcoo.mp.pojo.entity.Shop;
import com.jd.mallcoo.mp.pojo.entity.ShopFloor;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.Block;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;
import org.w3c.dom.Document;
import org.w3c.dom.Element;
import org.w3c.dom.NodeList;
import org.xml.sax.InputSource;

import javax.xml.parsers.DocumentBuilder;
import javax.xml.parsers.DocumentBuilderFactory;
import javax.xml.transform.OutputKeys;
import javax.xml.transform.Transformer;
import javax.xml.transform.TransformerFactory;
import javax.xml.transform.dom.DOMSource;
import javax.xml.transform.stream.StreamResult;
import java.io.StringReader;
import java.io.StringWriter;
import java.time.LocalDateTime;
import java.util.List;
import java.util.ArrayList;

@Service
public class ShopBusiness {

    @Autowired
    private MallFloorPlanRepo mallFloorPlanRepo;

    @Autowired
    private MallCategoryRepo mallCategoryRepo;

    public boolean updateMallFloorPlan(Long mallID, Integer floorID, String mapAreaID, String svg, Long userId, String name) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID).and("FloorID").is(floorID));
        MallFloorPlan mallFloorPlan = mallFloorPlanRepo.get(query);
        
        if (mallFloorPlan != null) {
            MallFloorPlanBak mfpl = new MallFloorPlanBak();
            mfpl.setMfpId(mallFloorPlan.getId());
            mfpl.setMallID(mallFloorPlan.getMallID());
            mfpl.setFloorID(mallFloorPlan.getFloorID());
            mfpl.setShopList(mallFloorPlan.getShopList());
            mfpl.setMapAreaList(mallFloorPlan.getMapAreaList());
            mfpl.setParkingList(mallFloorPlan.getParkingList());
            mfpl.setSvg(mallFloorPlan.getSvg());
            mfpl.setUpdateTime(mallFloorPlan.getUpdateTime());
            mfpl.setUpdator(mallFloorPlan.getUpdator());
            mfpl.setUpdatorID(mallFloorPlan.getUpdatorID());
            
            mallFloorPlanRepo.getMongoTemplate().save(mfpl);
        }

        Update update = new Update();
        update.set("SVG", svg);
        update.set("UpdateTime", LocalDateTime.now());
        update.set("UpdatorID", userId);
        update.set("Updator", name);
        mallFloorPlanRepo.getMongoTemplate().updateFirst(query, update, MallFloorPlan.class);
        return true;
    }

    public boolean updateShop(Long mallID, Integer floorID, String svg, MallFloorPlan.FloorShop floorShop, Long userId, String name, boolean removeOldLoc) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID).and("FloorID").is(floorID));
        MallFloorPlan mallFloorPlan = mallFloorPlanRepo.get(query);
        
        if (mallFloorPlan != null) {
            MallFloorPlanBak mfpl = new MallFloorPlanBak();
            mfpl.setMfpId(mallFloorPlan.getId());
            mfpl.setMallID(mallFloorPlan.getMallID());
            mfpl.setFloorID(mallFloorPlan.getFloorID());
            mfpl.setShopList(mallFloorPlan.getShopList());
            mfpl.setMapAreaList(mallFloorPlan.getMapAreaList());
            mfpl.setParkingList(mallFloorPlan.getParkingList());
            mfpl.setSvg(mallFloorPlan.getSvg());
            mfpl.setUpdateTime(mallFloorPlan.getUpdateTime());
            mfpl.setUpdator(mallFloorPlan.getUpdator());
            mfpl.setUpdatorID(mallFloorPlan.getUpdatorID());
            
            mallFloorPlanRepo.getMongoTemplate().save(mfpl);
        }

        Query pullQuery = new Query();
        pullQuery.addCriteria(Criteria.where("MallID").is(mallID));
        Update pullUpdate = new Update();
        Criteria pullCriteria = new Criteria().orOperator(
            Criteria.where("ID").is(floorShop.getId()),
            Criteria.where("MapAreaID").is(floorShop.getMapAreaID())
        );
        pullUpdate.pull("ShopList", pullCriteria);
        mallFloorPlanRepo.getMongoTemplate().updateMulti(pullQuery, pullUpdate, MallFloorPlan.class);

        Query updateQuery = new Query();
        updateQuery.addCriteria(Criteria.where("FloorID").is(floorID));
        Update update = new Update();
        update.set("SVG", svg);
        update.set("UpdateTime", LocalDateTime.now());
        update.set("UpdatorID", userId);
        update.set("Updator", name);
        mallFloorPlanRepo.getMongoTemplate().updateFirst(updateQuery, update, MallFloorPlan.class);
        
        return true;
    }

    public ShopFloorResult getShopFloorList(String shopFloorString, Mall mall, Integer blockID) {
        List<ShopFloor> shopfloorList = new ArrayList<>();
        String error = "";
        
        if (shopFloorString != null && !shopFloorString.isEmpty()) {
            String[] aList = shopFloorString.trim().split("[;；]");
            java.util.Set<String> uniqueSet = new java.util.LinkedHashSet<>();
            for (String s : aList) {
                uniqueSet.add(s);
            }
            
            if (!uniqueSet.isEmpty()) {
                for (String strFloorDoorNo : uniqueSet) {
                    String[] itemfloordoorno = strFloorDoorNo.split("[,，]");
                    String strFloorName = itemfloordoorno.length > 0 ? itemfloordoorno[0] : "";
                    String strDoorNo = itemfloordoorno.length > 1 ? itemfloordoorno[1] : "";

                    ShopFloor shopFloor = new ShopFloor();
                    Block block = null;
                    if (blockID != null && blockID > 0 && mall.getBlockList() != null) {
                        block = mall.getBlockList().stream()
                            .filter(c -> c.getId() != null && c.getId().equals(blockID.longValue()))
                            .findFirst()
                            .orElse(null);
                    }
                    
                    if (block != null) {
                        if (block.getFloorList() != null) {
                            var floor = block.getFloorList().stream()
                                .filter(c -> strFloorName.equals(c.getName()))
                                .findFirst()
                                .orElse(null);
                            if (floor != null) {
                                shopFloor.setFloorID(floor.getId());
                                shopFloor.setFloorName(floor.getName());
                                shopFloor.setDoorNo(strDoorNo);
                            } else {
                                error = "楼层" + strFloorName + "无法与街区关联,请先去商场页面关联楼层";
                            }
                        }
                    } else {
                        if (mall.getFloorList() != null) {
                            var floor = mall.getFloorList().stream()
                                .filter(c -> strFloorName.equals(c.getName()))
                                .findFirst()
                                .orElse(null);
                            if (floor != null) {
                                shopFloor.setFloorID(floor.getId());
                                shopFloor.setFloorName(floor.getName());
                                shopFloor.setDoorNo(strDoorNo);
                            } else {
                                error = "楼层" + strFloorName + "无法在数据库中找到对应的楼层,请先去商场页面添加楼层";
                            }
                        }
                    }
                    shopfloorList.add(shopFloor);
                }
            }
        }
        return new ShopFloorResult(shopfloorList, error);
    }

    private String updateSvgFillColor(String content, String mapAreaID, String color) {
        try {
            Document doc = parseSvgDocument(content);
            if (doc == null) return content;
            
            updateSvgElementFill(doc, mapAreaID, color);
            return documentToString(doc);
        } catch (Exception e) {
            return content;
        }
    }

    private Document parseSvgDocument(String content) {
        try {
            DocumentBuilderFactory factory = DocumentBuilderFactory.newInstance();
            factory.setNamespaceAware(true);
            DocumentBuilder builder = factory.newDocumentBuilder();
            return builder.parse(new InputSource(new StringReader(content)));
        } catch (Exception e) {
            return null;
        }
    }

    private void updateSvgElementFill(Document doc, String mapAreaID, String color) {
        NodeList gList = doc.getElementsByTagNameNS("http://www.w3.org/2000/svg", "g");
        for (int i = 0; i < gList.getLength(); i++) {
            Element g = (Element) gList.item(i);
            String id = g.getAttribute("id");
            if (mapAreaID.equals(id)) {
                NodeList children = g.getChildNodes();
                for (int j = 0; j < children.getLength(); j++) {
                    if (children.item(j) instanceof Element) {
                        Element child = (Element) children.item(j);
                        child.setAttribute("fill", color);
                        break;
                    }
                }
                break;
            }
        }
    }

    private String documentToString(Document doc) {
        try {
            TransformerFactory transformerFactory = TransformerFactory.newInstance();
            Transformer transformer = transformerFactory.newTransformer();
            transformer.setOutputProperty(OutputKeys.OMIT_XML_DECLARATION, "no");
            transformer.setOutputProperty(OutputKeys.METHOD, "xml");
            transformer.setOutputProperty(OutputKeys.INDENT, "no");
            
            StringWriter writer = new StringWriter();
            transformer.transform(new DOMSource(doc), new StreamResult(writer));
            return "<!--?xml version=\"1.0\" encoding=\"utf-8\"?-->\n\n" + writer.toString();
        } catch (Exception e) {
            return "";
        }
    }

    public static class ShopFloorResult {
        private List<ShopFloor> shopFloorList;
        private String error;

        public ShopFloorResult(List<ShopFloor> shopFloorList, String error) {
            this.shopFloorList = shopFloorList;
            this.error = error;
        }

        public List<ShopFloor> getShopFloorList() {
            return shopFloorList;
        }

        public String getError() {
            return error;
        }
    }
}