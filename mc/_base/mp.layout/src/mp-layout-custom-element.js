/**
 * MP Layout 自定义元素主入口
 * 按模块化思想拆分后的主文件
 */

// 导入各模块
import { Http } from './http.js';
import { initJQuery } from './ajax-error-handler.js';
import { formatImgUrl, openIconUrl, closeIconUrl, arrowIconUrl, defaultAvatar, firstRenderFlag, initSubItemsFlag, getUrlParam } from './utils.js';
import { layoutStyles, hostGlobalStyles } from './styles.js';
import { renderMenuItems, renderType1Sidebar, renderType2Sidebar, renderUserInfo, renderMallShopInfo, renderMallName, getMallIdFromUrl, renderSubMenu, renderSubMenuItem } from './menu-renderer.js';
import { getCurrentRoute, isRouteMatch, findMatchingMenuItem, findTopLevelMenu, processUrlTemplate, overrideHistoryMethods } from './route-handler.js';
import { addMenuEventListeners, bindSideMenuEvent, bindSubMenuItem1Events, bindCollapseButton, expandMenuPath } from './event-handler.js';
import { APP_BASE_URL } from './config.js';
import './permissions.js'

class MPLayoutElement extends HTMLElement {
  constructor() {
    super();

    // 创建 Shadow DOM 以实现样式封装
    this.attachShadow({ mode: "open" });
    this.http = new Http("");
    this.menuList = [];
    this.userInfo = {};
    this.menuConfig = { menuList: [], sysMenuType: 1 };
    this.isCollapsed = true; // 添加折叠状态
    this.activeMenuItem = null; // 添加选中菜单项状态
    this.expandedSubMenuItems = new Set(); // 添加子菜单展开状态管理
    this.currentRoute = ""; // 当前路由
    this.currentMenuParams = ""; // 当前影响菜单的路由参数快照（projectId/mgroupID/orgId）
    this.topLevelMenu = "";
    this.matchedMenuItem = null; // 路由匹配的菜单项
    this.mallShopInfo = {}; // 商场商户信息
    this.mallBasicInfo = {}; // 商场基础信息
    
    // 使用 ref 来保持全局标志的引用（使其可被修改）
    this.firstRenderFlagRef = { current: true };
    this.initSubItemsFlagRef = { current: true };
  }

  // 声明需要监听变化的属性（必须写，否则属性变化不触发回调）
  static get observedAttributes() {
    return ["app-id", "menu-identify", 'shop-id', 'side-menu-bg-color', 'side-menu-active-bg-color', 'side-menu-text-color', 'side-menu-active-text-color', 'site-id']; // 要监听的属性名列表
  }

  // 获取侧边菜单样式配置
  getSideMenuStyles() {
    return {
      bgColor: this.getAttribute('side-menu-bg-color') || '',
      activeBgColor: this.getAttribute('side-menu-active-bg-color') || '',
      textColor: this.getAttribute('side-menu-text-color') || '',
      activeTextColor: this.getAttribute('side-menu-active-text-color') || '',
      subMenuActiveTextColor: this.getAttribute('side-sub-menu-active-text-color') || ''
    };
  }

  // 渲染方法
  render() {
    const one = this.menuConfig.sysMenuType === 1
    this.shadowRoot.innerHTML = `
      <style>
        ${layoutStyles}
      </style>
      
      <div class="mp-layout">
        ${
          this.menuConfig.sysMenuType === 1
            ? renderType1Sidebar(this.menuList, this.menuConfig, this.isCollapsed)
            : renderType2Sidebar(this.menuConfig, this.mallBasicInfo, this.activeMenuItem, this.getSideMenuStyles())
        }

        <div class='mp-layout-main'>
          <div class='mp-layout-header' style="left: ${this.isCollapsed ? (one ? '0' : '90px') : (one ? '200px' : '250px') }">
            <button class="collapse-btn ${this.isCollapsed ? "collapsed" : ""}">
              <img src=${openIconUrl} />
            </button>

            ${this.getAttribute('shop-id') ? '' : renderMallName(this.mallBasicInfo)}
            ${this.getAttribute('shop-id') ? renderMallShopInfo(this.mallShopInfo) : ''}
            ${renderUserInfo(this.userInfo)}
          </div>

          <div class='mp-layout-content'>
            <slot></slot>
          </div>

        </div>
      </div>
    `;

    // 添加菜单点击事件监听
    addMenuEventListeners(this.shadowRoot, this.dispatchEvent.bind(this), this.getAttribute.bind(this));

    // 绑定折叠按钮事件
    bindCollapseButton(this.shadowRoot, this.toggleSidebar.bind(this));

    // 如果是二级菜单类型，绑定侧边栏菜单事件
    if (this.menuConfig.sysMenuType === 2) {
      bindSideMenuEvent(this.shadowRoot, this.menuConfig, this.handleMenuItemClick.bind(this));
    }
  }

