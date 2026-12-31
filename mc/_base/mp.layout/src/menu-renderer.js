/**
 * 菜单渲染模块
 */

import { formatImgUrl, arrowIconUrl, defaultAvatar } from './utils.js';
import { processUrlTemplate } from './route-handler.js';
import {
  APP_BASE_URL,
  IMAGE_BASE_URL,
  buildLogoutUrl,
} from './config.js';

// 默认 logo（侧边栏 sysMenuType === 2 时使用）
const defaultLogo = `${IMAGE_BASE_URL}/sp_mall/62ncbf2e-07f8-4786-b09e-df0e3411031e.png`;

// 从完整 URL 中提取 host（兼容带或不带协议的情况）
function hostOf(url) {
  try {
    return new URL(url).host;
  } catch (_) {
    return String(url).replace(/^\/\//, "").split("/")[0];
  }
}

// 渲染菜单项（支持递归渲染子菜单）, 只有一级菜单的时候
export function renderMenuItems(menuList, level = 0) {
  return menuList
    .map((menu) => {
      const menuId = menu.id || menu.menuId;
      const menuName =
        menu.name || menu.title || menu.menuName || "未命名菜单";
      const hasChildren = menu.childMenuList && menu.childMenuList.length > 0;

      if (hasChildren) {
        return `
        <li class="menu-item has-children" data-menu-id="${menuId}">
          <div class="menu-header">
            ${
              menu.icon
                ? `<span
              class="menu-icon"
              style="background: url(${formatImgUrl("", menu.icon, 100, 100)}) left top 2px / auto 80% no-repeat"
            ></span>`
                : ""
            }
            ${
              menu.childMenuList.length
                ? `<a data-id="${menuId}">${menuName}</a>`
                : `<a href="${menu.url}" data-id="${menuId}">${menuName}</a>`
            }
            <span class="toggle-icon"> <img src='${arrowIconUrl}'></img> </span>
          </div>
          <div class="submenu">
            <ul class="submenu-list">
              ${menu.childMenuList
                .map((childMenu) => {
                  const childMenuId = childMenu.id;
                  const childMenuName = childMenu.name || "未命名子菜单";

                  return `
                  <li class="submenu-item" data-menu-id="${childMenuId}">
                    <a href="${childMenu.url}" data-id="${childMenuId}">${childMenuName}</a>
                  </li>
                `;
                })
                .join("")}
            </ul>
          </div>
        </li>
      `;
      } else {
        return `
        <li class="menu-item single-item" data-menu-id="${menuId}">
          <a href="javascript:void(0)" data-id="${menuId}">${menuName}</a>
        </li>
      `;
      }
    })
    .join("");
}

// 渲染子菜单项（支持递归和多层级）二列菜单
export function renderSubMenuItem(childItem, level = 0, expandedSubMenuItems, isMenuItemActive, processUrlTemplate) {
  const childMenuId = childItem.id;
  const childMenuName = childItem.name || "未命名子菜单";
  const hasChildren =
    childItem.childMenuList && childItem.childMenuList.length > 0;
  const isExpanded = expandedSubMenuItems.has(childMenuId);
  const isActive = isMenuItemActive(childItem);
  
  let url = childItem.url;
  if (url) {
    url = processUrlTemplate(url);
  }

  return `
    <li class="submenu-item1 ${hasChildren ? "has-children" : ""} ${
    isActive ? "route-active" : ""
  }" data-menu-id="${childMenuId}" data-level="${level}">
      <div class="submenu-header">
        ${
          hasChildren
            ? `<span class="toggle-icon ${isExpanded ? "expanded" : ""}">
                <img src='${arrowIconUrl}'></img>
              </span>`
            : `<span class="toggle-icon"></span>`
        }
        <a href="${url ? url : "javascript:void(0)"}" data-id="${childMenuId}" ${
    isActive ? 'class="route-active"' : ""
  }>${childMenuName}</a>
      </div>
      ${
        hasChildren
          ? `
        <ul class="submenu-children ${isExpanded ? "expanded" : ""}">
          ${childItem.childMenuList
            .map((grandChild) =>
              renderSubMenuItem(grandChild, level + 1, expandedSubMenuItems, isMenuItemActive, processUrlTemplate)
            )
            .join("")}
        </ul>
      `
          : ""
      }
    </li>
  `;
}

// 渲染子菜单
export function renderSubMenu(menuList2, activeMenuItem, menuConfig) {
  if (menuList2 && activeMenuItem && activeMenuItem.childMenuList) {
    menuList2.innerHTML = `
      <a class='logo' href="//${hostOf(APP_BASE_URL)}">
        <img src=${formatImgUrl("", menuConfig.nameIcon, 150, 60)} />
      </a>

      <ul class="submenu-list">
        ${activeMenuItem.childMenuList
          .map((childItem) => renderSubMenuItem(childItem))
          .join("")}
      </ul>
    `;
  } else if (menuList2) {
    menuList2.innerHTML =
      '<div class="no-submenu">请选择有子菜单的菜单项</div>';
  }
}

// 渲染一级菜单（sysMenuType === 1）
export function renderType1Sidebar(menuList, menuConfig, isCollapsed) {
  return `<div class="mp-layout-side mp-layout-side-${
    menuConfig.sysMenuType
  } ${isCollapsed ? "collapsed" : ""}">
      <div class='logo-img' style="cursor: pointer;" onclick="window.open('${APP_BASE_URL}/', '_self')">
        <img
          src="${formatImgUrl("", menuConfig.nameIcon, 150, 50)}"
        />
      </div>
      <ul class="menu-list">
        ${renderMenuItems(menuList)}
      </ul>
    </div>`;
}

// 渲染二级菜单（sysMenuType === 2）
// sideMenuStyles: { bgColor, activeBgColor, textColor, activeTextColor }
export function renderType2Sidebar(menuConfig, mallBasicInfo, activeMenuItem, sideMenuStyles = {}) {
  const processUrl = (url) => {
    const _match = location.search.match(/mallId=(\d+)/);
    const _match1 = location.search.match(/mallID=(\d+)/);
    const _match2 = location.search.match(/mallid=(\d+)/);
    const match = _match || _match1 || _match2;
    const mallId = match ? match[1] : "";

    return url.replace("{mallID}", mallId);
  }

  // 构建自定义样式变量
  const customStyles = [];
  if (sideMenuStyles.bgColor) {
    customStyles.push(`--side-menu-bg-color: ${sideMenuStyles.bgColor};`);
  }
  if (sideMenuStyles.activeBgColor) {
    customStyles.push(`--side-menu-active-bg-color: ${sideMenuStyles.activeBgColor};`);
  }
  if (sideMenuStyles.textColor) {
    customStyles.push(`--side-menu-text-color: ${sideMenuStyles.textColor};`);
  }
  if (sideMenuStyles.activeTextColor) {
    customStyles.push(`--side-menu-active-text-color: ${sideMenuStyles.activeTextColor};`);
  }
  if (sideMenuStyles.subMenuActiveTextColor) {
    customStyles.push(`--side-sub-menu-active-text-color: ${sideMenuStyles.subMenuActiveTextColor};`);
  }

  const logo = mallBasicInfo.MallInfo?.logo ? formatImgUrl("", mallBasicInfo.MallInfo.logo || menuConfig.sysIcon, 300, 300) : defaultLogo

  return `<div class="mp-layout-side mp-layout-side-2" ${customStyles.length ? `style="${customStyles.join(' ')}"` : ''}>
      <div class='side-menu'>
        <div class='logo-img-2' style="cursor: pointer;" onclick="window.open('${APP_BASE_URL}/', '_self')">
         <img
            src="${logo}"
          />
        </div>
        <ul class="side-menu-list">
          ${menuConfig.menuList
            .map((item) => {
              const hasChildren =
                item.childMenuList && item.childMenuList.length > 0;
              return `<li
                class="menu-item ${
                  activeMenuItem?.id === item.id ? "active" : ""
                }"
                data-menu-id="${item.id || item.menuId}"
                data-has-children="${hasChildren}"
              >
                <span
                  class="menu-icon"
                  data-url='${
                    item.url ? processUrl(item.url) : ""
                  }'
                  style="background: url(${formatImgUrl(
                    "",
                    item.icon,
                    100,
                    100
                  )}) ${
                activeMenuItem?.id === item.id ? "right" : "right"
                // activeMenuItem?.id === item.id ? "left" : "right"
              } top 2px / auto 80% no-repeat"
                    ></span>
                ${item.name}
              </li>`;
            })
            .join("")}
        </ul>
      </div>

      <div class='menu-list-2'></div>
    </div>`;
}

