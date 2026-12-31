# jd-project-selector 支持指定绑定值字段 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 给 `jd-project-selector` 增加 `valueField` prop，让使用方指定 v-model 绑定 `id` 还是 `businessId`，同时保持现有调用方零破坏。

**Architecture:** 主组件新增 `valueField` prop 与 `resolvedValueField` computed（显式优先，未传时按 `selectorType` 推导默认：`projectGroup`→`'id'`，`project`/`organization`→`'businessId'`），并把 `resolvedValueField` 传给两个子组件 `pool-selector` 和 `common-selector`。三处组件内部把硬编码的 `id` / `businessId` 匹配键统一改读 `valueField`。

**Tech Stack:** Vue 3 Composition API、TypeScript、Element Plus 2.x（`el-radio` / `el-checkbox` 的 `value` / `label` 属性）、Vite。

**Spec:** `docs/superpowers/specs/2026-08-21-jd-project-selector-value-field-design.md`

## Global Constraints

- 不提交代码（session-rules 强制）：所有"commit"步骤均为占位说明，实际 git 操作由用户自行执行。
- 中文回答、中文注释建议（session-rules）。
- 不改 `Project` interface（已同时含 `id` 与 `businessId`）。
- 不改 `modelValue: number` / `modelValueList: number[]` 的 prop 类型。
- 不改后端接口或 `BusinessPoolDetail` 类型。
- 子组件 `pool-selector` / `common-selector` 只在 `jd-project-selector` 内部使用，无外部直接调用，因此新增必填 `valueField` prop 不破坏外部代码。

## File Structure

| 文件 | 责任 | 操作 |
|---|---|---|
| `src/components/jd-business/jd-project-selector/jd-project-selector.vue` | 主组件：接收 `valueField`、解析 `resolvedValueField`、向子组件传 prop、在 `syncConfirmedItems` / `selectedProject` / `selectedItems` / `handleTriggerRemove` 中按 `resolvedValueField` 匹配 | 修改 |
| `src/components/jd-business/jd-project-selector/pool-selector.vue` | 子组件：接收 `valueField`、`el-radio` / `el-checkbox` 的 `:value` / `:label`、`selectedProject` / `selectedItems` 计算属性按 `valueField` 取值 | 修改 |
| `src/components/jd-business/jd-project-selector/common-selector.vue` | 子组件：接收 `valueField`、`el-radio` / `el-checkbox` 的 `:value`、`selectedProjectIds.includes`、`handleCheckboxChange` 全部按 `valueField` 取值 | 修改 |
| `src/components/jd-business/jd-project-selector/readme.md` | 文档：补 `valueField` prop 说明与示例 | 修改 |
| `src/views/business/organization/index.vue` | demo：补 1 个 `valueField="id"` 场景的卡片，验证切换字段生效 | 修改 |

---

### Task 1: 主组件新增 valueField prop 与 resolvedValueField computed

**Files:**
- Modify: `src/components/jd-business/jd-project-selector/jd-project-selector.vue`

**Interfaces:**
- Consumes: `props.valueField`（`'id' | 'businessId' | undefined`）、`props.selectorType`（已存在）
- Produces: `resolvedValueField` computed，返回 `'id' | 'businessId'`；后续 Task 2/3 依赖主组件通过 prop 传 `:value-field="resolvedValueField"` 给子组件；Task 4 依赖主组件内部读取 `resolvedValueField` 做匹配

- [ ] **Step 1: 在 props 定义中新增 valueField**

在 `src/components/jd-business/jd-project-selector/jd-project-selector.vue` 的 `defineProps` 中，在 `queryProject` prop 之后、`placeholder` prop 之前，新增：

```ts
  // 绑定值使用的字段：'id' 或 'businessId'，未传时按 selectorType 推导
  // projectGroup 默认 'id'；project / organization 默认 'businessId'
  valueField: {
    type: String as () => 'id' | 'businessId',
    default: undefined
  },
```

- [ ] **Step 2: 在 script 中新增 resolvedValueField computed**

