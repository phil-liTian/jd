<!--
 * @Author: phil
 * @Date: 2026-08-20
 * @Description: JdRichText 富文本组件演示页面
-->
<template>
  <div class="richtext-demo">
    <div class="demo-page-head">
      <h1>JdRichText 富文本编辑器</h1>
      <p>基于 jQuery xhEditor 1.1.14 封装的 Vue3 富文本组件，自带依赖与 270+ 静态资源，支持图片/视频上传</p>
    </div>

    <el-alert
      class="mf-hint"
      type="success"
      :closable="false"
      show-icon
    >
      <template #title>
        模块联邦已暴露为 <code>crm-base/JDRichText</code>，宿主应用可 <code>defineAsyncComponent(() => import('crm-base/JDRichText'))</code> 远程加载。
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
            <el-tag size="small" type="info">v-model + blur 同步</el-tag>
          </div>
        </div>
        <p class="demo-hint">
          v-model 绑定 HTML，编辑器在 <strong>失焦</strong> 时把内容同步回父组件（xheditor 无统一 change 事件，组件以 textarea 的 blur 兜底）。
        </p>

        <div class="demo-stage">
          <jd-rich-text
            v-model="basicHtml"
            :height="300"
            placeholder="请输入内容..."
            @ready="handleReady('basic')"
          />
        </div>

        <div class="demo-result">
          <div class="result-label">v-model 值（失焦后刷新）：</div>
          <pre class="result-code">{{ basicHtml || '（空）' }}</pre>
        </div>
      </div>

      <!-- 工具栏布局切换 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>tools · 工具栏布局切换</h3>
            <el-tag size="small" type="info">tools prop</el-tag>
          </div>
          <div class="card-actions">
            <el-radio-group v-model="toolsVal" size="small">
              <el-radio-button label="full">full</el-radio-button>
              <el-radio-button label="simple">simple</el-radio-button>
              <el-radio-button label="mini">mini</el-radio-button>
              <el-radio-button label="mfull">mfull</el-radio-button>
              <el-radio-button label="skin1">skin1</el-radio-button>
            </el-radio-group>
          </div>
        </div>
        <p class="demo-hint">
          <code>tools</code> 控制按钮布局，<code>skin</code> 控制皮肤，二者独立。切换 tools 需重新初始化编辑器（组件用 <code>:key</code> 强制重建）。
        </p>

        <div class="demo-stage">
          <jd-rich-text
            :key="`tools-${toolsVal}`"
            v-model="toolsHtml"
            :tools="toolsVal"
            :height="260"
          />
        </div>
      </div>

      <!-- 皮肤切换 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>skin · 皮肤切换</h3>
            <el-tag size="small" type="info">skin prop</el-tag>
          </div>
          <div class="card-actions">
            <el-radio-group v-model="skinVal" size="small">
              <el-radio-button label="default">default</el-radio-button>
              <el-radio-button label="nostyle">nostyle</el-radio-button>
              <el-radio-button label="o2007blue">o2007blue</el-radio-button>
              <el-radio-button label="o2007silver">o2007silver</el-radio-button>
              <el-radio-button label="vista">vista</el-radio-button>
            </el-radio-group>
          </div>
        </div>

        <div class="demo-stage">
          <jd-rich-text
            :key="`skin-${skinVal}`"
            v-model="skinHtml"
            :skin="skinVal"
            :height="260"
          />
        </div>
      </div>

      <!-- ref 调用 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>ref · 调用暴露方法</h3>
            <el-tag size="small" type="success">defineExpose</el-tag>
          </div>
        </div>
        <p class="demo-hint">
          通过 ref 调用 <code>getHtml()</code> / <code>setHtml(html)</code> / <code>getEditor()</code> / <code>destroy()</code>。
        </p>

        <div class="demo-actions">
          <el-button type="primary" @click="handleGetHtml">getHtml()</el-button>
          <el-button type="success" @click="handleSetHtml">setHtml(预设内容)</el-button>
          <el-button @click="handleClearHtml">setHtml('')</el-button>
        </div>

        <div class="demo-stage">
          <jd-rich-text ref="editorRef" v-model="refHtml" :height="240" />
        </div>

        <div class="demo-result" v-if="refResult">
          <div class="result-label">getHtml 返回：</div>
          <pre class="result-code">{{ refResult }}</pre>
        </div>
      </div>

      <!-- cleanPaste 粘贴净化 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>cleanPaste · 粘贴净化</h3>
            <el-tag size="small" type="warning">cleanPaste prop</el-tag>
          </div>
          <div class="card-actions">
            <el-radio-group v-model="cleanPasteVal" size="small">
              <el-radio-button :label="0">0 不清理</el-radio-button>
              <el-radio-button :label="1">1 仅清理 Word</el-radio-button>
              <el-radio-button :label="2">2 清理所有 HTML</el-radio-button>
            </el-radio-group>
          </div>
        </div>
        <p class="demo-hint">
          默认 <code>cleanPaste:2</code> 清理所有 HTML 且过滤 <code>&lt;img&gt;</code>。从 Word/网页粘贴内容到下方编辑器观察差异。
        </p>

        <div class="demo-stage">
          <jd-rich-text
            :key="`clean-${cleanPasteVal}`"
            v-model="cleanHtml"
            :clean-paste="cleanPasteVal"
            :height="240"
          />
        </div>
      </div>

      <!-- disabled / 只读 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>初始内容回填</h3>
            <el-tag size="small" type="info">v-model 初始值</el-tag>
          </div>
          <div class="card-actions">
            <el-button size="small" @click="presetHtml = presetA">预设方案 A</el-button>
            <el-button size="small" @click="presetHtml = presetB">预设方案 B</el-button>
            <el-button size="small" @click="presetHtml = ''">清空</el-button>
          </div>
        </div>
        <p class="demo-hint">
          外部 <code>v-model</code> 变化会同步到编辑器（组件内 watch + 同步锁防循环），可用于编辑场景反显已有 HTML。
        </p>

        <div class="demo-stage">
          <jd-rich-text
            :key="`preset-${presetKey}`"
            v-model="presetHtml"
            :height="240"
          />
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
          <el-alert v-else title="暂无事件日志" type="info" :closable="false" />
        </div>
      </div>

      <!-- Props -->
      <div class="demo-card">
        <div class="demo-card-head">
          <h3>Props</h3>
        </div>
        <table class="opt-table">
          <thead>
            <tr><th>属性名</th><th>类型</th><th>默认值</th><th>说明</th></tr>
          </thead>
          <tbody>
            <tr><td><code>modelValue</code></td><td>string</td><td><code>''</code></td><td>v-model 绑定的 HTML 内容</td></tr>
            <tr><td><code>tools</code></td><td>string</td><td><code>'skin1'</code></td><td>工具栏布局：<code>full</code>/<code>simple</code>/<code>mini</code>/<code>mfull</code>/<code>skin1</code></td></tr>
            <tr><td><code>skin</code></td><td>string</td><td><code>'default'</code></td><td>皮肤：<code>default</code>/<code>nostyle</code>/<code>o2007blue</code>/<code>o2007silver</code>/<code>vista</code></td></tr>
            <tr><td><code>height</code></td><td>number</td><td><code>300</code></td><td>编辑器高度（px）</td></tr>
            <tr><td><code>rows</code></td><td>number</td><td><code>20</code></td><td>textarea 行数（占位，初始化后由 xheditor 接管）</td></tr>
            <tr><td><code>placeholder</code></td><td>string</td><td><code>''</code></td><td>占位提示文本</td></tr>
            <tr><td><code>cleanPaste</code></td><td>number</td><td><code>2</code></td><td>粘贴模式：0 不清理 / 1 仅清理 Word / 2 清理所有 HTML</td></tr>
            <tr><td><code>uploadImgUrl</code></td><td>string</td><td>—</td><td>自定义图片上传页 URL（带 <code>!</code> 前缀表示 iframe 模态）</td></tr>
            <tr><td><code>uploadVideoUrl</code></td><td>string</td><td>—</td><td>自定义视频上传页 URL</td></tr>
            <tr><td><code>upImgExt</code></td><td>string</td><td><code>'jpg,jpeg,gif,png'</code></td><td>允许上传的图片扩展名</td></tr>
          </tbody>
        </table>
      </div>

      <!-- Events / Expose -->
      <div class="demo-card">
        <div class="demo-card-head">
          <h3>Events & 暴露方法</h3>
        </div>
        <ul class="prop-list">
          <li><code>update:modelValue(value)</code><span>编辑器内容变化（失焦时同步）</span></li>
          <li><code>ready(editor)</code><span>xheditor 实例初始化完成</span></li>
          <li><code>getHtml()</code><span>获取编辑器 HTML 源码</span></li>
          <li><code>setHtml(html)</code><span>设置编辑器 HTML 源码</span></li>
          <li><code>getEditor()</code><span>获取底层 xheditor 实例</span></li>
          <li><code>destroy()</code><span>销毁编辑器（组件卸载时自动调用）</span></li>
        </ul>
      </div>

      <!-- env & 注意事项 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <h3>环境变量与限制</h3>
        </div>
        <p class="demo-hint">
          上传相关域名统一从 <code>.env</code> 读取：<code>VITE_APP_IMG_URL</code> / <code>VITE_APP_UPLOAD_URL</code> /
          <code>VITE_APP_VIDEO_UPLOAD_URL</code> / <code>VITE_APP_CDN_URL</code>。无 hostname 嗅探回退。
        </p>
        <p class="demo-hint">
          <strong>CSP：</strong>xhEditor 在上传回调中使用 <code>eval</code>，宿主 <code>script-src</code> 须允许 <code>'unsafe-eval'</code>，否则上传流程失败。
        </p>
        <p class="demo-hint">
          <strong>jQuery 污染：</strong>组件会把 jQuery 挂到 <code>window.$</code>/<code>window.jQuery</code>，覆盖宿主已有的 jQuery（设计接受）。
        </p>
        <p class="demo-hint">
          <strong>上传 iframe CDN：</strong><code>upload.html</code>/<code>upload2.html</code> 通过 <code>//i0.mallcoo.net</code> 加载 uploadify/app.js，该 CDN 不可达则上传不可用。
        </p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import { ElMessage } from 'element-plus';
