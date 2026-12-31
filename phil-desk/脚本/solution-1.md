问题一：商户 Logo 加载异常

根因：本地化域名访问被跨域劫持。前端目前兜底使用 i1 域名的资源，但运维侧可能已限制本地化域名无法直接访问 i1 资源，导致图片请求失败。

解决方案：
方案一（推荐）：后端在 api/pmsn/frame/get/basic 接口中，对 MallInfo.logo 返回兜底默认图片地址，防止因外部资源不可访问导致空白。
方案二：该 Logo 本质为商场 Logo，可由运营/管理员在 Mall / BasicSetting 页面中手动配置一张可正常访问的图片地址，替换默认的 i1 资源。

示例（api/pmsn/frame/get/basic 接口响应）：
{ e: '', m: 1, d: { MallInfo: { logo: 'https://your-cdn.com/default-mall-logo.png' } } }

=== CHUNK SPLIT ===

问题二：菜单前面的 Icon 个别展示不正确

根因：老版菜单的 Icon 匹配逻辑基于 groupId，如果接口返回的菜单数据缺少该字段或值不匹配，则无法正确映射图标。

解决方案：检查 auth/Frame/Menu/GetMenu 接口或 get/menu 接口，确认每个菜单项是否携带了 groupId。

groupId 与 Icon 的映射关系：
groupId 0 -> micon-home
groupId 1 -> micon-operate
groupId 3 -> micon-transaction
groupId 4 -> micon-configure
groupId 5 -> micon-member
groupId 6 -> micon-service
groupId 7 -> micon-page
groupId 8 -> micon-manage
groupId 12 -> micon-marketing
groupId 11 -> micon-log

示例：
{ "menuName": "营销管理", "groupId": 12, "icon": "micon-marketing" }

=== CHUNK SPLIT ===

问题三：菜单高亮异常

根因：.net 站点的菜单匹配逻辑比较特殊：当从列表页进入详情页时，期望列表页菜单保持高亮状态，但当前菜单路由匹配规则无法自动将详情页指向列表页。

解决方案：访问后台菜单配置页面 /a/pmsn/menu/sysmenu，在需要保持高亮的列表菜单路由后面，添加一个不展示的详情页菜单项。这样当访问详情页时，菜单高亮会通过该隐藏节点正确回退到对应的列表页菜单。

示例：
路由结构：
- 券管理列表，路由 /marketing/coupon/list，展示
- 券详情，路由 /marketing/coupon/detail/:id，不展示

配置步骤：
1. 添加展示菜单「券管理」，路由为 /marketing/coupon/list。
2. 紧接其后添加一个不展示的子菜单「券详情」，路由为 /marketing/coupon/detail/:id。

当用户从列表页点击「查看详情」进入 /marketing/coupon/detail/123 时，菜单系统会匹配到隐藏的「券详情」节点，并自动高亮其父级「券管理」菜单，从而实现列表页菜单的持续高亮。