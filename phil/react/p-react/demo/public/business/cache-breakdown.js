function renderCacheBreakdown(t) {

  // ── 场景描述 ────────────────────────────────────────────────────────────────

  const scenarioBox = `
    <div class="biz-scenario">
      <div class="biz-scenario-title">📍 场景描述</div>
      <div class="biz-scenario-row">
        <span class="biz-scenario-label">活动</span>
        <span>大促主会场首屏，热点商品 SKU 详情缓存 <strong>key 失效瞬间</strong>，<strong>10w+ QPS</strong> 同一 key 并发回源</span>
      </div>
      <div class="biz-problem-row">
        <div class="biz-problem-card">
          <div class="biz-problem-card-title">⚠️ 缓存击穿</div>
          <div class="biz-problem-card-desc">单个热点 key 过期瞬间，所有请求穿透到 DB → DB 瞬时过载 → 雪崩</div>
        </div>
        <div class="biz-problem-card">
          <div class="biz-problem-card-title">⚠️ 区分易混概念</div>
          <div class="biz-problem-card-desc">击穿=单 key 失效；雪崩=大量 key 同时失效；穿透=查不存在的 key</div>
        </div>
      </div>
      <p style="margin-top:8px;font-size:12px;color:var(--text-secondary)">核心矛盾：<strong style="color:var(--text-primary)">热点 key 高并发回源</strong> + <strong style="color:var(--text-primary)">缓存重建延迟</strong> + <strong style="color:var(--text-primary)">数据一致性</strong>。四个方案层层递进，从"扛住"到"无感"。</p>
    </div>`;

  // ── Tabs + 四个分屏面板 ──────────────────────────────────────────────────────

  const tabsBar = `
    <div class="biz-tabs">
      <button class="biz-tab active" data-tab="t1"><span class="biz-tab-num">1</span>互斥锁重建</button>
      <button class="biz-tab" data-tab="t2"><span class="biz-tab-num">2</span>逻辑过期</button>
      <button class="biz-tab" data-tab="t3"><span class="biz-tab-num">3</span>永不过期 + 主动更新</button>
      <button class="biz-tab" data-tab="t4"><span class="biz-tab-num">4</span>多级缓存 + 限流降级</button>
    </div>`;

  // ── Tab 1: 互斥锁重建 ───────────────────────────────────────────────────────

  const tab1 = `
    <div class="biz-tab-panel active" id="t1">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">SETNX 抢锁，单线程重建</span>
            <span class="biz-layer-tag biz-tag-green">简单</span>
            <span class="biz-layer-tag biz-tag-yellow">有等待</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">User</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">API</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-redis">Redis MISS</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-redis">SETNX 抢锁</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0">缓存 miss 后用 <code style="font-family:var(--font-code);font-size:11.5px;background:var(--bg-overlay);border:1px solid var(--border);border-radius:4px;padding:1px 6px;color:var(--accent-light)">SETNX</code> 抢锁：抢到的线程查 DB 重建缓存，其余线程<strong style="color:var(--text-primary)">短暂自旋 / sleep 重试读缓存</strong>。</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">关键点：</strong>锁必须设过期时间（防进程崩溃死锁）；重建失败要释放锁；等待时间要短于锁 TTL。</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul>
                <li>实现简单，3 行代码搞定</li>
                <li>强一致，永远读到最新值</li>
                <li>无脏数据</li>
              </ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">问题</div>
              <ul>
                <li>等待线程多，吞吐受限于单 key</li>
                <li>重建线程宕机 → 锁需 TTL 兜底</li>
                <li>高并发下自旋消耗 CPU</li>
              </ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('Java · 互斥锁重建缓存', 'dot-orange', 'java',
`String key = "sku:detail:" + skuId;
String val = redis.get(key);
if (val != null) return JSON.parse(val);

// 缓存 miss → 抢锁
String lockKey = "lock:sku:" + skuId;
boolean locked = redis.setIfAbsent(
    lockKey, "1", 10, TimeUnit.SECONDS);

if (locked) {
    try {
        // 双重检查：可能已被其他线程重建
        val = redis.get(key);
        if (val != null) return JSON.parse(val);

        // 查 DB 并回填缓存
        SkuDetail s = skuMapper.selectById(skuId);
        redis.set(key, JSON.stringify(s),
            30, TimeUnit.MINUTES);
        return s;
    } finally {
        redis.delete(lockKey);
    }
} else {
    // 没抢到锁 → 短暂自旋重试
    Thread.sleep(50);
    return querySkuDetail(skuId);  // 递归重读缓存
}`)}
        </div>
      </div>
    </div>`;

  // ── Tab 2: 逻辑过期 ──────────────────────────────────────────────────────────

  const tab2 = `
    <div class="biz-tab-panel" id="t2">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">不设 TTL，value 内嵌逻辑过期</span>
            <span class="biz-layer-tag biz-tag-green">无等待</span>
            <span class="biz-layer-tag biz-tag-yellow">短暂脏读</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">User</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">API</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-redis">Redis (无 TTL)</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">逻辑过期?</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0">缓存 key <strong style="color:var(--text-primary)">不设物理 TTL</strong>，value 里存一个逻辑过期时间。读到未过期 → 直接返回；读到已过期 → 抢锁异步重建，<strong style="color:var(--text-primary)">当前线程先返回旧值</strong>。</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">关键：</strong>无锁等待，所有线程都不阻塞；用"短暂脏读"换吞吐。适合<strong>能容忍几秒旧数据</strong>的热点（如商品详情、排行榜）。</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul>
                <li>零等待，吞吐极高</li>
                <li>无缓存击穿（永不过期）</li>
                <li>用户体验丝滑</li>
              </ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">问题</div>
              <ul>
                <li>短暂返回旧数据（脏读窗口）</li>
                <li>缓存常驻内存，需监控容量</li>
                <li>不适合强一致场景（库存、价格）</li>
              </ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('Json · value 结构', 'dot-yellow', 'json',
`{
  "data": { "skuId": 1001, "name": "iPhone", "price": 5999 },
  "expireAt": 1735660800000   // 逻辑过期时间戳
}`)}
          <div style="margin-top:10px">
          ${codeBlock('Java · 逻辑过期判断 + 异步重建', 'dot-orange', 'java',
`String json = redis.get("sku:detail:" + skuId);
CacheEntry entry = JSON.parseObject(json, CacheEntry.class);

if (entry.getExpireAt() > System.currentTimeMillis()) {
    return entry.getData();   // 未过期 → 直接返回
}

// 逻辑过期 → 抢锁异步重建
boolean locked = redis.setIfAbsent(
    "lock:sku:" + skuId, "1", 10, TimeUnit.SECONDS);
if (locked) {
    // 异步线程池重建，主线程不阻塞
    rebuildExecutor.submit(() -> {
        try {
            SkuDetail s = skuMapper.selectById(skuId);
            CacheEntry fresh = new CacheEntry();
            fresh.setData(s);
            fresh.setExpireAt(now() + 30 * 60_000);
            redis.set("sku:detail:" + skuId,
                JSON.toJSONString(fresh));  // 不设 TTL
        } finally {
            redis.delete("lock:sku:" + skuId);
        }
    });
}
// 主线程：返回旧值，不等待
return entry.getData();`)}
          </div>
        </div>
      </div>
    </div>`;

  // ── Tab 3: 永不过期 + 主动更新 ───────────────────────────────────────────────

  const tab3 = `
    <div class="biz-tab-panel" id="t3">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">缓存常驻 + 业务变更驱动更新</span>
            <span class="biz-layer-tag biz-tag-green">无击穿</span>
            <span class="biz-layer-tag biz-tag-yellow">一致性依赖业务</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">User</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">API</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-redis">Redis (常驻)</span>
            <span class="biz-arch-arrow" style="margin:0 4px;color:var(--text-secondary)">⇠</span>
            <span class="biz-arch-node biz-arch-mq">MQ / 定时任务</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0">缓存 key <strong style="color:var(--text-primary)">永不设物理 TTL</strong>，由<strong style="color:var(--text-primary)">业务变更主动更新</strong> + <strong style="color:var(--text-primary)">定时任务兜底刷新</strong>。彻底没有"失效瞬间"，从源头消除击穿。</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">关键：</strong>更新缓存的链路必须可靠（MQ 至少一次 + 幂等）；定时任务做兜底防漏更新；监控缓存与 DB 差异。</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul>
                <li>无失效瞬间，根治击穿</li>
                <li>读路径零回源，性能最佳</li>
                <li>可控的更新时机</li>
              </ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">问题</div>
              <ul>
                <li>更新链路复杂，要保证可靠</li>
                <li>冷数据常驻浪费内存</li>
                <li>一致性窗口依赖 MQ 延迟</li>
              </ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('Java · 业务变更主动更新', 'dot-orange', 'java',
`// 商品修改 API：DB + 缓存 + MQ 三处联动
@Transactional
public void updateSku(SkuDetail s) {
    skuMapper.updateById(s);

    // 主动更新缓存（不设 TTL）
    CacheEntry fresh = new CacheEntry();
    fresh.setData(s);
    fresh.setExpireAt(now() + 30 * 60_000);
    redis.set("sku:detail:" + s.getId(),
        JSON.toJSONString(fresh));

    // 发 MQ 通知其他机房 / 备用缓存
    mqTemplate.send("cache.refresh",
        new CacheRefreshMsg("sku:detail:" + s.getId()));
}`)}
          <div style="margin-top:10px">
          ${codeBlock('Java · 定时任务兜底刷新', 'dot-green', 'java',
`// 每 5 分钟扫描热点 SKU，刷新缓存
@Scheduled(fixedRate = 5 * 60_000)
public void refreshHotKeys() {
    List<Long> hotIds = hotKeyTracker.topN(100);
    for (Long id : hotIds) {
        SkuDetail s = skuMapper.selectById(id);
        CacheEntry fresh = new CacheEntry();
        fresh.setData(s);
        fresh.setExpireAt(now() + 30 * 60_000);
        redis.set("sku:detail:" + id,
            JSON.toJSONString(fresh));
    }
    // 兜底：即使业务侧漏发 MQ，定时任务也能补
}`)}
          </div>
        </div>
      </div>
    </div>`;

  // ── Tab 4: 多级缓存 + 限流降级 ──────────────────────────────────────────────

  const tab4 = `
    <div class="biz-tab-panel" id="t4">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">本地缓存 + Redis + 限流 + 熔断</span>
            <span class="biz-layer-tag biz-tag-green">高可用</span>
            <span class="biz-layer-tag biz-tag-red">复杂</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">User</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">API (限流)</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-redis">Caffeine 本地</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-redis">Redis</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-db">MySQL (熔断)</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0">面向双 11 主会场级别。叠加四层保障：</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">① 本地缓存 Caffeine</strong> — 进程内 1s~5s 短 TTL，扛第一波<br>
          <strong style="color:var(--text-primary)">② Redis 集群</strong> — 配逻辑过期 / 永不过期策略<br>
          <strong style="color:var(--text-primary)">③ Sentinel 限流</strong> — 单 key QPS 上限，超出返回降级<br>
          <strong style="color:var(--text-primary)">④ DB 熔断降级</strong> — DB 慢查询触发熔断，返回兜底数据</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul>
                <li>多级兜底，单点不致命</li>
                <li>本地缓存削掉 80% 流量</li>
                <li>故障自动降级保命</li>
              </ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">代价</div>
              <ul>
                <li>架构复杂，一致性窗口长</li>
                <li>本地缓存数据有差异</li>
                <li>降级返回旧数据需业务容忍</li>
              </ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('Java · 多级缓存查询', 'dot-orange', 'java',
`// Caffeine 本地缓存（短 TTL）
private Cache<String, SkuDetail> local = Caffeine.newBuilder()
    .expireAfterWrite(5, TimeUnit.SECONDS)
    .maximumSize(10_000)
    .build();

public SkuDetail query(Long skuId) {
    String key = "sku:detail:" + skuId;

    // ① 本地缓存
    SkuDetail v = local.getIfPresent(key);
    if (v != null) return v;

    // ② Redis（逻辑过期，见 Tab 2）
    v = redisCache.getWithLogicalExpire(key);
    if (v != null) {
        local.put(key, v);
        return v;
    }

    // ③ 限流检查
    if (!sentinel.canPass("sku:" + skuId, 1000)) {
        return getFallbackSku(skuId);   // 降级
    }

    // ④ 查 DB（已被熔断保护）
    v = skuMapper.selectById(skuId);
    if (v != null) {
        redisCache.set(key, v);
        local.put(key, v);
    }
    return v;
`)}
          <div style="margin-top:10px">
          ${codeBlock('Text · 限流 + 熔断配置', 'dot-yellow', 'text',
`# Sentinel 限流（单 key QPS）
sku:{skuId}:qps = 1000
超出 → 返回降级数据 / 排队等待

# DB 熔断（Sentinel / Hystrix）
慢查询 RT > 1s        → 半开
异常比例 > 50%        → 熔断 10s
熔断期间 → 返回兜底数据（旧缓存 / 默认值）

# 兜底数据来源
1. 上次成功缓存的快照
2. CDN 静态化的商品页
3. 业务默认值（"商品加载中"）`)}
          </div>
        </div>
      </div>
    </div>`;

  // ── 对比表 ──────────────────────────────────────────────────────────────────

  const compareRows = [
    ['回源 QPS',    '~1 (单线程)', '0 (异步重建)', '0 (常驻)',     '0 (本地兜底)'],
    ['一致性',      '强一致',      '短暂脏读',     '依赖 MQ 延迟', '最弱（多级）'],
    ['等待阻塞',    '有（自旋）',  '无',           '无',           '无'],
    ['实现复杂度',  '低',          '中',           '中高',         '高'],
    ['内存占用',    '低',          '中（常驻）',   '高（常驻）',   '高（多级）'],
    ['失效瞬间',    '有锁等待',    '无感',         '无失效',       '无感 + 兜底'],
    ['适用',        '强一致热点',  '容忍脏读热点', '商品/排行榜',  '双 11 主会场'],
  ];

  const compareTableHtml = `
    <div class="compare-card" style="grid-template-columns: 1fr 1fr 1fr 1fr 1fr">
      <div class="compare-card-header" style="grid-template-columns: 1fr 1fr 1fr 1fr 1fr">
        <div class="compare-card-header-cell desc">维度</div>
        <div class="compare-card-header-cell frontend">① 互斥锁</div>
        <div class="compare-card-header-cell biz">② 逻辑过期</div>
        <div class="compare-card-header-cell biz">③ 永不过期</div>
        <div class="compare-card-header-cell biz">④ 多级缓存</div>
      </div>
      ${compareRows.map(([dim, a, b, c, d]) => `
        <div class="compare-card-row" style="grid-template-columns: 1fr 1fr 1fr 1fr 1fr">
          <div class="compare-card-cell desc" style="font-family:var(--font-ui);font-size:12.5px;color:var(--text-primary);font-weight:500">${escHtml(dim)}</div>
          <div class="compare-card-cell frontend">${escHtml(a)}</div>
          <div class="compare-card-cell biz">${escHtml(b)}</div>
          <div class="compare-card-cell biz">${escHtml(c)}</div>
          <div class="compare-card-cell biz">${escHtml(d)}</div>
        </div>`).join('')}
    </div>`;

  // ── 易混概念辨析 ─────────────────────────────────────────────────────────────

  const confusionBox = `
    <div class="biz-conclusion" style="margin-bottom:10px">
      <strong>易混概念辨析：</strong>
      <strong>击穿</strong>=<em>单个热点 key</em> 失效瞬间被高并发打穿（本文主题）；
      <strong>雪崩</strong>=<em>大量 key</em> 同时失效（解决：TTL 加随机抖动 + 多级缓存）；
      <strong>穿透</strong>=查<em>不存在</em>的 key，每次都打到 DB（解决：布隆过滤器 + 缓存空值）。
      三者症状相似（DB 被打挂），病根不同，药方也不同。
    </div>`;

  // ── 选型建议 ────────────────────────────────────────────────────────────────

  const conclusionBox = `
    <div class="biz-conclusion">
      <strong>选型建议：</strong>90% 的场景<strong>方案一互斥锁</strong>够用（代码少、强一致）；强热点且能容忍短暂脏读上<strong>方案二逻辑过期</strong>（性能最佳）；商品/排行榜等读多写少场景用<strong>方案三永不过期 + 主动更新</strong>；双 11 主会场级别才上<strong>方案四多级缓存</strong>。<strong>方案四是兜底而非首选</strong>——简单方案能扛住就别上重型武器。
    </div>`;

  return articleShell(t, `
    ${section('场景描述', scenarioBox)}
    ${tabsBar}
    ${tab1}
    ${tab2}
    ${tab3}
    ${tab4}
    ${section('方案对比', compareTableHtml)}
    ${section('易混概念', confusionBox)}
    ${section('选型建议', conclusionBox)}`);
}