在 `jd-project-selector.vue` 的 `<script setup>` 中，`isSingleSelectMode` computed 定义之后、`filteredProjects` computed 之前，新增：

```ts
// 计算属性：实际使用的绑定值字段
// 显式传 valueField 时以显式值为准，否则按 selectorType 推导默认值
const resolvedValueField = computed<'id' | 'businessId'>(() => {
  if (props.valueField) return props.valueField;
  return props.selectorType === 'projectGroup' ? 'id' : 'businessId';
});
```

- [ ] **Step 3: 手测编译无报错**

Run: `rtk vue-tsc --noEmit` 或项目脚本 `rtk npm run type-check`（按项目实际命令）
Expected: 不产生新的类型错误（与改造前一致）。

> 说明：本仓库未强制单元测试框架，主组件为 Vue SFC，采用"类型检查 + 后续 Task 的手测 demo"作为验证手段。

- [ ] **Step 4: Commit（由用户自行执行）**

提示用户执行：

```bash
rtk git add src/components/jd-business/jd-project-selector/jd-project-selector.vue
rtk git commit -m "feat(jd-project-selector): 新增 valueField prop 与 resolvedValueField computed"
```

---

### Task 2: pool-selector 接收 valueField 并按其取值

**Files:**
- Modify: `src/components/jd-business/jd-project-selector/pool-selector.vue`

**Interfaces:**
- Consumes: 主组件通过 `:value-field="resolvedValueField"` 传入；Task 1 已产出 `resolvedValueField`
- Produces: `pool-selector` 的 `el-radio` / `el-checkbox` 的 `:value` / `:label` 按 `valueField` 取值；`selectedProject` / `selectedItems` 计算属性按 `valueField` 匹配

- [ ] **Step 1: 新增 valueField prop**

在 `pool-selector.vue` 的 `defineProps` 中，在 `forceMultiple` prop 之后新增（必填，不设默认，避免与主组件推导不一致）：

```ts
  // 绑定值使用的字段：'id' 或 'businessId'，由父组件 resolvedValueField 传入
  valueField: {
    type: String as () => 'id' | 'businessId',
    required: true
  }
```

- [ ] **Step 2: el-radio 的 :label 改读 valueField**

在 `pool-selector.vue` template 的单选模式 `el-radio-group` 块中，将：

```vue
<el-radio
  v-for="project in filteredProjects"
  :key="project.id"
  :label="project.id"
  class="project-radio"
>
```

改为：

```vue
<el-radio
  v-for="project in filteredProjects"
  :key="project.id"
  :label="project[valueField]"
  class="project-radio"
>
```

- [ ] **Step 3: el-checkbox 的 :label 改读 valueField**

在 `pool-selector.vue` template 的多选模式 `el-checkbox-group` 块中，将：

```vue
<el-checkbox
  v-for="project in filteredProjects"
  :key="project.id"
  :label="project.id"
  class="project-checkbox"
>
```

改为：

```vue
<el-checkbox
  v-for="project in filteredProjects"
  :key="project.id"
  :label="project[valueField]"
  class="project-checkbox"
>
```

- [ ] **Step 4: selectedProject 与 selectedItems 计算属性改读 valueField**

在 `pool-selector.vue` 的 `<script setup>` 中，将 `selectedProject` 计算属性：

```ts
const selectedProject = computed<Project | undefined>(() => {
  return props.projectList.find(project => project.id === selectedProjectId.value);
});
```

改为：

```ts
const selectedProject = computed<Project | undefined>(() => {
  return props.projectList.find(project => project[valueField] === selectedProjectId.value);
});
```

将 `selectedItems` 计算属性：

```ts
return props.projectList.filter(project =>
  selectedProjectIds.value.includes(project.id)
);
```

改为：

```ts
return props.projectList.filter(project =>
  selectedProjectIds.value.includes(project[valueField])
);
```

- [ ] **Step 5: 父组件传入 value-field**

在 `jd-project-selector.vue` 的 template 中，`PoolSelector` 调用上新增 `:value-field="resolvedValueField"`：