import JdRichText from '@/components/jd-business/jd-richText/jd-richText.vue';

interface EventLog {
  timestamp: string;
  message: string;
  type: 'primary' | 'success' | 'warning' | 'danger' | 'info';
}

const localImportCode = `import JdRichText from '@/components/jd-business/jd-richText/jd-richText.vue';`;

const remoteImportCode = `import { defineAsyncComponent } from 'vue';
const JdRichText = defineAsyncComponent(() => import('crm-base/JDRichText'));`;

const templateCode = `<jd-rich-text
  v-model="html"
  :tools="'skin1'"
  :skin="'default'"
  :height="400"
  :clean-paste="2"
  placeholder="请输入内容..."
  @ready="handleReady"
/>`;

const basicHtml = ref('<p>初始 <strong>内容</strong>，编辑后失焦同步到下方。</p>');
const toolsHtml = ref('<p>切换 tools 观察按钮布局变化</p>');
const skinHtml = ref('<p>切换 skin 观察皮肤变化</p>');
const refHtml = ref('<p>点击下方按钮调用 ref 方法</p>');
const cleanHtml = ref('');

const toolsVal = ref<'full' | 'simple' | 'mini' | 'mfull' | 'skin1'>('skin1');
const skinVal = ref<'default' | 'nostyle' | 'o2007blue' | 'o2007silver' | 'vista'>('default');
const cleanPasteVal = ref<0 | 1 | 2>(2);

