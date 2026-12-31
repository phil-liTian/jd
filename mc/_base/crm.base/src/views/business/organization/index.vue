<template>
  <!-- 组织管理页面 开始 -->
  <div class="organization-container">
    <!-- 页面头部 -->
    <header class="page-header">
      <h1 class="page-title">组织管理</h1>
      <p class="page-description">演示项目组选择器组件的各种用法</p>
    </header>

    <!-- 代码接入示例 -->
    <section class="code-section">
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
    </section>

    <!-- 主要内容区域 -->
    <main class="page-content">
      <!-- 单选项目示例 -->
      <section class="demo-section">
        <h2 class="section-title">单选项目示例</h2>
        <div class="demo-card">
          <div class="demo-controls">
            <el-button
              type="primary"
              @click="showSingleProjectSelector"
              icon="Document"
            >
              选择单个项目
            </el-button>
            <el-button
              type="primary"
              @click="projectSelectorVisible = true"
              icon="Document"
            >
              选择单个项目 - 1
            </el-button>
            <div
              class="selected-result"
              v-if="selectedSingleProject"
            >
              <el-tag type="success">
                <el-icon><document /></el-icon>
                {{ selectedSingleProject.name }}
              </el-tag>
            </div>
          </div>
          <div class="demo-description">
            <p>适用于需要选择单个项目的场景，如项目详情页、项目配置等</p>
          </div>
        </div>
      </section>

      <!-- 多选项目示例 -->
      <section class="demo-section">
        <h2 class="section-title">多选项目示例</h2>
        <div class="demo-card">
          <div class="demo-controls">
            <el-button
              type="warning"
              @click="showMultipleProjectSelector"
              icon="DocumentCopy"
            >
              选择多个项目
            </el-button>
            <el-button
              type="info"
              @click="clearMultipleProjectSelection"
              icon="Delete"
              :disabled="selectedMultipleProjects.length === 0"
            >
              清空选择
            </el-button>
          </div>

          <div
            class="selected-projects"
            v-if="selectedMultipleProjects.length > 0"
          >
            <h4>已选项目列表：</h4>
            <el-space wrap>
              <el-tag
                v-for="project in selectedMultipleProjects"
                :key="project.id"
                type="success"
                closable
                @close="removeMultipleProject(project.id)"
              >
                <el-icon><document /></el-icon>
                {{ project.name }}
              </el-tag>
            </el-space>
          </div>

          <div
            class="empty-state"
            v-else
          >
            <el-empty description="暂未选择任何项目" />
          </div>

          <div class="demo-description">
            <p>适用于需要批量选择项目的场景，如批量操作、项目分组等</p>
          </div>
        </div>
      </section>

      <!-- 单选项目组示例 -->
      <section class="demo-section">
        <h2 class="section-title">单选项目组示例</h2>
        <div class="demo-card">
          <div class="demo-controls">
            <el-button
              type="success"
              @click="showSingleProjectGroupSelector"
              icon="Folder"
            >
              选择单个项目组
            </el-button>
            <div
              class="selected-result"
              v-if="selectedSingleProjectGroup"
            >
              <el-tag type="primary">
                <el-icon><folder /></el-icon>
                {{ selectedSingleProjectGroup.name }}
              </el-tag>
            </div>
          </div>
          <div class="demo-description">
            <p>适用于需要选择单个项目组的场景，如项目组管理、权限分配等</p>
          </div>
        </div>
      </section>

      <!-- 多选项目组示例 -->
      <section class="demo-section">
        <h2 class="section-title">多选项目组示例</h2>
        <div class="demo-card">
          <div class="demo-controls">
            <el-button
              type="danger"
              @click="showMultipleProjectGroupSelector"
              icon="FolderOpened"
            >
              选择多个项目组
            </el-button>
            <el-button
              type="info"
              @click="clearMultipleProjectGroupSelection"
              icon="Delete"
              :disabled="selectedMultipleProjectGroups.length === 0"
            >
              清空选择
            </el-button>
          </div>

          <div
            class="selected-project-groups"
            v-if="selectedMultipleProjectGroups.length > 0"
          >
            <h4>已选项目组列表：</h4>
            <el-space wrap>
              <el-tag
                v-for="projectGroup in selectedMultipleProjectGroups"
                :key="projectGroup.id"
                type="primary"
                closable
                @close="removeMultipleProjectGroup(projectGroup.id)"
              >
                <el-icon><folder /></el-icon>
                {{ projectGroup.name }}
              </el-tag>
            </el-space>
          </div>

          <div
            class="empty-state"
            v-else
          >
            <el-empty description="暂未选择任何项目组" />
          </div>

          <div class="demo-description">
            <p>适用于需要批量选择项目组的场景，如权限批量设置、项目组批量操作等</p>
          </div>
        </div>
      </section>

      <!-- 选择项目也加几个带 isTriggerVisible 的示例 -->
      <!-- show-trigger - 单选项目 -->
      <section class="demo-section">
        <h2 class="section-title">isTriggerVisible - 单选项目</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>通过 <code>show-trigger</code> 开启组件内置 trigger 默认展示，单选模式显示一行带边框的占位/选中内容，点击触发选择器</p>
          </div>
          <jd-project-selector
            v-model:modelValue="triggerVisibleSingleProjectId"
            v-model:visible="triggerVisibleSingleProjectDialogVisible"
            show-trigger
            selector-type="project"
            select-mode="single"
            placeholder="请选择单个项目"
            trigger-width="320px"
            @confirm="handleTriggerVisibleSingleProjectConfirm"
          />
        </div>
      </section>

      <!-- show-trigger - 多选项目 -->
      <section class="demo-section">
        <h2 class="section-title">isTriggerVisible - 多选项目</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>通过 <code>show-trigger</code> 开启组件内置 trigger 默认展示，多选模式以标签形式展示已选项，点击空白处触发选择器</p>
          </div>
          {{ triggerVisibleMultipleProjectIds }}
          <jd-project-selector
            v-model:modelValueList="triggerVisibleMultipleProjectIds"
            v-model:visible="triggerVisibleMultipleProjectDialogVisible"
            show-trigger
            selector-type="project"
            select-mode="multiple"
            value-field="id"
            placeholder="请选择多个项目"
            trigger-width="100%"
            @confirm="handleTriggerVisibleMultipleProjectConfirm"
          />
          <!-- <div v-if="triggerVisibleMultipleProjects.length > 0" class="demo-controls" style="margin-top: 16px;">
            <el-tag
              v-for="project in triggerVisibleMultipleProjects"
              :key="project.id"
              type="success"
              closable
              @close="removeTriggerVisibleMultipleProject(project.id)"
            >
              {{ project.name }}
            </el-tag>
          </div> -->
        </div>
      </section>

      <!-- show-trigger - 单选项目组 -->
      <section class="demo-section">
        <h2 class="section-title">isTriggerVisible - 单选项目组</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>show-trigger 配合 projectGroup 类型，演示内置默认 trigger 样式（包含图标、名称、删除按钮、上下箭头）</p>
          </div>
          <jd-project-selector
            v-model="triggerVisibleSingleGroupId"
            v-model:visible="triggerVisibleSingleGroupDialogVisible"
            show-trigger
            selector-type="projectGroup"
            select-mode="single"
            placeholder="请选择单个项目组"
            trigger-width="280px"
            @confirm="handleTriggerVisibleSingleGroupConfirm"
          />
          <div v-if="triggerVisibleSingleGroup" class="demo-controls" style="margin-top: 16px;">
            <el-tag type="primary">已选择：{{ triggerVisibleSingleGroup.name }}</el-tag>
          </div>
        </div>
      </section>

      <!-- show-trigger - 多选项目组 -->
      <section class="demo-section">
        <h2 class="section-title">isTriggerVisible - 多选项目组</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>show-trigger 配合 projectGroup 多选模式，演示标签列表样式，并支持通过 <code>modelValueList</code> 反显初始已选项</p>
          </div>
          {{ triggerVisibleMultipleGroupIds }}
          <jd-project-selector
            v-model:modelValueList="triggerVisibleMultipleGroupIds"
            v-model:visible="triggerVisibleMultipleGroupDialogVisible"
            show-trigger
            selector-type="projectGroup"
            select-mode="multiple"
            placeholder="请选择多个项目组"
            trigger-width="100%"
            @confirm="handleTriggerVisibleMultipleGroupConfirm"
          />
          <div class="demo-controls" style="margin-top: 16px;">
            <el-button size="small" @click="triggerVisibleMultipleGroupIds = [1, 2]">预设 [1, 2]</el-button>
            <el-button size="small" @click="triggerVisibleMultipleGroupIds = [3]">预设 [3]</el-button>
            <el-button size="small" @click="triggerVisibleMultipleGroupIds = []">清空预设</el-button>
          </div>
        </div>
      </section>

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

      <!-- organizationId - 指定集团下的项目 -->
      <section class="demo-section">
        <h2 class="section-title">organizationId - 指定集团</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>传入 <code>organization-id</code> 后，选择器直接以该集团为根展示其下项目组（调用 /organization/v2/getListByParentId），点击进入项目组后选择项目，不再展示「全部集团」。本示例 organizationId = 31</p>
          </div>
          <div class="demo-controls" style="margin-bottom: 12px;">
            <el-radio-group v-model="fixedOrgDemoMode" @change="handleFixedOrgDemoModeChange">
              <el-radio-button label="single">单选</el-radio-button>
              <el-radio-button label="multiple">多选</el-radio-button>
            </el-radio-group>
          </div>
          <jd-project-selector
            :key="`fixed-org-${fixedOrgDemoMode}`"
            v-model:modelValue="fixedOrgDemoId"
            v-model:modelValueList="fixedOrgDemoIds"
            v-model:visible="fixedOrgDemoDialogVisible"
            show-trigger
            selector-type="project"
            :select-mode="fixedOrgDemoMode"
            :organization-id="31"
            placeholder="请选择项目"
            trigger-width="100%"
            @confirm="handleFixedOrgDemoConfirm"
          />
          <div class="demo-controls" style="margin-top: 16px;">
            <el-tag v-if="fixedOrgDemoMode === 'single'" type="info">当前 modelValue: {{ fixedOrgDemoId }}</el-tag>
            <el-tag v-else type="info">当前 modelValueList: {{ fixedOrgDemoIds }}</el-tag>
          </div>
        </div>
      </section>

      <!-- 入参组合说明 -->
      <section class="demo-section">
        <h2 class="section-title">入参组合 - 选择范围对照</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>选择器的「可选范围」由入参组合决定，四种典型场景如下：</p>
          </div>
          <el-table :data="scopeData" border style="width: 100%">
            <el-table-column prop="scene" label="场景" width="180" />
            <el-table-column prop="params" label="入参" width="260" />
            <el-table-column prop="desc" label="可选范围说明" />
          </el-table>
        </div>
      </section>

      <!-- 默认：选择组织架构 -->
      <section class="demo-section">
        <h2 class="section-title">不传参数 - 选择组织架构（默认）</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>不传 <code>organization-id</code> / <code>only-group</code> / <code>project-id</code> 时，默认展示「全部集团」列表（调用 /mallGroup/getAllNormal），可逐级下钻到组织、项目并勾选任意层级节点。</p>
          </div>
          <div class="demo-controls" style="margin-bottom: 12px;">
            <el-radio-group v-model="orgTreeDemoMode" @change="handleOrgTreeDemoModeChange">
              <el-radio-button label="single">单选</el-radio-button>
              <el-radio-button label="multiple">多选</el-radio-button>
            </el-radio-group>
          </div>
          <jd-project-selector
            :key="`org-tree-${orgTreeDemoMode}`"
            v-model:modelValue="orgTreeDemoId"
            v-model:modelValueList="orgTreeDemoIds"
            v-model:visible="orgTreeDemoDialogVisible"
            show-trigger
            selector-type="organization"
            :select-mode="orgTreeDemoMode"
            placeholder="请选择组织架构"
            trigger-width="100%"
            @confirm="handleOrgTreeDemoConfirm"
          />
          <div class="demo-controls" style="margin-top: 16px;">
            <el-tag v-if="orgTreeDemoMode === 'single'" type="info">当前 modelValue: {{ orgTreeDemoId }}</el-tag>
            <el-tag v-else type="info">当前 modelValueList: {{ orgTreeDemoIds }}</el-tag>
            <el-tag type="success" style="margin-left: 8px;">includeChildren: {{ orgTreeDemoIncludeChildren }}</el-tag>
          </div>
        </div>
      </section>

      <!-- onlyGroup - 只可选集团 -->
      <section class="demo-section">
        <h2 class="section-title">onlyGroup - 只可选集团</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>传入 <code>only-group</code> 后，仅展示全部集团列表，集团节点不可下钻（无箭头、点击无响应），只能勾选集团本身。</p>
          </div>
          <div class="demo-controls" style="margin-bottom: 12px;">
            <el-radio-group v-model="onlyGroupDemoMode" @change="handleOnlyGroupDemoModeChange">
              <el-radio-button label="single">单选</el-radio-button>
              <el-radio-button label="multiple">多选</el-radio-button>
            </el-radio-group>
          </div>
          <jd-project-selector
            :key="`only-group-${onlyGroupDemoMode}`"
            v-model:modelValue="onlyGroupDemoId"
            v-model:modelValueList="onlyGroupDemoIds"
            v-model:visible="onlyGroupDemoDialogVisible"
            show-trigger
            selector-type="organization"
            :select-mode="onlyGroupDemoMode"
            only-group
            placeholder="请选择集团"
            trigger-width="100%"
            @confirm="handleOnlyGroupDemoConfirm"
          />
          <div class="demo-controls" style="margin-top: 16px;">
            <el-tag v-if="onlyGroupDemoMode === 'single'" type="info">当前 modelValue: {{ onlyGroupDemoId }}</el-tag>
            <el-tag v-else type="info">当前 modelValueList: {{ onlyGroupDemoIds }}</el-tag>
          </div>
        </div>
      </section>

      <!-- projectId - 指定项目下的商户 -->
      <section class="demo-section">
        <h2 class="section-title">projectId - 指定项目下的商户</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>传入 <code>project-id</code>（业务 ID）后，选择器以该项目为根展示其下商户列表，可直接勾选商户。本示例 projectId = 1000</p>
          </div>
          <div class="demo-controls" style="margin-bottom: 12px;">
            <el-radio-group v-model="projectIdDemoMode" @change="handleProjectIdDemoModeChange">
              <el-radio-button label="single">单选</el-radio-button>
              <el-radio-button label="multiple">多选</el-radio-button>
            </el-radio-group>
          </div>
          <jd-project-selector
            :key="`project-id-${projectIdDemoMode}`"
            v-model:modelValue="projectIdDemoId"
            v-model:modelValueList="projectIdDemoIds"
            v-model:visible="projectIdDemoDialogVisible"
            show-trigger
            selector-type="organization"
            :select-mode="projectIdDemoMode"
            :project-id="5"
            placeholder="请选择商户"
            trigger-width="100%"
            @confirm="handleProjectIdDemoConfirm"
          />
          <div class="demo-controls" style="margin-top: 16px;">
            <el-tag v-if="projectIdDemoMode === 'single'" type="info">当前 modelValue: {{ projectIdDemoId }}</el-tag>
            <el-tag v-else type="info">当前 modelValueList: {{ projectIdDemoIds }}</el-tag>
          </div>
        </div>
      </section>

      <!-- includeChildren - 选择的父节点包含其子节点 -->
      <section class="demo-section">
        <h2 class="section-title">includeChildren - 选择的父节点包含其子节点</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>多选模式下弹窗底部左侧会显示「选择的父节点包含其子节点」开关（可通过 <code>:show-include-children="false"</code> 隐藏）。该值通过 <code>v-model:includeChildren</code> 双向绑定，并作为 <code>confirm</code> 事件的第二个参数 <code>{ includeChildren }</code> 回传，提交给服务端。</p>
          </div>
          <jd-project-selector
            v-model:modelValueList="includeChildrenDemoIds"
            v-model:visible="includeChildrenDemoDialogVisible"
            v-model:includeChildren="includeChildrenDemoValue"
            show-trigger
            selector-type="organization"
            select-mode="multiple"
            placeholder="请选择组织架构"
            trigger-width="100%"
            @confirm="handleIncludeChildrenDemoConfirm"
          />
          <div class="demo-controls" style="margin-top: 16px;">
            <el-tag type="info">当前 modelValueList: {{ includeChildrenDemoIds }}</el-tag>
            <el-tag type="success" style="margin-left: 8px;">includeChildren: {{ includeChildrenDemoValue }}</el-tag>
          </div>
        </div>
      </section>

      <!-- 插槽示例：默认内容 - 单选 -->
      <section class="demo-section">
        <h2 class="section-title">插槽默认内容 - 单选模式</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>不传入 trigger 插槽内容，使用组件内置默认展示。单选模式：一行带边框，含图标、名称、X删除、上下箭头</p>
          </div>
          <jd-project-selector
            v-model:visible="slotDefaultSingleVisible"
            selector-type="projectGroup"
            select-mode="single"
            @confirm="handleSlotSingleConfirm"
          />
          <el-button size="small" @click="slotDefaultSingleVisible = true" style="margin-top: 10px;">打开选择器</el-button>
        </div>
      </section>

      <!-- 插槽示例：默认内容 - 多选 -->
      <section class="demo-section">
        <h2 class="section-title">插槽默认内容 - 多选模式{{ preSelectedProjectIds }}</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>不传入 trigger 插槽内容，使用组件内置默认展示。多选模式：标签列表，每个标签含图标、名称、X删除</p>
          </div>
          <jd-project-selector
            show-trigger
            v-model:visible="slotDefaultMultipleVisible"
            selector-type="projectGroup"
            select-mode="multiple"
            :model-value-list="preSelectedProjectIds"
            @confirm="handleSlotMultipleConfirm"
          />
          <el-button size="small" @click="slotDefaultMultipleVisible = true" style="margin-top: 10px;">打开选择器</el-button>
        </div>
      </section>

      <!-- 测试示例：传入 modelValueList 反选 -->
      <section class="demo-section">
        <h2 class="section-title">测试 modelValueList 反选功能</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>测试传入 modelValueList 属性后，已选项可以反选，输入框中内容也要反选到</p>
          </div>
          <jd-project-selector
            v-model:visible="modelValueListTestVisible"
            selector-type="projectGroup"
            select-mode="multiple"
            :model-value-list="testModelValueList"
            @confirm="handleModelValueListTestConfirm"
          />
          <el-button size="small" @click="testModelValueList = [1, 2]" style="margin-top: 10px;">预设选中 [1, 2]</el-button>
          <el-button size="small" @click="testModelValueList = [3]" style="margin-top: 10px; margin-left: 10px;">预设选中 [3]</el-button>
          <el-button size="small" @click="testModelValueList = []" style="margin-top: 10px; margin-left: 10px;">清空</el-button>
        </div>
      </section>

      <!-- 插槽示例：自定义内容 - 单选 -->
      <section class="demo-section">
        <h2 class="section-title">插槽自定义内容 - 单选模式</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>通过 trigger 插槽自定义展示，覆盖组件默认内容</p>
          </div>
          <jd-project-selector
            v-model:visible="slotSingleVisible"
            selector-type="projectGroup"
            select-mode="single"
            @confirm="handleSlotSingleConfirm"
            ref="slotSingleRef"
          >
            <template #trigger="{ selectedItems, remove, open, moveUp, moveDown }">
              <div class="slot-single-trigger" v-if="selectedItems.length > 0">
                <div class="slot-single-item">
                  <img src="https://i1.mallcoo.cn/sp_mall/8d6eyd8f-d6f4-4ff0-9989-5cdaa528dfed.png" class="slot-item-icon" />
                  <span class="slot-item-name">{{ selectedItems[0].name }}</span>
                  <el-icon class="slot-item-remove" @click="remove(selectedItems[0].id)"><Close /></el-icon>
                  <el-icon class="slot-item-arrow" @click="moveUp()"><ArrowUp /></el-icon>
                  <el-icon class="slot-item-arrow" @click="moveDown()"><ArrowDown /></el-icon>
                </div>
              </div>
              <el-button v-else type="primary" link @click="open">
                + 选择项目
              </el-button>
            </template>
          </jd-project-selector>
          <el-button size="small" @click="slotSingleVisible = true" style="margin-top: 10px;">打开选择器</el-button>
        </div>
      </section>

      <!-- 插槽示例：自定义内容 - 多选 -->
      <section class="demo-section">
        <h2 class="section-title">插槽自定义内容 - 多选模式</h2>
        <div class="demo-card">
          <div class="demo-description">
            <p>通过 trigger 插槽自定义展示，覆盖组件默认内容</p>
          </div>
          <jd-project-selector
            v-model:visible="slotMultipleVisible"
            selector-type="projectGroup"
            select-mode="multiple"
            @confirm="handleSlotMultipleConfirm"
            ref="slotMultipleRef"
          >
            <template #trigger="{ selectedItems, remove, open }">
              <div class="slot-multiple-trigger" v-if="selectedItems.length > 0">
                <span
                  v-for="item in selectedItems"
                 :key="item.id"
                  class="slot-tag-item"
                >
                  <img src="https://i1.mallcoo.cn/sp_mall/8d6eyd8f-d6f4-4ff0-9989-5cdaa528dfed.png" class="slot-tag-icon" />
                  <span class="slot-tag-name">{{item.name }}</span>
                  <el-icon class="slot-tag-remove" @click="remove(item.id)"><Close /></el-icon>
                </span>
                <el-button type="primary" link @click="open">+ 添加</el-button>
              </div>
              <el-button v-else type="primary" link @click="open">
                + 选择项目
              </el-button>
            </template>
          </jd-project-selector>
          <el-button size="small" @click="slotMultipleVisible = true" style="margin-top: 10px;">打开选择器</el-button>
        </div>
      </section>

      <!-- 多选组织架构示例 -->
      <section class="demo-section">
        <h2 class="section-title">多选组织架构示例</h2>
        <div class="demo-card">
          <div class="demo-controls">
            <el-button
              type="primary"
              @click="showOrganizationSelector"
              icon="OfficeBuilding"
            >
              选择组织架构
            </el-button>
            <el-button
              type="info"
              @click="clearOrganizationSelection"
              icon="Delete"
              :disabled="selectedOrganizations.length === 0"
            >
              清空选择
            </el-button>
          </div>

          <div
            class="selected-organizations"
            v-if="selectedOrganizations.length > 0"
          >
            <h4>已选组织架构：</h4>
            <el-space wrap>
              <el-tag
                v-for="org in selectedOrganizations"
                :key="org.id"
                type="warning"
                closable
                @close="removeOrganization(org.id)"
              >
                <el-icon><office-building /></el-icon>
                {{ org.name }}
              </el-tag>
            </el-space>
          </div>

          <div
            class="empty-state"
            v-else
          >
            <el-empty description="暂未选择任何组织架构" />
          </div>

          <div class="demo-description">
            <p>适用于需要选择组织架构的场景，如部门权限设置、组织架构管理等</p>
            <p class="note">注意：组织架构选择器强制为多选模式</p>
          </div>
        </div>
      </section>

      <!-- 事件日志 -->
      <section class="demo-section">
        <h2 class="section-title">事件日志</h2>
        <div class="demo-card">
          <div class="log-controls">
            <el-button
              type="danger"
              @click="clearLogs"
              icon="Delete"
              :disabled="eventLogs.length === 0"
            >
              清空日志
            </el-button>
          </div>

          <div class="event-logs">
            <el-timeline v-if="eventLogs.length > 0">
              <el-timeline-item
                v-for="(log, index) in eventLogs"
                :key="index"
                :timestamp="log.timestamp"
                :type="log.type"
              >
                {{ log.message }}
              </el-timeline-item>
            </el-timeline>

            <div
              class="no-logs"
              v-else
            >
              <el-alert
                title="暂无事件日志"
                type="info"
                :closable="false"
              />
            </div>
          </div>
        </div>
      </section>

      <!-- 组件属性说明 -->
      <section class="demo-section">
        <h2 class="section-title">组件属性说明</h2>
        <div class="demo-card">
          <el-table
            :data="propsData"
            style="width: 100%"
          >
            <el-table-column
              prop="name"
              label="属性名"
              width="150"
            />
            <el-table-column
              prop="type"
              label="类型"
              width="100"
            />
            <el-table-column
              prop="required"
              label="必填"
              width="80"
            >
              <template #default="scope">
                <el-tag :type="scope.row.required ? 'danger' : 'info'">
                  {{ scope.row.required ? '是' : '否' }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column
              prop="default"
              label="默认值"
              width="100"
            />
            <el-table-column
              prop="description"
              label="说明"
            />
          </el-table>
        </div>
      </section>

      <!-- 组件事件说明 -->
      <section class="demo-section">
        <h2 class="section-title">组件事件说明</h2>
        <div class="demo-card">
          <el-table
            :data="eventsData"
            style="width: 100%"
          >
            <el-table-column
              prop="name"
              label="事件名"
              width="150"
            />
            <el-table-column
              prop="params"
              label="参数"
              width="200"
            />
            <el-table-column
              prop="description"
              label="说明"
            />
          </el-table>
        </div>
      </section>
    </main>

    <!-- 项目组选择器组件 -->
    <jd-project-selector
      :model-value="1"
      :model-value-list="selectedProjectIds"
      v-model:visible="selectorVisible"
      :selector-type="currentSelectorType"
      :select-mode="currentSelectMode"
      @update:visible="handleVisibleChange"
      @confirm="handleProjectConfirm"
    />
    
    <jd-project-selector
      v-model:visible="projectSelectorVisible"
      selector-type="projectGroup"
      select-mode="single"
      @confirm="() => {}"
      @cancel="projectSelectorVisible = false"
    />
  </div>
  <!-- 组织管理页面 结束 -->
</template>

<script lang="ts" setup>
  import { ref, reactive, computed } from 'vue';
  import { Folder, Document, OfficeBuilding, Close, ArrowUp, ArrowDown } from '@element-plus/icons-vue';
  import JdProjectSelector from '@/components/jd-business/jd-project-selector/jd-project-selector.vue';

  // 代码接入示例
  const localImportCode = `import JdProjectSelector from '@/components/jd-business/jd-project-selector/jd-project-selector.vue';`;

  const remoteImportCode = `import { defineAsyncComponent } from 'vue';
const JdProjectSelector = defineAsyncComponent(() => import('crm-base/JDProjectSelector'));`;

  const templateCode = `<jd-project-selector
  v-model:visible="selectorVisible"
  selector-type="project"
  select-mode="single"
  placeholder="请选择项目"
  @confirm="handleConfirm"
  @cancel="handleCancel"
/>

<!-- 多选项目组 -->
<jd-project-selector
  v-model:visible="groupSelectorVisible"
  selector-type="projectGroup"
  select-mode="multiple"
  @confirm="handleGroupConfirm"
/>`;

  // 项目数据类型
  interface Project {
    id: string;
    name: string;
  }

  // 事件日志类型
  interface EventLog {
    timestamp: string;
    message: string;
    type: 'primary' | 'success' | 'warning' | 'danger' | 'info';
  }

  // 响应式数据
  const selectedProjectAdvancedId = ref<string>('');
  const selectorVisible = ref<boolean>(false);
  const selectorMode = ref<'basic' | 'advanced'>('basic');
  const selectionTime = ref<string>('');
  const eventLogs = ref<EventLog[]>([]);
  const projectSelectorVisible = ref<boolean>(false);

  // 插槽示例相关数据
  const slotSingleVisible = ref<boolean>(false);
  const slotMultipleVisible = ref<boolean>(false);
  const slotDefaultSingleVisible = ref<boolean>(false);
  const slotDefaultMultipleVisible = ref<boolean>(false);
  const slotSingleRef = ref<any>(null);
  const slotMultipleRef = ref<any>(null);

  const handleSlotSingleConfirm = (data: any) => {
    addEventLog(`插槽单选确认：${data?.name || ''}`, 'success');
  };

  const handleSlotMultipleConfirm = (data: any) => {
    const items = Array.isArray(data) ? data : [data];
    addEventLog(`插槽多选确认：选择了 ${items.length} 项`, 'success');
  };

  // show-trigger / isTriggerVisible 示例相关数据
  const triggerVisibleSingleProjectDialogVisible = ref<boolean>(false);
  const triggerVisibleSingleProjectId = ref<number>(352);

  const triggerVisibleMultipleProjectDialogVisible = ref<boolean>(false);
  const triggerVisibleMultipleProjectIds = ref<number[]>([5]);

  const triggerVisibleSingleGroupDialogVisible = ref<boolean>(false);
  const triggerVisibleSingleGroupId = ref<number>(0);
  const triggerVisibleSingleGroup = computed<Project | undefined>(() => {
    return projectList.find(project => project.id === String(triggerVisibleSingleGroupId.value));
  });

  const triggerVisibleMultipleGroupDialogVisible = ref<boolean>(false);
  const triggerVisibleMultipleGroupIds = ref<number[]>([352]);

  // valueField 切换 demo 相关数据
  const valueFieldDemoDialogVisible = ref(false);
  const valueFieldDemoIds = ref<number[]>([]);
  const valueFieldDemoField = ref<'id' | 'businessId'>('id');

  // organizationId 指定集团 demo 相关数据
  const fixedOrgDemoDialogVisible = ref(false);
  const fixedOrgDemoIds = ref<number[]>([]);
  const fixedOrgDemoId = ref<number>(0);
  const fixedOrgDemoMode = ref<'single' | 'multiple'>('multiple');

  // 切换单选/多选时清空已选，避免两种绑定值互相干扰
  const handleFixedOrgDemoModeChange = () => {
    fixedOrgDemoIds.value = [];
    fixedOrgDemoId.value = 0;
  };

  const handleFixedOrgDemoConfirm = (selected: any) => {
    const items = Array.isArray(selected) ? selected : selected ? [selected] : [];
    if (fixedOrgDemoMode.value === 'multiple') {
      fixedOrgDemoIds.value = items.map((item: any) => Number(item.id));
    }
    addEventLog(`organizationId 指定集团：选择了 ${items.length} 项`, 'success');
  };

  // 默认（不传参数）选择组织架构 demo 相关数据
  const orgTreeDemoDialogVisible = ref(false);
  const orgTreeDemoIds = ref<number[]>([]);
  const orgTreeDemoId = ref<number>(0);
  const orgTreeDemoMode = ref<'single' | 'multiple'>('multiple');
  const orgTreeDemoIncludeChildren = ref(false);

  const handleOrgTreeDemoModeChange = () => {
    orgTreeDemoIds.value = [];
    orgTreeDemoId.value = 0;
    orgTreeDemoIncludeChildren.value = false;
  };

  const handleOrgTreeDemoConfirm = (selected: any, extra?: { includeChildren: boolean }) => {
    const items = Array.isArray(selected) ? selected : selected ? [selected] : [];
    if (orgTreeDemoMode.value === 'multiple') {
      orgTreeDemoIds.value = items.map((item: any) => Number(item.id));
    }
    orgTreeDemoIncludeChildren.value = !!extra?.includeChildren;
    addEventLog(
      `默认组织架构：选择了 ${items.length} 项，includeChildren = ${orgTreeDemoIncludeChildren.value}`,
      'success'
    );
  };

  // onlyGroup 只可选集团 demo 相关数据
  const onlyGroupDemoDialogVisible = ref(false);
  const onlyGroupDemoIds = ref<number[]>([]);
  const onlyGroupDemoId = ref<number>(0);
  const onlyGroupDemoMode = ref<'single' | 'multiple'>('multiple');

  const handleOnlyGroupDemoModeChange = () => {
    onlyGroupDemoIds.value = [];
    onlyGroupDemoId.value = 0;
  };

  const handleOnlyGroupDemoConfirm = (selected: any, extra?: { includeChildren: boolean }) => {
    const items = Array.isArray(selected) ? selected : selected ? [selected] : [];
    if (onlyGroupDemoMode.value === 'multiple') {
      onlyGroupDemoIds.value = items.map((item: any) => Number(item.id));
    }
    addEventLog(
      `onlyGroup 只可选集团：选择了 ${items.length} 个集团，includeChildren = ${!!extra?.includeChildren}`,
      'success'
    );
  };

  // projectId 指定项目下商户 demo 相关数据
  const projectIdDemoDialogVisible = ref(false);
  const projectIdDemoIds = ref<number[]>([]);
  const projectIdDemoId = ref<number>(0);
  const projectIdDemoMode = ref<'single' | 'multiple'>('multiple');

  const handleProjectIdDemoModeChange = () => {
    projectIdDemoIds.value = [];
    projectIdDemoId.value = 0;
  };

  const handleProjectIdDemoConfirm = (selected: any) => {
    const items = Array.isArray(selected) ? selected : selected ? [selected] : [];
    if (projectIdDemoMode.value === 'multiple') {
      projectIdDemoIds.value = items.map((item: any) => Number(item.id));
    }
    addEventLog(`projectId 指定项目：选择了 ${items.length} 个商户`, 'success');
  };

  // includeChildren「父节点包含子节点」demo 相关数据
  const includeChildrenDemoDialogVisible = ref(false);
  const includeChildrenDemoIds = ref<number[]>([]);
  const includeChildrenDemoValue = ref(false);

  const handleIncludeChildrenDemoConfirm = (
    selected: any,
    extra?: { includeChildren: boolean }
  ) => {
    const items = Array.isArray(selected) ? selected : selected ? [selected] : [];
    includeChildrenDemoIds.value = items.map((item: any) => Number(item.id));
    // extra.includeChildren 即弹窗底部开关的最终状态，提交服务端时一并上报
    addEventLog(
      `includeChildren 示例：选择了 ${items.length} 项，includeChildren = ${!!extra?.includeChildren}`,
      'success'
    );
  };

  // 入参组合 - 选择范围对照表
  const scopeData = [
    {
      scene: '选组织架构（默认）',
      params: '不传任何范围参数',
      desc: '展示全部集团，可逐级下钻到组织/项目，支持勾选任意层级节点'
    },
    {
      scene: '选集团下的项目',
      params: 'organizationId = 集团业务ID',
      desc: '以该集团为根展示其下级列表，不展示「全部集团」面包屑'
    },
    {
      scene: '只可选集团',
      params: 'onlyGroup = true',
      desc: '仅展示全部集团列表，集团节点不可下钻，只能勾选集团本身'
    },
    {
      scene: '选项目下的商户',
      params: 'projectId = 项目业务ID',
      desc: '以该项目为根展示其下级商户列表，可直接勾选商户'
    }
  ];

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

  const handleTriggerVisibleSingleProjectConfirm = (data: any) => {
    triggerVisibleSingleProjectId.value = Number(data?.id) || 0;
    addEventLog(`isTriggerVisible 单选项目：选择了 "${data?.name || ''}"`, 'success');
  };

  const handleTriggerVisibleMultipleProjectConfirm = (data: any) => {
    const items = Array.isArray(data) ? data : [data];
    triggerVisibleMultipleProjectIds.value = items.map((item: Project) => Number(item.id));
    addEventLog(`isTriggerVisible 多选项目：选择了 ${items.length} 项`, 'success');
  };

  const handleTriggerVisibleSingleGroupConfirm = (data: any) => {
    triggerVisibleSingleGroupId.value = Number(data?.id) || 0;
    addEventLog(`isTriggerVisible 单选项目组：选择了 "${data?.name || ''}"`, 'success');
  };

  const handleTriggerVisibleMultipleGroupConfirm = (data: any) => {
    const items = Array.isArray(data) ? data : [data];
    triggerVisibleMultipleGroupIds.value = items.map((item: Project) => Number(item.id));
    addEventLog(`isTriggerVisible 多选项目组：选择了 ${items.length} 项`, 'success');
  };

  // 测试 modelValueList 反选功能
  const modelValueListTestVisible = ref<boolean>(false);
  const testModelValueList = ref<number[]>([100196]);
  const preSelectedProjectIds = ref<number[]>([100196]);

  const handleModelValueListTestConfirm = (data: any) => {
    const items = Array.isArray(data) ? data : [data];
    addEventLog(`modelValueList 测试确认：选择了 ${items.length} 项，IDs: ${items.map((i: any) => i.id).join(', ')}`, 'success');
  };

  // 新增的选择器相关数据
  const currentSelectorType = ref<'project' | 'projectGroup' | 'organization'>('project');
  const currentSelectMode = ref<'single' | 'multiple'>('single');

  // 单选项目
  const selectedSingleProjectId = ref<string>('');
  const selectedSingleProject = computed<Project | undefined>(() => {
    return projectList.find(project => project.id === selectedSingleProjectId.value);
  });
  const selectedProjectIds = ref([1, 2]);

  // 多选项目
  const selectedMultipleProjectIds = ref<string[]>([]);
  const selectedMultipleProjects = computed<Project[]>(() => {
    return projectList.filter(project => selectedMultipleProjectIds.value.includes(project.id));
  });

  // 单选项目组
  const selectedSingleProjectGroupId = ref<string>('');
  const selectedSingleProjectGroup = computed<Project | undefined>(() => {
    return projectList.find(project => project.id === selectedSingleProjectGroupId.value);
  });

  // 多选项目组
  const selectedMultipleProjectGroupIds = ref<string[]>([]);
  const selectedMultipleProjectGroups = computed<Project[]>(() => {
    return projectList.filter(project => selectedMultipleProjectGroupIds.value.includes(project.id));
  });

  // 多选组织架构
  const selectedOrganizationIds = ref<string[]>([]);
  const selectedOrganizations = computed<Project[]>(() => {
    return projectList.filter(project => selectedOrganizationIds.value.includes(project.id));
  });

  // 模拟项目组数据
  const projectList = reactive<Project[]>([
    { id: '1', name: '电商平台项目' },
    { id: '2', name: '移动端应用开发' },
    { id: '3', name: '数据分析系统' },
    { id: '4', name: '客户关系管理系统' },
    { id: '5', name: '供应链管理平台' },
    { id: '6', name: '人力资源管理系统' },
    { id: '7', name: '财务管理系统' },
    { id: '8', name: '办公自动化系统' },
  ]);

  // 计算属性
  // const selectedProject = computed<Project | undefined>(() => {
  //   return projectList.find(project => project.id === selectedProjectId.value);
  // });

  // const selectedProjectAdvanced = computed<Project | undefined>(() => {
  //   return projectList.find(project => project.id === selectedProjectAdvancedId.value);
  // });

  // 组件属性说明数据
  const propsData = [
    {
      name: 'visible',
      type: 'Boolean',
      required: true,
      default: 'false',
      description: '控制弹窗显示状态',
    },
    {
      name: 'projectList',
      type: 'Array',
      required: true,
      default: '[]',
      description: '项目组列表数据',
    },
    {
      name: 'modelValue',
      type: 'String',
      required: false,
      default: "''",
      description: '当前选中的项目ID（支持v-model）',
    },
    {
      name: 'valueField',
      type: "'id' | 'businessId'",
      required: false,
      default: 'undefined',
      description:
        '指定 v-model 绑定的字段。未传时按 selectorType 推导默认：projectGroup → id；project / organization → businessId。显式传值时覆盖默认',
    },
    {
      name: 'organizationId',
      type: 'Number',
      required: false,
      default: 'undefined',
      description:
        '传入时选择器直接以该集团为根展示其下项目组（/organization/v2/getListByParentId），不传时默认展示全部集团',
    },
    {
      name: 'onlyGroup',
      type: 'Boolean',
      required: false,
      default: 'false',
      description:
        '只可选集团。为 true 时仅展示全部集团列表，集团节点不可下钻，只能勾选集团本身（与 organizationId / projectId 互斥，优先生效）',
    },
    {
      name: 'projectId',
      type: 'Number',
      required: false,
      default: 'undefined',
      description:
        '传入项目业务 ID 时，以该项目为根展示其下级商户列表，可直接勾选商户（优先级高于 organizationId）',
    },
    {
      name: 'includeChildren',
      type: 'Boolean',
      required: false,
      default: 'false',
      description:
        '「选择的父节点包含其子节点」开关值，支持 v-model:includeChildren 双向绑定；确认时作为 confirm 第二个参数回传',
    },
    {
      name: 'showIncludeChildren',
      type: 'Boolean',
      required: false,
      default: 'true',
      description:
        '是否在弹窗底部左侧显示「选择的父节点包含其子节点」复选框（仅多选模式下显示，单选模式自动隐藏）',
    },
  ];

  // 组件事件说明数据
  const eventsData = [
    {
      name: 'update:visible',
      params: 'visible: Boolean',
      description: '更新弹窗显示状态',
    },
    {
      name: 'update:modelValue',
      params: 'value: String',
      description: '更新选中项目ID',
    },
    {
      name: 'update:includeChildren',
      params: 'includeChildren: Boolean',
      description: '底部「父节点包含子节点」开关变化时触发，可配合 v-model:includeChildren 使用',
    },
    {
      name: 'confirm',
      params: 'selected: Project | Project[], extra: { includeChildren: Boolean }',
      description:
        '用户确认选择时触发。第一个参数为选中项（单选为对象、多选为数组），第二个参数携带 includeChildren，需随选中节点一起提交服务端',
    },
    {
      name: 'cancel',
      params: '无',
      description: '用户取消选择时触发',
    },
  ];

  // 方法定义
  /**
   * 显示单选项目选择器
   */
  const showSingleProjectSelector = () => {
    currentSelectorType.value = 'project';
    currentSelectMode.value = 'single';
    selectorVisible.value = true;
    addEventLog('打开单选项目选择器', 'primary');
  };

  /**
   * 显示多选项目选择器
   */
  const showMultipleProjectSelector = () => {
    currentSelectorType.value = 'project';
    currentSelectMode.value = 'multiple';
    selectorVisible.value = true;
    addEventLog('打开多选项目选择器', 'primary');
  };

  /**
   * 清空多选项目选择
   */
  const clearMultipleProjectSelection = () => {
    selectedMultipleProjectIds.value = [];
    addEventLog('清空了多选项目选择', 'warning');
  };

  /**
   * 移除多选项目
   */
  const removeMultipleProject = (projectId: string) => {
    const index = selectedMultipleProjectIds.value.indexOf(projectId);
    if (index > -1) {
      selectedMultipleProjectIds.value.splice(index, 1);
      const project = projectList.find(p => p.id === projectId);
      addEventLog(`移除了项目 "${project?.name}"`, 'warning');
    }
  };

  /**
   * 显示单选项目组选择器
   */
  const showSingleProjectGroupSelector = () => {
    currentSelectorType.value = 'projectGroup';
    currentSelectMode.value = 'single';
    selectorVisible.value = true;
    addEventLog('打开单选项目组选择器', 'primary');
  };

  /**
   * 显示多选项目组选择器
   */
  const showMultipleProjectGroupSelector = () => {
    currentSelectorType.value = 'projectGroup';
    currentSelectMode.value = 'multiple';
    selectorVisible.value = true;
    addEventLog('打开多选项目组选择器', 'primary');
  };

  /**
   * 清空多选项目组选择
   */
  const clearMultipleProjectGroupSelection = () => {
    selectedMultipleProjectGroupIds.value = [];
    addEventLog('清空了多选项目组选择', 'warning');
  };

  /**
   * 移除多选项目组
   */
  const removeMultipleProjectGroup = (projectGroupId: string) => {
    const index = selectedMultipleProjectGroupIds.value.indexOf(projectGroupId);
    if (index > -1) {
      selectedMultipleProjectGroupIds.value.splice(index, 1);
      const projectGroup = projectList.find(p => p.id === projectGroupId);
      addEventLog(`移除了项目组 "${projectGroup?.name}"`, 'warning');
    }
  };

  /**
   * 显示组织架构选择器
   */
  const showOrganizationSelector = () => {
    currentSelectorType.value = 'organization';
    currentSelectMode.value = 'multiple'; // 组织架构强制多选
    selectorVisible.value = true;
    addEventLog('打开组织架构选择器', 'primary');
  };

  /**
   * 清空组织架构选择
   */
  const clearOrganizationSelection = () => {
    selectedOrganizationIds.value = [];
    addEventLog('清空了组织架构选择', 'warning');
  };

  /**
   * 移除组织架构
   */
  const removeOrganization = (organizationId: string) => {
    const index = selectedOrganizationIds.value.indexOf(organizationId);
    if (index > -1) {
      selectedOrganizationIds.value.splice(index, 1);
      const organization = projectList.find(p => p.id === organizationId);
      addEventLog(`移除了组织架构 "${organization?.name}"`, 'warning');
    }
  };

  /**
   * 显示基础选择器（兼容原有功能）
   */
  // const showBasicSelector = () => {
  //   selectorMode.value = 'basic';
  //   currentSelectorType.value = 'projectGroup';
  //   currentSelectMode.value = 'single';
  //   selectorVisible.value = true;
  //   addEventLog('打开基础选择器', 'primary');
  // };

  // /**
  //  * 显示高级选择器（兼容原有功能）
  //  */
  // const showAdvancedSelector = () => {
  //   selectorMode.value = 'advanced';
  //   currentSelectorType.value = 'projectGroup';
  //   currentSelectMode.value = 'single';
  //   selectorVisible.value = true;
  //   addEventLog('打开高级选择器', 'primary');
  // };

  /**
   * 处理可见性变化
   */
  const handleVisibleChange = (visible: boolean) => {
    selectorVisible.value = visible;
    if (!visible) {
      addEventLog('选择器已关闭', 'info');
    }
  };

  /**
   * 处理项目确认（统一处理所有选择器类型）
   */
  const handleProjectConfirm = (selectedData: Project | Project[]) => {
    const isArray = Array.isArray(selectedData);
    const items = isArray ? selectedData : [selectedData];
    console.log('items', selectedData)

    if (currentSelectorType.value === 'project' && currentSelectMode.value === 'single') {
      selectedSingleProjectId.value = items[0].id;
      addEventLog(`单选项目：选择了 "${items[0].name}"`, 'success');
    } else if (currentSelectorType.value === 'project' && currentSelectMode.value === 'multiple') {
      selectedMultipleProjectIds.value = items.map(item => item.id);
      addEventLog(`多选项目：选择了 ${items.length} 个项目`, 'success');
    } else if (currentSelectorType.value === 'projectGroup' && currentSelectMode.value === 'single') {
      selectedSingleProjectGroupId.value = items[0].id;
      addEventLog(`单选项目组：选择了 "${items[0].name}"`, 'success');
    } else if (currentSelectorType.value === 'projectGroup' && currentSelectMode.value === 'multiple') {
      selectedMultipleProjectGroupIds.value = items.map(item => item.id);
      addEventLog(`多选项目组：选择了 ${items.length} 个项目组`, 'success');
    } else if (currentSelectorType.value === 'organization') {
      selectedOrganizationIds.value = items.map(item => item.id);
      addEventLog(`组织架构：选择了 ${items.length} 个组织架构`, 'success');
    }

    // 兼容原有功能
    if (selectorMode.value === 'basic') {
      // selectedProjectId.value = items[0].id;
      addEventLog(`基础模式：选择了项目 "${items[0].name}"`, 'success');
    } else if (selectorMode.value === 'advanced') {
      selectedProjectAdvancedId.value = items[0].id;
      selectionTime.value = new Date().toLocaleString();
      addEventLog(`高级模式：确认了项目 "${items[0].name}"`, 'success');
    }
  };

  /**
   * 处理项目取消
   */

  /**
   * 清空选择（兼容原有功能）
   */
  // const clearSelection = () => {
  //   selectedProjectAdvancedId.value = '';
  //   selectionTime.value = '';
  //   addEventLog('清空了高级模式的选择', 'warning');
  // };

  /**
   * 清空日志
   */
  const clearLogs = () => {
    eventLogs.value = [];
    addEventLog('清空了事件日志', 'danger');
  };

  /**
   * 添加事件日志
   */
  const addEventLog = (message: string, type: EventLog['type'] = 'info') => {
    eventLogs.value.unshift({
      timestamp: new Date().toLocaleTimeString(),
      message,
      type,
    });
  };
</script>

<style scoped lang="scss">
  .organization-container {
    padding: 24px 32px 48px;
    max-width: 1200px;
    margin: 0 auto;
    background: #f7f8fa;
    min-height: 100vh;
  }

  .page-header {
    padding-bottom: 20px;
    margin-bottom: 24px;
    border-bottom: 1px solid #ebeef5;
    text-align: left;

    .page-title {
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

    .page-description {
      font-size: 13px;
      color: #8c8c8c;
      margin: 0;
      padding-left: 12px;
    }
  }

  .code-section {
    display: flex;
    flex-direction: column;
    gap: 16px;
    margin-bottom: 40px;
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

  .page-title {
    font-size: 22px;
    font-weight: 600;
    margin: 0 0 8px;
    color: #1f1f1f;
  }

  .page-description {
    font-size: 13px;
    color: #8c8c8c;
    margin: 0;
  }

  .page-content {
    display: flex;
    flex-direction: column;
    gap: 30px;
  }

  .demo-section {
    background: #ffffff;
    border: 1px solid #ebeef5;
    border-radius: 10px;
    box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05), 0 4px 12px rgba(0, 0, 0, 0.03);
    overflow: hidden;
    transition: box-shadow 0.2s, border-color 0.2s;

    &:hover {
      box-shadow: 0 2px 6px rgba(0, 0, 0, 0.06), 0 8px 24px rgba(0, 0, 0, 0.05);
      border-color: #d9e2ec;
    }
  }

  .section-title {
    font-size: 16px;
    font-weight: 600;
    color: #1f1f1f;
    padding: 16px 24px;
    margin: 0;
    background: linear-gradient(180deg, #f5f7fa 0%, #f0f4f8 100%);
    border-bottom: 1px solid #f0f2f5;
    position: relative;
    padding-left: 28px;

    &::before {
      content: '';
      position: absolute;
      left: 16px;
      top: 50%;
      transform: translateY(-50%);
      width: 3px;
      height: 16px;
      background: #409eff;
      border-radius: 1.5px;
    }
  }

  .demo-card {
    padding: 24px;
  }

  .demo-controls {
    display: flex;
    align-items: center;
    gap: 16px;
    margin-bottom: 20px;
  }

  .selected-result {
    display: flex;
    align-items: center;
  }

  .project-info {
    margin-top: 20px;
  }

  .empty-state {
    text-align: center;
    padding: 40px 0;
  }

  .log-controls {
    margin-bottom: 20px;
  }

  .event-logs {
    max-height: 300px;
    overflow-y: auto;
  }

  .no-logs {
    text-align: center;
    padding: 20px 0;
  }

  // 插槽示例 - 单选模式样式
  .slot-single-trigger {
    .slot-single-item {
      display: flex;
      align-items: center;
      padding: 8px 12px;
      border: 1px solid #dcdfe6;
      border-radius: 4px;
      gap: 8px;

      .slot-item-icon {
        width: 18px;
        height: 18px;
      }

      .slot-item-name {
        flex: 1;
        font-size: 14px;
        color: #303133;
      }

      .slot-item-remove {
        cursor: pointer;
        color: #909399;
        font-size: 14px;
        &:hover {
          color: #f56c6c;
        }
      }

      .slot-item-arrow {
        cursor: pointer;
        color: #909399;
        font-size: 14px;
        &:hover {
          color: #409eff;
        }
      }
    }
  }

  // 插槽示例 - 多选模式样式
  .slot-multiple-trigger {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    gap: 8px;

    .slot-tag-item {
      display: inline-flex;
      align-items: center;
      padding: 4px 8px;
      background: #f0f9ff;
      border: 1px solid #d9ecff;
      border-radius: 4px;
      gap: 4px;

      .slot-tag-icon {
        width: 16px;
        height: 16px;
      }

      .slot-tag-name {
        font-size: 13px;
        color: #303133;
      }

      .slot-tag-remove {
        cursor: pointer;
        color: #909399;
        font-size: 12px;
        &:hover {
          color: #f56c6c;
        }
      }
    }
  }

  // 响应式设计
  @media (max-width: 768px) {
    .organization-container {
      padding: 16px;
    }

    .page-title {
      font-size: 20px;
    }

    .demo-controls {
      flex-direction: column;
      align-items: flex-start;
    }

    .section-title {
      font-size: 18px;
      padding: 16px 20px;
    }

    .demo-card {
      padding: 20px;
    }
  }
</style>