```vue
<PoolSelector
  ref="poolSelectorRef"
  :project-list="filteredProjects"
  v-model="selectedProjectId"
  v-model:modelValueList="selectedProjectIds"
  :select-mode="selectMode"
  :force-multiple="selectedType === 'organization'"
  :value-field="resolvedValueField"
  @change="handlePoolSelectorChange"
/>
```

- [ ] **Step 6: 类型检查**

Run: `rtk vue-tsc --noEmit` 或项目对应脚本
Expected: 不产生新的类型错误。

- [ ] **Step 7: Commit（由用户自行执行）**

提示用户执行：

```bash
rtk git add src/components/jd-business/jd-project-selector/pool-selector.vue src/components/jd-business/jd-project-selector/jd-project-selector.vue
rtk git commit -m "feat(pool-selector): 按 valueField 取绑定值字段"
```

---

### Task 3: common-selector 接收 valueField 并按其取值

**Files:**
- Modify: `src/components/jd-business/jd-project-selector/common-selector.vue`

**Interfaces:**
- Consumes: 主组件通过 `:value-field="resolvedValueField"` 传入；Task 1 已产出 `resolvedValueField`
- Produces: `common-selector` 的 `el-radio` / `el-checkbox` 的 `:value`、`selectedProjectIds.includes`、`handleCheckboxChange` 全部按 `valueField` 取值

- [ ] **Step 1: 新增 valueField prop**

在 `common-selector.vue` 的 `defineProps` 中，在 `queryProject` prop 之后新增（必填）：

```ts
  // 绑定值使用的字段：'id' 或 'businessId'，由父组件 resolvedValueField 传入
  valueField: {
    type: String as () => 'id' | 'businessId',
    required: true
  }
```

- [ ] **Step 2: 组织节点（type === 2）多选 checkbox 的 :value 与 includes 改读 valueField**

在 `common-selector.vue` template 中，组织节点（`item.type === 2`）的多选 `el-checkbox`：

```vue
<el-checkbox
  :model-value="selectedProjectIds.includes(item.businessId)"
  @click.stop
  @change="(checked) => handleCheckboxChange(item.businessId, checked)"
  :value="item.businessId"
>
```

改为：

```vue
<el-checkbox
  :model-value="selectedProjectIds.includes(item[valueField])"
  @click.stop
  @change="(checked) => handleCheckboxChange(item[valueField], checked)"
  :value="item[valueField]"
>
```

- [ ] **Step 3: 组织节点单选 radio 的 :value 改读 valueField**

组织节点（`item.type === 2`）的单选 `el-radio`：

```vue
<el-radio
  v-if="isSingleSelectMode"
  v-model="selectedProjectId"
  @click.stop
  :value="item.businessId"
  class="project-radio"
>
```

改为：

```vue
<el-radio
  v-if="isSingleSelectMode"
  v-model="selectedProjectId"
  @click.stop
  :value="item[valueField]"
  class="project-radio"
>
```

- [ ] **Step 4: 项目节点（type === 3）单选 radio 的 :value 改读 valueField**

项目节点（`item.type === 3`）的 `el-radio`：

```vue
<el-radio
  v-if="isSingleSelectMode"
  v-model="selectedProjectId"
  :value="item.businessId"
  class="project-radio"
>
```

改为：

```vue
<el-radio
  v-if="isSingleSelectMode"
  v-model="selectedProjectId"
  :value="item[valueField]"
  class="project-radio"
>
```

- [ ] **Step 5: 项目节点多选 checkbox 的 :model-value / @change / :value 改读 valueField**

项目节点的 `el-checkbox`：

```vue
<el-checkbox
  v-else
  :model-value="selectedProjectIds.includes(item.businessId)"
  @change="(checked) => handleCheckboxChange(item.businessId, checked)"
  :value="item.businessId"
  class="project-checkbox"
>
```

改为：

```vue
<el-checkbox
  v-else
  :model-value="selectedProjectIds.includes(item[valueField])"
  @change="(checked) => handleCheckboxChange(item[valueField], checked)"
  :value="item[valueField]"
  class="project-checkbox"
>
```

