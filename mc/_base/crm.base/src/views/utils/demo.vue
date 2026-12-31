<!--
 * @Author: phil
 * @Date: 2026-08-20
 * @Description: JDUtils 工具方法集演示页面
-->
<template>
  <div class="utils-demo">
    <div class="demo-page-head">
      <h1>JDUtils 工具方法集</h1>
      <p>通用工具函数集合，涵盖防抖节流、深拷贝、剪贴板、图片 URL 格式化、导出任务处理等</p>
    </div>

    <el-alert
      class="mf-hint"
      type="success"
      :closable="false"
      show-icon
    >
      <template #title>
        使用 <code>pmc</code> 脚手架创建的项目已自动集成 <code>crm-base/JDUtils</code> 模块联邦配置，可直接 <code>import { deepClone, debounce, copyText } from 'crm-base/JDUtils'</code>。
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
          下方代码仅为示例，实际项目接入请使用对应的 <strong>skill</strong> 完成模块联邦配置与工具方法引入，不要直接复制粘贴。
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
      <!-- 防抖与节流 -->
      <div class="demo-card" data-anchor="debounce-throttle">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>防抖与节流</h3>
            <el-tag size="small" type="info">debounce · throttle</el-tag>
          </div>
        </div>

        <div class="demo-row">
          <div class="demo-col">
            <div class="col-title">debounce（默认 300ms，最后一次触发后执行）</div>
            <el-input v-model="inputDebounce" placeholder="快速输入触发防抖" @input="onInputDebounce" />
            <div class="demo-result-inline">
              <span class="result-label">触发次数：</span>
              <el-tag size="small">{{ debounceCount }}</el-tag>
              <span class="result-label" style="margin-left: 16px;">最新值：</span>
              <el-tag size="small" type="success">{{ debounceLastValue || '—' }}</el-tag>
            </div>
          </div>

          <div class="demo-col">
            <div class="col-title">throttle（1000ms 内只执行一次）</div>
            <el-button type="primary" @click="onClickThrottle">
              连续点击触发节流 ({{ throttleClickCount }})
            </el-button>
            <div class="demo-result-inline">
              <span class="result-label">实际执行：</span>
              <el-tag size="small">{{ throttleExecCount }}</el-tag>
            </div>
          </div>
        </div>

        <ul class="prop-list">
          <li><code>debounce(fn, delay=300)</code><span>延迟执行，多次触发只执行最后一次</span></li>
          <li><code>debounceImmediate(fn, delay, immediate=true)</code><span>首次立即执行，后续延迟</span></li>
          <li><code>debounceWithCancel(fn, delay)</code><span>返回 { debouncedFn, cancel }，可手动取消</span></li>
          <li><code>throttle(fn, delay)</code><span>时间窗内只执行一次</span></li>
          <li><code>throttleImmediate(fn, delay)</code><span>首次立即执行</span></li>
          <li><code>throttleWithCancel(fn, delay)</code><span>带 cancel 方法</span></li>
          <li><code>useDebouncedRef(value, delay)</code><span>Vue customRef，输入框双向绑定时延迟更新</span></li>
          <li><code>useDebounce(fn, delay=500)</code><span>基于 ref 的防抖包装</span></li>
        </ul>
      </div>

      <!-- 深拷贝 -->
      <div class="demo-card" data-anchor="deep-clone">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>深拷贝</h3>
            <el-tag size="small" type="info">deepClone</el-tag>
          </div>
        </div>

        <div class="demo-actions">
          <el-button type="primary" @click="runDeepClone">运行 deepClone</el-button>
          <el-button type="primary" @click="runFastDeepClone">运行 fastDeepClone</el-button>
          <el-button type="warning" @click="runCircularClone">带循环引用 deepCloneWithCircular</el-button>
        </div>

        <div class="demo-result" v-if="results.clone">
          <div class="result-label">原始对象：</div>
          <pre class="result-code">{{ formatResult(results.clone.original) }}</pre>
          <div class="result-label">克隆结果：</div>
          <pre class="result-code">{{ formatResult(results.clone.cloned) }}</pre>
          <div class="result-label">修改克隆后不影响原对象：{{ results.clone.independent }}</div>
        </div>

        <ul class="prop-list">
          <li><code>deepClone(value)</code><span>支持 Date/RegExp/Map/Set/数组/对象，保留原型链与访问器</span></li>
          <li><code>deepCloneWithCircular(value, visited?)</code><span>带循环引用检测，推荐默认使用</span></li>
          <li><code>fastDeepClone(value)</code><span>JSON 方案，不支持函数/Symbol/循环引用，失败自动回退</span></li>
        </ul>
      </div>

      <!-- 剪贴板 -->
      <div class="demo-card" data-anchor="clipboard">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>剪贴板</h3>
            <el-tag size="small" type="info">copyText</el-tag>
          </div>
        </div>

        <div class="demo-actions">
          <el-input v-model="copyInput" placeholder="输入文本后点击复制" style="width: 360px" />
          <el-button type="primary" @click="onCopy">复制文本</el-button>
        </div>

        <p class="demo-hint">
          基于 <code>vue-clipboard3</code>，自带 ElMessage 成功/失败提示；非 HTTPS 环境自动回退 <code>document.execCommand('copy')</code>。
        </p>

        <ul class="prop-list">
          <li><code>copyText(text, successMsg?, errorMsg?)</code><span>返回 Promise&lt;boolean&gt;，空文本会 warning 提示</span></li>
        </ul>
      </div>

      <!-- 图片 URL 格式化 -->
      <div class="demo-card" data-anchor="img-url">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>图片 URL 格式化</h3>
            <el-tag size="small" type="info">formatImgUrl</el-tag>
          </div>
        </div>

        <div class="demo-actions">
          <el-input v-model="imgInput" placeholder="原图相对路径，如 mallcoo/2024/01/01/abc.jpg" style="width: 360px" />
          <el-input-number v-model="imgWidth" :min="1" :max="2000" placeholder="宽" style="width: 120px" />
          <el-input-number v-model="imgHeight" :min="1" :max="2000" placeholder="高" style="width: 120px" />
          <el-select v-model="imgType" style="width: 160px">
            <el-option label="0 等比缩放" :value="0" />
            <el-option label="1 裁剪" :value="1" />
            <el-option label="2 补白" :value="2" />
            <el-option label="3 以宽为准等比" :value="3" />
            <el-option label="4 以高为准等比" :value="4" />
          </el-select>
          <el-button type="primary" @click="runFormatImg">生成</el-button>
        </div>

        <div class="demo-result" v-if="results.imgUrl">
          <div class="result-label">生成结果：</div>
          <pre class="result-code">{{ results.imgUrl }}</pre>
        </div>

        <p class="demo-hint">
          <code>formatImgUrl(value, width?, height?, type?, quality=100, folder='png')</code>
          按宽高 / 缩放模式拼出 CDN 图片地址，host 从 <code>VITE_APP_IMG_URL</code> 取（缺省回退 <code>https://i1-t.mallcoo.cn</code>）。type: 0 等比 / 1 裁剪 / 2 补白 / 3 以宽为准 / 4 以高为准。
        </p>
      </div>

      <!-- 导出任务处理 -->
      <div class="demo-card" data-anchor="export">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>导出任务处理</h3>
            <el-tag size="small" type="info">handleExportResult</el-tag>
          </div>
        </div>

        <div class="demo-actions">
          <el-button type="success" @click="runExportSuccess">bizCode=1 成功</el-button>
          <el-button type="warning" @click="runExportBizError">bizCode=2000 业务错误</el-button>
          <el-button type="danger" @click="runExportFail">其他失败</el-button>
        </div>

        <p class="demo-hint">
          统一处理导出接口返回的 BizResult：bizCode=1 询问是否跳转下载中心；bizCode=2000 弹窗按 msg 提示；其他 ElMessage.error。
        </p>

        <ul class="prop-list">
          <li><code>handleExportResult(res, { downloadUrl, successText, failText })</code><span>res 为 { bizCode, msg, data }，用户取消弹窗不抛错不跳转</span></li>
        </ul>
      </div>

      <!-- 通用工具 -->
      <div class="demo-card" data-anchor="common">
        <div class="demo-card-head">
          <h3>其他通用工具</h3>
        </div>
        <ul class="prop-list">
          <li><code>isFunction(val)</code><span>判断是否为函数</span></li>
          <li><code>isNullOrEmpty(val)</code><span>判空：null/undefined/空串/'undefined'/'null' 均视为空</span></li>
        </ul>
      </div>

      <!-- 导出清单 -->
      <div class="demo-card" data-anchor="exports">
        <div class="demo-card-head">
          <h3>主要导出</h3>
        </div>
        <ul class="prop-list">
          <li><code>deepClone / deepCloneWithCircular / fastDeepClone</code><span>深拷贝三件套</span></li>
          <li><code>debounce / debounceImmediate / debounceWithCancel</code><span>防抖三件套</span></li>
          <li><code>throttle / throttleImmediate / throttleWithCancel</code><span>节流三件套</span></li>
          <li><code>useDebouncedRef / useDebounce</code><span>Vue ref 防抖</span></li>
          <li><code>copyText</code><span>剪贴板复制</span></li>
          <li><code>formatImgUrl</code><span>图片 URL 格式化</span></li>
          <li><code>handleExportResult</code><span>导出任务统一处理</span></li>
          <li><code>isNullOrEmpty / isFunction</code><span>类型与空值判断</span></li>
        </ul>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onUnmounted } from 'vue';
