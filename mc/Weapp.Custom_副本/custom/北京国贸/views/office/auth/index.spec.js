/**
 * office/auth（写字楼员工身份认证页）自动化测试用例 — 北京国贸
 *
 * 运行: node ~/Desktop/mcp/wxauto-mcp/spec-runner.mjs custom/北京国贸/views/office/auth/index.spec.js
 * 前提: 已构建北京国贸（.env.local MALL=北京国贸）且开发者工具打开 dist/
 * 接口: extra/apis/office → api/customv3/GuoMao/OfficeIdentityInfo（接口8 查询）/ OfficeIdentityAuth（接口7 认证）
 *
 * 真实测试数据（N1-N5）：
 *  N1: cardCode=1129658004, Company=中国国际金融股份有限公司, Mobile=13910269588
 *  N2: cardCode=3005011332, Company=北京金诚同达律师事务所, Mobile=18717894623
 *  N3: cardCode=123458, Company=阿迪达斯体育（中国）有限公司, Mobile=13901141546
 *  N4: cardCode=123459, Company=中国国际贸易股份有限公司, Mobile=18515995008
 *  N5: cardCode=140522198402012710, Company=A座国贸中心7层（物管财务工会）, Mobile=13683116876
 *
 * ⚠️ mock wx.redirectTo + wx.navigateTo 全程阻止跳转：N1 认证通过后用户已 authenticated，
 *    后续 nav 到 auth 页 getAuthStatus 会 goRoutePage→redirectTo success，mock 确保停留 auth 页执行 handleSubmit。
 *    代码改为 goRoutePage(H5链接,'redirectTo') 后，goRoutePage 内部 async（privacyAuth 等）+ gotoH5 可能走 navigateTo，
 *    故同时 mock redirectTo + navigateTo 确保所有跳转路径被拦截。
 *
 * 覆盖点：
 *  - 页面结构（表单标题/标签/输入框/协议/提交按钮）
 *  - 接口8：getAuthStatus 触发 OfficeIdentityInfo 查询
 *  - 表单校验：空字段提交被拦截（submitting 不变 true）
 *  - 接口7：N1-N5 全量提交，验证字段映射 mobile/cardCode/company + 请求体精确值 + 旧字段名不存在
 *  - 控制台健康
 */

// 真实测试数据
const TEST_DATA = [
  { tag: 'N1', cardCode: '1129658004', company: '中国国际金融股份有限公司', mobile: '13910269588' },
  { tag: 'N2', cardCode: '3005011332', company: '北京金诚同达律师事务所', mobile: '18717894623' },
  { tag: 'N3', cardCode: '123458', company: '阿迪达斯体育（中国）有限公司', mobile: '13901141546' },
  { tag: 'N4', cardCode: '123459', company: '中国国际贸易股份有限公司', mobile: '18515995008' },
  { tag: 'N5', cardCode: '140522198402012710', company: 'A座国贸中心7层（物管财务工会）', mobile: '13683116876' },
]

export const meta = {
  title: '写字楼员工身份认证页（北京国贸）',
  route: '/views/office/auth/index',
  note: 'auth:true 需登录态；全程 mock wx.redirectTo + wx.navigateTo 阻止跳转',
}

export const setup = async (t) => {
  // 全程 mock wx.redirectTo + wx.navigateTo：防止 getAuthStatus（已认证用户）和 handleSubmit（认证通过）
  // 通过 goRoutePage 跳转 success（goRoutePage 内部 gotoH5 可能走 navigateTo）
  await t.mock('redirectTo')
  await t.mock('navigateTo')
  await t.nav(t.meta.route)
}