- [ ] **Step 6: selectedProject 计算属性改读 valueField**

`common-selector.vue` 的 `selectedProject` 计算属性：

```ts
const selectedProject = computed<Project | undefined>(() => {
  return organizationList.value.find(item => item.businessId === selectedProjectId.value && item.type === 3);
});
```

改为：

```ts
const selectedProject = computed<Project | undefined>(() => {
  return organizationList.value.find(item => item[valueField] === selectedProjectId.value && item.type === 3);
});
```

- [ ] **Step 7: selectedItems 计算属性改读 valueField**

`selectedItems` 计算属性：

```ts
return organizationList.value.filter(item =>
  item.type === 3 && selectedProjectIds.value.includes(item.businessId)
);
```

改为：

```ts
return organizationList.value.filter(item =>
  item.type === 3 && selectedProjectIds.value.includes(item[valueField])
);
```

- [ ] **Step 8: 父组件传入 value-field**

在 `jd-project-selector.vue` 的 template 中，`CommonSelector` 调用上新增 `:value-field="resolvedValueField"`：

```vue
<CommonSelector
  v-else
  ref="commonSelectorRef"
  :project-list="filteredProjects"
  v-model="selectedProjectId"
  v-model:modelValueList="selectedProjectIds"
  :keyword="searchKeyword"
  :select-mode="selectMode"
  :selectorType="selectedType"
  :queryProject="queryProject"
  :force-multiple="selectedType === 'organization'"
  :value-field="resolvedValueField"
  :organizationId="organizationId"
  @change="handleCommonSelectorChange"
/>
```

- [ ] **Step 9: 类型检查**

Run: `rtk vue-tsc --noEmit` 或项目对应脚本
Expected: 不产生新的类型错误。

- [ ] **Step 10: Commit（由用户自行执行）**

提示用户执行：

```bash
rtk git add src/components/jd-business/jd-project-selector/common-selector.vue src/components/jd-business/jd-project-selector/jd-project-selector.vue
rtk git commit -m "feat(common-selector): 按 valueField 取绑定值字段"
```

---

### Task 4: 主组件匹配逻辑统一改读 resolvedValueField

**Files:**
- Modify: `src/components/jd-business/jd-project-selector/jd-project-selector.vue`

**Interfaces:**
- Consumes: Task 1 产出的 `resolvedValueField`
- Produces: 主组件 `syncConfirmedItems` / `selectedProject` / `selectedItems` / `handleTriggerRemove` 全部按 `resolvedValueField` 匹配

- [ ] **Step 1: syncConfirmedItems 单选匹配改读 resolvedValueField**

在 `jd-project-selector.vue` 的 `syncConfirmedItems` 函数中，单选分支：

```ts
if (isSingleSelectMode.value) {
  // 单选模式
  if (selectedProjectId.value) {
    const sourceList = selectedType.value === 'projectGroup' ? projectGroupList.value : (commonSelectorRef.value?.organizationList || []);
    const item = sourceList.find(p => p.businessId === selectedProjectId.value);
    if (item) {
      confirmedItems.value = [item];
    }
  } else {
    confirmedItems.value = [];
  }
}
```

改为：

```ts
if (isSingleSelectMode.value) {
  // 单选模式
  if (selectedProjectId.value) {
    const sourceList = selectedType.value === 'projectGroup' ? projectGroupList.value : (commonSelectorRef.value?.organizationList || []);
    const item = sourceList.find(p => p[resolvedValueField.value] === selectedProjectId.value);
    if (item) {
      confirmedItems.value = [item];
    }
  } else {
    confirmedItems.value = [];
  }
}
```

- [ ] **Step 2: syncConfirmedItems 多选过滤改读 resolvedValueField**

同函数多选分支：

```ts
confirmedItems.value = sourceList.filter(p => selectedProjectIds.value.includes(p.businessId));
```

改为：

```ts
confirmedItems.value = sourceList.filter(p => selectedProjectIds.value.includes(p[resolvedValueField.value]));
```

- [ ] **Step 3: selectedProject 计算属性改读 resolvedValueField**

