package com.jd.mallcoo.mp.user.pmsn.core.service;

import com.jd.mallcoo.mall.dao.MenuDao;
import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.GetMenuRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.GetMenuResponse;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MenuDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionSimpleDTO;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SiteDao;
import com.jd.mallcoo.mp.user.pojo.Site;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.w3c.dom.*;

import javax.validation.constraints.NotNull;
import javax.xml.parsers.DocumentBuilder;
import javax.xml.parsers.DocumentBuilderFactory;
import java.io.ByteArrayInputStream;
import java.util.ArrayList;
import java.util.List;

/**
 * 菜单服务
 *
 * @author xyy
 * @date 2020-09-12
 */
@Service
public class MenuService {
    @Autowired
    private MenuDao menuDao;

    @Autowired
    private SiteDao siteDao;

    @Autowired
    private PermissionService permissionService;

    private CMSUserDTO currentUser() {
        return AuthContextUtil.getCurrentUser();
    }

    public GetMenuResponse getMenu(@NotNull GetMenuRequest request) throws BizException, Exception {
        GetMenuResponse response = new GetMenuResponse();
        var currentPermission = permissionService.getCurrentPermission();
        //是否超级用户
        var isInnerSuperUser = currentUser().getUserType() == CMSUserType.InnerUser.getCode() && currentUser().getRoleIdList().contains(1L);
        var menuData = menuDao.getMenu(request.getAppId(), request.getSiteId());
        if (menuData == null || menuData.getMenuXml().isBlank()) {
            throw new BizException(ExceptionEnum.MENU_DATA_IS_NULL);
        }
        response.setAppId(menuData.getAppId());
        response.setSiteId(menuData.getSiteId());
        response.setPlatformName(menuData.getMenuName());
        List<Site> siteList = siteDao.getAllSite();
        //创建DocumentBuilderFactory对象
        DocumentBuilderFactory factory = DocumentBuilderFactory.newInstance();
        //创建DocumentBuilder对象
        DocumentBuilder builder = factory.newDocumentBuilder();
        //通过DocumentBuilder对象的parse方法返回一个Document对象
        Document document = builder.parse(new ByteArrayInputStream(menuData.getMenuXml().getBytes("UTF-8")));
        Element rootElement = document.getDocumentElement();
        rootElement.normalize();
        //通过Document对象的getElementsByTagName()返根节点的一个list集合
        NodeList menuNodeList = rootElement.getChildNodes();
        for (int i = 0; i < menuNodeList.getLength(); i++) {
            Node node = menuNodeList.item(i);
            // TEXT_NODE 说明该节点是文本节点
            // ELEMENT_NODE 说明该节点是个元素节点
            if (node.getNodeType() == Node.ELEMENT_NODE) {
                var menu = createMenuList(node.getChildNodes(), currentPermission, siteList, isInnerSuperUser, request.getGroupId(), request.getSubGroupId(), request.getMallId(), request.getShopId());
                response.setMenuList(menu);
            }
        }
        return response;
    }

    /**
     * 递归提取菜单
     *
     * @param menuNodeList 菜单XML节点列表
     * @param pList        当前用户
     * @param siteList     站点列表
     * @param isSupperUser 是否超级用户
     * @param groupId      集团ID
     * @param subgroupId   子集团ID
     * @param mallId       商场ID
     * @param shopId       商户ID
     * @return 菜单列表
     */
    private List<MenuDTO> createMenuList(NodeList menuNodeList, List<PermissionSimpleDTO> pList, List<Site> siteList, boolean isSupperUser, Long groupId, Long subgroupId, Long mallId, Long shopId) {
        List<MenuDTO> menuList = new ArrayList<>();
        for (int i = 0; i < menuNodeList.getLength(); i++) {
            MenuDTO dto = new MenuDTO();
            Node node = menuNodeList.item(i);
            if (node.getNodeType() == Node.ELEMENT_NODE) {
                NamedNodeMap nodeMap = node.getAttributes();
                dto.setId(i);
                dto.setTitle(getNodeValue(nodeMap, "title"));
                var target = getNodeValue(nodeMap, "target");
                dto.setTarget(target.isBlank() ? "_self" : target);
                dto.setPermissionName(getNodeValue(nodeMap, "permissionName"));
                var display = getNodeValue(nodeMap, "isDisPlay");
                dto.setDisplay(display.isBlank() || "1".equals(display));
                dto.setGroupId(getNodeValue(nodeMap, "groupID"));
                dto.setSiteId(getNodeValue(nodeMap, "siteID"));
                var siteDomain = siteList.stream().filter(x -> ((Long) x.getId()).toString().equals(dto.getSiteId())).findFirst();
                if (siteDomain.isPresent()) {
                    var site = siteDomain.get();
                    var domain = site.getDomainName();
                    if (!domain.endsWith("/")) {
                        site.setDomainName(domain + "/");
                    }
                    if (!domain.startsWith("http") && domain.startsWith("://")) {
                        site.setDomainName("https" + domain);
                    }
                    dto.setUrl(site.getDomainName());
                }
                var url = dto.getUrl() + getNodeValue(nodeMap, "url");
                //region URL参数替换
                if (mallId != null && mallId > 0) {
                    url = url.replace("{mallID}", mallId.toString());
                }
                if (shopId != null && shopId > 0) {
                    url = url.replace("{shopID}", shopId.toString());
                }
                if (groupId != null && groupId > 0) {
                    url = url.replace("{mgroupID}", groupId.toString());
                }
                if (subgroupId != null && subgroupId > 0) {
                    url = url.replace("{subgroupID}", subgroupId.toString());
                }
                //endregion
                dto.setUrl(url);
                //region PMSN站点验权SiteID替换
                if ("57".equals(dto.getSiteId())) {
                    dto.setSiteId("1");
                }
                //endregion
                var permissionMatch = pList.stream().anyMatch(x -> x.getName().equals(dto.getPermissionName()) && (dto.getSiteId().isBlank() || ((Long) x.getSiteId()).toString().equals(dto.getSiteId())));
                if (isSupperUser || dto.getPermissionName().isBlank() || permissionMatch) {
                    if (node.hasChildNodes()) {
                        //存在子节点，递归获取子节点
                        var menu = createMenuList(node.getChildNodes(), pList, siteList, isSupperUser, groupId, subgroupId, mallId, shopId);
                        dto.setChildMenuList(menu);
                    }
                    if (!node.hasChildNodes() || (node.hasChildNodes() && dto.getChildMenuList().size() > 0) || dto.getChildMenuList().stream().anyMatch(MenuDTO::getDisplay)) {
                        //if (dto.getDisplay()) {
                            menuList.add(dto);
                        //}
                    }
                }
            }
        }
        return menuList;
    }

    private String getNodeValue(NamedNodeMap nodeMap, String name) {
        var nameNode = nodeMap.getNamedItem(name);
        if (nameNode == null) {
            return "";
        } else {
            return nameNode.getNodeValue();
        }
    }

}
