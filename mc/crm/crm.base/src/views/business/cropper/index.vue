<!--
 * @Author: phil
 * @Date: 2026-08-20
 * @Description: JdCropper 图片裁剪组件演示页面
-->
<template>
  <div class="cropper-demo">
    <div class="demo-page-head">
      <h1>JdCropper 图片裁剪</h1>
      <p>基于 vue-cropper 封装的 Vue3 图片选择 / 裁剪 / 上传一体化组件，支持三种布局与固定比例裁剪</p>
    </div>

    <el-alert
      class="mf-hint"
      type="success"
      :closable="false"
      show-icon
    >
      <template #title>
        模块联邦已暴露为 <code>crm-base/JDCropper</code>，宿主应用可 <code>defineAsyncComponent(() => import('crm-base/JDCropper'))</code> 远程加载。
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
      <!-- leftRight 默认布局 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>leftRight · 左缩略图 + 右文案（默认）</h3>
            <el-tag size="small" type="info">uploadType=leftRight</el-tag>
          </div>
        </div>

        <div class="demo-stage">
          <jd-cropper
            :options="leftRightOptions"
            @submit="handleSubmit('leftRight', $event)"
            @cancel="handleCancel('leftRight')"
          />
        </div>

        <div class="demo-result" v-if="results.leftRight">
          <div class="result-label">submit 返回：</div>
          <pre class="result-code">{{ formatResult(results.leftRight) }}</pre>
        </div>
      </div>

      <!-- topBottom 上预览 + 下按钮 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>topBottom · 上预览 + 下按钮</h3>
            <el-tag size="small" type="info">uploadType=topBottom</el-tag>
          </div>
        </div>

        <div class="demo-stage">
          <jd-cropper
            :options="topBottomOptions"
            @submit="handleSubmit('topBottom', $event)"
            @cancel="handleCancel('topBottom')"
          />
        </div>

        <div class="demo-result" v-if="results.topBottom">
          <div class="result-label">submit 返回：</div>
          <pre class="result-code">{{ formatResult(results.topBottom) }}</pre>
        </div>
      </div>

      <!-- original 仅裁剪弹窗 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>original · 仅裁剪弹窗</h3>
            <el-tag size="small" type="info">uploadType=original</el-tag>
          </div>
        </div>
        <p class="demo-hint">
          original 模式不渲染缩略图，仅承载隐藏 file input 与裁剪弹窗；常作为其他布局的底层，也可单独使用。
        </p>

        <div class="demo-stage original-stage">
          <jd-cropper
            :options="originalOptions"
            @submit="handleSubmit('original', $event)"
            @cancel="handleCancel('original')"
          />
        </div>

        <div class="demo-result" v-if="results.original">
          <div class="result-label">submit 返回：</div>
          <pre class="result-code">{{ formatResult(results.original) }}</pre>
        </div>
      </div>

      <!-- ref 调用 showImg -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>ref 调用 showImg · 外部设置展示图</h3>
            <el-tag size="small" type="success">defineExpose</el-tag>
          </div>
        </div>
        <p class="demo-hint">
          通过 ref 调用 <code>showImg(url)</code> 可在外部设置 leftRight / topBottom 布局的展示图，常用于编辑场景反显已有图片。
        </p>

        <div class="demo-actions">
          <el-button type="primary" @click="setShowImg">
            设置展示图（leftRight）
          </el-button>
          <el-button @click="clearShowImg">
            清空展示图（传空串）
          </el-button>
        </div>

        <div class="demo-stage">
          <jd-cropper
            ref="cropperRef"
            :options="refOptions"
            @submit="handleSubmit('ref', $event)"
          />
        </div>
      </div>

      <!-- disabled 禁用 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>disabled · 禁用交互</h3>
            <el-tag size="small" type="warning">disabled=true</el-tag>
          </div>
          <div class="card-actions">
            <el-switch v-model="disabledVal" />
          </div>
        </div>

        <div class="demo-stage">
          <jd-cropper
            :options="disabledOptions"
            :disabled="disabledVal"
            @submit="handleSubmit('disabled', $event)"
          />
        </div>
      </div>

      <!-- 比例切换 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <div class="card-title-wrap">
            <h3>fixedNumber · 裁剪比例切换</h3>
            <el-tag size="small" type="info">fixed=true</el-tag>
          </div>
          <div class="card-actions">
            <el-radio-group v-model="ratioVal" size="small">
              <el-radio-button label="1:1">1:1</el-radio-button>
              <el-radio-button label="16:9">16:9</el-radio-button>
              <el-radio-button label="4:3">4:3</el-radio-button>
              <el-radio-button label="3:4">3:4</el-radio-button>
            </el-radio-group>
          </div>
        </div>

        <div class="demo-stage">
          <jd-cropper
            :options="ratioOptions"
            @submit="handleSubmit('ratio', $event)"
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
            <tr><td><code>options</code></td><td>object</td><td><code>{}</code></td><td>裁剪 / 上传配置，详见下表</td></tr>
            <tr><td><code>disabled</code></td><td>boolean</td><td><code>false</code></td><td>是否禁用</td></tr>
          </tbody>
        </table>
      </div>

      <!-- options 字段 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <h3>options 字段</h3>
        </div>
        <table class="opt-table">
          <thead>
            <tr><th>字段</th><th>类型</th><th>默认值</th><th>说明</th></tr>
          </thead>
          <tbody>
            <tr><td><code>uploadType</code></td><td>string</td><td><code>'original'</code></td><td>布局类型：<code>'original'</code> / <code>'leftRight'</code>(空值同) / <code>'topBottom'</code></td></tr>
            <tr><td><code>initImgUrl</code></td><td>string</td><td>—</td><td>初始图片地址（leftRight/topBottom 生效）</td></tr>
            <tr><td><code>imgTypesLimit</code></td><td>string</td><td>'.png,.jpg,.jpeg,.gif,.bmp'</td><td>允许的图片扩展名</td></tr>
            <tr><td><code>imgFolder</code></td><td>string</td><td><code>'sp_mall'</code></td><td>上传文件夹</td></tr>
            <tr><td><code>uploadUrl</code></td><td>string</td><td>—</td><td>自定义上传地址，缺省走 env / hostname 嗅探</td></tr>
            <tr><td><code>maxSize</code></td><td>number/string</td><td><code>2</code></td><td>图片大小上限（MB）</td></tr>
            <tr><td><code>outputType</code></td><td>string</td><td><code>'jpeg'</code></td><td>输出图片类型</td></tr>
            <tr><td><code>isShowDelBtn</code></td><td>boolean</td><td><code>true</code></td><td>是否显示删除按钮</td></tr>
            <tr><td><code>autoCrop</code></td><td>boolean</td><td><code>true</code></td><td>是否默认生成截图框</td></tr>
            <tr><td><code>fixed</code></td><td>boolean</td><td><code>true</code></td><td>是否开启截图框宽高固定比例</td></tr>
            <tr><td><code>fixedNumber</code></td><td>number[]</td><td><code>[1,1]</code></td><td>截图框宽高比例</td></tr>
            <tr><td><code>fixedBox</code></td><td>boolean</td><td><code>false</code></td><td>固定截图框大小</td></tr>
            <tr><td><code>full</code></td><td>boolean</td><td><code>true</code></td><td>是否输出原图比例截图</td></tr>
            <tr><td><code>canMoveBox</code></td><td>boolean</td><td><code>true</code></td><td>截图框能否拖动</td></tr>
            <tr><td><code>centerBox</code></td><td>boolean</td><td><code>true</code></td><td>截图框是否被限制在图片里</td></tr>
            <tr><td><code>autoCropWidth</code></td><td>number</td><td><code>100</code></td><td>自动截图框宽</td></tr>
            <tr><td><code>autoCropHeight</code></td><td>number</td><td><code>100</code></td><td>自动截图框高</td></tr>
            <tr><td><code>enlarge</code></td><td>number</td><td><code>1</code></td><td>输出比例倍数（0~max，过大可能卡顿）</td></tr>
            <tr><td><code>content</code></td><td>string</td><td>—</td><td>文案内容（leftRight 右侧 / topBottom 底部展示）</td></tr>
            <tr><td><code>imageFile</code></td><td>File</td><td>—</td><td>初始图片 File 对象（original 模式挂载后自动触发上传）</td></tr>
          </tbody>
        </table>
      </div>

      <!-- Events / Expose -->
      <div class="demo-card">
        <div class="demo-card-head">
          <h3>Events & 暴露方法</h3>
        </div>
        <ul class="prop-list">
          <li><code>submit(res)</code><span>裁剪上传完成返回上传响应对象（含 <code>fullPath</code>）；删除时返回 <code>''</code></span></li>
          <li><code>cancel(value)</code><span>用户取消裁剪</span></li>
          <li><code>showImg(url)</code><span>外部设置展示图地址（仅 leftRight/topBottom 布局生效）</span></li>
        </ul>
      </div>

      <!-- env 提示 -->
      <div class="demo-card">
        <div class="demo-card-head">
          <h3>上传地址与环境变量</h3>
        </div>
        <p class="demo-hint">
          上传地址解析优先级：<code>options.uploadUrl</code> &gt; <code>VITE_APP_UPLOAD_URL + 'UpLoad/UpLoadBase64'</code> &gt; hostname 嗅探兜底。
          demo 环境通常 <code>.env.development</code> 已配 <code>VITE_APP_UPLOAD_URL</code>，若上传失败请检查 SSO Cookie 是否同域。
        </p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, reactive, ref } from 'vue';