`jd-project-selector.vue` 的 `selectedProject` 计算属性：

```ts
return sourceList?.find(project => project.businessId == selectedProjectId.value);
```

改为：

```ts
return sourceList?.find(project => project[resolvedValueField.value] == selectedProjectId.value);
```

- [ ] **Step 4: selectedItems 计算属性改读 resolvedValueField**

`jd-project-selector.vue` 的 `selectedItems` 计算属性：

```ts
if (selectedType.value === 'projectGroup') {
  return projectGroupList.value.filter(project =>
    selectedProjectIds.value.includes(project.businessId)
  );
}

if ( ['project', 'organization'].includes(selectedType.value) ) {
  const _commonSelectorRef = commonSelectorRef.value
  return _commonSelectorRef?.organizationList.filter(project =>  selectedProjectIds.value.includes(project.businessId))
}
```

改为：

```ts
if (selectedType.value === 'projectGroup') {
  return projectGroupList.value.filter(project =>
    selectedProjectIds.value.includes(project[resolvedValueField.value])
  );
}

if ( ['project', 'organization'].includes(selectedType.value) ) {
  const _commonSelectorRef = commonSelectorRef.value
  return _commonSelectorRef?.organizationList.filter(project =>  selectedProjectIds.value.includes(project[resolvedValueField.value]))
}
```

- [ ] **Step 5: handleTriggerRemove 改读 resolvedValueField**

`jd-project-selector.vue` 的 `handleTriggerRemove` 函数：

```ts
const handleTriggerRemove = (projectId: number) => {
  confirmedItems.value = confirmedItems.value.filter(item => item.businessId !== projectId);
  emit('confirm', isSingleSelectMode.value ? (confirmedItems.value[0] || null) : confirmedItems.value);
};
```

改为：

```ts
const handleTriggerRemove = (projectId: number) => {
  confirmedItems.value = confirmedItems.value.filter(item => item[resolvedValueField.value] !== projectId);
  emit('confirm', isSingleSelectMode.value ? (confirmedItems.value[0] || null) : confirmedItems.value);
};
```

- [ ] **Step 6: 类型检查**

Run: `rtk vue-tsc --noEmit` 或项目对应脚本
Expected: 不产生新的类型错误。

- [ ] **Step 7: 手测默认场景（零破坏验证）**

在项目根目录启动 dev server（按项目实际命令，例如 `rtk npm run dev` 或 `rtk vite`），浏览器打开 `/a/base/demo/organization` 路径。

逐项手测，对照"改造前"行为：

1. `projectGroup` 单选 - 不传 `valueField`：选择一项 → trigger 反显正确，关闭重开仍反显。
2. `projectGroup` 多选 - 不传 `valueField`：选择多项 → trigger 反显正确，能逐个删除。
3. `project` 单选 - 不传 `valueField`：选择一项 → trigger 反显正确。
4. `project` 多选 - 不传 `valueField`：选择多项 → trigger 反显正确。
5. `organization` 多选 - 不传 `valueField`：面包屑导航 + 多选 → trigger 反显正确。

Expected: 所有现有 demo 行为与改造前一致。

- [ ] **Step 8: Commit（由用户自行执行）**

提示用户执行：

```bash
rtk git add src/components/jd-business/jd-project-selector/jd-project-selector.vue
rtk git commit -m "feat(jd-project-selector): 匹配逻辑统一按 resolvedValueField 取字段"
```

---

### Task 5: demo 补充 valueField 切换场景

**Files:**
- Modify: `src/views/business/organization/index.vue`

**Interfaces:**
- Consumes: Task 1-4 产出的 `valueField` prop
- Produces: demo 页面新增一张卡片，展示 `valueField="id"` 与 `valueField="businessId"` 切换

- [ ] **Step 1: 在 demo 页面找到合适的插入位置**

打开 `src/views/business/organization/index.vue`，定位到 "isTriggerVisible - 多选项目组" section（约 311-334 行）之后、"插槽示例" section 之前，作为新 section 的插入点。

- [ ] **Step 2: 新增 valueField 切换 demo section**

