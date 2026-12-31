<!--
 * @Author: phil
 * @Date: 2026-08-21
 * @Description: JdPagination 分页组件演示页面
-->
<template>
  <div class="pagination-demo">
    <div class="demo-page-head">
      <h1>JdPagination 分页</h1>
      <p>基于 el-pagination 封装的受控/非受控兼容分页组件，支持 v-model:current-page / v-model:page-size，切页大小自动回首页</p>
    </div>

    <el-alert
      class="mf-hint"
      type="success"
      :closable="false"
      show-icon
    >
      <template #title>
        组件位于 <code>@/components/jd-business/jd-pagination</code>，宿主应用可直接 <code>import JdPagination from 'crm-base/JDPagination'</code>（待模块联邦暴露）。
      </template>
    </el-alert>

    <!-- 代码接入示例 -->
    <div class="code-section">
      <el-alert
        type="warning"
        :closable="false"
        show-icon
        class="code-alert"
      >
        <template #title>
          下方代码仅为示例，实际项目接入请使用对应的 <strong>skill</strong> 完成模块联邦配置与组件引入，不要直接复制粘贴。
        </template>
      </el-alert>

      <div class="mac-window">
        <div class="mac-window__titlebar">
          <div class="mac-window__lights">
            <span class="mac-window__light mac-window__light--red"></span>
            <span class="mac-window__light mac-window__light--yellow"></span>
            <span class="mac-window__light mac-window__light--green"></span>
          </div>
          <div class="mac-window__title">local-import.ts</div>
          <div class="mac-window__spacer"></div>
        </div>
        <pre class="mac-window__body">{{ localImportCode }}</pre>
      </div>

      <div class="mac-window">
        <div class="mac-window__titlebar">
          <div class="mac-window__lights">
            <span class="mac-window__light mac-window__light--red"></span>
            <span class="mac-window__light mac-window__light--yellow"></span>
            <span class="mac-window__light mac-window__light--green"></span>
          </div>
          <div class="mac-window__title">remote-import.ts</div>
          <div class="mac-window__spacer"></div>
        </div>
        <pre class="mac-window__body">{{ remoteImportCode }}</pre>
      </div>

      <div class="mac-window">
        <div class="mac-window__titlebar">
          <div class="mac-window__lights">
            <span class="mac-window__light mac-window__light--red"></span>
            <span class="mac-window__light mac-window__light--yellow"></span>
            <span class="mac-window__light mac-window__light--green"></span>
          </div>
          <div class="mac-window__title">template.vue</div>
          <div class="mac-window__spacer"></div>
        </div>
        <pre class="mac-window__body">{{ templateCode }}</pre>
      </div>
    </div>

    <div class="demo-body">
      <!-- 基础用法 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>基础用法 · v-model 双向绑定</h3>
            <el-tag size="small" type="info">default</el-tag>
          </div>
        </div>
        <p class="demo-hint">
          最常见的列表分页场景：通过 <code>v-model:current-page</code> 与 <code>v-model:page-size</code> 双向绑定，<code>total</code> 传入总条数即可。
        </p>
        <div class="demo-stage">
          <jd-pagination
            v-model:current-page="basic.cur"
            v-model:page-size="basic.size"
            :total="basic.total"
            @current-change="logEvent('current-change', $event)"
            @size-change="logEvent('size-change', $event)"
          />
        </div>
        <div class="demo-result">
          <div class="result-label">当前状态：</div>
          <pre class="result-code">{{ formatState({ currentPage: basic.cur, pageSize: basic.size, total: basic.total }) }}</pre>
        </div>
      </div>

      <!-- 切换每页条数 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>size-change · 切页大小自动回首页</h3>
            <el-tag size="small" type="success">auto reset</el-tag>
          </div>
        </div>
        <p class="demo-hint">
          组件在 <code>handleSizeChange</code> 中检测到当前页非首页时会自动重置为 1，避免切大页后落在不存在的页码上。
        </p>
        <div class="demo-actions">
          <el-button size="small" @click="jumpToPage5">跳到第 5 页</el-button>
          <el-button size="small" @click="resetSizeDemo">重置</el-button>
        </div>
        <div class="demo-stage">
          <jd-pagination
            v-model:current-page="sizeDemo.cur"
            v-model:page-size="sizeDemo.size"
            :total="sizeDemo.total"
            @current-change="logEvent('size-demo current-change', $event)"
            @size-change="logEvent('size-demo size-change', $event)"
          />
        </div>
        <div class="demo-result">
          <div class="result-label">当前状态：</div>
          <pre class="result-code">{{ formatState({ currentPage: sizeDemo.cur, pageSize: sizeDemo.size }) }}</pre>
        </div>
      </div>

      <!-- 事件日志 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <h3>事件日志</h3>
          <el-button size="small" type="danger" :disabled="eventLogs.length === 0" @click="clearLogs">
            清空
          </el-button>
        </div>

        <div class="event-logs">
          <el-timeline v-if="eventLogs.length > 0">
            <el-timeline-item
              v-for="(log, i) in eventLogs"
              :key="i"
              :timestamp="log.timestamp"
              :type="log.type"
            >
              {{ log.message }}
            </el-timeline-item>
          </el-timeline>
          <el-alert v-else title="暂无事件日志，点击上方分页按钮触发" type="info" :closable="false" />
        </div>
      </div>

      <!-- Props -->
      <div class="demo-card">
        <div class="demo-card-head">
          <h3>Props</h3>
          <el-tag size="small" type="info">仅列出新增/封装层属性，其余 Element Plus 原生属性（<code>disabled</code> / <code>small</code> / <code>background</code> / <code>pagerCount</code> 等）通过 <code>$attrs</code> 透传</el-tag>
        </div>
        <table class="opt-table">
          <thead>
            <tr><th>属性名</th><th>类型</th><th>默认值</th><th>说明</th></tr>
          </thead>
          <tbody>
            <tr><td><code>currentPage</code></td><td>number</td><td><code>1</code></td><td>当前页码，支持 <code>v-model:current-page</code></td></tr>
            <tr><td><code>pageSize</code></td><td>number</td><td><code>10</code></td><td>每页条数，支持 <code>v-model:page-size</code></td></tr>
            <tr><td><code>total</code></td><td>number</td><td><code>0</code></td><td>数据总条数</td></tr>
            <tr><td><code>layout</code></td><td>string</td><td><code>'total, sizes, prev, pager, next, jumper, -&gt;, slot'</code></td><td>组件布局，子组件间逗号分隔</td></tr>
            <tr><td><code>pageSizes</code></td><td>number[]</td><td><code>[10, 20, 50, 100, 200]</code></td><td>每页条数选择器的选项</td></tr>
          </tbody>
        </table>
      </div>

      <!-- Events / Expose -->
      <div class="demo-card">
        <div class="demo-card-head">
          <h3>Events & 暴露方法</h3>
        </div>
        <ul class="prop-list">
          <li><code>update:current-page</code><span>当前页码变化时触发（v-model:current-page 同步）</span></li>
          <li><code>update:page-size</code><span>每页条数变化时触发（v-model:page-size 同步）</span></li>
          <li><code>size-change(size)</code><span>每页条数变化；非首页时自动回 1</span></li>
          <li><code>current-change(page)</code><span>当前页码变化</span></li>
          <li><code>prev-click(page)</code><span>点击上一页</span></li>
          <li><code>next-click(page)</code><span>点击下一页</span></li>
          <li><code>currentPage / pageSize</code><span>defineExpose 暴露，可通过 ref 直接读取受控值</span></li>
        </ul>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue';
