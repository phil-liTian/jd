<!--
 * @Author: phil
 * @Date: 2026-08-20
 * @Description: JDEnums 演示页面 - 业务枚举 / 标签 / 下拉选项的统一管理
-->
<template>
  <div class="enum-demo">
    <div class="demo-page-head">
      <h1>JDEnums 业务枚举</h1>
      <p>统一管理业务枚举值、中文标签与下拉选项，与后端枚举保持严格一致</p>
    </div>

    <el-alert
      class="mf-hint"
      type="success"
      :closable="false"
      show-icon
    >
      <template #title>
        使用 <code>pmc</code> 脚手架创建的项目已自动集成 <code>crm-base/JDEnums</code> 模块联邦配置，可直接 <code>import { CouponType, CouponTypeOptions } from 'crm-base/JDEnums'</code>，无需手动配置 remote。
      </template>
    </el-alert>

    <div class="quick-nav">
      <span class="quick-nav-label">快捷：</span>
      <el-link
        v-for="item in quickNav"
        :key="item.id"
        :underline="false"
        class="quick-nav-item"
        @click="scrollToCard(item.id)"
      >
        {{ item.title }}
      </el-link>
    </div>

    <!-- 代码接入示例 -->
    <div class="code-section">
      <el-alert
        type="warning"
        :closable="false"
        show-icon
        class="code-alert"
      >
        <template #title>
          下方代码仅为示例，实际项目接入请使用对应的 <strong>skill</strong> 完成模块联邦配置与枚举引入，不要直接复制粘贴。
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
          <div class="mac-window__title">usage.ts</div>
          <div class="mac-window__spacer"></div>
        </div>
        <pre class="mac-window__body">{{ usageCode }}</pre>
      </div>
    </div>

    <div class="demo-body">
      <!-- 枚举值 -->
      <div class="demo-card" data-anchor="enum-values">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>CouponType 枚举值</h3>
            <el-tag size="small" type="info">src/enums/coupon.ts</el-tag>
          </div>
        </div>
        <p class="demo-hint">
          取值与后端 <code>CouponType</code> 严格一致，<strong>请勿随意调整</strong>。<code>None = 0</code> 为占位值，防止序列化报错。
        </p>
        <table class="opt-table">
          <thead>
            <tr>
              <th>枚举名</th>
              <th>值</th>
              <th>中文标签</th>
              <th>说明</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="row in couponRows" :key="row.value">
              <td><code>{{ row.name }}</code></td>
              <td>{{ row.value }}</td>
              <td>
                <el-tag size="small" :type="row.value === 0 ? 'info' : 'success'">
                  {{ row.label }}
                </el-tag>
              </td>
              <td>{{ row.desc }}</td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- 下拉选项 -->
      <div class="demo-card" data-anchor="options">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>CouponTypeOptions 下拉选项</h3>
            <el-tag size="small" type="info">过滤 None</el-tag>
          </div>
        </div>
        <p class="demo-hint">
          <code>CouponTypeOptions</code> 自动过滤 <code>None</code>，直接喂给 <code>el-select</code> / <code>JDForm select</code> / <code>JDTable 列筛选项</code>。
        </p>
        <div class="demo-actions">
          <el-select v-model="selected" placeholder="选择券类型" style="width: 240px">
            <el-option
              v-for="opt in CouponTypeOptions"
              :key="opt.value"
              :label="opt.label"
              :value="opt.value"
            />
          </el-select>
        </div>
        <div class="demo-result" v-if="selected !== null">
          <div class="result-label">当前选中：</div>
          <pre class="result-code">value: {{ selected }}
