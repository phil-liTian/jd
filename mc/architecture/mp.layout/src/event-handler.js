/**
 * 事件处理模块
 */

import { formatImgUrl } from './utils.js';
import { processUrlTemplate } from './route-handler.js';

// menu-identify 黑名单关键词：命中则为 .net 站点 MPA 应用
export const IGNORE_MENU_IDENTIFY_KEYWORDS = [
  'catcoupon', 'content', 'coupon', 'hui', 'incentive', 'invite',
  'liteapp', 'map', 'mp', 'pay', 'park', 'transfer', 'tuan', 'user', 'vip',
];

export function isMenuIdentifyIgnored(menuIdentify) {
  if (!menuIdentify) return true;
  const lower = menuIdentify.toLowerCase();
  return IGNORE_MENU_IDENTIFY_KEYWORDS.some(keyword => lower.includes(keyword));
}

// 添加菜单事件监听（一级菜单）
export function addMenuEventListeners(shadowRoot, dispatchEvent, getAttribute, layout) {
  // 处理有子菜单的菜单项点击（折叠/展开功能）
  const menuHeaders = shadowRoot.querySelectorAll(".menu-header");
  menuHeaders.forEach((header) => {
    header.addEventListener("click", (e) => {
      // 如果点击的是链接，阻止默认行为
      const menuItem = header.closest(".menu-item.has-children");
      const submenu = menuItem.querySelector(".submenu");
      const toggleIcon = header.querySelector(".toggle-icon");

      // 切换折叠状态
      const isExpanded = submenu.classList.contains("expanded");

      if (isExpanded) {
        // 折叠
        submenu.classList.remove("expanded");
        toggleIcon.classList.remove("expanded");
      } else {
        // 展开
        submenu.classList.add("expanded");
        toggleIcon.classList.add("expanded");
      }

      const menuLink = header.querySelector("a");
      const menuId = menuLink.getAttribute("data-id");
      const menuName = menuLink.textContent;

      // 触发自定义事件
      dispatchEvent(
        new CustomEvent("menu-toggle", {
          detail: {
            menuId: menuId,
            menuName: menuName,
            expanded: !isExpanded,
            originalEvent: e,
          },
          bubbles: true,
        })
      );
    });
  });

  // 处理单级菜单项点击
  const singleMenuItems = shadowRoot.querySelectorAll(
    ".menu-item.single-item a"
  );

  singleMenuItems.forEach((item) => {
    item.addEventListener("click", (e) => {
      const menuId = item.getAttribute("data-id");
      const menuName = item.textContent;
      // 触发自定义事件
      dispatchEvent(
        new CustomEvent("menu-click", {
          detail: {
            menuId: menuId,
            menuName: menuName,
            originalEvent: e,
          },
          bubbles: true,
        })
      );
    });
  });

  // 处理子菜单项点击
  const submenuItems = shadowRoot.querySelectorAll(".submenu-item a");

  submenuItems.forEach((item) => {
    item.addEventListener("click", (e) => {
      const menuId = item.getAttribute("data-id");
      const _href = item.getAttribute("href");
      const menuIdentify = getAttribute("menu-identify");
      const menuName = item.textContent;
      if (_href.includes(menuIdentify) && !isMenuIdentifyIgnored(menuIdentify)) {
        layout.initSubItemsFlagRef.current = false;
        e.preventDefault();
        // 触发自定义事件
        dispatchEvent(
          new CustomEvent("submenu-click", {
            detail: {
              menuId: menuId,
              menuName: menuName,
              originalEvent: e,
              url: _href,
            },
            bubbles: true,
          })
        );
      }
    });
  });
}

// 绑定侧边栏菜单点击事件（二级菜单）
export function bindSideMenuEvent(shadowRoot, menuConfig, handleMenuItemClick) {
  const sideMenuList = shadowRoot.querySelector(".side-menu-list");

  if (sideMenuList) {
    sideMenuList.addEventListener("click", (e) => {
      const menuItem = e.target.closest(".menu-item");

      if (menuItem) {
        const menuId = menuItem.getAttribute("data-menu-id");
        const hasChildren = menuItem.getAttribute("data-has-children");

        // 找到对应的菜单项数据
        const menuData = menuConfig.menuList.find(
          (item) => item.id == menuId
        );

        if (menuData) {
          handleMenuItemClick(menuData);

          // 更新active状态
          sideMenuList.querySelectorAll(".menu-item").forEach((item) => {
            const span = item.querySelector(".menu-icon");
            const itemMenuId = item.getAttribute("data-menu-id");

            // 获取对应菜单项的数据
            const currentMenuData = menuConfig.menuList.find(
              (item) => item.id == itemMenuId
            );

            if (currentMenuData && currentMenuData.icon) {
              if (item === menuItem) {
                const url = span.getAttribute("data-url");

                if (url && hasChildren === "false") {
                  window.location.href = processUrlTemplate(url);
                }

                // 点击的菜单项使用 left top
                span.style.background = `url(${formatImgUrl(
                  "",
                  currentMenuData.icon,
                  100,
                  100
                )}) left top 0px / auto 80% no-repeat`;
              } else {
                // 其他菜单项使用 right top
                span.style.background = `url(${formatImgUrl(
                  "",
                  currentMenuData.icon,
                  100,
                  100
                )}) right top 0px / auto 80% no-repeat`;
              }
            }

            item.classList.remove("active");
          });
          menuItem.classList.add("active");
        }
      }
    });
  }
}