import JdPagination from '@/components/jd-business/jd-pagination/jd-pagination.vue';

interface EventLog {
  timestamp: string;
  message: string;
  type: 'primary' | 'success' | 'warning' | 'danger' | 'info';
}

const localImportCode = `import JdPagination from '@/components/jd-business/jd-pagination/jd-pagination.vue';`;

const remoteImportCode = `import { defineAsyncComponent } from 'vue';
const JdPagination = defineAsyncComponent(() => import('crm-base/JDPagination'));`;

const templateCode = `<jd-pagination
  v-model:current-page="cur"
  v-model:page-size="size"
  :total="total"
  @current-change="loadList"
  @size-change="loadList"
/>`;

const basic = reactive({ cur: 1, size: 10, total: 256 });

const sizeDemo = reactive({ cur: 1, size: 10, total: 500 });
const jumpToPage5 = () => {
  sizeDemo.cur = 5;
};
const resetSizeDemo = () => {
  sizeDemo.cur = 1;
  sizeDemo.size = 10;
};

const eventLogs = ref<EventLog[]>([]);

const logEvent = (name: string, val: number) => {
  eventLogs.value.unshift({
    timestamp: new Date().toLocaleTimeString(),
    message: `${name} → ${val}`,
    type: 'primary',
  });
};