import JdCropper from '@/components/jd-business/jd-cropper/jd-cropper.vue';

interface EventLog {
  timestamp: string;
  message: string;
  type: 'primary' | 'success' | 'warning' | 'danger' | 'info';
}

const SAMPLE_IMG = 'https://i1.mallcoo.cn/sp_mall/8d6eyd8f-d6f4-4ff0-9989-5cdaa528dfed.png';

const localImportCode = `import JdCropper from '@/components/jd-business/jd-cropper/jd-cropper.vue';`;

const remoteImportCode = `import { defineAsyncComponent } from 'vue';
const JdCropper = defineAsyncComponent(() => import('crm-base/JDCropper'));`;

const templateCode = `<jd-cropper
  :options="{
    uploadType: 'leftRight',
    fixedNumber: [1, 1],
    content: '建议尺寸 100×100',
  }"
  @submit="handleSubmit"
  @cancel="handleCancel"
/>`;

const leftRightOptions = reactive({
  uploadType: 'leftRight',
  fixedNumber: [1, 1],
  content: '建议尺寸 100×100，方形头像',
});

const topBottomOptions = reactive({
  uploadType: 'topBottom',
  fixedNumber: [16, 9],
  content: '建议尺寸 300×169，横幅',
});

const originalOptions = reactive({
  uploadType: 'original',
  fixedNumber: [1, 1],
});

