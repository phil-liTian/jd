package com.jd.mallcoo.mp.user.pmsn.core.service;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.client.ClientUserApi;
import com.jd.mallcoo.mp.user.contract.clientUser.GetMallCardSettingRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.*;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.*;
import com.jd.mallcoo.mp.user.pmsn.core.dao.*;
import com.jd.mallcoo.mp.user.pmsn.menu.dao.MenuDao;
import com.jd.mallcoo.mp.user.pojo.Role;
import com.jd.mallcoo.mp.user.pojo.Site;
import com.jd.mallcoo.mp.user.pojo.SysApp;
import com.jd.mallcoo.mp.user.pojo.SysMenu;
import com.jd.mallcoo.pms.contract.client.PMSServiceClient;
import com.jd.mallcoo.pms.contract.mpapi.dto.MaintSimDTO;
import com.jd.mallcoo.pms.contract.service.GetMaintRequest;
import org.apache.commons.collections4.ListUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.w3c.dom.*;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import javax.xml.parsers.DocumentBuilder;
import javax.xml.parsers.DocumentBuilderFactory;
import java.io.ByteArrayInputStream;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 站点服务
 *
 * @author damon
 * @date 2020-08-18
 */
@Service
public class Menu2Service {

    @Autowired
    private SysAppDao sysAppDao;

    @Autowired
    private SysMenuDao sysMenuDao;

    @Autowired
    private RoleDao roleDao;

    @Autowired
    private MenuDao menuDao;

    @Autowired
    private SiteDao siteDao;
    @Autowired
    private SysPermissionDao sysPermissionDao;

    @Resource
    private ClientUserApi clientUserApi;

    @Autowired
    private PMSServiceClient pMSServiceClient;
    //region 系统层级

    /**
     * 保存系统层级
     */
    public Boolean saveSysApp(SaveSysAppRequest request) throws BizException {

        var currentUser = AuthContextUtil.getCurrentUser();

        var exist = sysAppDao.getExistByAppId(request.getId(), request.getAppId());
        if (exist != null) {
            throw new BizException(ExceptionEnum.Repeat.getCode(), "APPID重复，请重新输入");
        }

        var entity = ModelConverter.toVo(request, SysApp.class);
        entity.setCreator(currentUser.getName());
        entity.setCreatorId(currentUser.getId());
        entity.setCreateTime(LocalDateTime.now());
        entity.setUpdator(currentUser.getName());
        entity.setUpdatorId(currentUser.getId());
        entity.setUpdateTime(LocalDateTime.now());
        entity.setStatus(1);

        var result = sysAppDao.saveSysApp(entity);

        return result > 0;
    }

    /**
     * 通过ID查询系统层级（状态正常）
     */
    public SysAppDTO getSysAppById(long id) {
        var data = sysAppDao.getSysAppById(id);
        var dto = ModelConverter.toVo(data, SysAppDTO.class);
        return dto;
    }

    /**
     * 通过ID删除系统层级（逻辑删除）
     */
    public Boolean deleteSysAppById(long id) {

        var currentUser = AuthContextUtil.getCurrentUser();
        return sysAppDao.deleteSysAppById(id, currentUser.getName(), currentUser.getId());
    }

    /**
     * 查询有效系统曾及列表
     */
    public List<SysAppDTO> getSysAppList() {

        var list = sysAppDao.getSysAppList();
        var dtoList = ModelConverter.toVos(list, SysAppDTO.class);
        return dtoList;
    }

    //endregion

    //region 系统菜单

    /**
     * 保存系统菜单
     */
    public Boolean saveSysMenu(SaveSysMenuRequest request) {

        var currentUser = AuthContextUtil.getCurrentUser();

        var entity = ModelConverter.toVo(request, SysMenu.class);
        entity.setCreator(currentUser.getName());
        entity.setCreatorId(currentUser.getId());
        entity.setCreateTime(LocalDateTime.now());
        entity.setUpdator(currentUser.getName());
        entity.setUpdatorId(currentUser.getId());
        entity.setUpdateTime(LocalDateTime.now());
        entity.setStatus(1);

        var result = sysMenuDao.saveSysMenu(entity);

        return result > 0;
    }

    /**
     * 通过ID查询系统菜单（状态正常）
     */
    public SysMenuDTO getSysMenuById(long id) {
        var entity = sysMenuDao.getSysMenuById(id);

        var dto = ModelConverter.toVo(entity, SysMenuDTO.class);
        return dto;
    }

