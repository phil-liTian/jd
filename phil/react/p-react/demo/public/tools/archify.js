function renderArchify(t) {
  const installCode = `# 方式一：全局安装（推荐）
npx skills add tt-a1i/archify -g

# 方式二：非交互式安装到 Cursor
npx -y skills add tt-a1i/archify --skill archify --agent cursor --global --copy --yes

# 方式三：免安装试用
npx skills use tt-a1i/archify@archify --agent codex

# 各代理平台安装位置
# Claude Code  → ~/.claude/skills/ 或 .claude/skills/
# Codex CLI    → ~/.agents/skills/ 或 .agents/skills/
# opencode     → ~/.config/opencode/skills/
# Claude.ai    → 上传 archify.zip 到 Settings → Capabilities → Skills`;

  const cliCode = `# 环境检查
node bin/archify.mjs doctor

# 生成演示到 /tmp/archify-demo
node bin/archify.mjs demo /tmp/archify-demo

# 场景推荐（输入一句话，返回合适的图型与结构建议）
node bin/archify.mjs guide "Show an API request with Redis cache miss"

# 验证（输出 JSON 诊断，showcase 级需 9 项全过）
node bin/archify.mjs validate workflow examples/agent-tool-call.workflow.json --quality showcase --json

# 预览（循环监听文件，仅本地回环）
node bin/archify.mjs preview workflow examples/agent-tool-call.workflow.json /tmp/workflow.html --quality showcase

# 交付（原子替换目标文件，可选自动打开）
node bin/archify.mjs deliver workflow examples/agent-tool-call.workflow.json /tmp/workflow.html --quality showcase --open --json

# 架构差异对比（Before / Delta / After + 机读收据）
node archify/bin/archify.mjs compare architecture base.json head.json architecture-delta.html --json`;

  const typeTable = `
    <table style="width:100%;border-collapse:collapse;font-size:13px;margin-top:8px">
      <thead>
        <tr style="border-bottom:1px solid var(--border)">
          <th style="text-align:left;padding:6px 10px;color:var(--text-muted);font-weight:600;font-size:11px;letter-spacing:0.5px">图型</th>
          <th style="text-align:left;padding:6px 10px;color:var(--text-muted);font-weight:600;font-size:11px;letter-spacing:0.5px">适用场景</th>
          <th style="text-align:left;padding:6px 10px;color:var(--text-muted);font-weight:600;font-size:11px;letter-spacing:0.5px">提示词应包含</th>
        </tr>
      </thead>
      <tbody>
        ${[
          ['architecture', '组件、服务、存储、信任边界、基础设施', '范围、核心组件、主路径'],
          ['workflow', 'CI/CD、审批、工具调用、运维手册', '参与者、顺序、分支、异常'],
          ['sequence', 'API 调用链、缓存回退、认证、异步追踪', '调用方、被调用方、返回、时序'],
          ['dataflow', '数据管道、血缘、PII、消费者', '来源、转换、存储、边界'],
          ['lifecycle', '状态/状态机、重试、等待、终态', '状态、事件、重试与取消路径'],
        ].map(([type, scene, hint]) => `
          <tr style="border-bottom:1px solid var(--border)">
            <td style="padding:8px 10px;font-family:var(--font-code);font-size:11.5px;color:var(--accent-light)">${type}</td>
            <td style="padding:8px 10px;color:var(--text-secondary)">${scene}</td>
            <td style="padding:8px 10px;color:var(--text-muted)">${hint}</td>
          </tr>`).join('')}
      </tbody>
    </table>`;

  const outputTable = `
    <table style="width:100%;border-collapse:collapse;font-size:13px;margin-top:8px">
      <thead>
        <tr style="border-bottom:1px solid var(--border)">
          <th style="text-align:left;padding:6px 10px;color:var(--text-muted);font-weight:600;font-size:11px;letter-spacing:0.5px">产物</th>
          <th style="text-align:left;padding:6px 10px;color:var(--text-muted);font-weight:600;font-size:11px;letter-spacing:0.5px">说明</th>
        </tr>
      </thead>
      <tbody>
        ${[
          ['自包含 HTML', '内联 SVG 的单文件，浏览器直接打开，无需服务器'],
          ['PNG / SVG / WebM', '可复制到剪贴板、嵌入 README 或社交媒体'],
          ['1200×630 分享卡片', 'README / 发布说明 / 社交媒体专用'],
          ['路由 / 可达性卡片', '追踪特定路径或上下游关系后导出'],
          ['delta.html', '架构差异对比：Before / Delta / After 三视图 + 机读收据'],
        ].map(([file, desc]) => `
          <tr style="border-bottom:1px solid var(--border)">
            <td style="padding:8px 10px;font-family:var(--font-code);font-size:11.5px;color:var(--accent-light)">${file}</td>
            <td style="padding:8px 10px;color:var(--text-muted)">${desc}</td>
          </tr>`).join('')}
      </tbody>
    </table>`;

  const mermaidCode = `# 粘贴 Mermaid 时，archify 读拓扑与语义后重新生成 Archify JSON，
# 不是机械渲染 Mermaid 样式

flowchart / graph      → workflow（或 architecture 做组件图）
sequenceDiagram       → sequence（参与者→语义参与者，箭头→消息）
stateDiagram          → lifecycle（状态与转移保留含义）`;

  const chatCode = `# 在对话中迭代（自然语言指令）
add Redis
move auth to the left
highlight the rollback path

# 也可直接：从一句话需求生成
Use Archify to draw: Browser -> API -> Redis cache -> PostgreSQL fallback

# 或从源码分析生成
Analyze this repository, then use archify to create a high-level runtime architecture diagram`;

  const steps = `
    <ol class="step-list">
      <li><span class="step-num">01</span><span>安装：<code>npx skills add tt-a1i/archify -g</code></span></li>
      <li><span class="step-num">02</span><span>选图型：architecture / workflow / sequence / dataflow / lifecycle（不确定时用 <code>guide</code>）</span></li>
      <li><span class="step-num">03</span><span>读对应 <code>schemas/</code> + <code>examples/</code>，生成候选 JSON（<code>meta.quality_profile="showcase"</code>）</span></li>
      <li><span class="step-num">04</span><span>验证：<code>node bin/archify.mjs validate &lt;type&gt; &lt;candidate.json&gt; --quality showcase --json</code></span></li>
      <li><span class="step-num">05</span><span>交付：<code>node bin/archify.mjs deliver &lt;type&gt; &lt;candidate.json&gt; &lt;output.html&gt; --quality showcase --open --json</code></span></li>
      <li><span class="step-num">06</span><span>迭代：用自然语言指令（<code>add</code> / <code>move</code> / <code>highlight</code>）逐步精炼</span></li>
    </ol>`;

  const notes = [
    ruleBox('success', '<strong>确定性编译：</strong>Agent 生成类型化 JSON IR，archify 用确定性渲染器编译为 HTML/SVG。<strong>同一份 JSON 产物稳定</strong>，可 diff、可版本化，避免 LLM 每次画图结果都不一样的痛点。'),
    ruleBox('warning', '<strong>原子化校验：</strong>schema / 布局 / HTML / SVG / 路由 / 标签清查全部通过才替换输出。<code>validate --json</code> 返回稳定规则码、精确主体、证据与支持的修复，showcase 级需 9 项全过、0 error 0 warning。'),
    ruleBox('info', '<strong>不是 Mermaid 替代品：</strong>读 Mermaid 的拓扑与语义后<strong>重新生成</strong> Archify JSON，不机械复刻样式。<code>flowchart</code>→workflow、<code>sequenceDiagram</code>→sequence、<code>stateDiagram</code>→lifecycle。'),
    ruleBox('info', '<strong>源码证据可选：</strong>节点可标记 <code>SRC n</code> 并关联 Git 验证过的文件和行范围，让架构图能回溯到具体代码位置，不仅是示意图。'),
    ruleBox('success', '<strong>交互能力：</strong>节点搜索、上下游可达性追踪、路由探查、角色对比、引导式故事播放——全部基于已建模的节点和关系，不臆造拓扑。'),
    ruleBox('warning', '<strong>5 种图型 + 4 种视觉预设：</strong>architecture / workflow / sequence / dataflow / lifecycle × Signal Flow / Blueprint / Classic 等，支持深浅色主题一键切换。'),
  ];

  return articleShell(t, `
    ${section('是什么', `<p>${t.summary}</p><p style="margin-top:8px">由 tt-a1i 开源（MIT），基于 Cocoon-AI/architecture-diagram-generator v1.0 演进。面向 Cursor、Claude Code、Codex CLI、opencode 等 AI 编程代理。</p>`)}
    ${section('安装', codeBlock('安装到 AI 代理', 'dot-green', 'bash', installCode))}
    ${section('CLI 命令速查', codeBlock('archify.mjs 命令', 'dot-yellow', 'bash', cliCode))}
    ${section('五种图型路由', typeTable)}
    ${section('输出产物', outputTable)}
    ${section('Mermaid 输入', codeBlock('Mermaid → Archify 映射', 'dot-cyan', 'bash', mermaidCode))}
    ${section('对话式迭代', codeBlock('自然语言精炼', 'dot-orange', 'bash', chatCode))}
    ${section('典型流程', steps)}
    ${section('注意事项', notes.join(''))}`);
}
