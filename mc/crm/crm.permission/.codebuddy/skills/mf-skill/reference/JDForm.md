# JDForm 组件使用文档

## 概述

JDForm 是一个基于 Element Plus 的高阶表单组件，提供了简洁的 API 和强大的功能，支持动态表单配置、自动校验、响应式布局等特性。该组件采用 Vue 3 Composition API 开发，具有类型安全、性能优异、易于扩展等特点。

## 核心特性

- 🎯 **配置驱动**：通过 JSON 配置快速生成表单
- 🔧 **组件丰富**：内置多种常用表单组件
- 📱 **响应式布局**：基于 Element Plus 的栅格系统
- ✅ **自动校验**：支持同步和异步校验规则
- 🎨 **主题定制**：支持自定义样式和主题
- 🚀 **性能优化**：按需加载，减少打包体积
- 📝 **TypeScript**：完整的类型定义支持

## 快速开始

### 基础用法

```vue
<template>
  <BasicForm
    :schemas="formSchemas"
    :form-data="formData"
    @submit="handleSubmit"
    @reset="handleReset"
  />
</template>

<script setup lang="ts">
import { ref } from "vue";
import BasicForm from "@/components/jd-form/BasicForm.vue";

// 表单配置
const formSchemas = ref([
  {
    prop: "username",
    label: "用户名",
    component: "input",
    required: true,
    componentProps: {
      placeholder: "请输入用户名",
    },
  },
  {
    prop: "password",
    label: "密码",
    component: "input",
    required: true,
    componentProps: {
      type: "password",
      placeholder: "请输入密码",
    },
  },
]);

// 表单数据
const formData = ref({
  username: "",
  password: "",
});

// 提交处理
const handleSubmit = (values) => {
  console.log("表单提交:", values);
};

// 重置处理
const handleReset = () => {
  console.log("表单重置");
};
</script>
```

## API 参考

### BasicForm Props

| 属性名                  | 类型                    | 默认值                | 说明                         |
| ----------------------- | ----------------------- | --------------------- | ---------------------------- |
| `type`                  | `'default' \| 'search'` | `'default'`           | 表单类型，支持默认和搜索类型 |
| `schemas`               | `FormSchema[]`          | `[]`                  | 表单字段配置数组             |
| `formData`              | `Record<string, any>`   | `{}`                  | 表单初始数据                 |
| `compact`               | `boolean`               | `false`               | 是否紧凑模式                 |
| `baseColProps`          | `Partial<ColProps>`     | `{}`                  | 基础列配置                   |
| `baseRowStyle`          | `CSSProperties`         | `{}`                  | 行内联样式                   |
| `rowProps`              | `Partial<RowProps>`     | `{ gutter: 12 }`      | 行配置                       |
| `autoSetPlaceHolder`    | `boolean`               | `true`                | 是否自动设置占位符           |
| `actionColOptions`      | `ColProps`              | `{}`                  | 操作按钮列配置               |
| `showActionButtonGroup` | `boolean`               | `true`                | 是否显示操作按钮组           |
| `showResetButton`       | `boolean`               | `true`                | 是否显示重置按钮             |
| `showSubmitButton`      | `boolean`               | `true`                | 是否显示提交按钮             |
| `showSearchIcon`        | `boolean`               | `true`                | 是否显示搜索图标             |
| `resetButtonTxt`        | `string`                | `'重置'`              | 重置按钮文本                 |
| `submitButtonTxt`       | `string`                | `'提交'`              | 提交按钮文本                 |
| `submitButtonOptions`   | `ButtonProps`           | `{ type: 'primary' }` | 提交按钮配置                 |
| `resetButtonOptions`    | `ButtonProps`           | `{ type: 'default' }` | 重置按钮配置                 |
| `colon`                 | `boolean`               | `true`                | 是否在标签后显示冒号         |

### BasicForm Events

| 事件名     | 参数                            | 说明             |
| ---------- | ------------------------------- | ---------------- |
| `submit`   | `(values: Record<string, any>)` | 表单提交事件     |
| `reset`    | `()`                            | 表单重置事件     |
| `register` | `(formAction: FormActionType)`  | 注册表单操作方法 |

### FormSchema 配置

```typescript
interface FormSchema extends FormItemProps {
  component: string; // 组件类型
  componentProps?: Record<string, any>; // 组件属性
  colProps?: Partial<ColProps>; // 列配置
  changeEvent?: string; // 变更事件名
  prop: string; // 字段名
  label: string; // 标签文本
  required?: boolean; // 是否必填
  rules?: FormItemRule[]; // 校验规则
}
```

