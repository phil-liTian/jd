# JD Cropper 图片裁剪组件

## 组件概述

`jd-cropper` 是基于 [vue-cropper](https://github.com/xyxiao001/vue-cropper) 封装的 Vue3 图片裁剪组件，由 `src/mc_cropper_v3` 重构而来，为京东业务场景提供图片选择 / 裁剪 / 上传一体化能力。组件内置三种布局（原始 / 左右 / 上下），支持裁剪框比例固定、预览、重新上传、删除等常用交互；上传地址统一从 `.env` 读取（与 `jd-richText` 共用 `VITE_APP_UPLOAD_URL`），缺省时按当前 hostname 兜底嗅探。

> 本组件由 `src/mc_cropper_v3` 原型重构：原组件上传域名按 hostname 硬编码分散在 `original.vue` 中、依赖 `lodash` 全量引入。本组件改为 env 注入上传地址、`lodash-es` 按需引入、Vue3 `<script setup lang="ts">` 风格，并暴露为模块联邦组件。

## 功能特性

- **三种布局**：`original`（仅上传按钮 + 裁剪弹窗）/ `leftRight`（左缩略图 + 右文案，默认）/ `topBottom`（上预览 + 下按钮）。
- **裁剪能力**：固定比例 `fixed`/`fixedNumber`、固定框 `fixedBox`、自动裁剪框宽高、输出原图比例 `full`、输出倍数 `enlarge`、限位 `centerBox` 等，全部透传 vue-cropper。
- **实时预览**：右侧预览区随裁剪框实时刷新（20ms 防抖）。
- **格式 / 大小校验**：`imgTypesLimit` 限制扩展名、`maxSize` 限制体积（MB）。
- **环境隔离**：上传域名走 `VITE_APP_UPLOAD_URL`，dev/preview/prod 自动切换；老项目无 env 时回退 hostname 嗅探（mallcoo / mallcoo.net / cmsk1979 / grandjoy / panasonic）。
- **Vue3 风格**：Composition API + `<script setup lang="ts">`，`ref` 暴露方法。

## 组件结构

```
jd-cropper/
├── jd-cropper.vue          # 主组件（Vue3 SFC），按 uploadType 分发到三种布局
├── env.ts                  # 上传域名解析 / Base64 上传方法
├── readme.md               # 本文档
├── components/
│   └── Cropper.vue         # 裁剪面板（vue-cropper + 预览 + 重新上传/取消/确定）
└── models/
    ├── original.vue        # original 布局：上传按钮 + 裁剪弹窗
    ├── leftRight.vue       # leftRight 布局：左缩略图 + 右文案
    └── topBottom.vue       # topBottom 布局：上预览 + 下按钮
```

## 使用方法

### 基础用法

```vue
<template>
  <jd-cropper :options="cropperOptions" :disabled="false" @submit="handleSubmit" @cancel="handleCancel" />
</template>

<script setup lang="ts">
import { ref } from 'vue';
import JdCropper from '@/components/jd-business/jd-cropper/jd-cropper.vue';

const cropperOptions = ref({
  uploadType: 'leftRight', // 'original' | 'leftRight' | 'topBottom'
  fixedNumber: [16, 9],
  content: '建议尺寸 320×180',
});

const handleSubmit = (res: any) => {
  // res 为上传接口返回对象，通常含 fullPath
  console.log('上传结果：', res?.fullPath);
};

const handleCancel = () => {
  console.log('用户取消');
};
</script>
```

### 通过 ref 调用方法

```vue
<template>
  <jd-cropper ref="cropperRef" :options="cropperOptions" @submit="handleSubmit" />
  <el-button @click="setImg">设置展示图</el-button>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import JdCropper from '@/components/jd-business/jd-cropper/jd-cropper.vue';

const cropperRef = ref<InstanceType<typeof JdCropper>>();

const setImg = () => {
  cropperRef.value?.showImg('https://i1.mallcoo.cn/xxx.png');
};
</script>
```

### 联邦远程引入（模块联邦）

本组件已在 `vite.config.ts` federation `exposes` 注册为 `./JDCropper`，宿主应用可通过模块联邦远程加载：

```ts
// 宿主应用
const JdCropper = defineAsyncComponent(() => import('crm-base/JDCropper'));
```

## API 文档

### Props

| 属性名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| `options` | `object` | `{}` | 裁剪 / 上传配置，详见下表 |
| `disabled` | `boolean` | `false` | 是否禁用 |

#### options 字段

| 字段 | 类型 | 默认值 | 说明 |
|------|------|--------|------|
| `uploadType` | `string` | `'original'` | 布局类型：`'original'` / `'leftRight'`(空值同) / `'topBottom'` |
| `initImgUrl` | `string` | — | 初始图片地址（leftRight/topBottom 生效） |
| `imgTypesLimit` | `string` | `'.png,.jpg,.jpeg,.gif,.bmp'` | 允许的图片扩展名 |
| `imgFolder` | `string` | `'sp_mall'` | 上传文件夹 |
| `uploadUrl` | `string` | — | 自定义上传地址，缺省走 env / hostname 嗅探 |
| `maxSize` | `number/string` | `2` | 图片大小上限（MB） |
| `outputType` | `string` | `'jpeg'` | 输出图片类型（vue-cropper outputType） |
| `isShowDelBtn` | `boolean` | `true` | 是否显示删除按钮 |
| `autoCrop` | `boolean` | `true` | 是否默认生成截图框 |
| `fixed` | `boolean` | `true` | 是否开启截图框宽高固定比例 |
| `fixedNumber` | `number[]` | `[1,1]` | 截图框宽高比例 |
| `fixedBox` | `boolean` | `false` | 固定截图框大小 |
| `full` | `boolean` | `true` | 是否输出原图比例截图 |
| `canMoveBox` | `boolean` | `true` | 截图框能否拖动 |
| `centerBox` | `boolean` | `true` | 截图框是否被限制在图片里 |
| `autoCropWidth` | `number` | `100` | 自动截图框宽 |
| `autoCropHeight` | `number` | `100` | 自动截图框高 |
| `enlarge` | `number` | `1` | 输出比例倍数（0~max，过大可能卡顿） |
| `content` | `string` | — | 文案内容（leftRight 右侧 / topBottom 底部展示） |
| `imageFile` | `File` | — | 初始图片 File 对象（original 模式挂载后自动触发上传） |

### Events

| 事件名 | 回调参数 | 说明 |
|--------|----------|------|
| `submit` | `(res: any)` | 裁剪上传完成返回上传响应对象（含 `fullPath`）；删除时返回 `''` |
| `cancel` | `(value: string)` | 用户取消裁剪 |

### 暴露方法（defineExpose）

| 方法名 | 返回值 | 说明 |
|--------|--------|------|
| `showImg(url)` | `void` | 外部设置展示图地址（仅 leftRight/topBottom 布局生效） |

## 环境变量配置

`.env.development` / `.env.preview` / `.env.production` 中需配置以下变量（与 `jd-richText` 共用，已默认添加）：

| 变量名 | 说明 | dev/preview | production |
|--------|------|-------------|------------|
| `VITE_APP_IMG_URL` | 图片展示域名 | `https://i1-t.mallcoo.cn` | `https://i1.mallcoo.cn` |
| `VITE_APP_UPLOAD_URL` | 图片上传服务基址（带尾斜杠） | `https://upload3-t.mallcoo.cn/` | `https://upload3.mallcoo.cn/` |

上传地址解析优先级：`options.uploadUrl` > `VITE_APP_UPLOAD_URL + 'UpLoad/UpLoadBase64'` > hostname 嗅探兜底。

## 上传接口契约

默认调用 `POST {uploadUrl}` （`UpLoad/UpLoadBase64`），`multipart/form-data`：

- `data`：base64 裁剪图
- `folder`：图片文件夹（默认 `sp_mall`）

返回体中需含 `fullPath` 字段，作为最终图片地址。

## 注意事项与限制

1. **依赖安装**：本组件依赖 `vue-cropper`，已加入 `package.json`，新接入项目执行 `npm install` 即可。
2. **SSO Cookie**：上传请求头带 `SSOCookie: document.cookie`，宿主须保证同域 cookie 可用。
3. **跨租户域名**：未配置 `VITE_APP_UPLOAD_URL` 时按 hostname 兜底，覆盖 mallcoo / mallcoo.net / cmsk1979 / grandjoy / panasonic。新增租户建议直接配 env，不再扩 hostname 分支。
4. **多实例**：组件无全局状态，支持多实例。

## 更新日志

### v1.0.0 (2026-07-28)
- ✨ 由 `src/mc_cropper_v3` 原型重构为 Vue3 `<script setup lang="ts">` 风格
- ✨ 上传域名抽取到 `.env`，缺省回退 hostname 嗅探
- ✨ `lodash` 全量改为 `lodash-es` 按需 `debounce`
- ✨ 联邦暴露为 `./JDCropper`