const editorRef = ref<InstanceType<typeof JdRichText>>();
const refResult = ref('');

const presetA = `<h3>方案 A</h3><p>这是一段预设的 <strong>HTML</strong> 内容，包含 <em>样式</em> 与 <a href="https://example.com">链接</a>。</p><ul><li>列表项 1</li><li>列表项 2</li></ul>`;
const presetB = `<h2>方案 B</h2><p>表格示例：</p><table border="1"><tr><th>A</th><th>B</th></tr><tr><td>1</td><td>2</td></tr></table>`;
const presetHtml = ref(presetA);
const presetKey = ref(0);

const eventLogs = ref<EventLog[]>([]);

const addLog = (message: string, type: EventLog['type'] = 'info') => {
  eventLogs.value.unshift({
    timestamp: new Date().toLocaleTimeString(),
    message,
    type,
  });
};

const handleReady = (tag: string) => {
  addLog(`[${tag}] ready: xheditor 初始化完成`, 'success');
};

const handleGetHtml = () => {
  const html = editorRef.value?.getHtml() ?? '';
  refResult.value = html;
  addLog(`ref.getHtml() 调用，长度 ${html.length}`, 'primary');
};

const handleSetHtml = () => {
  editorRef.value?.setHtml('<h3>setHtml 注入</h3><p>通过 ref.setHtml 同步到编辑器。</p>');
  refHtml.value = editorRef.value?.getHtml() ?? '';
  addLog('ref.setHtml() 已注入预设内容', 'success');
  ElMessage.success('setHtml 完成');
};

const handleClearHtml = () => {
  editorRef.value?.setHtml('');
  refHtml.value = '';
  addLog('ref.setHtml("") 已清空', 'warning');
  ElMessage.info('已清空');
};

const clearLogs = () => {
  eventLogs.value = [];
  addLog('已清空事件日志', 'danger');
};
</script>

<style scoped lang="less">
.richtext-demo {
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
    max-height: 240px;
    overflow-y: auto;
  }
}

.code-block-label {
  font-size: 12px;
  color: #303133;
  font-weight: 600;
  margin: 12px 0 6px;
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
      min-width: 220px;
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