const refOptions = reactive({
  uploadType: 'leftRight',
  fixedNumber: [1, 1],
  content: '点击下方按钮外部设置展示图',
});

const disabledOptions = reactive({
  uploadType: 'leftRight',
  fixedNumber: [1, 1],
  initImgUrl: SAMPLE_IMG,
  content: '禁用后无法上传 / 删除',
});

const disabledVal = ref(true);

const ratioVal = ref<'1:1' | '16:9' | '4:3' | '3:4'>('1:1');
const ratioOptions = computed(() => {
  const map: Record<string, number[]> = {
    '1:1': [1, 1],
    '16:9': [16, 9],
    '4:3': [4, 3],
    '3:4': [3, 4],
  };
  return {
    uploadType: 'leftRight',
    fixedNumber: map[ratioVal.value],
    content: `当前比例 ${ratioVal.value}`,
  };
});

const cropperRef = ref<InstanceType<typeof JdCropper>>();

const results = reactive<Record<string, any>>({
  leftRight: null,
  topBottom: null,
  original: null,
});

const eventLogs = ref<EventLog[]>([]);

const addLog = (message: string, type: EventLog['type'] = 'info') => {
  eventLogs.value.unshift({
    timestamp: new Date().toLocaleTimeString(),
    message,
    type,
  });
};

const formatResult = (val: any) => {
  if (val === null || val === undefined || val === '') return '（空，通常是删除操作）';
  if (typeof val === 'string') return val;
  try {
    return JSON.stringify(val, null, 2);
  } catch {
    return String(val);
  }
};

const handleSubmit = (tag: string, res: any) => {
  results[tag] = res;
  const path = res?.fullPath || '(空)';
  addLog(`[${tag}] submit: ${path}`, res?.fullPath ? 'success' : 'warning');
};

const handleCancel = (tag: string) => {
  addLog(`[${tag}] cancel`, 'info');
};

const setShowImg = () => {
  cropperRef.value?.showImg(SAMPLE_IMG);
  addLog('ref.showImg 已设置展示图', 'primary');
};

const clearShowImg = () => {
  cropperRef.value?.showImg('');
  addLog('ref.showImg 已清空展示图', 'warning');
};

const clearLogs = () => {
  eventLogs.value = [];
  addLog('已清空事件日志', 'danger');
};
</script>

<style scoped lang="less">
.cropper-demo {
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
  min-height: 120px;
  display: flex;
  align-items: center;
  justify-content: flex-start;
}

.original-stage {
  min-height: 80px;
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