在 "多选项目组" section 结束后插入：

```vue
      <!-- valueField 切换 - 单选项目组 -->
      <section class="demo-section">
        <h2 class="section-title">valueField - 切换绑定字段</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>通过 <code>value-field</code> 指定 v-model 绑定 <code>id</code> 或 <code>businessId</code>。默认按 selectorType 推导：projectGroup 默认 'id'，project / organization 默认 'businessId'。下面以 projectGroup 多选为例，切换 valueField 后观察绑定的值。</p>
          </div>
          <jd-project-selector
            v-model:modelValueList="valueFieldDemoIds"
            v-model:visible="valueFieldDemoDialogVisible"
            show-trigger
            selector-type="projectGroup"
            select-mode="multiple"
            :value-field="valueFieldDemoField"
            placeholder="请选择项目组"
            trigger-width="100%"
            @confirm="handleValueFieldDemoConfirm"
          />
          <div class="demo-controls" style="margin-top: 16px; display: flex; gap: 12px; align-items: center;">
            <el-radio-group v-model="valueFieldDemoField" size="small">
              <el-radio-button label="id">valueField = id</el-radio-button>
              <el-radio-button label="businessId">valueField = businessId</el-radio-button>
            </el-radio-group>
            <el-tag type="info">当前 modelValueList: {{ valueFieldDemoIds }}</el-tag>
          </div>
        </div>
      </section>
```

- [ ] **Step 3: 在 script setup 中新增对应状态与回调**

在 `src/views/business/organization/index.vue` 的 `<script setup>` 块中，在其他 `triggerVisible*` ref 声明附近，新增：

```ts
const valueFieldDemoDialogVisible = ref(false);
const valueFieldDemoIds = ref<number[]>([]);
const valueFieldDemoField = ref<'id' | 'businessId'>('id');

const handleValueFieldDemoConfirm = (selected: any) => {
  // selected 为完整 Project 对象或数组
  if (Array.isArray(selected)) {
    valueFieldDemoIds.value = selected.map((item: any) =>
      valueFieldDemoField.value === 'id' ? item.id : item.businessId
    );
  } else if (selected) {
    valueFieldDemoIds.value = [
      valueFieldDemoField.value === 'id' ? selected.id : selected.businessId
    ];
  } else {
    valueFieldDemoIds.value = [];
  }
};
```

> 注意：confirm 事件回传完整 Project 对象，这里按当前 `valueFieldDemoField` 从回传对象中取对应字段，保持与 v-model 绑定字段一致。

- [ ] **Step 4: 类型检查**

Run: `rtk vue-tsc --noEmit` 或项目对应脚本
Expected: 不产生新的类型错误。

- [ ] **Step 5: 手测切换 valueField 生效**

浏览器打开 `/a/base/demo/organization`，找到新增的 "valueField - 切换绑定字段" section。

测试步骤：

1. 默认 `valueField = id`：选择 2 个项目组 → 标签下方 "当前 modelValueList" 显示的值应为 `id` 数组。
2. 切换到 `valueField = businessId`：先清空选择，再重新选择 2 个项目组 → "当前 modelValueList" 显示的值应为 `businessId` 数组（与上一步不同的值）。
3. trigger 反显在两种 valueField 下都应正确显示项目名称。

Expected: 切换 valueField 后，绑定的数值确实从 id 切到 businessId（或反之），且 trigger 反显不失效。

- [ ] **Step 6: Commit（由用户自行执行）**

提示用户执行：

```bash
rtk git add src/views/business/organization/index.vue
rtk git commit -m "demo(organization): 新增 valueField 切换场景演示"
```

---

### Task 6: readme 文档补充 valueField

**Files:**
- Modify: `src/components/jd-business/jd-project-selector/readme.md`

**Interfaces:**
- Consumes: Task 1-4 产出的 `valueField` prop 语义
- Produces: readme 中 `valueField` 的 prop 表格行、示例代码、更新日志条目

- [ ] **Step 1: Props 表格补充 valueField 行**

在 `readme.md` 的 "Props 属性" 表格中，在 `triggerWidth` 行之后新增一行：