    /**
     * 通过ID删除系统菜单（逻辑删除）
     */
    public Boolean deleteSysMenuById(long id) {

        var currentUser = AuthContextUtil.getCurrentUser();
        return sysMenuDao.deleteSysMenuById(id, currentUser.getName(), currentUser.getId());
    }

    /**
     * 根据AppID查询菜单列表
     */
    public List<SysMenuDTO> getSysMenuListByAppId(long appId) {
        var list = sysMenuDao.getSysMenuListByAppId(appId);
        var dtoList = ModelConverter.toVos(list, SysMenuDTO.class);
        //递归出菜单结构
        var dtoListReturn = dtoList.stream().filter(x -> x.getParentId() == null || x.getParentId().equals(0L)).collect(Collectors.toList());
        createSysMenuDtoList(dtoListReturn, dtoList);
        return dtoListReturn;
    }

    private void createSysMenuDtoList(List<SysMenuDTO> dtoListReturn, List<SysMenuDTO> dtoList) {
        for (var dto : dtoListReturn) {
            var childList = dtoList.stream().filter(x -> x.getParentId() != null && x.getParentId().equals(dto.getId())).collect(Collectors.toList());
            if (childList.size() > 0) {
                createSysMenuDtoList(childList, dtoList);
            }
            dto.setChildMenuList(childList);
        }
    }
    //endregion

    /**
     * 菜单输出
     */
    public GetMenu2Response getMenu2(GetMenu2Request request, String requestUrl) {

        // region params
        var appId = request.getAppId();
        var groupId = request.getGroupId();
        var subGroupId = request.getSubGroupId();
        var mallId = request.getMallId();
        var shopId = request.getShopId();
        //endregion

        var app = sysAppDao.getSysAppByAppId(appId);
        if (app == null) {
            throw new BizException(ExceptionEnum.MENU_DATA_IS_NULL.getCode(), "APPID不存在");
        }
        //创建返回实体
        var result = new GetMenu2Response();
        result.setSysUrl(replaceUrl(app.getUrl(), groupId, subGroupId, mallId, shopId));
        result.setSysName(app.getAppName());
        result.setSysMenuType(app.getMenuType());
        result.setSysIcon(app.getIcon());
        result.setNameIcon(app.getNameIcon());
        //处理菜单
        var sysMenuList = sysMenuDao.getSysMenuListByAppId(appId);
        sysMenuList = filterSysMenu(sysMenuList, mallId, groupId);
        if (sysMenuList != null && sysMenuList.size() > 0) {
            List<Menu2DTO> dtoList = ModelConverter.toVos(sysMenuList, Menu2DTO.class);
            //回参处理
            try {
                dtoList.forEach(x -> {
                    x.setUrl(replaceUrl(x.getUrl(), groupId, subGroupId, mallId, shopId));
                });
                sysMenuList.forEach(x -> {
                    if (StringUtils.isNotBlank(x.getChildUrl())) {
                        var data = dtoList.stream().filter(d -> d.getId().equals(x.getId())).findFirst();
                        if (data.isPresent()) {
                            var dto = data.get();
                            dto.setChildUrlList(Arrays.asList(x.getChildUrl().replace("\n", "").split(",")));
                        }
                    }
                });
            } catch (Exception ignored) {
            }
            //递归出菜单结构
            var dtoListReturn = dtoList.stream().filter(x -> x.getParentId() == null || x.getParentId().equals(0L)).collect(Collectors.toList());
            createMenu2DtoList(dtoListReturn, dtoList);
            result.setMenuList(dtoListReturn);
        }
        return result;
    }

