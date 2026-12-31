---
name: mf-cropper-integration
description: >
  接入模块联邦(MF)远端图片裁剪组件(jd-cropper)的标准指南。支持图片选择 / 裁剪 /
  上传一体化，三种布局（original / leftRight / topBottom）与固定比例、预览等能力。
  当用户提到接入图片裁剪、头像裁剪、jd-cropper、MF 裁剪组件、
  remoteApp/JDCropper 时应激活此 skill。
---

# MF 图片裁剪组件接入指南

- 适用范围：通过模块联邦消费 `crm.base` 基座 `./JDCropper` 导出的 `jd-cropper` 组件
- 触发场景：当用户需要在当前项目中接入图片选择/裁剪/上传功能时
- 前置依赖：`vite.config.ts` 已配置 `remotes.remoteApp`

## 1. 接入流程

按以下步骤完成裁剪组件的接入：

### 步骤 1：声明模块类型（`src/types/remoteApp.d.ts`）

在类型声明文件中追加 `remoteApp/JDCropper` 模块声明（如已存在则跳过）：

```ts
declare module 'remoteApp/JDCropper' {
  import { DefineComponent } from 'vue';

  /** 裁剪/上传配置，透传给 vue-cropper 与上传逻辑 */
  interface JdCropperOptions {
    /** 布局类型：'original' / 'leftRight'(空值同) / 'topBottom' */
    uploadType?: 'original' | 'leftRight' | 'topBottom';
    /** 初始图片地址（leftRight/topBottom 生效） */
    initImgUrl?: string;
    /** 允许的图片扩展名，默认 '.png,.jpg,.jpeg,.gif,.bmp' */
    imgTypesLimit?: string;
    /** 上传文件夹，默认 'sp_mall' */
    imgFolder?: string;
    /** 自定义上传地址，缺省走 env / hostname 嗅探 */
    uploadUrl?: string;
    /** 图片大小上限（MB），默认 2 */
    maxSize?: number | string;
    /** 输出图片类型，默认 'jpeg' */
    outputType?: string;
    /** 是否显示删除按钮，默认 true */
    isShowDelBtn?: boolean;
    /** 是否默认生成截图框，默认 true */
    autoCrop?: boolean;
    /** 是否开启截图框宽高固定比例，默认 true */
    fixed?: boolean;
    /** 截图框宽高比例，默认 [1,1] */
    fixedNumber?: number[];
    /** 固定截图框大小，默认 false */
    fixedBox?: boolean;
    /** 是否输出原图比例截图，默认 true */
    full?: boolean;
    /** 截图框能否拖动，默认 true */
    canMoveBox?: boolean;
    /** 截图框是否被限制在图片里，默认 true */
    centerBox?: boolean;
    /** 自动截图框宽，默认 100 */
    autoCropWidth?: number;
    /** 自动截图框高，默认 100 */
    autoCropHeight?: number;
    /** 输出比例倍数（0~max，过大可能卡顿），默认 1 */
    enlarge?: number;
    /** 文案内容（leftRight 右侧 / topBottom 底部展示） */
    content?: string;
    /** 初始图片 File 对象（original 模式挂载后自动触发上传） */
    imageFile?: File;
    [key: string]: any;
  }

  const component: DefineComponent<{
    /** 裁剪配置 */
    options?: JdCropperOptions;
    /** 是否禁用 */
    disabled?: boolean;
  }> & {
    /** 外部设置展示图地址（仅 leftRight/topBottom 布局生效） */
    showImg: (url: string) => void;
  };

  export default component;
}
```

**命名约定**：模块名与基座 `vite.config.ts` 中 `exposes['./JDCropper']` 严格一致，导入路径固定为 `remoteApp/JDCropper`。

### 步骤 2：在视图/业务文件中引用

#### 异步引用（推荐，按需加载）

```ts
const JdCropper = defineAsyncComponent(() => import('remoteApp/JDCropper'));
```

#### 同步引用（仅当裁剪器在首屏关键路径时使用）