const clearLogs = () => {
  eventLogs.value = [];
};

const formatState = (state: Record<string, number>) => {
  return JSON.stringify(state, null, 2);
};
</script>

<style scoped lang="less">
.pagination-demo {
  padding: 24px 32px 48px;
  max-width: 1200px;
  margin: 0 auto;
  background: #f7f8fa;
  min-height: 100vh;
}

.demo-page-head {
  padding-bottom: 20px;
  margin-bottom: 24px;
  border-bottom: 1px solid #ebeef5;

  h1 {
    font-size: 22px;
    color: #1f1f1f;
    margin: 0 0 8px;
    font-weight: 600;
    padding-left: 12px;
    position: relative;

    &::before {
      content: '';
      position: absolute;
      left: 0;
      top: 2px;
      bottom: 2px;
      width: 4px;
      background: linear-gradient(180deg, #409eff 0%, #337ecc 100%);
      border-radius: 2px;
    }
  }

  p {
    font-size: 13px;
    color: #8c8c8c;
    margin: 0;
    padding-left: 12px;
  }
}

.mf-hint {
  margin-bottom: 20px;

  code {
    background: rgba(103, 194, 58, 0.12);
    color: #67c23a;
    padding: 1px 6px;
    border-radius: 3px;
    font-family: 'Monaco', monospace;
    font-size: 12px;
  }
}

.code-section {
  display: flex;
  flex-direction: column;
  gap: 16px;
  margin-bottom: 20px;
}

.code-alert {
  margin: 0;
}

.mac-window {
  background: #1e1e1e;
  border-radius: 10px;
  box-shadow: 0 12px 32px rgba(0, 0, 0, 0.28), 0 2px 6px rgba(0, 0, 0, 0.18);
  overflow: hidden;
  border: 1px solid #0a0a0a;
}

.mac-window__titlebar {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 9px 14px;
  background: linear-gradient(180deg, #3a3a3c 0%, #2c2c2e 100%);
  border-bottom: 1px solid #000;
  user-select: none;
}

.mac-window__lights {
  display: flex;
  gap: 8px;
  flex-shrink: 0;
}

.mac-window__light {
  width: 12px;
  height: 12px;
  border-radius: 50%;
  display: inline-block;
  box-shadow: inset 0 0 0 0.5px rgba(0, 0, 0, 0.4);

  &--red { background: #ff5f57; }
  &--yellow { background: #febc2e; }
  &--green { background: #28c840; }
}

.mac-window__title {
  flex: 1;
  text-align: center;
  color: #c7c7c7;
  font-size: 12px;
  font-family: -apple-system, BlinkMacSystemFont, 'SF Pro Text', sans-serif;
  letter-spacing: 0.3px;
}

.mac-window__spacer {
  width: 48px;
  flex-shrink: 0;
}

.mac-window__body {
  margin: 0;
  padding: 16px 20px;
  color: #f0f0f0;
  font-family: 'Monaco', 'Menlo', 'SF Mono', monospace;
  font-size: 13px;
  line-height: 1.75;
  overflow-x: auto;
  white-space: pre;
  background: #1e1e1e;
  min-height: 60px;
}

.demo-body {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.demo-card {
  background: #ffffff;
  border: 1px solid #ebeef5;
  border-radius: 10px;
  padding: 20px 24px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05), 0 4px 12px rgba(0, 0, 0, 0.03);
  transition: box-shadow 0.2s, border-color 0.2s;

  &:hover {
    box-shadow: 0 2px 6px rgba(0, 0, 0, 0.06), 0 8px 24px rgba(0, 0, 0, 0.05);
    border-color: #d9e2ec;
  }
}

.demo-card-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
  padding-bottom: 12px;
  border-bottom: 1px solid #f0f2f5;

  .card-title-wrap {
    display: flex;
    align-items: center;
    gap: 10px;
  }

  h3 {
    font-size: 15px;
    color: #1f1f1f;
    margin: 0;
    font-weight: 600;
    position: relative;
    padding-left: 10px;

    &::before {
      content: '';
      position: absolute;
      left: 0;
      top: 3px;
      bottom: 3px;
      width: 3px;
      background: #409eff;
      border-radius: 1.5px;
    }
  }
}

.demo-actions {
  display: flex;
  gap: 12px;
  flex-wrap: wrap;
  margin-bottom: 16px;
}

.demo-stage {
  padding: 16px;
  background: #fff;
  border: 1px solid #f0f0f0;
  border-radius: 6px;
  min-height: 80px;
  display: flex;
  align-items: center;
  justify-content: flex-start;
}

.demo-hint {
  margin: 0 0 12px;
  font-size: 12px;
  color: #606266;
  line-height: 1.7;
  background: linear-gradient(180deg, #f5f7fa 0%, #f0f4f8 100%);
  padding: 10px 14px;
  border-radius: 6px;
  border-left: 3px solid #409eff;

  code {
    background: #ecf5ff;
    color: #1b6dc1;
    padding: 1px 6px;
    border-radius: 3px;
    font-family: 'Monaco', monospace;
    font-size: 11px;
  }
}

.demo-result {
  margin-top: 16px;
  display: flex;
  flex-direction: column;
  gap: 6px;

  .result-label {
    font-size: 12px;
    color: #303133;
    font-weight: 600;
  }

  .result-code {
    margin: 0;
    background: #1f1f1f;
    color: #f0f0f0;
    padding: 12px 14px;
    border-radius: 6px;
    font-family: 'Monaco', 'Menlo', monospace;
    font-size: 12px;
    line-height: 1.6;
    overflow-x: auto;
    white-space: pre-wrap;
    word-break: break-all;
  }
}

.event-logs {
  max-height: 300px;
  overflow-y: auto;
}

.prop-list {
  list-style: none;
  padding: 0;
  margin: 0;

  li {
    padding: 9px 0;
    border-bottom: 1px solid #f5f7fa;
    font-size: 13px;
    color: #303133;
    line-height: 1.6;
    transition: background 0.15s;

    &:hover {
      background: #fafcff;
    }

    &:last-child {
      border-bottom: 0;
    }

    code {
      display: inline-block;
      min-width: 200px;
      background: #ecf5ff;
      color: #1b6dc1;
      padding: 2px 8px;
      border-radius: 3px;
      font-family: 'Monaco', monospace;
      font-size: 12px;
      margin-right: 12px;
    }
  }
}

.opt-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 8px;
  font-size: 12px;

  th,
  td {
    border: 1px solid #ebeef5;
    padding: 9px 11px;
    text-align: left;
    vertical-align: middle;
    line-height: 1.6;
  }

  th {
    background: linear-gradient(180deg, #f5f7fa 0%, #eef2f7 100%);
    color: #303133;
    font-weight: 600;
  }

  td {
    color: #606266;
  }

  tr:hover td {
    background: #fafcff;
  }

  td:first-child {
    color: #1f1f1f;
  }

  code {
    background: #ecf5ff;
    color: #1b6dc1;
    padding: 1px 6px;
    border-radius: 3px;
    font-family: 'Monaco', monospace;
    font-size: 11px;
    white-space: nowrap;
  }
}
</style>