import {
  debounce,
  throttle,
  deepClone,
  deepCloneWithCircular,
  fastDeepClone,
  copyText,
  formatImgUrl,
  handleExportResult,
} from '@/utils';

// ---- 快捷菜单锚点列表（新增方法时在此追加即可）----
const quickNav = [
  { id: 'debounce-throttle', title: '防抖节流' },
  { id: 'deep-clone', title: '深拷贝' },
  { id: 'clipboard', title: '剪贴板' },
  { id: 'img-url', title: '图片URL' },
  { id: 'export', title: '导出任务' },
  { id: 'common', title: '通用工具' },
  { id: 'exports', title: '导出清单' },
];

const localImportCode = `import {
  debounce,
  throttle,
  deepClone,
  deepCloneWithCircular,
  fastDeepClone,
  copyText,
  formatImgUrl,
  handleExportResult,
  useDebouncedRef,
  isNullOrEmpty,
  isFunction,
} from '@/utils';`;

const remoteImportCode = `import {
  debounce,
  throttle,
  deepClone,
  copyText,
  formatImgUrl,
  handleExportResult,
} from 'crm-base/JDUtils';`;

const usageCode = `// 1. 防抖：输入框 500ms 后触发
const onSearch = debounce((keyword: string) => {
  console.log('搜索：', keyword);
}, 500);

// 2. 深拷贝（带循环引用检测）
const cloned = deepCloneWithCircular(original);

// 3. 剪贴板复制
await copyText('Hello JDUtils');

// 4. 图片 URL 格式化（200×200 以宽为准等比缩放）
const url = formatImgUrl('Mall/00/00/wKgB91aB.png', 200, 200, 3);

// 5. 导出任务统一处理
await handleExportResult(res, {
  downloadUrl: 'https://example.com/download-center',
});

// 6. Vue ref 防抖
const keyword = useDebouncedRef('', 300);`;