```ts
import JdCropper from 'remoteApp/JDCropper';
```

### 步骤 3：典型用法

#### 场景 A：基础裁剪 + 上传（leftRight 布局，默认）

```vue
<template>
  <jd-cropper
    :options="cropperOptions"
    :disabled="false"
    @submit="handleSubmit"
    @cancel="handleCancel"
  />
</template>

<script setup lang="ts">
  import { ref, defineAsyncComponent } from 'vue';

  const JdCropper = defineAsyncComponent(() => import('remoteApp/JDCropper'));

  const cropperOptions = ref({
    uploadType: 'leftRight',
    fixedNumber: [16, 9],
    content: '建议尺寸 320×180',
  });

  // res 为上传接口返回对象，通常含 fullPath
  const handleSubmit = (res: any) => {
    console.log('上传结果：', res?.fullPath);
  };
  const handleCancel = () => {
    console.log('用户取消');
  };
</script>
```

#### 场景 B：通过 ref 外部设置展示图

```vue
<template>
  <jd-cropper ref="cropperRef" :options="cropperOptions" @submit="handleSubmit" />
  <el-button @click="setImg">设置展示图</el-button>
</template>

<script setup lang="ts">
  import { ref, defineAsyncComponent } from 'vue';

  const JdCropper = defineAsyncComponent(() => import('remoteApp/JDCropper'));
  const cropperRef = ref<InstanceType<typeof JdCropper>>();
  const cropperOptions = ref({ uploadType: 'leftRight', initImgUrl: '' });

  const setImg = () => {
    cropperRef.value?.showImg('https://i1.mallcoo.cn/xxx.png');
  };
  const handleSubmit = (res: any) => {
    console.log('上传结果：', res?.fullPath);
  };
</script>
```

#### 场景 C：固定头像比例（1:1，original 布局 + 初始 File 自动上传）

```vue
<template>
  <jd-cropper :options="cropperOptions" @submit="handleSubmit" />
</template>

<script setup lang="ts">
  import { ref, defineAsyncComponent } from 'vue';

  const JdCropper = defineAsyncComponent(() => import('remoteApp/JDCropper'));

  const cropperOptions = ref({
    uploadType: 'original',
    fixed: true,
    fixedNumber: [1, 1],
    fixedBox: true,
    autoCropWidth: 200,
    autoCropHeight: 200,
    maxSize: 2,
    // imageFile: 初始 File 对象，挂载后自动触发上传
  });

  const handleSubmit = (res: any) => {
    console.log('头像地址：', res?.fullPath);
  };
</script>
```

## 2. Props 速查

| 属性名     | 类型      | 默认值  | 说明          |
| ---------- | --------- | ------- | ------------- |
| `options`  | `object`  | `{}`    | 裁剪/上传配置 |
| `disabled` | `boolean` | `false` | 是否禁用      |

### options 字段速查

| 字段             | 类型             | 默认值                        | 说明                                                 |
| ---------------- | ---------------- | ----------------------------- | ---------------------------------------------------- |
| `uploadType`     | `string`         | `'original'`                  | 布局：`original` / `leftRight`(空值同) / `topBottom` |
| `initImgUrl`     | `string`         | —                             | 初始图片地址（leftRight/topBottom 生效）             |
| `imgTypesLimit`  | `string`         | `'.png,.jpg,.jpeg,.gif,.bmp'` | 允许的图片扩展名                                     |
| `imgFolder`      | `string`         | `'sp_mall'`                   | 上传文件夹                                           |
| `uploadUrl`      | `string`         | —                             | 自定义上传地址，缺省走 env/hostname 嗅探             |
| `maxSize`        | `number\|string` | `2`                           | 图片大小上限（MB）                                   |
| `outputType`     | `string`         | `'jpeg'`                      | 输出图片类型                                         |
| `isShowDelBtn`   | `boolean`        | `true`                        | 是否显示删除按钮                                     |
| `autoCrop`       | `boolean`        | `true`                        | 是否默认生成截图框                                   |
| `fixed`          | `boolean`        | `true`                        | 是否开启截图框宽高固定比例                           |
| `fixedNumber`    | `number[]`       | `[1,1]`                       | 截图框宽高比例                                       |
| `fixedBox`       | `boolean`        | `false`                       | 固定截图框大小                                       |
| `full`           | `boolean`        | `true`                        | 是否输出原图比例截图                                 |
| `canMoveBox`     | `boolean`        | `true`                        | 截图框能否拖动                                       |
| `centerBox`      | `boolean`        | `true`                        | 截图框是否被限制在图片里                             |
| `autoCropWidth`  | `number`         | `100`                         | 自动截图框宽                                         |
| `autoCropHeight` | `number`         | `100`                         | 自动截图框高                                         |
| `enlarge`        | `number`         | `1`                           | 输出比例倍数（0~max，过大可能卡顿）                  |
| `content`        | `string`         | —                             | 文案内容                                             |
| `imageFile`      | `File`           | —                             | 初始图片 File 对象（original 模式自动上传）          |

