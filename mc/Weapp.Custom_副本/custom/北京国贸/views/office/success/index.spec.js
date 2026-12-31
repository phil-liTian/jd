/**
 * 已认证状态 + 成功页权益配置 自动化测试 — 北京国贸
 *
 * 运行: node ~/Desktop/mcp/wxauto-mcp/spec-runner.mjs custom/北京国贸/views/office/success/index.spec.js
 * 前提: 已构建北京国贸（.env.local MALL=北京国贸）且开发者工具打开 dist/
 *
 * 测试流程:
 *  1. auth 页：getAuthStatus 触发接口8 OfficeIdentityInfo（不依赖 goRoutePage 跳转）
 *  2. success 页：getCustomConfig({ key:'office_privilege' }) → 权益图渲染
 *  3. success 页结构验证（卡片/印章/标题/权益图/按钮）
 *  4. 权益图点击交互：模拟 onPrivilegeTap（配置中心 link 返回 {Url} 对象 → 提取字符串跳转）
 *  5. 再次导航 auth 页 → 验证接口8 再次触发
 *
 * 说明：goRoutePage 是 async + gotoH5 行为在测试环境不可控（privacyAuth 等），
 *       spec 不依赖 auth→success 的 goRoutePage 跳转，直接导航到 success 页验证功能。
 */

export const meta = {
  title: '已认证状态 + 成功页权益配置（北京国贸）',
  route: '/views/office/success/index',
  note: '直接导航到 success 页；auth 页接口8触发单独验证',
}

export const setup = async (t) => {
  // 直接导航到 success 页（goRoutePage async 行为在测试环境不可控）
  await t.nav(t.meta.route)
}

