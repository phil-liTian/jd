package com.jd.mallcoo.mp.user.pmsn.menu.service;

import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.client.ClientUserApi;
import com.jd.mallcoo.mp.user.contract.clientUser.GetMallCardSettingRequest;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.GetMenu2Request;
import com.jd.mallcoo.mp.user.contract.pmsn.GetMenu2Response;
import com.jd.mallcoo.mp.user.contract.pmsn.GetMenuRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.GetMenuResponse;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.Menu2DTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MenuDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionSimpleDTO;
import com.jd.mallcoo.mp.user.pmsn.core.dao.SiteDao;
import com.jd.mallcoo.mp.user.pmsn.core.service.PermissionService;
import com.jd.mallcoo.mp.user.pmsn.menu.dao.MenuDao;
import com.jd.mallcoo.mp.user.pojo.Site;
import com.jd.mallcoo.mp.user.pojo.SysMenu;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.w3c.dom.*;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import javax.xml.parsers.DocumentBuilder;
import javax.xml.parsers.DocumentBuilderFactory;
import java.io.ByteArrayInputStream;
import java.util.ArrayList;
import java.util.Arrays;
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

    @Resource
    private ClientUserApi clientUserApi;

    private CMSUserDTO currentUser() {
        return AuthContextUtil.getCurrentUser();
    }

    public GetMenuResponse getMenu(@NotNull GetMenuRequest request, String requestUrl) throws BizException, Exception {
        GetMenuResponse response = new GetMenuResponse();
        var currentPermission = permissionService.getCurrentPermission();
        //是否超级用户
        var isInnerSuperUser = currentUser().getUserType() == CMSUserType.InnerUser.getCode() && currentUser().getRoleIdList().contains(1L);
        var menuData = menuDao.getMenu(request.getAppId(), request.getSiteId());
        if (menuData == null || StringUtils.isBlank(menuData.getMenuXml())) {
            throw new BizException(ExceptionEnum.MENU_DATA_IS_NULL);
        }

        if (StringUtils.isBlank(request.getVersion())) {
            var version = getCrmVersion(request.getMallId());
            request.setVersion(version);
        }

        response.setAppId(menuData.getAppId());
        response.setSiteId(menuData.getSiteId());
        response.setPlatformName(menuData.getMenuName());
        List<Site> siteList = siteDao.getAllSite();
        //region 预发布环境地址处理
        if (requestUrl.indexOf("mp-p.mallcoo.cn") > 0) {
            for (var site : siteList) {
                var domain = site.getDomainName();
                domain = domain.replace("mp.mallcoo.cn", "mp-p.mallcoo.cn");
                site.setDomainName(domain);
            }
        }
        //endregion

        try {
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
                    var menu = createMenuList(node.getChildNodes(), currentPermission, siteList, isInnerSuperUser, request.getGroupId(), request.getSubGroupId(), request.getMallId(), request.getShopId(), request.getCbId(), request.getVersion());
                    for (var m : menu) {
                        getDefaultUrl(m);
                    }
                    response.setMenuList(menu);
                }
            }
            return response;
        } catch (Exception exception) {
            throw new BizException(ExceptionEnum.MENU_DATA_IS_ERROR);
        }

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
    private List<MenuDTO> createMenuList(NodeList menuNodeList, List<PermissionSimpleDTO> pList, List<Site> siteList, boolean isSupperUser, Long groupId, Long subgroupId, Long mallId, Long shopId, Long cbId, String version) {
        List<MenuDTO> menuList = new ArrayList<>();
        for (int i = 0; i < menuNodeList.getLength(); i++) {
            MenuDTO dto = new MenuDTO();
            Node node = menuNodeList.item(i);
            if (node.getNodeType() == Node.ELEMENT_NODE) {
                NamedNodeMap nodeMap = node.getAttributes();
                // region  菜单版本控制
                var menuVersion = getNodeValue(nodeMap, "version");
                if (!StringUtils.isBlank(menuVersion)) {
                    var versionList = menuVersion.split(",");
                    var isSpMenu = Arrays.stream(versionList).anyMatch(x -> x.endsWith("00"));
                    if (StringUtils.isBlank(version)) {
                        if (!isSpMenu) {
                            continue;
                        }
                    } else {
                        if (Arrays.stream(versionList).noneMatch(x -> x.equals(version))) {
                            continue;
                        }
                    }
                }
                //endregion

                //region mallId控制
                var mallIdAuth = getNodeValue(nodeMap, "mallID");
                if (StringUtils.isNotBlank(mallIdAuth)) {
                    if (mallIdAuth.startsWith("^") && mallIdAuth.contains(mallId.toString())) {
                        continue;
                    }
                    if (!mallIdAuth.startsWith("^") && !mallIdAuth.contains(mallId.toString())) {
                        continue;
                    }
                }
                //endregion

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
                if (cbId != null && cbId > 0) {
                    url = url.replace("{cbId}", cbId.toString());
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
                        var childList = createMenuList(node.getChildNodes(), pList, siteList, isSupperUser, groupId, subgroupId, mallId, shopId, cbId, version);
                        dto.setChildMenuList(childList);
                    }
                    if (!node.hasChildNodes() || (node.hasChildNodes() && dto.getChildMenuList().size() > 0 && dto.getChildMenuList().stream().anyMatch(MenuDTO::getDisplay)) || dto.getTitle().equals("首页")) {
                        menuList.add(dto);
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

    private void getDefaultUrl(MenuDTO m) {
        try {
            var url = m.getUrl();
            if (!url.isBlank()) {
                var child = m.getChildMenuList().stream().findFirst().get();
                if (child.getChildMenuList() != null && (long) child.getChildMenuList().size() > 0) {
                    url = child.getChildMenuList().stream().findFirst().get().getUrl();
                } else {
                    url = child.getUrl();
                }
                m.setUrl(url);
            }
        } catch (Exception ignored) {
        }
    }

    private String getCrmVersion(long mallid) {
        var version = "";
        if (mallid > 0) {
            try {
                var req = new GetMallCardSettingRequest();
                req.setMallId(mallid);
                var result = clientUserApi.getMallCardSetting(req);
                if (result.code == 1) {
                    switch (result.data.getCrmType()) {
                        case 1:
                            version = "101";
                            break;
                        case 3:
                            version = "102";
                            break;
                        case 6:
                            version = "103";
                            break;
                        default://2，4，5
                            version = "100";
                            break;
                    }
                }

            } catch (Exception ignored) {
            }
        }
        return version;
    }

    public GetMenu2Response getMenu4(GetMenu2Request request, String requestUrl) {
        var appId = request.getAppId();
        if (appId == 1) return getMenu4Test1(request, requestUrl);
        if (appId == 2) return getMenu4Test2(request, requestUrl);
        return new GetMenu2Response();
    }

    /**
     * [TEST]获取菜单
     */
    public GetMenu2Response getMenu4Test1(GetMenu2Request request, String requestUrl) {

        var response = new GetMenu2Response();
        response.setSysName("运营平台");
        response.setSysMenuType(1);
        response.setSysUrl("https://mp-t.mallcoo.cn");
        List<Menu2DTO> childMenuList = new ArrayList<>();
        for (var i = 1; i <= 10; i++) {
            var menu = new Menu2DTO();
            menu.setName("测试一级菜单" + i);
            menu.setMenuType(2);
            menu.setTarget(1);
            menu.setUrl("https://mp-t.mallcoo.cn");
            List<Menu2DTO> childMenuList2 = new ArrayList<>();
            for (var j = 1; j <= 10; j++) {
                var menu2 = new Menu2DTO();
                menu2.setName("测试二级菜单" + i);
                menu2.setMenuType(2);
                menu2.setTarget(1);
                menu2.setUrl("https://mp-t.mallcoo.cn");
                childMenuList2.add(menu2);
            }
            menu.setChildMenuList(childMenuList2);
            childMenuList.add(menu);
        }
        response.setMenuList(childMenuList);

        return response;

    }

    /**
     * [TEST]获取菜单
     */
    public GetMenu2Response getMenu4Test2(GetMenu2Request request, String requestUrl) {

        var mallId = request.getMallId();
        var testNames = new String[]{"首页", "营销", "交易", "服务", "会员", "页面", "消息", "应用", "日志", "配置"};
        var defaultUrl = "https://mp-t.mallcoo.cn/a/home/mall/index?mallID=" + mallId;
        var response = new GetMenu2Response();
        response.setSysName("商场运营平台");
        response.setSysMenuType(2);
        response.setSysUrl(defaultUrl);
        List<Menu2DTO> childMenuList = new ArrayList<>();
        for (var name : testNames) {
            var menu = new Menu2DTO();
            menu.setName(name);
            menu.setMenuType(2);
            menu.setTarget(3);
            menu.setUrl(defaultUrl);
            List<Menu2DTO> childMenu1List = new ArrayList<>();
            for (var i = 1; i <= 10; i++) {
                var menu1 = new Menu2DTO();
                menu1.setName("测试二级菜单" + i);
                menu1.setMenuType(2);
                menu1.setTarget(1);
                menu1.setUrl(defaultUrl);
                List<Menu2DTO> childMenu2List = new ArrayList<>();
                for (var j = 1; j <= 10; j++) {
                    var menu2 = new Menu2DTO();
                    menu2.setName("测试三级菜单" + i);
                    menu2.setMenuType(2);
                    menu2.setTarget(1);
                    menu2.setUrl(defaultUrl);
                    childMenu2List.add(menu2);
                }
                menu1.setChildMenuList(childMenu2List);
                childMenu1List.add(menu1);
            }
            menu.setChildMenuList(childMenu1List);
            childMenuList.add(menu);
        }
        response.setMenuList(childMenuList);

        return response;

    }
}