const scrollToCard = (id: string) => {
  const el = document.querySelector(`[data-anchor="${id}"]`);
  if (el) el.scrollIntoView({ behavior: 'smooth', block: 'start' });
};

// ---- 防抖 ----
const inputDebounce = ref('');
const debounceCount = ref(0);
const debounceLastValue = ref('');
const debouncedHandler = debounce((val: string) => {
  debounceCount.value += 1;
  debounceLastValue.value = val;
}, 500);
const onInputDebounce = (val: string) => debouncedHandler(val);

// ---- 节流 ----
const throttleClickCount = ref(0);
const throttleExecCount = ref(0);
const throttledClick = throttle(() => {
  throttleExecCount.value += 1;
}, 1000);
const onClickThrottle = () => {
  throttleClickCount.value += 1;
  throttledClick();
};

// ---- 深拷贝 ----
const results = reactive<Record<string, any>>({
  clone: null,
  imgUrl: null,
});

const formatResult = (val: any) => {
  if (val === null || val === undefined) return '';
  if (typeof val === 'string') return val;
  try {
    return JSON.stringify(val, (_k, v) => (typeof v === 'function' ? '[Function]' : v), 2);
  } catch {
    return String(val);
  }
};

const runDeepClone = () => {
  const original = { name: 'phil', tags: ['a', 'b'], meta: { age: 18, time: new Date() } };
  const cloned = deepClone(original);
  cloned.tags.push('c');
  cloned.meta.age = 99;
  results.clone = {
    original,
    cloned,
    independent: original.tags.length === 2 && original.meta.age === 18,
  };
};