  // 属性变化时的回调
  attributeChangedCallback(name, oldValue, newValue) {
    if (oldValue !== newValue) {
      this[name] = newValue;
      if (name === "app-id") {
        setTimeout(() => {
          this.getMenu();
        }, 100);
      } else if (name === "shop-id") {
        this.getMallShopInfo();
      }

      if(name === 'site-id') {
        const siteIdValue = newValue;
        if (siteIdValue) {
          // 将 site-id 字符串转换为数组并调用权限初始化
          const siteIds = siteIdValue.split(',').map(id => id.trim());
          localStorage.setItem('siteIds', JSON.stringify(siteIds));
          window.initPermissionSystem(siteIds);
        }
      }
    }
  }

  // 组件连接DOM时的生命周期回调
  connectedCallback() {
    // 注入需要作用于宿主应用的全局样式(Shadow DOM 内部无法影响宿主 DOM)
    this.injectHostGlobalStyles();

    // 加载 jQuery 并初始化异常处理
    initJQuery().catch(err => {
      console.error('Failed to initialize jQuery:', err);
    });
    this.startRouteListening();
  }

  // 组件从DOM移除时的生命周期回调
  disconnectedCallback() {
    // 清理注入到宿主的全局样式
    this.removeHostGlobalStyles();
  }

  // 将宿主全局样式注入到 document.head(全局仅注入一次)
  injectHostGlobalStyles() {
    const STYLE_ID = 'mp-layout-host-global-styles';
    if (document.getElementById(STYLE_ID)) return;
    const styleEl = document.createElement('style');
    styleEl.id = STYLE_ID;
    styleEl.textContent = hostGlobalStyles;
    document.head.appendChild(styleEl);
  }

  // 移除注入到宿主的全局样式(仅在页面上不再存在该组件实例时移除)
  removeHostGlobalStyles() {
    const STYLE_ID = 'mp-layout-host-global-styles';
    if (document.querySelector('mp-layout')) return;
    const styleEl = document.getElementById(STYLE_ID);
    if (styleEl) styleEl.remove();
  }

  // 开始监听路由变化
  startRouteListening() {
    // 重写 history.pushState 和 replaceState 来触发自定义事件
    overrideHistoryMethods();

    // 监听自定义的 history 变化事件
    window.addEventListener("historychange", () => {
      this.handleRouteChange();
    });

    // 初始路由匹配
    this.handleRouteChange();
  }

  // 处理路由变化
  handleRouteChange() {
    const newRoute = getCurrentRoute();
    if (this.currentRoute !== newRoute) {
      this.currentRoute = newRoute;
      this.matchRouteAndHighlight();
    }

    // 监听影响菜单的路由参数（projectId/mgroupID/orgId）变化，变化时重新请求菜单
    const newMenuParams = this.getMenuParamsSnapshot();
    if (this.currentMenuParams !== newMenuParams) {
      const isFirst = this.currentMenuParams === "";
      this.currentMenuParams = newMenuParams;
      if (!isFirst) {
        this.getMenu();
      }
    }
  }

  // 读取影响菜单请求的路由参数快照
  getMenuParamsSnapshot() {
    const projectId = getUrlParam() || getUrlParam('projectId');
    const mGroupId = getUrlParam('mgroupID') || getUrlParam('orgId');
    return `${projectId}|${mGroupId}`;
  }

  // 路由匹配和高亮
  matchRouteAndHighlight() {
    const matchedItem = findMatchingMenuItem(this.currentRoute, this.menuList);

    if (matchedItem) {
      this.highlightMenuItem(matchedItem);
    }
  }