// 绑定submenu-item1的事件监听器（二级菜单子项）
export function bindSubMenuItem1Events(shadowRoot, expandedSubMenuItems, dispatchEvent, getAttribute, firstRenderFlagRef, layout) {
  const menuList2 = shadowRoot.querySelector(".menu-list-2");
  if (!menuList2 || !firstRenderFlagRef.current) return;

  // 使用事件委托处理submenu-item1的点击事件
  menuList2.addEventListener("click", (e) => {
    const submenuItem1 = e.target.closest(".submenu-item1");
    if (submenuItem1) {
      e.stopPropagation();

      const subMenuItem1 = e.target.parentNode?.parentNode?.parentNode?.parentNode?.parentNode;
      if (subMenuItem1 && e.target.href !== 'javascript:void(0)') {
        
        let submenuItem1All = subMenuItem1.querySelectorAll(".expanded .submenu-item1");

        if ( !submenuItem1All.length ) {
          submenuItem1All = subMenuItem1.querySelectorAll('.route-active')
        }
        for (const item of submenuItem1All) {
          item.classList.remove("route-active");
        }
      }

      // submenuItem1.classList.add("route-active");

      const menuId = submenuItem1.getAttribute("data-menu-id");
      const level = submenuItem1.getAttribute("data-level");
      const linkElement = submenuItem1.querySelector("a");
      const menuName = linkElement
        ? linkElement.textContent.trim()
        : "未知菜单";
      const hasChildren = submenuItem1.classList.contains("has-children");
      if (hasChildren) {
        // 处理有子菜单的展开/收起
        const isExpanded = expandedSubMenuItems.has(menuId);

        if (isExpanded) {
          expandedSubMenuItems.delete(menuId);
        } else {
          expandedSubMenuItems.add(menuId);
        }

        // 直接操作DOM元素的class，而不是重新渲染
        const childrenUl = submenuItem1.querySelector(".submenu-children");
        const toggleIcon = submenuItem1.querySelector(".toggle-icon");
        if (childrenUl) {
          if (isExpanded) {
            childrenUl.classList.remove("expanded");
          } else {
            childrenUl.classList.add("expanded");
          }
        }

        if (toggleIcon) {
          if (isExpanded) {
            toggleIcon.classList.remove("expanded");
          } else {
            toggleIcon.classList.add("expanded");
          }
        }
      } else {
        const _href = submenuItem1.querySelector("a").getAttribute("href");
        const menuIdentify = getAttribute("menu-identify");
        submenuItem1.classList.add("route-active");
        if (_href.includes(menuIdentify) && !isMenuIdentifyIgnored(menuIdentify)) {
          e.preventDefault();
          layout.initSubItemsFlagRef.current = false;

          // 处理无子菜单的普通点击 - 触发自定义事件
          dispatchEvent(
            new CustomEvent("submenu-click", {
              detail: {
                menuId: menuId,
                menuName: menuName,
                level: level,
                originalEvent: e,
                url: _href,
              },
              bubbles: true,
            })
          );
        }
      }
    }
  });

  firstRenderFlagRef.current = false;
}

// 绑定折叠按钮事件
export function bindCollapseButton(shadowRoot, toggleSidebar) {
  const collapseBtn = shadowRoot.querySelector(".collapse-btn");
  if (collapseBtn) {
    collapseBtn.addEventListener("click", () => toggleSidebar());
  }
}

// 展开菜单路径
export function expandMenuPath(shadowRoot, parentId) {
  const subMenuItem1 = shadowRoot.querySelector(
    `[data-menu-id="${parentId}"]`
  );
  if (!subMenuItem1) return;
  const toggleIcon = subMenuItem1?.querySelector(".toggle-icon");
  const submenuChildren = subMenuItem1?.querySelector(".submenu-children");
  const submenu = subMenuItem1?.querySelector(".submenu");
  // const headerMenu = subMenuItem1?.querySelector(".submenu-header");

  toggleIcon?.classList.add("expanded");
  submenuChildren?.classList.add("expanded");
  // headerMenu?.classList.add("active");
  submenu?.classList.add("expanded");
}