const runFastDeepClone = () => {
  const original = { name: 'phil', list: [1, 2, 3], time: new Date().toISOString() };
  const cloned = fastDeepClone(original);
  cloned.list.push(4);
  results.clone = {
    original,
    cloned,
    independent: original.list.length === 3,
  };
};

const runCircularClone = () => {
  const original: any = { name: 'phil' };
  original.self = original;
  original.list = [1, 2];
  original.list.push(original);
  try {
    const cloned = deepCloneWithCircular(original);
    results.clone = {
      original: '[含循环引用，无法序列化展示]',
      cloned: '[克隆成功，cloned.self === cloned]',
      independent: cloned.self === cloned && cloned.list[2] === cloned,
    };
  } catch (e: any) {
    results.clone = { error: e?.message || String(e) };
  }
};

// ---- 剪贴板 ----
const copyInput = ref('Hello JDUtils');
const onCopy = () => copyText(copyInput.value);

// ---- 图片 URL ----
const imgInput = ref('mallcoo/2024/01/01/abc.jpg');
const imgWidth = ref(200);
const imgHeight = ref(200);
const imgType = ref(3);
const runFormatImg = () => {
  results.imgUrl = formatImgUrl(
    imgInput.value,
    imgWidth.value,
    imgHeight.value,
    imgType.value,
  );
};

// ---- 导出任务 ----
const runExportSuccess = () =>
  handleExportResult(
    { bizCode: 1, msg: '任务生成成功', data: null },
    { downloadUrl: 'https://demo.example.com/download-center' },
  );
const runExportBizError = () =>
  handleExportResult({ bizCode: 2000, msg: '查询条件不能为空' });
const runExportFail = () =>
  handleExportResult({ bizCode: 500, msg: '服务器繁忙' });

onUnmounted(() => {
  // 避免 SPA 路由切换后定时器仍在跑
});
</script>

<style scoped lang="less">
.utils-demo {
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

.demo-row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 24px;

  @media (max-width: 768px) {
    grid-template-columns: 1fr;
  }
}

.demo-col {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.col-title {
  font-size: 13px;
  color: #303133;
  font-weight: 600;
}

.demo-actions {
  display: flex;
  gap: 12px;
  flex-wrap: wrap;
  align-items: center;
}

.demo-hint {
  margin: 12px 0 0;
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

.demo-result-inline {
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 12px;

  .result-label {
    color: #303133;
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

.prop-list {
  list-style: none;
  padding: 0;
  margin: 12px 0 0;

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
      min-width: 280px;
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