  // 高亮匹配的菜单项
  highlightMenuItem(matchedItem) {
    this.matchedMenuItem = matchedItem;

    // 找到对应的顶级菜单
    const topLevelMenu = findTopLevelMenu(matchedItem, this.menuConfig);
    if (topLevelMenu) {
      const submenuList = this.shadowRoot.querySelectorAll(".menu-item");

      for (const menuItem of submenuList) {
        const menuId = menuItem.getAttribute("data-menu-id");

        const submenu = menuItem.querySelector(".submenu");
        const subMenuItems = submenu?.querySelectorAll(".submenu-item");
        if (subMenuItems) {
          for (const subMenuItem of subMenuItems) {
            const _menuId = subMenuItem.getAttribute("data-menu-id");
            if (matchedItem.id == _menuId) {
              subMenuItem.classList.add("route-active");
            } else {
              subMenuItem.classList.remove("route-active");
            }
          }
        }

        const toggleIcon = menuItem?.querySelector(".toggle-icon");
        const span = menuItem.querySelector(".menu-icon");

        if (menuId == topLevelMenu.id) {
          menuItem.classList.add("active");
          if (span) {
            // span.style.background = `url(${formatImgUrl(
            //   "",
            //   topLevelMenu.icon,
            //   40,
            //   40
            // )}) left top 2px / auto 80% no-repeat`;
            span.style.background = `url(${formatImgUrl(
              "",
              topLevelMenu.icon,
              40,
              40
            )}) right top 2px / auto 80% no-repeat`;
          }

          toggleIcon?.classList.add("expanded");
          submenu?.classList.add("expanded");
          // this.expandedSubMenuItems.add(menuId);
          this.activeMenuItem = topLevelMenu;
        } else {
          if (span) {
            span.style = span.getAttribute("style").replace("left", "right");
          }

          menuItem.classList.remove("active");
          toggleIcon?.classList.remove("expanded");
          submenu?.classList.remove("expanded");
        }
      }
      // 设置活跃菜单项
      this.setActiveMenuItem(topLevelMenu);
      if (this.initSubItemsFlagRef.current) {
        this.renderSubMenu();
      }
      this.initSubItemsFlagRef.current = false;
      // 展开对应的子菜单路径
      expandMenuPath(this.shadowRoot, matchedItem?.parentId);
    }
  }

  get(className) {
    return this.shadowRoot.querySelector(className);
  }

  /**
   * 异步获取菜单数据并渲染
   * @async
   * @returns {Promise<void>}
   */
  async getMenu() {
    const appId = this.getAttribute("app-id");
    const shopId = this.getAttribute("shop-id")
    if (appId == null) return;
    const data = { appId }
    if ( shopId !== '0' && shopId ) {
      data.shopId = shopId
    }

    if ( getUrlParam('orgId') ) {
      data.appId = 9
    }
    
    const mGroupId = getUrlParam('mgroupID') || getUrlParam('groupId');
    if ( mGroupId ) {
      data.groupId = mGroupId
      data.appId = 16
    }
    
    const mallId = getUrlParam() || getUrlParam('projectId');
    if ( mallId ) {
      data.mallId = mallId
      data.appId = 5
    }
    
    const appId1 = getUrlParam('appId')
    if ( appId1 ) {
      data.appId = appId1
    }

    const res = await this.http.post("/api/pmsn/frame/get/menu2", data);
    this.menuList = res.menuList;
    this.menuConfig = res;

    // 触发自定义事件，抛出菜单列表
    this.dispatchEvent(
      new CustomEvent("menu-loaded", {
        detail: { menuList: res.menuList },
        bubbles: true,
        composed: true,
      })
    );

    // 设置默认活跃菜单项
    this.setActiveMenuItem(res.menuList[0]);

    if (this.firstRenderFlagRef.current) {
      await this.getCurr();
      await this.getMallBasicInfo();
      await this.getMallShopInfo();
    }

    // 获取数据后重新渲染
    this.render();

    // 渲染完成后进行路由匹配
    setTimeout(() => {
      this.matchRouteAndHighlight();
    }, 100);
  }

  /**
   * 异步获取当前账户信息并缓存到 userInfo
   * @returns {Promise<void>}
   */
  async getCurr() {
    const res = await this.http.post("/api/pmsn/account/get/curr", {});
    this.userInfo = res;
  }

  /**
   * 异步获取商场基础信息
   * @returns {Promise<void>}
   */
  async getMallBasicInfo() {
    try {
      const mallId = getMallIdFromUrl();
      if (!mallId) {
        console.warn("未找到 mallId，跳过获取商场基础信息");
        return;
      }
      const res = await this.http.getMallBasicInfo(mallId);
      this.mallBasicInfo = res || {};
    } catch (error) {
      console.error("获取商场基础信息失败:", error);
      this.mallBasicInfo = {};
    }
  }

  /**
   * 异步获取商场商户信息
   * @returns {Promise<void>}
   */
  async getMallShopInfo() {
    try {
      // 优先从属性获取 shopId，其次从 userInfo 获取
      const shopId = this.getAttribute('shop-id') || this.userInfo?.ShopId || this.userInfo?.shopId;
      if (!shopId) {
        console.warn("未找到 shopId，跳过获取商场商户信息");
        return;
      }
      const res = await this.http.getMallShopInfo(shopId);
      this.mallShopInfo = res || {};
    } catch (error) {
      console.error("获取商场商户信息失败:", error);
      this.mallShopInfo = {};
    }
  }

