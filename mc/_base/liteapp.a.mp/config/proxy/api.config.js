/**
 * API 接口代理配置
 * 定义所有后端 API 的代理规则
 */

// API 代理规则列表
export const apiProxyRules = [
  {
    // 匹配模式：以 /api/ 开头的请求
    pattern: /^\/api\//,
    // 目标服务器地址
    target: 'https://mp-midend-t.mallcoo.net',
    // 描述
    description: 'API 接口代理'
  }
  // 可扩展更多 API 代理规则，例如：
  // {
  //   pattern: /^\/CatMenuGroup\/GetMenuGroup/,
  //   target: 'https://catcoupon.mp-t.mallcoo.cn',
  //   description: '菜单分组接口'
  // }
];

// 默认导出
export default apiProxyRules;