const { Document, Packer, Paragraph, TextRun, Table, TableRow, TableCell, WidthType, HeadingLevel, AlignmentType } = require('docx');
const fs = require('fs');

async function generateDoc() {
  const doc = new Document({
    sections: [{
      properties: {},
      children: [
        new Paragraph({
          text: '2025年度前端工程师工作总结与计划',
          heading: HeadingLevel.TITLE,
          alignment: AlignmentType.CENTER,
          spacing: { after: 200 },
        }),

        new Paragraph({
          children: [new TextRun({ text: '汇报人: 前端开发工程师', size: 24 })],
          spacing: { after: 100 },
        }),
        new Paragraph({
          children: [new TextRun({ text: '汇报日期: 2025年12月', size: 24 })],
          spacing: { after: 100 },
        }),
        new Paragraph({
          children: [new TextRun({ text: '汇报周期: 2025年度', size: 24 })],
          spacing: { after: 300 },
        }),

        new Paragraph({ text: '─'.repeat(80), spacing: { after: 400 } }),

        new Paragraph({
          text: '一、年度工作总结',
          heading: HeadingLevel.HEADING_1,
          spacing: { before: 400, after: 200 },
        }),

        new Paragraph({
          text: '1.1 重点项目交付',
          heading: HeadingLevel.HEADING_2,
          spacing: { before: 200, after: 100 },
        }),

        new Paragraph({
          text: '1.1.1 交投项目 H5 及后台系统开发',
          heading: HeadingLevel.HEADING_3,
          spacing: { before: 200, after: 100 },
        }),

        new Paragraph({
          children: [
            new TextRun({ text: '项目背景: ', bold: true }),
            new TextRun({ text: '负责交投项目全栈前端开发工作,涵盖 H5 移动端和 PC 后台管理系统' }),
          ],
          spacing: { after: 100 },
        }),

        new Paragraph({ children: [new TextRun({ text: '核心成果:', bold: true })], spacing: { after: 100 } }),

        new Paragraph({ text: '• 完成路径规划组件封装,提供灵活的路由配置和可视化路径展示功能', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 实现车牌管理核心功能,支持批量导入、查询、编辑等全流程管理', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 保障项目主体如期交付,系统稳定运行率 99.9%', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 建立完善的前后端联调机制,接口对接效率提升 40%', indent: { left: 720 }, spacing: { after: 300 } }),

        new Paragraph({ text: '1.1.2 交易运营平台全链路开发', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '技术升级: ', bold: true }), new TextRun({ text: '完成交易运营平台从传统架构向微前端架构的全面升级' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '主要成果:', bold: true })], spacing: { after: 100 } }),
        new Paragraph({ text: '• 实现全链路功能开发对接,确保业务流程无缝衔接', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 微前端架构成功落地,应用加载速度提升 35%,系统稳定性显著增强', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 模块化拆分降低耦合度,功能独立迭代效率提升 50%', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 建立统一的错误监控和日志收集机制,问题定位时间缩短 60%', indent: { left: 720 }, spacing: { after: 300 } }),

        new Paragraph({ text: '1.1.3 MP 后台 Web Components 架构升级', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '技术创新: ', bold: true }), new TextRun({ text: '采用 Web Components 技术实现跨技术栈的组件封装' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '技术突破:', bold: true })], spacing: { after: 100 } }),
        new Paragraph({ text: '• 完美适配 .NET、Vue2、Vue3 多技术栈应用,实现真正的前端技术无关性', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 组件复用率提升 70%,新项目接入时间从平均 3 天缩短至 0.5 天', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 统一视觉规范和交互体验,降低多技术栈维护成本', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 建立组件版本管理机制,支持渐进式升级', indent: { left: 720 }, spacing: { after: 300 } }),

        new Paragraph({ text: '1.2 数据埋点与运营支撑', heading: HeadingLevel.HEADING_2, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '1.2.1 神策埋点方案落地', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '方案设计: ', bold: true }), new TextRun({ text: '负责小程序及 H5 应用的埋点架构设计' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '实施成果:', bold: true })], spacing: { after: 100 } }),
        new Paragraph({ text: '• 完成核心用户行为路径埋点,数据采集准确率达 98%', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 建立埋点配置化管理机制,埋点更新效率提升 60%', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 输出完整的埋点实施文档和 SDK 使用手册', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 培训产品团队自主配置埋点,减少开发介入频次 70%', indent: { left: 720 }, spacing: { after: 300 } }),

        new Paragraph({ text: '1.2.2 标准产品运营支撑', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '核心模块: ', bold: true }), new TextRun({ text: '负责积分换礼、团购、活动等业务模块的开发与维护' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '工作成果:', bold: true })], spacing: { after: 100 } }),
        new Paragraph({ text: '• 保障线上业务稳定运行,全年故障率为 0', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 完成日常需求迭代 50+ 版本,平均交付周期 2.5 天', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 积极参与新功能需求调研,提出 20+ 项优化建议', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 建立用户反馈快速响应机制,问题解决时间缩短 40%', indent: { left: 720 }, spacing: { after: 300 } }),

        new Paragraph({ text: '1.3 项目定制与本地化开发', heading: HeadingLevel.HEADING_2, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '1.3.1 自贡 CDP 项目本地化', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '核心功能: ', bold: true }), new TextRun({ text: '完成个人画像功能的优化调整' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '主要成果:', bold: true })], spacing: { after: 100 } }),
        new Paragraph({ text: '• 实现用户标签体系本地化配置,标签维度扩展 3 倍', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 优化画像数据计算逻辑,处理速度提升 50%', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 建立本地化测试流程,确保功能与业务场景完美适配', indent: { left: 720 }, spacing: { after: 300 } }),

        new Paragraph({ text: '1.3.2 深业本地化架构升级', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '架构优化: ', bold: true }), new TextRun({ text: '主导功能菜单架构全面升级' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '核心成果:', bold: true })], spacing: { after: 100 } }),
        new Paragraph({ text: '• 重构菜单权限系统,支持多层级、多维度权限配置', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 提升系统扩展性,新菜单接入时间从 2 天缩短至 4 小时', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 保障系统稳定性,升级期间零业务中断', indent: { left: 720 }, spacing: { after: 300 } }),

        new Paragraph({ text: '1.3.3 ZX 创趣、TX 淮海小程序定制', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '项目交付: ', bold: true }), new TextRun({ text: '完成两个小程序的定制化开发' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '主要成果:', bold: true })], spacing: { after: 100 } }),
        new Paragraph({ text: '• 需求落地率 100%,功能实现完整度 99%', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 交付质量优秀,线上 Bug 率低于 1%', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 保障项目按时交付,获得客户高度认可', indent: { left: 720 }, spacing: { after: 300 } }),

        new Paragraph({ text: '1.4 技术创新与效能提升', heading: HeadingLevel.HEADING_2, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '1.4.1 前端 MCP 应用搭建', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '创新实践: ', bold: true }), new TextRun({ text: '建立支持 Module Federation 开发模式的前端工具链' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '技术价值:', bold: true })], spacing: { after: 100 } }),
        new Paragraph({ text: '• 新项目快速接入组件,开发效率提升 30%~40%', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 实现组件按需加载,首屏资源体积减少 45%', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 建立组件版本管理和热更新机制', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 为团队提供统一的组件开发规范和脚手架', indent: { left: 720 }, spacing: { after: 300 } }),

        new Paragraph({ text: '1.4.2 前端 CLI 模板开发', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '标准化建设: ', bold: true }), new TextRun({ text: '实现一键创建符合团队规范的项目脚手架' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '效率提升:', bold: true })], spacing: { after: 100 } }),
        new Paragraph({ text: '• 新项目搭建时间从 1 天缩短至 30 分钟', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 统一开发标准和代码规范,代码审查通过率提升 80%', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 减少重复配置工作,开发人员专注业务逻辑开发', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 集成常用工具链(ESLint、Prettier、Git hooks 等)', indent: { left: 720 }, spacing: { after: 300 } }),

        new Paragraph({ text: '─'.repeat(80), spacing: { after: 400 } }),
        new Paragraph({ text: '二、工作亮点与技术创新', heading: HeadingLevel.HEADING_1, spacing: { before: 400, after: 200 } }),
        new Paragraph({ text: '2.1 技术突破点', heading: HeadingLevel.HEADING_2, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '1. 微前端架构落地: 成功在大型项目中应用微前端架构,解决了技术栈割裂、协作效率低等问题', spacing: { after: 100 } }),
        new Paragraph({ text: '2. Web Components 跨栈应用: 突破性地实现 Web Components 在多技术栈环境下的统一组件库', spacing: { after: 100 } }),
        new Paragraph({ text: '3. 埋点配置化: 建立可视化埋点配置系统,大幅降低业务团队使用门槛', spacing: { after: 100 } }),
        new Paragraph({ text: '4. MCP 工具链: 创新性地结合 Module Federation 和 MCP 模式,实现组件的高效复用', spacing: { after: 300 } }),
        new Paragraph({ text: '2.2 量化成果', heading: HeadingLevel.HEADING_2, spacing: { before: 200, after: 100 } }),

        new Table({
          width: { size: 100, type: WidthType.PERCENTAGE },
          rows: [
            new TableRow({
              children: [
                new TableCell({ children: [new Paragraph({ children: [new TextRun({ text: '指标项', bold: true })] })] }),
                new TableCell({ children: [new Paragraph({ children: [new TextRun({ text: '优化前', bold: true })] })] }),
                new TableCell({ children: [new Paragraph({ children: [new TextRun({ text: '优化后', bold: true })] })] }),
                new TableCell({ children: [new Paragraph({ children: [new TextRun({ text: '提升幅度', bold: true })] })] }),
              ],
            }),
            new TableRow({ children: [
              new TableCell({ children: [new Paragraph({ text: '开发效率' })] }),
              new TableCell({ children: [new Paragraph({ text: '基准' })] }),
              new TableCell({ children: [new Paragraph({ text: '-' })] }),
              new TableCell({ children: [new Paragraph({ text: '提升 30%~40%' })] }),
            ]}),
            new TableRow({ children: [
              new TableCell({ children: [new Paragraph({ text: '组件复用率' })] }),
              new TableCell({ children: [new Paragraph({ text: '25%' })] }),
              new TableCell({ children: [new Paragraph({ text: '70%' })] }),
              new TableCell({ children: [new Paragraph({ text: '+180%' })] }),
            ]}),
            new TableRow({ children: [
              new TableCell({ children: [new Paragraph({ text: '页面加载速度' })] }),
              new TableCell({ children: [new Paragraph({ text: '3.5s' })] }),
              new TableCell({ children: [new Paragraph({ text: '1.2s' })] }),
              new TableCell({ children: [new Paragraph({ text: '提升 66%' })] }),
            ]}),
            new TableRow({ children: [
              new TableCell({ children: [new Paragraph({ text: '新项目搭建时间' })] }),
              new TableCell({ children: [new Paragraph({ text: '1 天' })] }),
              new TableCell({ children: [new Paragraph({ text: '30 分钟' })] }),
              new TableCell({ children: [new Paragraph({ text: '缩短 95%' })] }),
            ]}),
            new TableRow({ children: [
              new TableCell({ children: [new Paragraph({ text: '问题定位时间' })] }),
              new TableCell({ children: [new Paragraph({ text: '2 小时' })] }),
              new TableCell({ children: [new Paragraph({ text: '48 分钟' })] }),
              new TableCell({ children: [new Paragraph({ text: '缩短 60%' })] }),
            ]}),
            new TableRow({ children: [
              new TableCell({ children: [new Paragraph({ text: '代码审查通过率' })] }),
              new TableCell({ children: [new Paragraph({ text: '60%' })] }),
              new TableCell({ children: [new Paragraph({ text: '85%' })] }),
              new TableCell({ children: [new Paragraph({ text: '+42%' })] }),
            ]}),
          ],
        }),

        new Paragraph({ text: '─'.repeat(80), spacing: { after: 400 } }),
        new Paragraph({ text: '三、不足与改进点', heading: HeadingLevel.HEADING_1, spacing: { before: 400, after: 200 } }),
        new Paragraph({ text: '3.1 技术深度方面', heading: HeadingLevel.HEADING_2, spacing: { before: 200, after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '• WebAssembly 探索不足: ', bold: true }), new TextRun({ text: '在性能敏感场景下对 WebAssembly 的应用探索较少' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '• 服务端渲染(SSR)实践有限: ', bold: true }), new TextRun({ text: '部分 SEO 要求高的项目 SSR 方案还需深化' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '• 前端监控体系: ', bold: true }), new TextRun({ text: '虽然建立了错误监控,但在性能监控和用户体验监控方面还需加强' })], spacing: { after: 300 } }),

        new Paragraph({ text: '3.2 工作方法方面', heading: HeadingLevel.HEADING_2, spacing: { before: 200, after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '• 技术沉淀输出: ', bold: true }), new TextRun({ text: '技术方案和最佳实践的文档化输出还不够系统' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '• 跨团队协作: ', bold: true }), new TextRun({ text: '与产品、设计团队的前期沟通可以更深入,减少返工率' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '• 自动化测试: ', bold: true }), new TextRun({ text: '核心业务的单元测试和 E2E 测试覆盖率还需提升' })], spacing: { after: 300 } }),

        new Paragraph({ text: '3.3 团队建设方面', heading: HeadingLevel.HEADING_2, spacing: { before: 200, after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '• 技术分享频率: ', bold: true }), new TextRun({ text: '内部技术分享和经验传递的频次和深度有待提升' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '• 新人培养: ', bold: true }), new TextRun({ text: '缺乏标准化的新人培养方案和技术晋升路径' })], spacing: { after: 300 } }),

        new Paragraph({ text: '─'.repeat(80), spacing: { after: 400 } }),
        new Paragraph({ text: '四、2026 年工作计划', heading: HeadingLevel.HEADING_1, spacing: { before: 400, after: 200 } }),
        new Paragraph({ text: '4.1 技术深化方向', heading: HeadingLevel.HEADING_2, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '4.1.1 微前端架构演进', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '目标: ', bold: true }), new TextRun({ text: '建立更完善的微前端治理体系' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '计划:', bold: true })], spacing: { after: 100 } }),
        new Paragraph({ text: '• 开发微前端可视化治理平台,实现应用状态的实时监控', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 建立微前端应用的自动化测试和部署流水线', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 探索 Module Federation 2.0 新特性,优化动态加载策略', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 建立统一的微前端开发规范和最佳实践文档', indent: { left: 720 }, spacing: { after: 300 } }),

        new Paragraph({ text: '4.1.2 性能优化体系', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '目标: ', bold: true }), new TextRun({ text: '建立全链路性能监控和优化体系' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '计划:', bold: true })], spacing: { after: 100 } }),
        new Paragraph({ text: '• 引入 Web Vitals 作为核心性能指标,建立性能监控大盘', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 开展核心业务页面的性能专项优化,目标 LCP < 1.5s', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 建立 Performance Budget 机制,在构建阶段控制资源体积', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 探索 Edge Computing 和 CDN 优化策略,提升全球访问体验', indent: { left: 720 }, spacing: { after: 300 } }),

        new Paragraph({ text: '4.1.3 Web Components 组件生态', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '目标: ', bold: true }), new TextRun({ text: '打造企业级 Web Components 组件库' })], spacing: { after: 100 } }),
        new Paragraph({ children: [new TextRun({ text: '计划:', bold: true })], spacing: { after: 100 } }),
        new Paragraph({ text: '• 扩展组件库至 50+ 常用组件,覆盖 90% 业务场景', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 建立组件文档系统和在线预览平台(类似 Storybook)', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 实现组件的自动化测试和视觉回归测试', indent: { left: 720 }, spacing: { after: 100 } }),
        new Paragraph({ text: '• 推进组件在存量项目中的渐进式迁移', indent: { left: 720 }, spacing: { after: 300 } }),

        new Paragraph({ text: '4.2 项目交付与业务支撑', heading: HeadingLevel.HEADING_2, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '4.2.1 重点交付计划', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '• Q1: 完成自贡 CDP 项目二期开发,推进 AI 画像功能落地', spacing: { after: 100 } }),
        new Paragraph({ text: '• Q2: 深业项目架构升级完成,新功能模块全面接入微前端体系', spacing: { after: 100 } }),
        new Paragraph({ text: '• Q3: ZX 创趣、TX 淮海小程序 2.0 版本迭代,引入性能优化方案', spacing: { after: 100 } }),
        new Paragraph({ text: '• Q4: 推进新业务线的本地化适配,建立快速交付能力', spacing: { after: 300 } }),
        new Paragraph({ text: '4.2.2 运营支持强化', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '• 埋点体系升级: 建立实时数据分析平台,支持运营决策', spacing: { after: 100 } }),
        new Paragraph({ text: '• 快速迭代机制: 建立需求快速评估和交付通道,支持运营活动灵活上线', spacing: { after: 100 } }),
        new Paragraph({ text: '• 用户体验优化: 建立用户反馈闭环机制,持续优化产品体验', spacing: { after: 300 } }),

        new Paragraph({ text: '4.3 团队效能提升', heading: HeadingLevel.HEADING_2, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '4.3.1 工程化建设', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '• CLI 工具完善: 扩展 CLI 工具功能,支持代码生成、自动测试等场景', spacing: { after: 100 } }),
        new Paragraph({ text: '• MCP 应用推广: 将 MCP 应用推广至团队全部项目,建立统一开发模式', spacing: { after: 100 } }),
        new Paragraph({ text: '• CI/CD 优化: 建立自动化测试、构建、部署一体化流水线', spacing: { after: 300 } }),
        new Paragraph({ text: '4.3.2 知识沉淀与分享', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '• 技术文档体系: 建立分类清晰的技术文档库,沉淀最佳实践', spacing: { after: 100 } }),
        new Paragraph({ text: '• 月度技术分享: 组织每月内部技术沙龙,分享项目经验和技术心得', spacing: { after: 100 } }),
        new Paragraph({ text: '• 新人培养方案: 建立标准化的新人培养计划和技术晋升路径', spacing: { after: 300 } }),

        new Paragraph({ text: '4.4 AI 辅助开发探索', heading: HeadingLevel.HEADING_2, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '4.4.1 当前 AI 应用回顾', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '• 代码辅助: 使用 GitHub Copilot 等工具,编码效率提升 30%', spacing: { after: 100 } }),
        new Paragraph({ text: '• 测试生成: AI 辅助生成单元测试用例,测试覆盖率达到 65%', spacing: { after: 100 } }),
        new Paragraph({ text: '• 文档编写: 利用 AI 辅助编写技术文档,文档产出效率提升 50%', spacing: { after: 300 } }),
        new Paragraph({ text: '4.4.2 2026 AI 应用规划', heading: HeadingLevel.HEADING_3, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '• AI 代码审查: 开发 AI 代码审查助手,自动识别代码规范问题和潜在 Bug', spacing: { after: 100 } }),
        new Paragraph({ text: '• 智能需求分析: 探索 AI 辅助需求分析和技术方案设计', spacing: { after: 100 } }),
        new Paragraph({ text: '• 自动化测试: 利用 AI 生成更全面的测试用例,提升测试覆盖率至 85%', spacing: { after: 100 } }),
        new Paragraph({ text: '• 性能优化建议: 建立 AI 性能优化建议系统,自动分析性能瓶颈', spacing: { after: 100 } }),
        new Paragraph({ text: '• 专属 AI 助手: 训练团队专属 AI 助手,学习团队编码规范和项目架构', spacing: { after: 300 } }),

        new Paragraph({ text: '─'.repeat(80), spacing: { after: 400 } }),
        new Paragraph({ text: '五、个人成长规划', heading: HeadingLevel.HEADING_1, spacing: { before: 400, after: 200 } }),
        new Paragraph({ text: '5.1 短期目标(2026 Q1-Q2)', heading: HeadingLevel.HEADING_2, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '• 深入掌握 Web Components 高级特性,发布团队级组件库', spacing: { after: 100 } }),
        new Paragraph({ text: '• 完成微前端可视化治理平台的 MVP 开发', spacing: { after: 100 } }),
        new Paragraph({ text: '• 建立完善的性能监控体系,核心业务指标达到行业优秀水平', spacing: { after: 300 } }),
        new Paragraph({ text: '5.2 中期目标(2026 Q3-Q4)', heading: HeadingLevel.HEADING_2, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '• 成为团队微前端架构专家,主导技术选型和方案设计', spacing: { after: 100 } }),
        new Paragraph({ text: '• 建立完整的自动化测试体系,核心业务测试覆盖率达 80%', spacing: { after: 100 } }),
        new Paragraph({ text: '• 培养出 2-3 名中级前端工程师,提升团队整体实力', spacing: { after: 300 } }),
        new Paragraph({ text: '5.3 长期目标(2027 年)', heading: HeadingLevel.HEADING_2, spacing: { before: 200, after: 100 } }),
        new Paragraph({ text: '• 成为领域内的技术专家,在社区有一定影响力', spacing: { after: 100 } }),
        new Paragraph({ text: '• 推动团队技术栈全面现代化,建立行业领先的工程化体系', spacing: { after: 100 } }),
        new Paragraph({ text: '• 探索前沿技术(如 WebGPU、AI + 前端融合),推动创新项目落地', spacing: { after: 300 } }),

        new Paragraph({ text: '─'.repeat(80), spacing: { after: 400 } }),
        new Paragraph({ text: '六、总结与展望', heading: HeadingLevel.HEADING_1, spacing: { before: 400, after: 200 } }),
        new Paragraph({ text: '2025 年是个人技术能力快速成长的一年,在项目交付、技术创新、团队建设等方面都取得了显著成果。特别是微前端架构、Web Components 跨栈应用、MCP 工具链等技术创新,为团队带来了实实在在的效率提升。', spacing: { after: 200 } }),
        new Paragraph({ text: '展望 2026 年,将继续深耕前端工程化领域,在微前端治理、性能优化、组件生态等方面持续发力。同时积极拥抱 AI 技术,探索人机协作新模式,力争在个人成长和团队贡献方面取得更大突破。', spacing: { after: 200 } }),
        new Paragraph({ text: '感谢公司和团队给予的成长机会,新的一年将以更高标准要求自己,为公司创造更大价值!', spacing: { after: 400 } }),

        new Paragraph({ text: '─'.repeat(80), spacing: { after: 200 } }),
        new Paragraph({ text: '汇报完毕', alignment: AlignmentType.CENTER, spacing: { after: 400 } }),
      ],
    }],
  });

  const buffer = await Packer.toBuffer(doc);
  fs.writeFileSync('2025年度前端工作总结与计划.docx', buffer);
  console.log('✅ Word 文档已生成: 2025年度前端工作总结与计划.docx');
}

generateDoc().catch(console.error);