  // 切换侧边栏折叠状态
  toggleSidebar(flag) {
    this.isCollapsed = flag ?? !this.isCollapsed;

    // 动态控制侧边栏和按钮的 collapsed 类
    const sidebar = this.shadowRoot.querySelector(".mp-layout-side");
    if ( !sidebar ) return
    const collapseBtn = this.shadowRoot.querySelector(".collapse-btn");
    const header = this.shadowRoot.querySelector('.mp-layout-header')
    const img = collapseBtn?.querySelector("img");

    if (this.isCollapsed) {
      // 关闭侧边栏 - 添加 collapsed 类
      sidebar.classList.add("collapsed");
      if ( collapseBtn ) {
        collapseBtn.classList.add("collapsed");
      }
      // header.style.left = '90px'
      header.style.left = this.menuConfig.sysMenuType === 1 ? '0' : '90px'
      img.src = openIconUrl;
    } else {
      // 打开侧边栏 - 移除 collapsed 类
      sidebar.classList.remove("collapsed");
      if ( collapseBtn ) {
        collapseBtn.classList.remove("collapsed");
      }
      // header.style.left = '240px'
      header.style.left = this.menuConfig.sysMenuType === 1 ? '200px' : '240px'
      img.src = closeIconUrl;
    }
  }

  // 处理菜单项点击事件
  handleMenuItemClick(menuItem) {
    this.setActiveMenuItem(menuItem);
    this.renderSubMenu(); // 重新渲染子菜单
  }

  setActiveMenuItem(menuItem) {
    this.activeMenuItem = menuItem;
    setTimeout(() => {
      this.toggleSidebar(!menuItem.childMenuList?.length);

      const collapseBtn = this.shadowRoot.querySelector(".collapse-btn");
      if ( !collapseBtn ) return

      collapseBtn.style.display = menuItem.childMenuList?.length
        ? "block"
        : "none";
    }, 200);
  }

  // 检查菜单项是否为活跃状态（路由匹配）
  isMenuItemActive(menuItem) {
    if (!this.currentRoute || !menuItem.url) {
      return false;
    }

    const processedUrl = processUrlTemplate(menuItem.url);
    return isRouteMatch(processedUrl, this.currentRoute, menuItem);
  }

  // 渲染子菜单
  renderSubMenu() {
    const menuList2 = this.shadowRoot.querySelector(".menu-list-2");

    if (menuList2 && this.activeMenuItem && this.activeMenuItem.childMenuList) {
      let logoHost = APP_BASE_URL;
      try {
        logoHost = `//${new URL(APP_BASE_URL).host}`;
      } catch (_) {
        logoHost = APP_BASE_URL;
      }
      menuList2.innerHTML = `
        <a class='logo' href='${logoHost}'>
          <img src=${formatImgUrl("", this.menuConfig.nameIcon, 150, 60)} />
        </a>

        <ul class="submenu-list">
          ${this.activeMenuItem.childMenuList
            .map((childItem) => this.renderSubMenuItem(childItem))
            .join("")}
        </ul>
      `;

      // 子菜单渲染完成后，绑定事件监听器
      bindSubMenuItem1Events(
        this.shadowRoot,
        this.expandedSubMenuItems,
        this.dispatchEvent.bind(this),
        this.getAttribute.bind(this),
        this.firstRenderFlagRef
      );
    } else if (menuList2) {
      menuList2.innerHTML =
        '<div class="no-submenu">请选择有子菜单的菜单项</div>';
    }
  }

  // 渲染子菜单项（支持递归和多层级）二列菜单
  renderSubMenuItem(childItem, level = 0) {
    const childMenuId = childItem.id;
    const childMenuName = childItem.name || "未命名子菜单";
    const hasChildren =
      childItem.childMenuList && childItem.childMenuList.length > 0;
    const isExpanded = this.expandedSubMenuItems.has(childMenuId);
    const isActive = this.isMenuItemActive(childItem);
    if ( isActive && childItem?.parentId ) {
      this.expandedSubMenuItems.add(String(childItem.parentId));
    }
    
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
                this.renderSubMenuItem(grandChild, level + 1)
              )
              .join("")}
          </ul>
        `
            : ""
        }
      </li>
    `;
  }
}

// 注册自定义元素
window.customElements.define("mp-layout", MPLayoutElement);