## 支持的组件类型

### 输入框组件

```javascript
// 基础输入框
{
  component: 'input',
  componentProps: {
    placeholder: '请输入内容',
    clearable: true,
    maxlength: 50
  }
}

// 文本域
{
  component: 'input-textarea',
  componentProps: {
    rows: 4,
    placeholder: '请输入详细描述'
  }
}
```

### 选择器组件

```javascript
// 下拉选择
{
  component: 'select',
  componentProps: {
    options: [
      { label: '选项1', value: '1' },
      { label: '选项2', value: '2' }
    ],
    clearable: true
  }
}

// 多选
{
  component: 'select-multiple',
  componentProps: {
    options: [],
    multiple: true
  }
}
```

### 日期时间组件

```javascript
// 日期选择
{
  component: 'date-picker',
  componentProps: {
    type: 'date',
    format: 'YYYY-MM-DD'
  }
}

// 日期范围
{
  component: 'date-picker',
  componentProps: {
    type: 'daterange',
    startKey: 'startDate',
    endKey: 'endDate'
  }
}
```

### 开关和复选框

```javascript
// 开关
{
  component: 'switch',
  componentProps: {
    activeText: '开启',
    inactiveText: '关闭'
  }
}

// 复选框
{
  component: 'checkbox',
  componentProps: {
    options: [
      { label: '选项A', value: 'A' },
      { label: '选项B', value: 'B' }
    ]
  }
}
```

### 数字输入

```javascript
// 数字输入框
{
  component: 'input-number',
  componentProps: {
    min: 0,
    max: 100,
    precision: 2
  }
}
```

## 高级用法

### 自定义校验规则

```javascript
const formSchemas = ref([
  {
    prop: "email",
    label: "邮箱",
    component: "input",
    required: true,
    rules: [
      { required: true, message: "请输入邮箱地址", trigger: "blur" },
      { type: "email", message: "请输入正确的邮箱地址", trigger: "blur" },
    ],
  },
  {
    prop: "phone",
    label: "手机号",
    component: "input",
    rules: [
      {
        validator: (rule, value, callback) => {
          if (!/^1[3-9]\d{9}$/.test(value)) {
            callback(new Error("请输入正确的手机号"));
          } else {
            callback();
          }
        },
        trigger: "blur",
      },
    ],
  },
]);
```

### 动态表单

```javascript
// 根据条件显示/隐藏字段
const formSchemas = computed(() => {
  const baseSchemas = [
    {
      prop: "type",
      label: "类型",
      component: "select",
      componentProps: {
        options: [
          { label: "个人", value: "personal" },
          { label: "企业", value: "company" },
        ],
      },
    },
  ];

  if (formData.value.type === "company") {
    baseSchemas.push({
      prop: "companyName",
      label: "公司名称",
      component: "input",
      required: true,
    });
  }

  return baseSchemas;
});
```

### 响应式布局

```javascript
const formSchemas = ref([
  {
    prop: "name",
    label: "姓名",
    component: "input",
    colProps: {
      span: 24, // 占满整行
      xs: 24, // 超小屏幕
      sm: 12, // 小屏幕
      md: 8, // 中等屏幕
      lg: 6, // 大屏幕
    },
  },
]);
```

### 自定义组件

```javascript
// 注册自定义组件
import { componentMap } from "@/components/jd-form/componentMap";
import CustomComponent from "./CustomComponent.vue";

componentMap.set("custom-component", CustomComponent);

// 使用自定义组件
const formSchemas = ref([
  {
    prop: "custom",
    label: "自定义",
    component: "custom-component",
    componentProps: {
      // 自定义属性
    },
  },
]);
```

## 表单操作方法

通过 `register` 事件获取表单实例方法：

```vue
<template>
  <BasicForm :schemas="formSchemas" @register="handleRegister" />
</template>

<script setup lang="ts">
import { ref } from "vue";

let formAction = null;

const handleRegister = (action) => {
  formAction = action;
};

// 手动重置表单
const resetForm = () => {
  formAction?.resetFields();
};

// 手动提交表单
const submitForm = () => {
  formAction?.submitAction();
};
</script>
```

### 可用方法

| 方法名         | 参数 | 返回值          | 说明         |
| -------------- | ---- | --------------- | ------------ |
| `resetFields`  | `()` | `void`          | 重置表单字段 |
| `initDefault`  | `()` | `void`          | 初始化默认值 |
| `submitAction` | `()` | `Promise<void>` | 触发表单提交 |
| `searchAction` | `()` | `Promise<void>` | 触发搜索操作 |