// 渲染商场商户信息区域
export function renderMallShopInfo(mallShopInfo) {
  const shopName = mallShopInfo?.Name || "";
  
  if (!shopName) {
    return "";
  }
  
  return `
    <div class='mall-shop-info'>
      ${shopName ? `<span class="shop-name">${shopName}</span>` : ""}
    </div>
  `;
}

// 从URL获取mallId（不区分大小写）
export function getMallIdFromUrl() {
  const params = new URLSearchParams(window.location.search);
  for (const [key, value] of params) {
    if (key.toLowerCase() === 'mallid') {
      return value;
    }
  }
  return "";
}

// 渲染商场名称
export function renderMallName(mallBasicInfo) {
  const mallName = mallBasicInfo?.MallInfo?.name || "";
  
  if (!mallName) {
    return "";
  }
  
  return `
    <div class='mall-name-info'>
      <span class="mall-name">${mallName}</span>
    </div>
  `;
}

// 渲染用户信息区域
export function renderUserInfo(userInfo) {
  return `
    <div class='user-info'>
      <div class="user-avatar-container">
        <img src="${
          userInfo?.Avatar || defaultAvatar
        }" alt="用户头像" class="user-avatar">
        <span class="user-name">${userInfo?.Name || "用户"}</span>
        <span class="dropdown-icon">
          <img src='${arrowIconUrl}'></img>
        </span>
      </div>
      <div class="user-dropdown">
        <a href="${APP_BASE_URL}/a/pmsn/Account/Info/"> 个人信息 </a>
        <a href="${APP_BASE_URL}/a/pmsn/Account/Password/"> 修改密码 </a>

        <div > <a href="${buildLogoutUrl()}"> 退出登录 </a> </div>
      </div>
    </div>
  `;
}

// 渲染头部
export function renderHeader(isCollapsed, userInfo, openIconUrl, mallShopInfo) {
  return `
    <div class='mp-layout-header' style="left: 240px">
      <button class="collapse-btn ${isCollapsed ? "collapsed" : ""}">
        <img src=${openIconUrl} />
      </button>
      
      
      ${renderMallShopInfo(mallShopInfo)}
      ${renderUserInfo(userInfo)}
    </div>
  `;
}