    /**
     * 菜单过滤
     */
    private List<SysMenu> filterSysMenu(List<SysMenu> list, Long mallId, Long groupId) {
        if (list == null || list.size() == 0) return list;
        //查询用户权限
        var currentUser = AuthContextUtil.getCurrentUser();
        var currentRoles = roleDao.getRoleByIds(currentUser.getRoleIdList());
        List<Long> permissionIds = new ArrayList<>();
        for (Role role : currentRoles) {
            permissionIds = ListUtils.union(permissionIds, role.getPermissionIdList());
        }
        List<Long> finalPermissionIds = permissionIds.stream().distinct().collect(Collectors.toList());
        //权限过滤
        list = list.stream().filter(x -> x.getPermissionIdList() == null ||
                x.getPermissionIdList().size() == 0 ||
                x.getPermissionIdList().stream().anyMatch(finalPermissionIds::contains)).collect(Collectors.toList());
        if (list.size() == 0) return list;
        //隐藏过滤
        list = list.stream().filter(x -> x.getHide().equals(0)).collect(Collectors.toList());
        if (list.size() == 0) return list;
        //商场相关的过滤
        if (mallId != null && mallId > 0) {
            //CRM类型过滤
            var crmType = getCrmType(mallId);
            if (crmType != null) {
                list = list.stream().filter(x -> {
                    if (x.getCrmType() == null || x.getCrmType().size() == 0) return true;
                    return x.getCrmType().contains(crmType);
                }).collect(Collectors.toList());
            }
            if (list.size() == 0) return list;
            //项目展示范围过滤
            list = list.stream().filter(x -> {
                if (x.getRangeType() == null || x.getRangeType() == 0 ||
                        x.getMallIdList() == null || x.getMallIdList().size() == 0)
                    return true;
                if (x.getRangeType() == 1 && !x.getMallIdList().contains(mallId))
                    return true;
                if (x.getRangeType() == 2 && x.getMallIdList().contains(mallId))
                    return true;
                return false;
            }).collect(Collectors.toList());
            if (list.size() == 0) return list;
            //维保过滤
        }
        //维保过滤
        var hasMaintControl = list.stream().anyMatch(x -> StringUtils.isNotBlank(x.getProdCode()));
        if (hasMaintControl) {
            if ((groupId != null && groupId > 0) || (mallId != null && mallId > 0)) {
                try {
                    var request = new GetMaintRequest();
                    request.setGroupId(groupId);
                    request.setMallId(mallId);
                    var maintResult = pMSServiceClient.getMaintList(request);
                    if (maintResult.code == 1 && maintResult.data != null) {
                        var maintList = maintResult.data.getData();
                        var effectMaintList = maintList.stream().filter(x -> x.getProdStatus() == 1).collect(Collectors.toList());
                        var effectCodes = effectMaintList.stream().map(MaintSimDTO::getProdCode).collect(Collectors.toList());
                        list = list.stream().filter(x -> StringUtils.isBlank(x.getProdCode()) || effectCodes.contains(x.getProdCode())).collect(Collectors.toList());
                        if (list.size() == 0) return list;
                    }

                } catch (Exception ignore) {
                }
            }
        }


        return list;
    }

    /**
     * 获取商场crm类型
     */
    private Integer getCrmType(long mallId) {
        Integer crmType = null;
        try {
            var req = new GetMallCardSettingRequest();
            req.setMallId(mallId);
            var result = clientUserApi.getMallCardSetting(req);
            if (result.code == 1) {
                return result.data.getCrmType();
            }

        } catch (Exception ignored) {
        }
        return crmType;
    }

    /**
     * 菜单地址替换
     */
    private String replaceUrl(String url, Long groupId, Long subGroupId, Long mallId, Long shopId) {
        if (StringUtils.isBlank(url)) return url;
        url = url.replace("&amp;","&");
        if (mallId != null && mallId > 0) {
            url = url.replace("{mallID}", mallId.toString());
        }
        if (shopId != null && shopId > 0) {
            url = url.replace("{shopID}", shopId.toString());
        }
        if (groupId != null && groupId > 0) {
            url = url.replace("{mgroupID}", groupId.toString());
        }
        if (subGroupId != null && subGroupId > 0) {
            url = url.replace("{subgroupID}", subGroupId.toString());
        }
        return url;
    }

    /**
     * 递归出菜单结构
     */
    private void createMenu2DtoList(List<Menu2DTO> dtoListReturn, List<Menu2DTO> dtoList) {
        for (var dto : dtoListReturn) {
            var childList = dtoList.stream().filter(x -> x.getParentId() != null && x.getParentId().equals(dto.getId())).collect(Collectors.toList());
            if (childList.size() > 0) {
                createMenu2DtoList(childList, dtoList);
            }
            dto.setChildMenuList(childList);
        }
    }

    //region 同步xml数据到db  完了之后可以删除
    public void syncMenu(@NotNull SyncMenu2Request request, String requestUrl) throws BizException, Exception {
        var menuData = menuDao.getMenu(request.getAppId(), request.getSiteId());
        if (menuData == null || menuData.getMenuXml().isBlank()) {
            throw new BizException(ExceptionEnum.MENU_DATA_IS_NULL);
        }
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
        createSysMenuList(request.getAppId(), request.getAppName(),request.getNewAppId(), null, menuNodeList, siteList, 2);

    }

