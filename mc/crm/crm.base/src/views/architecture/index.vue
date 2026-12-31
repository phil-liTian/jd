<!--
 * @Author: phil
 * @Date: 2026-08-21
 * @Description: 前端分层架构总览页面 - 嵌入 archify 渲染的三层架构图
-->
<template>
  <div class="architecture-demo">
    <div class="demo-page-head">
      <h1>前端分层架构总览</h1>
      <p>应用层 / 组件层 / 基础层 + create-pmc CLI，三层协作与多策略组件共享的总览图</p>
    </div>

    <el-alert
      class="mf-hint"
      type="success"
      :closable="false"
      show-icon
    >
      <template #title>
        架构设计源文件 <code>docs/architecture-design.md</code>，图源 <code>docs/architecture.archify.json</code> 由 archify 渲染为 <code>public/architecture.html</code>。
      </template>
    </el-alert>

    <div class="arch-frame">
      <div class="arch-frame__toolbar">
        <span class="arch-frame__title">
          <el-icon><Share /></el-icon>
          架构图 Architecture Diagram
        </span>
        <div class="arch-frame__actions">
          <el-button
            size="small"
            type="primary"
            plain
            @click="openFullscreen"
          >
            <el-icon><FullScreen /></el-icon>
            全屏查看
          </el-button>
          <!-- <el-button
            size="small"
            @click="openSource"
          >
            <el-icon><Document /></el-icon>
            查看源文件
          </el-button> -->
        </div>
      </div>
      <div class="arch-frame__body">
        <iframe
          ref="frame"
          :src="`${baseUrl}/architecture.html?embed=1&theme=light`"
          class="arch-frame__iframe"
          title="前端分层架构总览"
          @load="onLoad"
        />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { Share, FullScreen } from '@element-plus/icons-vue';

const frame = ref<HTMLIFrameElement | null>(null);
const baseUrl = ref('/a/base');

onMounted(() => {
  // vite base 为 /a/base/，iframe 需使用同一前缀访问 public 资源
  const base = import.meta.env.BASE_URL || '/';
  baseUrl.value = base.endsWith('/') ? base.slice(0, -1) : base;
});

const onLoad = () => {
  // iframe 加载完成后可在此注入交互，目前仅作占位
};

const openFullscreen = () => {
  const url = `${baseUrl.value}/architecture.html?theme=light`;
  window.open(url, '_blank');
};
</script>

<style scoped lang="less">
.architecture-demo {
  padding: 24px 32px 48px;
  max-width: 1280px;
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

.arch-frame {
  background: #fff;
  border: 1px solid #ebeef5;
  border-radius: 8px;
  overflow: hidden;
  box-shadow: 0 4px 16px rgba(0, 0, 0, 0.04);
}

.arch-frame__toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 12px 16px;
  background: linear-gradient(90deg, #f5f7fa 0%, #ffffff 100%);
  border-bottom: 1px solid #ebeef5;
}

.arch-frame__title {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  font-size: 14px;
  font-weight: 600;
  color: #1f1f1f;

  .el-icon {
    color: #409eff;
  }
}

.arch-frame__actions {
  display: inline-flex;
  gap: 8px;
}

.arch-frame__body {
  position: relative;
  width: 100%;
  height: 720px;
  background: #fff;
}

.arch-frame__iframe {
  display: block;
  width: 100%;
  height: 100%;
  border: 0;
  background: #fff;
}
</style>