export const cases = [
  {
    name: 'auth 页：getAuthStatus 触发接口8 OfficeIdentityInfo 查询',
    run: async (t) => {
      // 导航到 auth 页触发 getAuthStatus
      await t.nav('/views/office/auth/index')
      await t.wait(500)

      const net = await t.waitForNet('OfficeIdentityInfo', { timeout: 10000 })
      t.expect(net.total, '捕获 OfficeIdentityInfo 请求').toBeGreaterThanOrEqual(1)

      const l = (net.logs || []).find((x) => x.url.includes('OfficeIdentityInfo'))
      t.expect(l && l.url, '请求 URL').toContain('OfficeIdentityInfo')
      t.expect(l.method, '请求方法').toBe('POST')

      // 导航回 success 页
      await t.nav('/views/office/success/index')
      await t.wait(500)
    },
  },

  {
    name: 'success 页：getCustomConfig({ key:"office_privilege" }) 触发配置中心请求',
    run: async (t) => {
      // onLoad 已触发 loadPrivilegeConfig，直接等待请求
      const net = await t.waitForNet('getConfig', { timeout: 10000 })
      t.expect(net.total, '捕获 getConfig 请求').toBeGreaterThanOrEqual(1)

      const l = (net.logs || []).find((x) => x.url.includes('getConfig'))
      t.expect(l && l.url, '请求 URL').toContain('getConfig')
      t.expect(l.method, '请求方法').toBe('POST')

      // 请求参数应含 key=office_privilege
      const req = l?.reqData || l?.requestBody || l?.data || {}
      const reqStr = typeof req === 'string' ? req : JSON.stringify(req)
      t.expect(reqStr.includes('office_privilege'), '请求参数含 key=office_privilege').toBe(true)
    },
  },

  {
    name: 'success 页：权益图从配置中心加载并渲染（widthFix 自适应高度）',
    run: async (t) => {
      await t.wait(1000)
      // 验证 privilegeImage 有值（来自 configValuesJson）
      const privilegeImage = await t.data('privilegeImage')
      t.expect(typeof privilegeImage === 'string' && privilegeImage.length > 0, 'privilegeImage 非空').toBe(true)
      t.expect(privilegeImage.includes('http'), 'privilegeImage 是 URL').toBe(true)

      // 验证 DOM 中权益图容器存在
      const imgWrap = await t.el('.privilege-img-wrap')
      t.expect(imgWrap.count, '权益图容器存在').toBeGreaterThanOrEqual(1)

      // 验证 mc-image 组件渲染
      const mcImg = await t.el('.privilege-img')
      t.expect(mcImg.count, 'mc-image 权益图渲染').toBeGreaterThanOrEqual(1)

      // 验证权益标题
      const title = await t.el('.privilege-title')
      t.expect(title.count, '权益标题存在').toBeGreaterThanOrEqual(1)
    },
  },

  {
    name: 'success 页：页面结构验证（卡片/印章/标题/副标题/按钮）',
    run: async (t) => {
      const card = await t.el('.result-card')
      t.expect(card.count, '认证结果卡片').toBeGreaterThanOrEqual(1)

      const seal = await t.el('.seal')
      t.expect(seal.count, '印章').toBeGreaterThanOrEqual(1)

      const title = await t.el('.result-title')
      t.expect(title.count, '主标题').toBeGreaterThanOrEqual(1)

      const sub = await t.el('.result-sub')
      t.expect(sub.count, '副标题').toBeGreaterThanOrEqual(1)

      const btn = await t.el('.entry-btn')
      t.expect(btn.count, '立即体验按钮').toBeGreaterThanOrEqual(1)
    },
  },

  {
    name: 'success 页：权益图点击交互 — 配置中心 link 返回 {Url} 对象时正常跳转',
    run: async (t) => {
      // 模拟配置中心 link 类型返回值：{Url: string} 对象
      await t.setData({ privilegeLink: { Url: '/views/user/slcPlan/index' } })

      // mock navigateTo 返回成功（避免真正跳转离开当前页）
      await t.mock('navigateTo')

      // 调用 onPrivilegeTap —— 旧代码会因 url.indexOf 报错
      await t.call({ method: 'onPrivilegeTap' })
      await t.wait(500)

      // 验证无 url.indexOf 崩溃（核心断言）
      const logs = await t.consoleLogs({ level: 'error', limit: 20 })
      const crashed = (logs.logs || []).some((l) =>
        /indexOf is not a function/.test(String((l.args || []).join(' '))),
      )
      t.expect(crashed, '无 url.indexOf is not a function 崩溃').toBe(false)

      await t.restore('navigateTo')
    },
  },

  {
    name: 'success 页：权益图点击 — privilegeLink 为空时不跳转',
    run: async (t) => {
      await t.setData({ privilegeLink: '' })
      await t.mock('navigateTo')
      await t.call({ method: 'onPrivilegeTap' })
      await t.wait(300)
      // 空链接不应触发任何导航请求
      const net = await t.net()
      const navReqs = (net.logs || []).filter((l) => l.url?.includes('slcPlan') || l.url?.includes('slcExchange'))
      t.expect(navReqs.length, 'privilegeLink 为空时不触发跳转').toBe(0)
      await t.restore('navigateTo')
    },
  },

  {
    name: 'success 页：权益图点击 — privilegeLink 为纯字符串时正常跳转（兼容）',
    run: async (t) => {
      await t.setData({ privilegeLink: '/views/user/slcExchange/index' })
      await t.mock('navigateTo')
      await t.call({ method: 'onPrivilegeTap' })
      await t.wait(500)
      // 验证无崩溃
      const logs = await t.consoleLogs({ level: 'error', limit: 10 })
      const crashed = (logs.logs || []).some((l) =>
        /is not a function/.test(String((l.args || []).join(' '))),
      )
      t.expect(crashed, '纯字符串 privilegeLink 无崩溃').toBe(false)
      await t.restore('navigateTo')
    },
  },

  {
    name: '已认证闭环：再次访问 auth 页 → getAuthStatus → 接口8 再次触发',
    run: async (t) => {
      // 导航到 auth 页
      await t.nav('/views/office/auth/index')
      await t.wait(500)

      // getAuthStatus 应再次触发 OfficeIdentityInfo
      const net = await t.waitForNet('OfficeIdentityInfo', { timeout: 10000 })
      t.expect(net.total, '再次访问 auth 页捕获 OfficeIdentityInfo').toBeGreaterThanOrEqual(1)

      // 导航回 success 页
      await t.nav('/views/office/success/index')
      await t.wait(500)
    },
  },

  {
    name: '控制台健康：无脚本级崩溃',
    run: async (t) => {
      const logs = await t.consoleLogs({ level: 'error', limit: 30 })
      const crashed = (logs.logs || []).some((l) =>
        /is not defined|is not a function/.test(String((l.args || []).join(' '))),
      )
      t.expect(crashed, 'error 日志中无脚本崩溃').toBe(false)
    },
  },
]
