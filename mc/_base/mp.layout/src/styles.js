/**
 * CSS 样式模块
 */

/**
 * 需要作用于宿主应用(主文档)的全局样式。
 * 由于组件使用 Shadow DOM 做样式隔离,这些规则无法从组件内部生效,
 * 需通过组件挂载时注入到 document.head 才能影响宿主 DOM。
 */
export const hostGlobalStyles = `
.app-main .app-homecontainer {
  margin: 0px !important;
}

.app-container {
  margin-left: 0px !important;
}

.app-container .mg-box {
  margin: 0px !important;
}

.pg-box {
  margin: 0px !important;
}
`;

export const layoutStyles = `
:host {
  display: block;
  height: 100vh;
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
  box-sizing: border-box;

  /* 全局主题色 */
  --mp-color-highlight: #E1251B;       /* 高亮字体颜色 */
  --mp-color-highlight-bg: #FFEDED;    /* 高亮背景色 */
}

.mp-layout {
  display: flex;
  background: #f0f5fb;
}

.mp-layout .mp-layout-side {
  width: 200px;
  transition: width 0.3s ease;
}

.mp-layout .mp-layout-side.collapsed {
  width: 0;
  overflow: hidden;
}
.mp-layout .mp-layout-side-2 {
  display: flex;
  width: 240px;
}

.mp-layout .mp-layout-side-1 .toggle-icon {
  margin-right: 20px
}

.mp-layout .mp-layout-side-1 .submenu-item {
  height: 40px;
  line-height: 40px;
  padding: 0 0 0 50px;
}


.mp-layout .mp-layout-side-2.collapsed .menu-list-2 {
  width: 0px;
}

.mp-layout .mp-layout-side.mp-layout-side-2.collapsed {
  width: 90px;
}

.mp-layout .mp-layout-side-2 .side-menu {
  display: flex;
  flex-direction: column;
  width: 90px;
  height: 100vh;
  background-color: var(--side-menu-bg-color, #ffffff);
  overflow: hidden;
  border-right: 1px solid #EDEEF2;
}

.mp-layout .mp-layout-side-2 .menu-list-2 {
  width: 150px;
  background-color: #fff;
  transition: width 0.3s ease;
}


.mp-layout .mp-layout-side-2 .menu-list-2.collapsed {
  width: 0px;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .logo {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 150px;
  height: 60px;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .logo img {
  width: 100px;
  height: 22px;
}


.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list {
  list-style: none;
  padding: 0;
  margin: 0;
  height: calc(100vh - 60px);
  overflow-y: auto;
  overflow-x: hidden;
}

.submenu-item.route-active a{
  color: var(--mp-color-highlight);
  font-weight: 600;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-item {
  position: relative;
  line-height: 40px;
  border-bottom: 1px solid #f0f0f0;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-item.has-children {
  cursor: pointer;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-header {
  display: flex;
  align-items: center;
  height: 40px;
  border-bottom: none;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-header a {
  padding: 0 10px;
  text-decoration: none;
  color: #303133;
  font-size: 14px;
  white-space: nowrap;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-header:hover {
  background-color: #ffeef1;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .toggle-icon.expanded {
  // transform: rotate(90deg);
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-children.expanded {
  display: block;
  max-height: 1000px;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-children {
  list-style: none;
  padding: 0;
  margin: 0;
  background-color: #fafafa;
  max-height: 0;
  overflow: hidden;
  transition: max-height 0.3s ease;
  background-color: #fff;

}

/* 删除旧的样式 - 使用.expanded class控制显示 */,
.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-children:not([style*="display: none"]) {
  max-height: 1000px;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-children .submenu-item {
  padding-left: 10px;
  font-size: 14px;
  color: #666;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-children .submenu-children .submenu-item {
  padding-left: 45px;
  font-size: 13px;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-item a {
  text-decoration: none;
  color: #333;
  flex: 1;
  display: block;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-item1 {
  position: relative;
  line-height: 40px;
  cursor: pointer;
  transition: background-color 0.2s ease;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-item1.has-children {
  cursor: pointer;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-item1 a {
  text-decoration: none;
  // color: #333;
  flex: 1;
  display: block;
  transition: color 0.2s ease;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-item1 a:hover {
  // color: var(--mp-color-highlight);
}

/* 路由匹配高亮样式 */
.submenu-item1.route-active {
  background-color: #ffeef1;
}

.submenu-item1.route-active .submenu-header a {
  // color: var(--mp-color-highlight) !important;
  color: var(--side-sub-menu-active-text-color, var(--mp-color-highlight)) !important;
  // font-weight: 500;
}

.submenu-children .submenu-item.route-active {
  background-color: #f0f8ff;
}

.submenu-children .submenu-item.route-active a {
  color: var(--mp-color-highlight) !important;
  font-weight: 500;
}

.mp-layout .mp-layout-side-2 .menu-list-2 .submenu-list .submenu-item1 .menu-icon {
  position: absolute;
  left: 20px;
  // margin: 0 20px;
}

.mp-layout .mp-layout-side-2 .side-menu .logo-img-2 {
  margin: 10px auto;
  border-radius: 10px;
  width: 42px;
  height: 42px;
}

.mp-layout .mp-layout-side-2 .side-menu .logo-img-2 img {
  width: 42px;
  height: 42px
}

.mp-layout .mp-layout-side-2 .side-menu .side-menu-list {
  list-style: none;
  margin: 0;
  min-width: 90px;
  overflow: hidden;
  padding-left: 0;
}

.mp-layout .mp-layout-side-2 .side-menu .side-menu-list li {
  display: flex;
  align-items: center;
  height: 42px;
  width: inherit;
  max-width: 90px;
  line-height: 42px;
  cursor: pointer;
  color: var(--side-menu-text-color, #303133);
  white-space: nowrap;
  text-overflow: ellipse;
  overflow: hidden;
  padding: 0 16px;
}

.mp-layout .mp-layout-side-2 .side-menu .side-menu-list .active {
  background: var(--side-menu-active-bg-color, var(--mp-color-highlight));
  color: var(--side-menu-active-text-color, #fff);
}


.mp-layout .mp-layout-side-2 .side-menu .side-menu-list li .menu-icon {
  display: inline-block;
  min-width: 20px;
  max-width: 20px;
  height: 20px;
  line-height: normal;
  opacity: 0.82;
  overflow: hidden;
  margin-right: 8px;
}

.mp-layout .mp-layout-side .logo-img {
  display: flex;
  align-items: center;
  justify-content: center;
  background: #fff;
  height: 60px;
}

.mp-layout .mp-layout-side .logo-img img {
  width: 132px;
  height: 30px;
}

.mp-layout .mp-layout-header {
  height: 60px;
  background: #fff;
  border-bottom: 12px solid #eef3fa;
  display: flex;
  align-items: center;
  padding: 0 20px;
  position: fixed;
  top: 0;
  // left: 240px;
  right: 0;
  z-index: 1000;
}

.mall-shop-info {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-right: auto;
  font-size: 14px;
  color: #333;
}

.mall-shop-info .mall-name {
  font-weight: 600;
}

.mall-shop-info .separator {
  color: #999;
}

.mall-shop-info .shop-name {
  color: #666;
}

.collapse-btn {
  background: none;
  border: none;
  font-size: 20px;
  cursor: pointer;
  padding: 8px;
  border-radius: 4px;
  transition: background-color 0.2s;
}

.collapse-btn img {
  width: 20px;
  height: 20px;
}

.collapse-btn:hover {
  background: #f0f0f0;
}

// .collapse-btn.collapsed::before {
//   content: "☰";
// }

// .collapse-btn:not(.collapsed)::before {
//   content: "✕";
// }

.menu-list {
  width: 200px;
  height: calc(100vh - 60px);
  list-style: none !important;
  padding: 0;
  margin: 0;
  background: #fff;
  overflow-y: auto;
}

/* 自定义滚动条样式 */
::-webkit-scrollbar {
  width: 6px;
}

::-webkit-scrollbar-track {
  background: #f1f1f1;
  border-radius: 3px;
}

::-webkit-scrollbar-thumb {
  background: #c1c1c1;
  border-radius: 3px;
}

::-webkit-scrollbar-thumb:hover {
  background: #a8a8a8;
}

/* Firefox 滚动条样式 */
.menu-list {
  scrollbar-width: thin;
  scrollbar-color: #c1c1c1 #f1f1f1;
}

.submenu-list {
  list-style: none !important;
  padding: 0;
  margin: 0;
}

.submenu.expanded .route-active {
  background:#ffeef1;
}

.submenu-list .route-active a {
  color: #db201f;

  // &::after {
  //   content: '';
  //   background: red;
  //   display: inline-block;
  //   width: 100%;
  //   height: 100%;
  // }
}

.menu-item {
  margin: 5px 0;
  transition: background-color 0.2s;
  font-size: 14px;
}

.menu-item.active .menu-header {
  // background: #c00327;
}
.menu-item.active .menu-header a {
  // color: #fff;
  color: #2a2b2d;
  // font-weight: 700;
}

.menu-item .active {
  background: #fff;
}

.menu-item.has-children {
}

.menu-header {
  padding: 10px 15px;
  cursor: pointer;
  display: flex;
  justify-content: space-between;
  align-items: center;
  user-select: none;
}

.menu-header:hover {
  border-radius: 4px;
}

.menu-header a {
  text-decoration: none;
  color: #333;
  flex: 1;
}

.menu-header .menu-icon {
  display: inline-block;
  min-width: 20px;
  max-width: 20px;
  height: 20px;
  line-height: normal;
  opacity: 0.82;
  overflow: hidden;
  margin-right: 8px;
}

.toggle-icon {
  font-size: 12px;
  transition: transform 0.3s ease;
  margin: 0 10px;
  width: 1px;
}

.toggle-icon img {
  width: 12px;
  height: 12px;
  display: inline-block;
  margin-right: 10px;
  transition: transform .3s;
}

.toggle-icon.expanded img {
  transform: rotate(90deg);
}

.submenu {
  max-height: 0;
  overflow: hidden;
  transition: max-height 0.3s ease;
  border-radius: 0 0 4px 4px;
  // padding-left: 20px;
  font-size: 14px;
}

.submenu.expanded {
  max-height: 500px;
}

.submenu-item {
  padding: 8px 15px 8px 50px;
  cursor: pointer;
  transition: background-color 0.2s;
  border-left: 3px solid transparent;
}

.submenu-item:hover {
  color: #007bff;
  background-color: #ffeef1;
}

.submenu-item a {
  text-decoration: none;
  color: #606266;
  display: block;
  font-size: 14px;
}

.menu-item.single-item {
  padding: 10px 15px 10px 40px;
  cursor: pointer;
  transition: background-color 0.2s;
}

.menu-item.single-item a {
  text-decoration: none;
  color: #333;
  display: block;
}

.mp-layout-main {
  flex: 1;
  height: calc(100vh - 84px);
  overflow-y: auto;
  overflow-x: hidden;
  padding-top: 60px;
  // background-color: #fff;
  // margin: 12px;
}

.user-info {
  position: absolute;
  right: 20px;
  top: 50%;
  transform: translateY(-50%);
  cursor: pointer;
  z-index: 99;
}

.user-avatar-container {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 8px 12px;
  border-radius: 4px;
  transition: background-color 0.2s ease;
}

.user-avatar-container:hover {
  background-color: #f5f5f5;
}

.user-avatar {
  width: 32px;
  height: 32px;
  border-radius: 50%;
  object-fit: cover;
}

.user-name {
  font-size: 14px;
  color: #333;
  white-space: nowrap;
}

.dropdown-icon {
  font-size: 12px;
  color: #666;
  transition: transform 0.2s ease;
}

.dropdown-icon img {
  width: 14px;
  height: 14px;
  transform: rotate(90deg);
}

.user-avatar-container:hover .dropdown-icon {
  transform: rotate(180deg);
}

.user-dropdown {
  position: absolute;
  top: 100%;
  right: -20px;
  background: #fff;
  border: 1px solid #e0e0e0;
  border-radius: 4px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  width: 260px;
  opacity: 0;
  visibility: hidden;
  transform: translateY(-10px);
  transition: all 0.2s ease;
  padding-top: 10px
}

.user-info:hover .user-dropdown {
  opacity: 1;
  visibility: visible;
  padding: 10px
  transform: translateY(0);
}

.user-dropdown >a,
.user-dropdown div {
  display: block;
  padding: 10px 16px;
  transition: background-color 0.2s ease;
  font-size: 14px;
  color: #333;
  cursor: pointer;
  text-decoration: none;
}

.user-dropdown a:hover {
  background-color: #f5f5f5;
}

.user-dropdown div {
  background-color: #f3f3f3;
  margin-top: 10px;
  cursor: pointer;
  text-align: center;
}

.user-dropdown div a {
  cursor: pointer;
  text-decoration: none;
  color: #fe5e1c;
}

.mp-layout-content {
  background: #fff;
  margin: 10px;
  border-radius: 4px;
  min-height: calc(100% - 10px);
  padding: 10px;
}
`;