## 3. Events 速查

| 事件名   | 回调参数          | 说明                                                           |
| -------- | ----------------- | -------------------------------------------------------------- |
| `submit` | `(res: any)`      | 裁剪上传完成返回上传响应对象（含 `fullPath`）；删除时返回 `''` |
| `cancel` | `(value: string)` | 用户取消裁剪                                                   |

## 4. 暴露方法速查（defineExpose / ref 调用）

| 方法名         | 返回值 | 说明                                                  |
| -------------- | ------ | ----------------------------------------------------- |
| `showImg(url)` | `void` | 外部设置展示图地址（仅 leftRight/topBottom 布局生效） |

## 5. 注意事项

1. **不要本地重复封装**：基座已通过 MF 暴露 `JDCropper`，消费端不应再自行 copy `jd-cropper` 组件或重复封装 vue-cropper，直接 `import('remoteApp/JDCropper')` 即可。
2. **类型声明必须同步**：`remoteApp.d.ts` 中的 `options` 字段/方法签名须与基座实际导出严格一致；基座升级组件（如新增 options 字段）时消费端需同步声明。
3. **上传地址优先级**：`options.uploadUrl` > 基座 `VITE_APP_UPLOAD_URL + 'UpLoad/UpLoadBase64'` > hostname 嗅探兜底（mallcoo / mallcoo.net / cmsk1979 / grandjoy / panasonic）。新增租户建议在基座侧直接配 env，不再扩 hostname 分支。
4. **SSO Cookie**：上传请求头带 `SSOCookie: document.cookie`，宿主须保证同域 cookie 可用，否则上传会失败。
5. **上传接口契约**：默认 `POST {uploadUrl}`（`multipart/form-data`，字段 `data`=base64 / `folder`=文件夹），返回体须含 `fullPath` 字段作为最终图片地址。
6. **`showImg` 适用范围**：仅 `leftRight` / `topBottom` 布局生效；`original` 布局无此能力。
7. **`imageFile` 自动上传**：仅 `original` 模式下，组件挂载后若 `options.imageFile` 存在会自动触发上传。
8. **多实例**：组件无全局状态，支持同页多实例。

## 6. 完整接入检查清单

- [ ] `src/types/remoteApp.d.ts` 已声明 `remoteApp/JDCropper` 模块及 options/方法签名
- [ ] 业务代码中通过 `defineAsyncComponent(() => import('remoteApp/JDCropper'))` 或 `import` 引用
- [ ] 未在本地重复 copy 或封装 jd-cropper 组件
- [ ] 已确定布局 `uploadType`（original / leftRight / topBottom）
- [ ] 已确定裁剪比例 `fixedNumber`（如头像 [1,1]、 banner [16,9]）
- [ ] 宿主同域 SSO cookie 可用（上传依赖）
- [ ] `submit` / `cancel` 事件已处理
- [ ] TypeScript 编译无错误
- [ ] 开发环境可从远端正常加载并完成一次裁剪上传