    private void createSysMenuList(Integer appId, String appName,Integer newAppId, SysMenu parentMenu, NodeList menuNodeList, List<Site> siteList, Integer menuType) {
        for (int i = 0; i < menuNodeList.getLength(); i++) {
            SysMenu menu = new SysMenu();
            Node node = menuNodeList.item(i);
            if (node.getNodeType() == Node.ELEMENT_NODE) {
                NamedNodeMap nodeMap = node.getAttributes();
                var title = getNodeValue(nodeMap, "title");
                if (StringUtils.isBlank(title)) {
                    if (node.hasChildNodes()) {
                        var childNodes = node.getChildNodes();
                        createSysMenuList(appId, appName, newAppId,menu, childNodes, siteList, 1);
                    }
                    continue;
                }
                menu.setAppId(newAppId);
                menu.setAppName(appName);
                menu.setName(title);
                menu.setDesc(title);
                menu.setMenuType(menuType);
                menu.setRank(i + 1);
                var target = getNodeValue(nodeMap, "target");
                menu.setTarget("_blank".equals(target) ? 2 : 1);
                var display = getNodeValue(nodeMap, "isDisPlay");
                menu.setHide("0".equals(display) ? 1 : 0);
                var siteIdStr = getNodeValue(nodeMap, "siteID");
                if (StringUtils.isNotBlank(siteIdStr)) {
                    var siteId = Long.parseLong(siteIdStr);
                    List<Long> listSiteId = new ArrayList<>();
                    listSiteId.add(siteId);
                    menu.setSiteIdList(listSiteId);
                    var siteDomain = siteList.stream().filter(x -> x.getId() == siteId).findFirst();
                    if (siteDomain.isPresent()) {
                        var site = siteDomain.get();
                        var domain = site.getDomainName();
                        if (!domain.endsWith("/")) {
                            site.setDomainName(domain + "/");
                        }
                        if (!domain.startsWith("http") && domain.startsWith("://")) {
                            site.setDomainName("https" + domain);
                        }
                        menu.setUrl(site.getDomainName());
                    }
                }
                var url = getNodeValue(nodeMap, "url");
                if (StringUtils.isNotBlank(url)) {
                    menu.setUrl(menu.getUrl() + url);
                }
                menu.setRangeType(1);
                menu.setMaintControl(0);
                if (parentMenu != null) {
                    menu.setParentId(parentMenu.getId());
                }
                menu.setStatus(1);
                sysMenuDao.saveSysMenu(menu);
                if (node.hasChildNodes()) {
                    var childNodes = node.getChildNodes();
                    createSysMenuList(appId, appName,newAppId, menu, childNodes, siteList, 1);
                }
            }
        }
    }

    private String getNodeValue(NamedNodeMap nodeMap, String name) {
        var nameNode = nodeMap.getNamedItem(name);
        if (nameNode == null) {
            return "";
        } else {
            return nameNode.getNodeValue();
        }
    }
    //endregion

    //region 根据AppID查询菜单列表（结合菜单权限）

    /**
     * 根据AppID查询菜单列表（结合菜单权限）
     */
    public List<SysMenuPermissionDTO> getSysMenuPermissionListByAppId(GetSysMenuPermissionRequest request) {
        var appId = request.getAppId();
        var permissionConfigId = request.getPermissionConfigId();
        var sysMenuList = sysMenuDao.getSysMenuListByAppId(appId);
        var sysPermissionList = sysPermissionDao.getSysPermissionList(appId, permissionConfigId);
        var menuDtoList = ModelConverter.toVos(sysMenuList, SysMenuPermissionDTO.class);
        var permissionDtoList = ModelConverter.toVos(sysPermissionList, SysMenuPermissionDTO.class);
        //递归出菜单结构
        var returnList = menuDtoList.stream().filter(x -> x.getParentId() == null || x.getParentId().equals(0L)).collect(Collectors.toList());
        createSysMenuPermissionDtoList(returnList, menuDtoList, permissionDtoList);
        return returnList;
    }

    private void createSysMenuPermissionDtoList(List<SysMenuPermissionDTO> dtoListReturn, List<SysMenuPermissionDTO> menuList, List<SysMenuPermissionDTO> permissionDtoList) {
        for (var dto : dtoListReturn) {
            var childList = menuList.stream().filter(x -> x.getParentId() != null && x.getParentId().equals(dto.getId())).collect(Collectors.toList());
            if (childList.size() > 0) {
                createSysMenuPermissionDtoList(childList, menuList, permissionDtoList);
            } else {
                childList = permissionDtoList.stream().filter(x -> x.getMenuId().equals(dto.getId())).collect(Collectors.toList());
            }
            dto.setChildren(childList);
        }
    }
    //endregion
}
