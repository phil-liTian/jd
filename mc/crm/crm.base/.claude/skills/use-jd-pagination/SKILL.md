---
name: use-jd-pagination
description: 当宿主项目需要接入 crm-base/JDPagination 分页组件时使用。检测模块联邦配置、生成 v-model 双向绑定与事件回调代码、提供列表分页/弹窗分页/加载禁用等场景模板。
---

# use-jd-pagination

宿主项目接入 `crm-base/JDPagination` 远程分页组件的集成向导。覆盖：模块联邦配置检测、远程依赖添加、使用代码生成、场景模板、验证。

## 触发场景

- 用户说「接入 JDPagination」「用 crm-base 的分页」「添加远程分页组件」
- 用户要在宿主项目使用 `<jd-pagination>` 但项目还没配模块联邦
- 用户复制了 demo 页代码但不知道怎么改成远程引入

## 前置知识

`JDPagination` 是 `crm-base` 通过模块联邦暴露的远程组件，宿主必须先配 `federation` 插件 + `crm-base` remote，才能 `import JdPagination from 'crm-base/JDPagination'`。

组件能力（详见 `crm-base` 仓库的 `src/components/jd-business/jd-pagination/jd-pagination.vue` 与 `src/views/business/pagination/index.vue`）：
- `v-model:current-page` / `v-model:page-size` 双向绑定
- `total` / `layout` / `pageSizes` / `background` / `small` / `disabled` / `pagerCount` props
- `size-change` / `current-change` / `prev-click` / `next-click` 事件
- `size-change` 时非首页自动回 1（组件内置）

## 执行步骤

### 1. 检测模块联邦配置

读宿主 `vite.config.ts`（或 `.ts` / `.js`），查是否同时满足：

- 已 `import federation from '@originjs/vite-plugin-federation'`（或等价插件）
- `plugins` 数组中调用了 `federation({...})`
- `federation` 配置的 `remotes` 中含 `'crm-base': '<crm-base 部署地址>/remoteEntry.js'`

**判断分支**：

| 检测结果 | 动作 |
|---------|------|
| 三项全有 | 跳到步骤 2 |
| 缺 federation 插件 | 引导安装 `@originjs/vite-plugin-federation` 并在 plugins 中初始化 |
| 缺 crm-base remote | 给出 remote 配置片段让用户追加 |
| 全缺 | 给出完整 federation 配置片段 |

**配置片段**（让用户参考，不直接改文件，先问是否需要我代改）：

```ts
// vite.config.ts
import federation from '@originjs/vite-plugin-federation';

export default defineConfig({
  plugins: [
    // ...其他插件
    federation({
      name: '<host-app-name>',
      remotes: {
        'crm-base': '<crm-base 部署地址>/remoteEntry.js',
      },
      shared: {
        vue: { singleton: true, requiredVersion: '^3.5.17' },
        'element-plus': { singleton: true, requiredVersion: '^2.11.4' },
        'vue-router': { singleton: true, requiredVersion: '^4.6.0' },
      },
    }),
  ],
  build: {
    target: 'esnext',
  },
});
```

### 2. 确认 JDPagination 已暴露

`crm-base` 的 `vite.config.ts` 的 `exposes` 中应含：

```ts
'./JDPagination': './src/components/jd-business/jd-pagination/index.ts'
```

若用户不确定，提示其检查 `crm-base` 仓库或访问 `<crm-base 部署地址>/remoteEntry.js` 在浏览器查看暴露列表。

### 3. 生成使用代码

根据用户场景选模板。先问用户场景，再给对应代码。

#### 场景 A · 列表分页（最常见）

```vue
<template>
  <div>
    <!-- 列表渲染 -->
    <el-table :data="list" v-loading="loading">
      <!-- columns -->
    </el-table>

    <jd-pagination
      v-model:current-page="page.cur"
      v-model:page-size="page.size"
      :total="page.total"
      @current-change="loadList"
      @size-change="loadList"
    />
  </div>
</template>

<script setup lang="ts">
import { reactive, ref, onMounted } from 'vue';
import { defineAsyncComponent } from 'vue';

const JdPagination = defineAsyncComponent(() => import('crm-base/JDPagination'));

const loading = ref(false);
const list = ref<any[]>([]);
const page = reactive({ cur: 1, size: 10, total: 0 });

const loadList = async () => {
  loading.value = true;
  try {
    const res = await fetchListApi({
      currentPage: page.cur,
      pageSize: page.size,
    });
    list.value = res.list;
    page.total = res.total;
  } finally {
    loading.value = false;
  }
};

onMounted(loadList);
</script>
```

#### 场景 B · 弹窗内分页（small 模式）

```vue
<template>
  <el-dialog v-model="visible" title="选择数据" width="600">
    <!-- 列表 -->
    <jd-pagination
      v-model:current-page="page.cur"
      v-model:page-size="page.size"
      :total="page.total"
      small
      layout="total, prev, pager, next"
      @current-change="loadList"
    />
  </el-dialog>
</template>

<script setup lang="ts">
import { defineAsyncComponent } from 'vue';
const JdPagination = defineAsyncComponent(() => import('crm-base/JDPagination'));
// ...page / loadList 同场景 A
</script>
```

#### 场景 C · 加载中禁用

```vue
<template>
  <jd-pagination
    v-model:current-page="page.cur"
    v-model:page-size="page.size"
    :total="page.total"
    :disabled="loading"
    @current-change="loadList"
    @size-change="loadList"
  />
</template>
```

### 4. 验证

- 让用户启动 dev server
- 访问使用了 `<jd-pagination>` 的页面
- 检查：
  - 控制台无 `crm-base/JDPagination` 加载失败报错
  - 分页按钮渲染正常，点击切页触发 `current-change`
  - 切换每页条数时若当前页非 1，自动回到第 1 页

## 风格约定

- **不直接改宿主 vite.config.ts**：先展示片段，问用户是否需要代改
- **不重复 API 文档**：指向 `crm-base` 仓库的 `src/views/business/pagination/index.vue` demo 页
- **不造抽象**：场景模板只给最小可用代码，不为「未来可能用到」的 prop 加示例
- **远程引入用 defineAsyncComponent**：与 `crm-base` 其他远程组件（JDCropper / JDRichText）保持一致

## 何时问用户

- 模块联邦配置缺项时：问是否需要代改 `vite.config.ts`
- 场景判断不了时：问是列表页 / 弹窗 / 抽屉 / 其他
- `crm-base` 部署地址未知时：问用户要地址
