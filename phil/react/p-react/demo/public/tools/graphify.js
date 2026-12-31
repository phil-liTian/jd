function renderGraphify(t) {
  const installCode = `# 前置：Python 3.10+，推荐 uv（或 pipx）
# PyPI 包名是 graphifyy（双 y），CLI 命令是 graphify

# 方式一：uv（推荐）
uv tool install graphifyy

# 方式二：pipx / pip
pipx install graphifyy
# 或
pip install graphifyy

# 注册 skill 到 Claude Code / Cursor / Codex / Gemini CLI 等
graphify install
# 项目级注册（写入当前仓库，团队共享）
graphify install --project`;

  const usageCode = `# 在 AI 助手中直接用斜杠命令
/graphify .                          # 当前目录建图
/graphify ./src --mode deep          # 深入抽取，更激进的 INFERRED 边
/graphify ./docs --update            # 增量：只重新抽取变更文件
/graphify ./src --cluster-only       # 只重跑社区检测
/graphify ./src --no-viz             # 跳过可视化，仅出报告 + JSON
/graphify ./src --svg                # 额外导出 graph.svg
/graphify ./src --neo4j-push bolt://localhost:7687   # 直推 Neo4j

# 查询已建好的图（在 graphify-out/ 所在目录执行）
/graphify query "认证流程涉及哪些模块"           # BFS 广度遍历
/graphify query "订单如何走到支付" --dfs          # DFS 深度路径
/graphify query "..." --budget 1500              # 限制答案 token
/graphify path "AuthModule" "Database"           # 最短路径
/graphify explain "SwinTransformer"              # 节点说明

# 累积语料
/graphify add https://arxiv.org/abs/2412.14118   # 抓 URL 入 ./raw 再 --update
/graphify add <url> --author "Name" --contributor "Name2"

# 自动化
graphify hook install         # git post-commit 自动重建图
graphify claude install       # 写进 CLAUDE.md，会话级 always-on
python3 -m graphify.watch . --debounce 3   # 监听文件变更
python3 -m graphify.serve graphify-out/graph.json  # MCP stdio 服务`;

  const outputTable = `
    <table style="width:100%;border-collapse:collapse;font-size:13px;margin-top:8px">
      <thead>
        <tr style="border-bottom:1px solid var(--border)">
          <th style="text-align:left;padding:6px 10px;color:var(--text-muted);font-weight:600;font-size:11px;letter-spacing:0.5px">产物</th>
          <th style="text-align:left;padding:6px 10px;color:var(--text-muted);font-weight:600;font-size:11px;letter-spacing:0.5px">用途</th>
        </tr>
      </thead>
      <tbody>
        ${[
          ['graph.html', '交互式力导向图，浏览器直接打开，无需服务器'],
          ['GRAPH_REPORT.md', '审计报告：God Nodes / Surprising Connections / Suggested Questions'],
          ['graph.json', '持久化图谱，后续 query/path/explain 都基于它，不必重读源文件'],
          ['obsidian/', 'Obsidian vault + graph.canvas，按社区着色的结构化布局'],
          ['cypher.txt', 'Neo4j / FalkorDB 的 Cypher 导入脚本（--neo4j）'],
          ['graph.svg / graph.graphml', '嵌入 Notion/GitHub、或用 Gephi/yEd 进一步分析'],
        ].map(([file, use]) => `
          <tr style="border-bottom:1px solid var(--border)">
            <td style="padding:8px 10px;font-family:var(--font-code);font-size:11.5px;color:var(--accent-light)">${file}</td>
            <td style="padding:8px 10px;color:var(--text-muted)">${use}</td>
          </tr>`).join('')}
      </tbody>
    </table>`;

  const edgeTable = `
    <table style="width:100%;border-collapse:collapse;font-size:13px;margin-top:8px">
      <thead>
        <tr style="border-bottom:1px solid var(--border)">
          <th style="text-align:left;padding:6px 10px;color:var(--text-muted);font-weight:600;font-size:11px;letter-spacing:0.5px">标签</th>
          <th style="text-align:left;padding:6px 10px;color:var(--text-muted);font-weight:600;font-size:11px;letter-spacing:0.5px">含义</th>
          <th style="text-align:left;padding:6px 10px;color:var(--text-muted);font-weight:600;font-size:11px;letter-spacing:0.5px">confidence_score</th>
        </tr>
      </thead>
      <tbody>
        ${[
          ['EXTRACTED', '源文件中显式存在（import / call / citation）', '1.0'],
          ['INFERRED', '合理推断（共享数据结构、隐含依赖）', '0.4–0.9'],
          ['AMBIGUOUS', '不确定，标记待人工复核', '0.1–0.3'],
        ].map(([tag, meaning, score]) => `
          <tr style="border-bottom:1px solid var(--border)">
            <td style="padding:8px 10px;font-family:var(--font-code);font-size:11.5px;color:var(--accent-light)">${tag}</td>
            <td style="padding:8px 10px;color:var(--text-secondary)">${meaning}</td>
            <td style="padding:8px 10px;color:var(--text-muted);font-family:var(--font-code);font-size:12px">${score}</td>
          </tr>`).join('')}
      </tbody>
    </table>`;

  const steps = `
    <ol class="step-list">
      <li><span class="step-num">01</span><span><code>uv tool install graphifyy && graphify install</code></span></li>
      <li><span class="step-num">02</span><span>在项目根目录对 Claude Code 说 <code>/graphify .</code></span></li>
      <li><span class="step-num">03</span><span>skill 自动检测文件 → AST 抽取代码 → 并行 subagent 抽取文档/论文/图片语义 → 合并</span></li>
      <li><span class="step-num">04</span><span>Leiden 算法做社区检测 → 生成 <code>graphify-out/</code> 三件套</span></li>
      <li><span class="step-num">05</span><span>用 <code>/graphify query "..."</code> / <code>path A B</code> / <code>explain X</code> 查询图谱</span></li>
      <li><span class="step-num">06</span><span>后续代码改动：<code>graphify hook install</code> 自动重建，或 <code>/graphify . --update</code> 增量</span></li>
    </ol>`;

  const notes = [
    ruleBox('success', '<strong>本地优先：</strong>纯代码语料走 tree-sitter AST 抽取，<strong>不调用 LLM、不离开本机</strong>。只有文档/论文/图片才派发 subagent 做语义抽取，并写进缓存，<code>--update</code> 时只重抽变更文件。'),
    ruleBox('info', '<strong>诚实审计：</strong>每条边都标 EXTRACTED / INFERRED / AMBIGUOUS，并带 confidence_score。你始终能区分"读到的"与"猜的"，不会把幻觉当事实。'),
    ruleBox('warning', '<strong>不是向量索引：</strong>没有 embedding、没有向量库。图谱是真实的 NetworkX 图，靠遍历、最短路径、社区结构回答问题，可解释性远高于 RAG 相似度检索。'),
    ruleBox('info', '<strong>跨语言跨文档：</strong>tree-sitter 支持 ~40 种语言，<code>calls</code> / <code>imports</code> / <code>inherits</code> / <code>mixes_in</code> 等边跨文件解析；文档、PDF、图片、音视频（faster-whisper 本地转写）都映射到同一张图。'),
    ruleBox('warning', '<strong>大规模语料注意：</strong>total_words &gt; 2,000,000 或文件数 &gt; 200 时，skill 会先列 top 5 子目录让你选范围，再继续；节点 &gt; 5000 时跳过 HTML 可视化，改用 Obsidian vault。'),
    ruleBox('success', '<strong>团队协作：</strong>把 <code>graphify-out/</code> 提交进 Git，所有人都从同一张地图开始；内置 merge driver 防止 <code>graph.json</code> 合并冲突。'),
  ];

  return articleShell(t, `
    ${section('是什么', `<p>${t.summary}</p><p style="margin-top:8px">由 Graphify-Labs 开源（Apache-2.0 + MIT 双协议），YC S26。覆盖 Claude Code、Cursor、Codex、Gemini CLI、Copilot、Aider 等 20+ AI 编程助手。</p>`)}
    ${section('安装', codeBlock('安装与注册', 'dot-green', 'bash', installCode))}
    ${section('使用', codeBlock('命令速查', 'dot-yellow', 'bash', usageCode))}
    ${section('输出产物', outputTable)}
    ${section('边的诚实标签', edgeTable)}
    ${section('典型流程', steps)}
    ${section('注意事项', notes.join(''))}`);
}