label: {{ CouponTypeLabel[selected as CouponType] }}
name:  {{ CouponType[selected as CouponType] }}</pre>
        </div>
      </div>

      <!-- 反查标签 -->
      <div class="demo-card" data-anchor="label-reverse">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>反查中文标签</h3>
            <el-tag size="small" type="info">CouponTypeLabel[value]</el-tag>
          </div>
        </div>
        <p class="demo-hint">
          表格、详情页展示后端返回的数值时，用 <code>CouponTypeLabel[value]</code> 直接反查中文标签，避免散落在各组件中硬编码 if-else。
        </p>
        <table class="opt-table">
          <thead>
            <tr>
              <th>后端返回值</th>
              <th>反查代码</th>
              <th>展示结果</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="v in [1, 2, 5, 6]" :key="v">
              <td>{{ v }}</td>
              <td><code>CouponTypeLabel[{{ v }}]</code></td>
              <td>
                <el-tag size="small">{{ CouponTypeLabel[v as CouponType] }}</el-tag>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- 使用规范 -->
      <div class="demo-card" data-anchor="rules">
        <div class="demo-card-head">
          <h3>使用规范</h3>
        </div>
        <ul class="prop-list">
          <li><code>新增业务枚举</code><span>在 <code>src/enums/</code> 下新建文件，并在 <code>index.ts</code> 中 re-export</span></li>
          <li><code>枚举值</code><span>取值与后端严格一致，禁止随意调整；保留 <code>None = 0</code> 占位</span></li>
          <li><code>Label 表</code><span>使用 <code>Record&lt;Enum, string&gt;</code>，UI 展示统一从 Label 表反查</span></li>
          <li><code>Options 数组</code><span>过滤占位值，直接用于下拉/筛选；结构 <code>{ label, value }</code></span></li>
          <li><code>禁止硬编码</code><span>组件中禁止 <code>v-if="type === 1"</code>，统一用 <code>CouponType.Vouchers</code></span></li>
          <li><code>命名约定</code><span>枚举名 PascalCase；Label 表 = 枚举名 + Label；Options = 枚举名 + Options</span></li>
        </ul>
      </div>

      <!-- 主要导出 -->
      <div class="demo-card" data-anchor="exports">
        <div class="demo-card-head">
          <h3>主要导出</h3>
        </div>
        <ul class="prop-list">
          <li><code>CouponType</code><span>券类型枚举（0~7）</span></li>
          <li><code>CouponTypeLabel</code><span>枚举值 → 中文标签映射表</span></li>
          <li><code>CouponTypeOptions</code><span>下拉选项数组，已过滤 None</span></li>
        </ul>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue';
import { CouponType, CouponTypeLabel, CouponTypeOptions } from '@/enums';

const localImportCode = `import {
  CouponType,
  CouponTypeLabel,
  CouponTypeOptions,
} from '@/enums';`;

const remoteImportCode = `import {
  CouponType,
  CouponTypeLabel,
  CouponTypeOptions,
} from 'crm-base/JDEnums';`;

const usageCode = `// 1. 下拉选项：直接喂给 el-select
<el-select v-model="type">
  <el-option
    v-for="opt in CouponTypeOptions"
    :key="opt.value"
    :label="opt.label"
    :value="opt.value"
  />
</el-select>

// 2. 反查中文标签：表格展示后端返回的数值
const text = CouponTypeLabel[res.type];

// 3. 业务判断：禁止硬编码 v-if="type === 1"
if (type === CouponType.Vouchers) {
  // 代金券逻辑
}`;

const quickNav = [
  { id: 'enum-values', title: '枚举值' },
  { id: 'options', title: '下拉选项' },
  { id: 'label-reverse', title: '反查标签' },
  { id: 'rules', title: '使用规范' },
  { id: 'exports', title: '导出清单' },
];

const scrollToCard = (id: string) => {
  const el = document.querySelector(`[data-anchor="${id}"]`);
  if (el) el.scrollIntoView({ behavior: 'smooth', block: 'start' });
};

const selected = ref<CouponType | null>(null);

const couponRows = computed(() => {
  const descMap: Record<number, string> = {
    0: '占位值，防止序列化报错',
    1: '代金券',
    2: '折扣券',
    3: '兑换券',
    4: '优惠券',
    5: '停车券',
    6: '团购券',
    7: '入场券',
  };
  return (Object.keys(CouponTypeLabel) as unknown as CouponType[])
    .map((key) => Number(key) as CouponType)
    .map((value) => ({
      value,
      name: CouponType[value],
      label: CouponTypeLabel[value],
      desc: descMap[value] || '',
    }));
});
</script>

<style scoped lang="less">
.enum-demo {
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

.quick-nav {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 8px;
  margin-bottom: 20px;
  padding: 10px 16px;
  background: linear-gradient(180deg, #ffffff 0%, #f8fafc 100%);
  border: 1px solid #e4e7ed;
  border-bottom: 2px solid #409eff;
  border-radius: 8px;
  position: sticky;
  top: 0;
  z-index: 10;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.08), 0 1px 2px rgba(0, 0, 0, 0.04);
  backdrop-filter: blur(8px);
}

.quick-nav-label {
  font-size: 12px;
  color: #909399;
  font-weight: 600;
  letter-spacing: 0.5px;
  padding-right: 8px;
  border-right: 1px solid #e4e7ed;
  margin-right: 4px;
}

.quick-nav-item {
  font-size: 13px;
  padding: 4px 10px;
  border-radius: 4px;
  color: #595959;
  transition: all 0.2s;

  &:hover {
    background: #409eff;
    color: #fff;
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

  &--red {
    background: #ff5f57;
  }
  &--yellow {
    background: #febc2e;
  }
  &--green {
    background: #28c840;
  }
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
}

.demo-hint {
  margin-top: 0;
  margin-bottom: 12px;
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
      min-width: 180px;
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
</style>