```markdown
| `valueField` | `'id' \| 'businessId'` | `undefined` | 指定 v-model 绑定的字段。未传时按 `selectorType` 推导默认：`projectGroup` → `'id'`；`project` / `organization` → `'businessId'`。显式传值时覆盖默认 |
```

- [ ] **Step 2: 新增"指定绑定字段"使用示例章节**

在 "高级用法 - 组织架构选择" 之后、"自定义 trigger 插槽" 之前，新增章节：

```markdown
### 指定绑定字段 valueField

默认情况下，`projectGroup` 类型绑定 `id` 字段，`project` / `organization` 类型绑定 `businessId` 字段。若需要切换，传 `value-field`：

```vue
<template>
  <!-- projectGroup 改为绑定 businessId -->
  <jd-project-selector
    v-model:visible="visible"
    v-model="singleId"
    selector-type="projectGroup"
    select-mode="single"
    value-field="businessId"
    @confirm="handleConfirm"
  />

  <!-- project 改为绑定 id -->
  <jd-project-selector
    v-model:visible="visible"
    v-model:modelValueList="ids"
    selector-type="project"
    select-mode="multiple"
    value-field="id"
    @confirm="handleConfirm"
  />
</template>
```

> 注意：`confirm` 事件始终回传完整 `Project` 对象（同时含 `id` 和 `businessId`），`valueField` 只决定 v-model 绑定哪个字段。调用方若在 `confirm` 中手动取字段，需与 `valueField` 保持一致。
```

- [ ] **Step 3: 更新日志新增 v1.3.0 条目**

在 "更新日志" 章节，在 v1.2.0 之上新增：

```markdown
### v1.3.0 (2026-08-21)
- ✨ 新增 `valueField` prop，支持使用方指定 v-model 绑定 `id` 或 `businessId`
- ✨ 默认值按 `selectorType` 推导：`projectGroup` → `'id'`；`project` / `organization` → `'businessId'`，保持零破坏
- ✨ 内部 `pool-selector` / `common-selector` 匹配键统一改读 `valueField`，消除 `id` / `businessId` 硬编码
```

- [ ] **Step 4: Commit（由用户自行执行）**

提示用户执行：

```bash
rtk git add src/components/jd-business/jd-project-selector/readme.md
rtk git commit -m "docs(jd-project-selector): 补充 valueField prop 说明与示例"
```

---

## Self-Review

**1. Spec 覆盖检查**：
- Spec §"新增 prop valueField" → Task 1 Step 1-2 ✅
- Spec §"默认值规则" → Task 1 Step 2（`resolvedValueField` computed） ✅
- Spec §"主组件 syncConfirmedItems / selectedProject / selectedItems / handleTriggerRemove" → Task 4 Step 1-5 ✅
- Spec §"pool-selector" → Task 2 Step 1-4 ✅
- Spec §"common-selector" → Task 3 Step 1-7 ✅
- Spec §"子组件间传递 value-field" → Task 2 Step 5 + Task 3 Step 8 ✅
- Spec §"readme 补充" → Task 6 ✅
- Spec §"测试策略 demo" → Task 5 ✅

**2. Placeholder 扫描**：无 TBD / TODO / "适当处理"等占位；每步都有具体代码或命令。

**3. 类型一致性**：`resolvedValueField` 在 Task 1 定义为 `ComputedRef<'id' | 'businessId'>`，在主组件内部使用时取 `.value`（Task 4 中的 `resolvedValueField.value`），在 template 传给子组件时直接 `:value-field="resolvedValueField"`（Vue 自动解包）。子组件 Task 2/3 的 `valueField` prop 类型均为 `String as () => 'id' | 'businessId'`，与主组件产出的值类型一致。`project[valueField]` 索引访问在 TypeScript 下需要 `Project` interface 同时含 `id` 与 `businessId`（当前满足）。

**4. 边界**：现有 demo 不传 `valueField` 时，`resolvedValueField` computed 按 `selectorType` 推导，行为与改造前一致；Task 4 Step 7 已安排手测验证零破坏。