export const cases = [
  {
    name: '页面加载：路由正确，表单结构完整',
    run: async (t) => {
      const info = await t.pageInfo()
      t.expect(info.path, '页面路由').toBe('views/office/auth/index')
      const title = await t.el('.form-title')
      t.expect(title.count, '表单标题').toBeGreaterThanOrEqual(1)
      const labels = await t.el('.field-label')
      t.expect(labels.count, '字段标签数(手机号+卡号+公司)').toBeGreaterThanOrEqual(3)
      const inputs = await t.el('.field-input')
      t.expect(inputs.count, '输入框数(卡号+公司)').toBeGreaterThanOrEqual(2)
      const btn = await t.el('.submit-btn')
      t.expect(btn.count, '提交按钮').toBeGreaterThanOrEqual(1)
    },
  },
  {
    name: '接口8：getAuthStatus 触发 OfficeIdentityInfo 查询',
    run: async (t) => {
      await t.wait(500)
      await t.netClear()
      await t.call({ method: 'getAuthStatus' })
      const net = await t.waitForNet('OfficeIdentityInfo', { timeout: 10000 })
      t.expect(net.total, '捕获 OfficeIdentityInfo 请求数').toBeGreaterThanOrEqual(1)
      const l = (net.logs || []).find((x) => x.url.includes('OfficeIdentityInfo'))
      t.expect(l && l.url, '请求 URL').toContain('OfficeIdentityInfo')
      t.expect(l.method, '请求方法').toBe('POST')
    },
  },
  {
    name: '表单校验：未填卡号时 handleSubmit 被拦截，不发请求',
    run: async (t) => {
      await t.setData({ cardNo: '', companyName: '', agree: false, canSubmit: false, submitting: false })
      await t.netClear()
      await t.call({ method: 'handleSubmit' })
      await t.wait(500)
      const submitting = await t.data('submitting')
      t.expect(submitting, 'submitting 应保持 false（未发请求）').toBe(false)
      const net = await t.net('OfficeIdentityAuth')
      t.expect(net.total, '不应发出 OfficeIdentityAuth 请求').toBe(0)
    },
  },

  // ── 参数化：N1-N5 全量提交 ──
  ...TEST_DATA.map((d) => ({
    name: `[${d.tag}] 提交认证 → OfficeIdentityAuth 字段映射 + 请求体精确值`,
    run: async (t) => {
      // 确保在 auth 页（redirectTo 已 mock，不会被 getAuthStatus 跳走）
      await t.nav(t.meta.route)
      await t.wait(500)

      // 注入测试数据：phone→mobile, cardNo→cardCode, companyName→company
      await t.setData({
        phone: d.mobile,
        cardNo: d.cardCode,
        companyName: d.company,
        agree: true,
        canSubmit: true,
        submitting: false,
      })
      await t.wait(200)
      await t.netClear()
      await t.call({ method: 'handleSubmit' })

      const net = await t.waitForNet('OfficeIdentityAuth', { timeout: 10000 })
      t.expect(net.total, `[${d.tag}] 捕获请求数`).toBeGreaterThanOrEqual(1)

      const l = (net.logs || []).find((x) => x.url.includes('OfficeIdentityAuth'))
      t.expect(l && l.url, `[${d.tag}] 请求 URL`).toContain('OfficeIdentityAuth')
      t.expect(l.method, `[${d.tag}] 请求方法`).toBe('POST')

      // 请求体解析
      const req = l?.reqData || l?.requestBody || l?.data || {}
      const reqStr = typeof req === 'string' ? req : JSON.stringify(req)

      // 字段名映射：mobile/cardCode/company（首字母大小写均可）
      t.expect(reqStr.includes('mobile') || reqStr.includes('Mobile'), `[${d.tag}] 含 mobile`).toBe(true)
      t.expect(reqStr.includes('cardCode') || reqStr.includes('CardCode'), `[${d.tag}] 含 cardCode`).toBe(true)
      t.expect(reqStr.includes('company') || reqStr.includes('Company'), `[${d.tag}] 含 company`).toBe(true)

      // 旧字段名不应出现
      t.expect(reqStr.includes('"phone"') || reqStr.includes('"Phone"'), `[${d.tag}] 不含旧 phone`).toBe(false)
      t.expect(reqStr.includes('"cardNo"') || reqStr.includes('"CardNo"'), `[${d.tag}] 不含旧 cardNo`).toBe(false)
      t.expect(reqStr.includes('"companyName"') || reqStr.includes('"CompanyName"'), `[${d.tag}] 不含旧 companyName`).toBe(false)

      // 请求体精确值验证
      t.expect(reqStr.includes(d.mobile), `[${d.tag}] 请求体含 mobile 值 ${d.mobile}`).toBe(true)
      t.expect(reqStr.includes(d.cardCode), `[${d.tag}] 请求体含 cardCode 值 ${d.cardCode}`).toBe(true)
      t.expect(reqStr.includes(d.company), `[${d.tag}] 请求体含 company 值`).toBe(true)
    },
  })),

  {
    name: '控制台健康：无脚本级崩溃',
    run: async (t) => {
      // 恢复 redirectTo + navigateTo
      await t.restore('redirectTo')
      await t.restore('navigateTo')
      await t.restore('redirectTo')
      const logs = await t.consoleLogs({ level: 'error', limit: 30 })
      const crashed = (logs.logs || []).some((l) =>
        /is not defined|is not a function/.test(String((l.args || []).join(' '))),
      )
      t.expect(crashed, 'error 日志中无脚本崩溃').toBe(false)
    },
  },
]
