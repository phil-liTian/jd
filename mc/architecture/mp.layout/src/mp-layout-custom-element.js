/**
 * MP Layout 自定义元素主入口
 * 按模块化思想拆分后的主文件
 */

// 导入各模块
import { Http } from './http.js';
import { initJQuery } from './ajax-error-handler.js';
import { formatImgUrl, openIconUrl, closeIconUrl, arrowIconUrl, defaultAvatar, firstRenderFlag, initSubItemsFlag, _getCookieVal, _setCookie, timeFn, clearCookie } from './utils.js';
import { layoutStyles } from './styles.js';
import { renderMenuItems, renderType1Sidebar, renderType2Sidebar, renderUserInfo, renderMallShopInfo, renderMallName, getMallIdFromUrl, renderSubMenuItem, getUrlParam } from './menu-renderer.js';
import { getCurrentRoute, isRouteMatch, findMatchingMenuItem, findTopLevelMenu, processUrlTemplate, overrideHistoryMethods } from './route-handler.js';
import { addMenuEventListeners, bindSideMenuEvent, bindSubMenuItem1Events, bindCollapseButton, expandMenuPath, isMenuIdentifyIgnored } from './event-handler.js';
import { DOMAIN_MP } from './config.js';
import './permissions.js'

class MPLayoutElement extends HTMLElement {
  constructor() {
    super();

    // 创建 Shadow DOM 以实现样式封装
    this.attachShadow({ mode: "open" });
    this.http = new Http();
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

    // 自动登出（闲置超时）相关状态
    this.autoLogoutMinute = 0;
    this._autoLogoutTimer = null;
    this._idleMouseHandler = null;
    
    // 使用 ref 来保持全局标志的引用（使其可被修改）
    this.firstRenderFlagRef = { current: true };
    this.initSubItemsFlagRef = { current: true };
  }