## 样式定制

### 紧凑模式

```vue
<BasicForm :schemas="formSchemas" compact />
```

### 自定义样式

```vue
<BasicForm
  :schemas="formSchemas"
  :base-row-style="{ padding: '20px' }"
  :action-col-options="{ style: { textAlign: 'center' } }"
/>
```

### CSS 变量

组件支持通过 CSS 变量进行主题定制：

```css
/* 自定义表单样式 */
.jd-form {
  --el-form-item-label-color: #333;
  --el-form-item-label-font-size: 14px;
}

/* 紧凑模式 */
.jd-form--compact {
  .el-form-item {
    margin-bottom: 8px;
  }
}
```

## 最佳实践

### 1. 表单数据管理

```javascript
// 推荐：使用 reactive 管理复杂表单数据
import { reactive } from "vue";

const formData = reactive({
  userInfo: {
    name: "",
    age: 0,
  },
  preferences: {
    theme: "light",
    language: "zh-CN",
  },
});

// 在 schema 中使用点语法访问嵌套属性
const schemas = [
  {
    prop: "userInfo.name",
    label: "用户名",
    component: "input",
  },
];
```

### 2. 异步数据加载

```javascript
// 异步加载选择器选项
const loadOptions = async () => {
  const response = await fetchOptions();
  return response.data.map((item) => ({
    label: item.name,
    value: item.id,
  }));
};

const formSchemas = ref([
  {
    prop: "category",
    label: "分类",
    component: "select",
    componentProps: {
      options: [],
      loading: true,
    },
  },
]);

// 组件挂载后加载数据
onMounted(async () => {
  const options = await loadOptions();
  formSchemas.value[0].componentProps.options = options;
  formSchemas.value[0].componentProps.loading = false;
});
```

### 3. 表单联动

```javascript
// 省市区联动示例
const formSchemas = ref([
  {
    prop: "province",
    label: "省份",
    component: "select",
    componentProps: {
      options: provinces,
      onChange: handleProvinceChange,
    },
  },
  {
    prop: "city",
    label: "城市",
    component: "select",
    componentProps: {
      options: [],
      disabled: true,
    },
  },
]);

const handleProvinceChange = (value) => {
  // 根据省份加载城市数据
  const cities = loadCities(value);
  formSchemas.value[1].componentProps.options = cities;
  formSchemas.value[1].componentProps.disabled = false;
};
```

### 4. 性能优化

```javascript
// 使用 computed 缓存复杂计算
const filteredSchemas = computed(() => {
  return formSchemas.value.filter(schema => {
    // 根据权限过滤字段
    return hasPermission(schema.prop)
  })
})

// 大数据量选择器使用虚拟滚动
{
  component: 'select-v2',
  componentProps: {
    options: largeOptionsList,
    'virtual-item-height': 32
  }
}
```

## 常见问题

### Q: 如何自定义校验错误提示？

A: 可以通过 `rules` 属性自定义校验规则和错误提示：

```javascript
{
  prop: 'age',
  label: '年龄',
  component: 'input-number',
  rules: [
    {
      required: true,
      message: '请输入年龄',
      trigger: 'blur'
    },
    {
      type: 'number',
      min: 18,
      max: 60,
      message: '年龄必须在18-60岁之间',
      trigger: 'blur'
    }
  ]
}
```

### Q: 如何处理表单提交数据？

A: 监听 `submit` 事件获取处理后的表单数据：

```javascript
const handleSubmit = (values) => {
  // values 是经过校验的表单数据
  console.log("提交数据:", values);

  // 可以在这里调用 API 提交数据
  submitFormData(values)
    .then(() => {
      // 提交成功处理
    })
    .catch((error) => {
      // 提交失败处理
    });
};
```

### Q: 如何实现表单字段的动态显示？

A: 使用计算属性根据条件动态生成 schemas：

```javascript
const formSchemas = computed(() => {
  const schemas = [...baseSchemas];

  if (showAdvancedFields.value) {
    schemas.push(...advancedSchemas);
  }

  return schemas;
});
```

### Q: 如何处理复杂的数据结构？

A: 支持使用点语法处理嵌套对象：

```javascript
const formData = reactive({
  user: {
    profile: {
      name: "",
      email: "",
    },
  },
});

const schemas = [
  {
    prop: "user.profile.name",
    label: "用户姓名",
    component: "input",
  },
];
```
