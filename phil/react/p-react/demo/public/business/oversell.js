function renderOversell(t) {

  // ── 场景描述 ────────────────────────────────────────────────────────────────

  const scenarioBox = `
    <div class="biz-scenario">
      <div class="biz-scenario-title">📍 场景描述</div>
      <div class="biz-scenario-row">
        <span class="biz-scenario-label">活动</span>
        <span>大促 / 秒杀活动，库存 <strong>1000 件</strong>，瞬时峰值 <strong>10w+ QPS</strong></span>
      </div>
      <div class="biz-problem-row">
        <div class="biz-problem-card">
          <div class="biz-problem-card-title">⚠️ 超卖</div>
          <div class="biz-problem-card-desc">卖出 &gt; 库存 → 发不出货、客诉、差价赔偿</div>
        </div>
        <div class="biz-problem-card">
          <div class="biz-problem-card-title">⚠️ 少买</div>
          <div class="biz-problem-card-desc">付款但订单未生成 → 资金对账不一致、用户流失</div>
        </div>
      </div>
      <p style="margin-top:8px;font-size:12px;color:var(--text-secondary)">核心矛盾：<strong style="color:var(--text-primary)">库存扣减的原子性</strong> + <strong style="color:var(--text-primary)">高并发性能</strong> + <strong style="color:var(--text-primary)">最终一致性</strong>。四个方案层层递进，每一层解决上一层暴露的问题。</p>
    </div>`;

  // ── Tabs + 四个分屏面板 ──────────────────────────────────────────────────────

  const tabsBar = `
    <div class="biz-tabs">
      <button class="biz-tab active" data-tab="t1"><span class="biz-tab-num">1</span>乐观锁</button>
      <button class="biz-tab" data-tab="t2"><span class="biz-tab-num">2</span>Redis + Lua</button>
      <button class="biz-tab" data-tab="t3"><span class="biz-tab-num">3</span>Redis + Lua + MQ + MySQL</button>
      <button class="biz-tab" data-tab="t4"><span class="biz-tab-num">4</span>分布式方案</button>
    </div>`;

  // ── Tab 1: 乐观锁 ───────────────────────────────────────────────────────────

  const tab1 = `
    <div class="biz-tab-panel active" id="t1">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">MySQL version 字段</span>
            <span class="biz-layer-tag biz-tag-green">简单</span>
            <span class="biz-layer-tag biz-tag-yellow">低并发</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">User</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">API</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-db">MySQL (version + 1)</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0">在 stock 表加 <code style="font-family:var(--font-code);font-size:11.5px;background:var(--bg-overlay);border:1px solid var(--border);border-radius:4px;padding:1px 6px;color:var(--accent-light)">version</code> 字段，更新时校验版本号。利用 MySQL 行锁的<strong style="color:var(--text-primary)">"影响行数"</strong>判断是否抢成功。</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">流程：</strong>读出 stock + version → 计算 → UPDATE WHERE version=? → 影响 1 行 = 成功，影响 0 行 = 冲突重试。</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul>
                <li>实现简单，无外部依赖</li>
                <li>强一致，DB 直接持久化</li>
                <li>适合中等并发（&lt;1k QPS）</li>
              </ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">问题</div>
              <ul>
                <li>高并发行锁冲突严重</li>
                <li>大部分请求被 rollback</li>
                <li>DB 直接扛峰值，易被打挂</li>
              </ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('SQL · 乐观锁扣减', 'dot-green', 'sql',
`-- stock 表：id, sku_id, count, version

-- ① 读出当前库存与版本号
SELECT count, version FROM stock
  WHERE sku_id = ?;

-- ② 基于读出的 version 做条件更新
UPDATE stock
SET count = count - 1,
    version = version + 1
WHERE sku_id = ?
  AND version = ?        -- 乐观锁
  AND count > 0;

-- 影响 1 行 → 抢成功，提交事务
-- 影响 0 行 → 版本冲突或库存不足
--             → 重试或返回"已售罄"`)}
        </div>
      </div>
    </div>`;

  // ── Tab 2: Redis + Lua ──────────────────────────────────────────────────────

  const tab2 = `
    <div class="biz-tab-panel" id="t2">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">Redis 单机原子扣减</span>
            <span class="biz-layer-tag biz-tag-green">高并发</span>
            <span class="biz-layer-tag biz-tag-yellow">DB 同步写</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">User</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">API</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-redis">Redis (Lua 原子)</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-db">MySQL (同步)</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0">把扣减从 MySQL 上移到 Redis，<strong style="color:var(--text-primary)">Lua 脚本保证 check + decr 原子性</strong>。Redis 单实例 10w+ QPS，解决 DB 行锁瓶颈。</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">关键：</strong>Lua 在 Redis 中单线程执行，不会被打断；DECRBY 后立即写 MySQL，仍同步。</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul>
                <li>Redis 10w+ QPS，扛得住峰值</li>
                <li>Lua 保证扣减原子性</li>
                <li>实时返回结果</li>
              </ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">问题</div>
              <ul>
                <li>DB 仍是同步写，性能瓶颈下移</li>
                <li>Redis 宕机 = 库存数据丢失</li>
                <li>单点 Redis，热点 key 集中</li>
              </ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('Lua · 原子 check + decr', 'dot-yellow', 'lua',
`-- KEYS[1] = stock:sku:1001
-- ARGV[1] = 扣减数量

local key = KEYS[1]
local amount = tonumber(ARGV[1])
local stock = tonumber(redis.call('GET', key) or 0)

if stock < amount then
  return 0                    -- 库存不足，拒绝
end

redis.call('DECRBY', key, amount)
return 1                      -- 扣减成功`)}
          <div style="margin-top:10px">
          ${codeBlock('Java · API 层调用', 'dot-orange', 'java',
`Long ok = redisTemplate.execute(
    luaScript,
    Collections.singletonList("stock:sku:" + skuId),
    1  // 扣减数量
);
if (ok == null || ok == 0) {
    return "已售罄";
}
// 同步写 MySQL（性能瓶颈仍在 DB）
stockMapper.decrInDb(skuId, 1);
return "抢购成功";`)}
          </div>
        </div>
      </div>
    </div>`;

  // ── Tab 3: Redis + Lua + MQ + MySQL ─────────────────────────────────────────

  const tab3 = `
    <div class="biz-tab-panel" id="t3">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">MQ 削峰 + 异步落库</span>
            <span class="biz-layer-tag biz-tag-green">高并发</span>
            <span class="biz-layer-tag biz-tag-yellow">最终一致</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">User</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">API</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-redis">Redis Lua</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-mq">MQ</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">Consumer</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-db">MySQL</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0">在 Tab 2 基础上<strong style="color:var(--text-primary)">把 DB 写入异步化</strong>：Redis 扣减成功 → 发 MQ → 消费者异步落 MySQL。<strong style="color:var(--text-primary)">Redis 扛峰值，MQ 削峰填谷，DB 只做最终持久化</strong>。</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">少买问题：</strong>MQ 消息丢失/重复消费会导致"扣减了但订单未生成"。解决：消费端做幂等 + 本地消息表。</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul>
                <li>DB 压力降到最低（按消费速率）</li>
                <li>用户感知：实时返回结果</li>
                <li>MQ 削峰，系统不雪崩</li>
              </ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">问题</div>
              <ul>
                <li>Redis 与 MySQL 最终一致（有窗口）</li>
                <li>MQ 可能丢消息/重复消费</li>
                <li>Redis 单点宕机风险</li>
              </ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('Java · API 层（扣减 + 发 MQ）', 'dot-orange', 'java',
`Long ok = redisTemplate.execute(
    luaScript,
    Collections.singletonList("stock:sku:" + skuId),
    1
);
if (ok == null || ok == 0) {
    return "已售罄";
}
// 关键：扣减成功后发 MQ，异步落库
mqTemplate.send("order.stock.deducted",
    new OrderMsg(orderId, userId, skuId));
return "抢购成功，订单生成中";`)}
          <div style="margin-top:10px">
          ${codeBlock('Java · MQ 消费者（幂等 + 落库）', 'dot-green', 'java',
`@RabbitListener(queues = "order.stock.deducted")
public void onStockDeducted(OrderMsg msg) {
    // 幂等：防 MQ 重试导致重复消费
    if (orderMapper.existsById(msg.getOrderId())) {
        return;
    }
    orderMapper.insert(msg.toOrder());         // 创建订单
    stockMapper.decrInDb(msg.getSkuId(), 1);   // DB 库存对账
}`)}
          </div>
        </div>
      </div>
    </div>`;

  // ── Tab 4: 分布式方案 ───────────────────────────────────────────────────────

  const tab4 = `
    <div class="biz-tab-panel" id="t4">
      <div class="biz-split">
        <div class="biz-split-left">
          <div class="biz-layer-title">
            <span class="biz-layer-name">分片 + 分布式锁 + 幂等 + TCC</span>
            <span class="biz-layer-tag biz-tag-green">高可用</span>
            <span class="biz-layer-tag biz-tag-red">复杂</span>
          </div>
          <div class="biz-arch">
            <span class="biz-arch-node biz-arch-user">User</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-api">API (限流)</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-redis">Redisson Lock</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-redis">Redis Cluster</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-mq">MQ</span><span class="biz-arch-arrow">→</span>
            <span class="biz-arch-node biz-arch-db">MySQL (TCC)</span>
          </div>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0">面向双 11 / 全球大促级别。在 Tab 3 基础上叠加四层保障：</p>
          <p style="font-size:12.5px;color:var(--text-secondary);margin:6px 0"><strong style="color:var(--text-primary)">① Redisson 分布式锁</strong> — 跨服务幂等（同用户同 SKU 只抢一次）<br>
          <strong style="color:var(--text-primary)">② 库存分片</strong> — 化单点为多点，10w QPS 分散到 10 个节点<br>
          <strong style="color:var(--text-primary)">③ TCC 跨服务事务</strong> — Try 预占 / Confirm 确认 / Cancel 回滚<br>
          <strong style="color:var(--text-primary)">④ 限流降级</strong> — Sentinel 令牌桶 + 熔断 + 降级</p>
          <div class="biz-pros-cons">
            <div class="biz-pros">
              <div class="biz-pros-title">优势</div>
              <ul>
                <li>可横向扩展，100w+ QPS</li>
                <li>多维度保障</li>
                <li>高可用，故障自动降级</li>
              </ul>
            </div>
            <div class="biz-cons">
              <div class="biz-cons-title">代价</div>
              <ul>
                <li>架构复杂，运维成本大</li>
                <li>TCC 业务侵入</li>
                <li>排查链路长</li>
              </ul>
            </div>
          </div>
        </div>
        <div class="biz-split-right">
          ${codeBlock('Java · Redisson 锁 + 幂等', 'dot-orange', 'java',
`String lockKey = "order:lock:" + userId + ":" + skuId;
RLock lock = redisson.getLock(lockKey);
try {
    // tryLock: 等 3s，持有 10s（看门狗续期）
    if (!lock.tryLock(3, 10, TimeUnit.SECONDS)) {
        return "系统繁忙";
    }
    // 幂等：同用户同 SKU 只能抢一次
    if (orderMapper.existsByUserAndSku(userId, skuId)) {
        return "您已抢到，请勿重复下单";
    }
    // 调 Tab 3 的 Lua 扣减（分片路由）
    Long ok = redisTemplate.execute(luaScript,
        Collections.singletonList("stock:sku:" + skuId), 1);
    if (ok == 0) return "已售罄";
    mqTemplate.send("order.stock.deducted", new OrderMsg(...));
    return "抢购成功";
} finally {
    if (lock.isHeldByCurrentThread()) lock.unlock();
}`)}
          <div style="margin-top:10px">
          ${codeBlock('Text · 库存分片 + TCC', 'dot-yellow', 'text',
`# ① 库存分片（化单点为多点）
stock:sku:1001:0  → 100
stock:sku:1001:1  → 100
...
stock:sku:1001:9  → 100
# 路由：hash(userId) % 10

# ② TCC 跨服务事务
Try:     预占库存 (Redis DECR + DB frozen + 1)
Confirm: 确认下单 (DB frozen - 1, real - 1, 订单=已支付)
Cancel:  回滚预占 (DB frozen - 1, real + 1)

# ③ 限流降级
令牌桶: 10w QPS 上限，超出返回"系统繁忙"
熔断: DB 慢查询 > 1s 触发，返回"已售罄"
降级: Redis 宕机 → 本地缓存 + 返回"售罄"`)}
          </div>
        </div>
      </div>
    </div>`;

  // ── 对比表 ──────────────────────────────────────────────────────────────────

  const compareRows = [
    ['峰值 QPS',   '~1k',          '~10w',         '~10w',         '~100w+'],
    ['原子性',     'MySQL 行锁',   'Redis Lua',    'Lua + MQ',     'Lua + 锁 + TCC'],
    ['一致性',     '强一致',       '强一致',       '最终一致',     '最终 + TCC'],
    ['DB 压力',    '高',           '中',           '低',           '低'],
    ['幂等',       'DB 唯一键',    '—',            'MQ 消费幂等',  '锁 + 幂等表'],
    ['复杂度',     '低',           '低',           '中',           '高'],
    ['适用',       '普通下单',     '中并发抢购',   '秒杀',         '双 11'],
  ];

  const compareTableHtml = `
    <div class="compare-card" style="grid-template-columns: 1fr 1fr 1fr 1fr 1fr">
      <div class="compare-card-header" style="grid-template-columns: 1fr 1fr 1fr 1fr 1fr">
        <div class="compare-card-header-cell desc">维度</div>
        <div class="compare-card-header-cell frontend">① 乐观锁</div>
        <div class="compare-card-header-cell biz">② Redis+Lua</div>
        <div class="compare-card-header-cell biz">③ +MQ+MySQL</div>
        <div class="compare-card-header-cell biz">④ 分布式</div>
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

  // ── 选型建议 ────────────────────────────────────────────────────────────────

  const conclusionBox = `
    <div class="biz-conclusion">
      <strong>选型建议：</strong>不要一上来就上方案四。<strong>方案一</strong>够用就上方案一（90% 的场景不需要 Redis）；并发到了 1w+ 再上<strong>方案二/三</strong>；多服务、多团队、双 11 级别才考虑<strong>方案四</strong>。<strong>过度设计与设计不足同样致命</strong>——前者浪费人力，后者大促当天挂。
    </div>`;

  return articleShell(t, `
    ${section('场景描述', scenarioBox)}
    ${tabsBar}
    ${tab1}
    ${tab2}
    ${tab3}
    ${tab4}
    ${section('方案对比', compareTableHtml)}
    ${section('选型建议', conclusionBox)}`);
}