  // 声明需要监听变化的属性（必须写，否则属性变化不触发回调）
  static get observedAttributes() {
    return ["app-id", "menu-identify", 'shop-id', 'auth-config', 'side-menu-bg-color', 'side-menu-active-bg-color', 'side-menu-text-color', 'side-menu-active-text-color']; // 要监听的属性名列表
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

            ${(this.getAttribute('shop-id') === '0' || !this.getAttribute('shop-id')) ? renderMallName(this.mallBasicInfo) : ''}
            ${this.getAttribute('shop-id') !== '0' ? renderMallShopInfo(this.mallShopInfo) : ''}
            ${renderUserInfo(this.userInfo)}
          </div>

          <div class='mp-layout-content' ${isMenuIdentifyIgnored(this.getAttribute("menu-identify")) ? "style='padding:10px;'" : ''}>
            <slot></slot>
          </div>

        </div>
      </div>
    `;

    // 添加菜单点击事件监听
    addMenuEventListeners(this.shadowRoot, this.dispatchEvent.bind(this), this.getAttribute.bind(this), this);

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
    }
  }

  // 组件连接DOM时的生命周期回调
  connectedCallback() {
    // 加载 jQuery 并初始化异常处理
    initJQuery().catch(err => {
      console.error('Failed to initialize jQuery:', err);
    });

    this.startRouteListening();
    
    // auth-config 属性作为开关：存在且非 "false" 时启用自动登出
    // if (this.hasAttribute('auth-config') && this.getAttribute('auth-config') !== 'false') {
    // }
    this.getAuthConfig();
  }

  // 组件从DOM移除时清理闲置计时器，避免泄漏
  disconnectedCallback() {
    if (this._autoLogoutTimer) {
      clearInterval(this._autoLogoutTimer);
      this._autoLogoutTimer = null;
    }
    if (this._idleMouseHandler && document.onmousemove === this._idleMouseHandler) {
      document.onmousemove = null;
    }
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
  async handleRouteChange() {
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
      setTimeout(() => {
        this.highlightMenuItem(matchedItem);
      }, 500);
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
            span.style.background = `url(${formatImgUrl(
              "",
              topLevelMenu.icon,
              100,
              100
            )}) left top 2px / auto 80% no-repeat`;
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
      this.initSubItemsFlagRef.current = true;
      // 展开对应的子菜单路径
      expandMenuPath(this.shadowRoot, matchedItem?.parentId);
      
      // 滚动到高亮的菜单项（如果不在可视区内）
      this.scrollActiveMenuIntoView();
    }
  }

  // 滚动到当前高亮的菜单项（如果不在可视区内）
  scrollActiveMenuIntoView() {
    const activeItem = this.shadowRoot.querySelector('.route-active');
    if (!activeItem) return;
    
    // 查找滚动容器（可能是 .menu-list-2 或 .submenu-list）
    const scrollContainer = this.shadowRoot.querySelector('.menu-list-2') || 
                           this.shadowRoot.querySelector('.submenu-list') ||
                           this.shadowRoot.querySelector('.menu-list');
    if (!scrollContainer) return;
    
    // 检查元素是否完全在可视区内
    const containerRect = scrollContainer.getBoundingClientRect();
    const itemRect = activeItem.getBoundingClientRect();
    
    // 判断是否需要滚动
    const isAbove = itemRect.top < containerRect.top;
    const isBelow = itemRect.bottom > containerRect.bottom;
    
    if (isAbove || isBelow) {
      // 元素不在可视区内，滚动到可视区
      activeItem.scrollIntoView({
        behavior: 'smooth',
        block: 'nearest' // 垂直方向就近滚动
      });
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
    const mallId = getUrlParam() || getUrlParam('projectId');
    if ( mallId && !data.shopId) {
      data.mallId = mallId
      data.appId = 5
    }

    const mGroupId = getUrlParam('mgroupID') || getUrlParam('orgId');
    if ( mGroupId && !data.shopId ) {
      data.groupId = mGroupId
      data.appId = 15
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

  /**
   * 获取权限/框架配置，若开启自动登出则启动闲置计时
   * .net 站点 MPA 应用与普通站点使用不同接口
   * @returns {Promise<void>}
   */
  async getAuthConfig() {
    try {
      // const isNet = isMenuIdentifyIgnored(this.getAttribute("menu-identify"));
      // const url = isNet
      //   ? "/api/auth/Frame/Basic/GetAuthConfig"
      //   : "/api/pmsn/frame/authConfig/current";

      const url = "/api/pmsn/frame/authConfig/current";
      const res = (await this.http.get(url)) || {};
      console.log('res', res);
      
      const { autoLogout, autoLogoutMinute } = res;
      if (autoLogout) {
        this.autoLogoutMinute = autoLogoutMinute;
        this._settimeFF();
        _setCookie("_Leisure", new Date());
      }
    } catch (error) {
      console.error("获取自动登出配置失败:", error);
    }
  }

  // 启动闲置检测：鼠标移动刷新活跃时间，超过阈值则清 cookie 并提示重新登录
  _settimeFF() {
    const autoLogoutMinute = this.autoLogoutMinute;

    this._idleMouseHandler = function () {
      if (timeFn(_getCookieVal("_Leisure")) > 5) {
        _setCookie("_Leisure", new Date());
      }
    };
    document.onmousemove = this._idleMouseHandler;

    this._autoLogoutTimer = setInterval(() => {
      if (timeFn(_getCookieVal("_Leisure")) >= parseInt(autoLogoutMinute) * 60) {
        clearInterval(this._autoLogoutTimer);
        this._autoLogoutTimer = null;
        clearCookie(() => {
          this.showAutoLogoutDialog(autoLogoutMinute);
        });
      }
    }, 1000);
  }

  // 展示闲置超时提示弹窗（Shadow DOM 内），点击后跳转登录页
  showAutoLogoutDialog(minute) {
    // 避免重复弹出
    if (this.shadowRoot.querySelector(".auto-logout-mask")) return;

    const mask = document.createElement("div");
    mask.className = "auto-logout-mask";
    mask.innerHTML = `
      <style>
        .auto-logout-mask {
          position: fixed;
          inset: 0;
          background: rgba(0, 0, 0, 0.5);
          z-index: 99999;
          display: flex;
          align-items: center;
          justify-content: center;
        }
        .auto-logout-dialog {
          background: #fff;
          border-radius: 4px;
          width: 420px;
          max-width: 90vw;
          box-shadow: 0 8px 24px rgba(0, 0, 0, 0.2);
          overflow: hidden;
          font-size: 14px;
          color: #303133;
        }
        .auto-logout-title {
          display: flex;
          align-items: center;
          justify-content: space-between;
          padding: 16px 20px;
          font-size: 16px;
          font-weight: 600;
        }
        .auto-logout-close {
          border: none;
          background: transparent;
          color: #909399;
          font-size: 18px;
          line-height: 1;
          cursor: pointer;
          padding: 0;
        }
        .auto-logout-close:hover {
          color: #409eff;
        }
        .auto-logout-message {
          padding: 4px 20px 24px;
          line-height: 1.6;
        }
        .auto-logout-footer {
          padding: 0 20px 20px;
          text-align: right;
        }
        .auto-logout-confirm {
          background: #409eff;
          color: #fff;
          border: none;
          padding: 9px 20px;
          border-radius: 4px;
          cursor: pointer;
          font-size: 14px;
        }
        .auto-logout-confirm:hover {
          background: #66b1ff;
        }
      </style>
      <div class="auto-logout-dialog">
        <div class="auto-logout-title">
          <span>提示</span>
          <button class="auto-logout-close" type="button">×</button>
        </div>
        <div class="auto-logout-message">你已超过${minute}分钟未做任何操作，请重新登录</div>
        <div class="auto-logout-footer">
          <button class="auto-logout-confirm" type="button">确定</button>
        </div>
      </div>
    `;

    this.shadowRoot.appendChild(mask);

    const goLogin = () => {
      const currentPath = window.location.href;
      window.location.href = `${DOMAIN_MP}/a/passport/login?callbackUrl=${encodeURIComponent(currentPath)}`;
    };
    mask.querySelector(".auto-logout-confirm").addEventListener("click", goLogin);
    mask.querySelector(".auto-logout-close").addEventListener("click", goLogin);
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
      header.style.left = this.menuConfig.sysMenuType === 1 ? '0' : '90px'
      img.src = openIconUrl;
    } else {
      // 打开侧边栏 - 移除 collapsed 类
      sidebar.classList.remove("collapsed");
      if ( collapseBtn ) {
        collapseBtn.classList.remove("collapsed");
      }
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
      menuList2.innerHTML = `
        <a class='logo' href='//${DOMAIN_MP.replace(/^https?:\/\//, "")}'>
          <img src=${formatImgUrl("", this.menuConfig.nameIcon, 300, 120)} />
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
        this.firstRenderFlagRef,
        this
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