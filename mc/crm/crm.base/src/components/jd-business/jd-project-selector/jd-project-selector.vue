<template>
  <!-- 项目选择器组件 开始 -->
  
  <!-- trigger 插槽：用于展示已选项目摘要，支持用户自定义 -->
  <slot
    name="trigger"
    :selectedItems="confirmedItems"
    :selectMode="effectiveSelectMode"
    :open="openDialog"
    :remove="handleTriggerRemove"
    :moveUp="handleMoveUp"
    :moveDown="handleMoveDown"
  >
    <!-- 默认内容：单选模式 -->
    <div
      v-if="isTriggerVisible && isSingleSelectMode"
      class="trigger-single"
      :style="triggerWidth !== undefined ? { width: typeof triggerWidth === 'number' ? triggerWidth + 'px' : triggerWidth } : {}"
      @click="openDialog"
    >
      <div class="trigger-single-item" v-if="confirmedItems.length > 0">
        <!-- <img
          :src="confirmedItems[0].type == 2 ? 'https://i1.mallcoo.cn/sp_mall/8d6eyd8f-d6f4-4ff0-9989-5cdaa528dfed.png' : 'https://i1.mallcoo.cn/sp_mall/8966y800-2282-497e-8d1a-bdf1ba8190d9.png'"
          class="trigger-item-icon"
        /> -->
        <span class="trigger-item-name">{{ confirmedItems[0].name }}</span>
        <el-icon class="trigger-item-close" @click.stop="handleTriggerRemove(confirmedItems[0][resolvedValueField])"><CircleClose /></el-icon>
        <el-icon class="trigger-item-arrow" @click.stop="handleMoveUp()"><arrow-up /></el-icon>
        <el-icon class="trigger-item-arrow" @click.stop="handleMoveDown()"><arrow-down /></el-icon>
      </div>
      <span v-else class="trigger-placeholder">{{ triggerPlaceholder }}</span>
    </div>

    <!-- 默认内容：多选模式 -->
    <div
      v-else-if="isTriggerVisible && !isSingleSelectMode"
      class="trigger-multiple"
      :style="triggerWidth !== undefined ? { width: typeof triggerWidth === 'number' ? triggerWidth + 'px' : triggerWidth } : {}"
      @click="openDialog"
    >
      <div class="trigger-multiple-inner" v-if="confirmedItems.length > 0">
        <!-- 已开启「包含子节点」时的状态提示（暂时隐藏）
        <div class="trigger-include-tip" v-if="isIncludeChildrenTipVisible">
          <el-icon class="trigger-include-tip-icon"><info-filled /></el-icon>
          <span class="trigger-include-tip-text">当前已开启：包含子节点</span>
        </div>
        -->
        <span
          v-for="item in confirmedItems"
          :key="item.id"
          class="trigger-tag"
        >
          <span class="trigger-tag-name">{{ item.name }}</span>
          <el-icon class="trigger-tag-close" @click.stop="handleTriggerRemove(item[resolvedValueField])"><CircleClose /></el-icon>
        </span>
      </div>
      <span v-else class="trigger-placeholder">{{ triggerPlaceholder }}</span>
    </div>
  </slot>

  <el-dialog
    v-model="isVisible"
    :title="dialogTitle"
    :width="700"
    :before-close="handleClose"
    :lock-scroll="false"
    destroy-on-close
  >
    <div class="project-selector-container">
      <!-- 左侧项目列表区域 -->
      <div class="project-list-panel">
        <div class="project-list-header">
          <h3 class="panel-title">{{ panelTitle }}</h3>
          <el-input
            v-model="searchKeyword"
            :placeholder="searchPlaceholder"
            class="search-input"
            :prefix-icon="Search"
            size="large"
          />
        </div>
        
        <template v-if="selectorType === 'projectGroup'">
          <!-- 使用池选择器组件 -->
          <PoolSelector
            ref="poolSelectorRef"
            :project-list="filteredProjects"
            v-model="selectedProjectId"
            v-model:modelValueList="selectedProjectIds"
            :select-mode="effectiveSelectMode"
            :force-multiple="selectedType === 'organization' && !isSingleSelectMode"
            :value-field="resolvedValueField"
            @change="handlePoolSelectorChange"
          />
        </template>
        <CommonSelector
          v-else
          ref="commonSelectorRef"
          :project-list="filteredProjects"
          v-model="selectedProjectId"
          v-model:modelValueList="selectedProjectIds"
          :keyword="searchKeyword"
          :select-mode="effectiveSelectMode"
          :selectorType="selectedType"
          :queryProject="queryProject"
          :force-multiple="selectedType === 'organization' && !isSingleSelectMode"
          :value-field="resolvedValueField"
          :organizationId="effectiveOrganizationId"
          :only-group="onlyGroup"
          :project-id="projectId"
          @change="handleCommonSelectorChange"
        />
      </div>
      
      <!-- 中间箭头图标 -->
      <div class="arrow-container">
        <el-icon class="arrow-icon"><arrow-right /></el-icon>
      </div>
      
      <!-- 右侧已选项目区域 -->
      <div class="selected-projects-panel">
        <div class="selected-header">
          <span class="selected-label">
            已选：{{ selectedItemsText }}
          </span>
          <el-button
            size="small"
            link
            class="clear-btn"
            @click="handleClearSelection"
            :disabled="!hasSelection"
          >
            清空
          </el-button>
        </div>
        
        <div class="selected-info" v-if="hasSelection">
          <div
            v-for="item in selectedItems"
            :key="`${item[resolvedValueField]}_${item.id}`"
            class="selected-item"
          >
            <!-- <el-icon class="project-icon"><folder /></el-icon> -->
            <div class="selected-item-content">
              <img :src="item.type == 2 ? 'https://i1.mallcoo.cn/sp_mall/8d6eyd8f-d6f4-4ff0-9989-5cdaa528dfed.png' : 'https://i1.mallcoo.cn/sp_mall/8966y800-2282-497e-8d1a-bdf1ba8190d9.png'" alt="">
              <span class="selected-project-name">{{ item.name }}</span>
              <CircleClose class="remove-btn" @click="handleRemoveItem(item[resolvedValueField])" />
            </div>

            <span class="selected-organization-str" v-if="item.organizationStr">{{ item.organizationStr }}</span>
          </div>
        </div>
        
        <div class="selection-tip" v-else>
          <div class="tip-content">{{ selectionTip }}</div>
        </div>
      </div>
    </div>
    
    <template #footer>
      <div class="dialog-footer">
        <!-- 左侧：是否包含子节点（暂时隐藏）
        <div class="footer-left">
          <template v-if="isIncludeChildrenVisible">
            <el-checkbox v-model="includeChildrenValue">选择的父节点包含其子节点</el-checkbox>
            <el-tooltip
              effect="light"
              placement="top"
              popper-class="include-children-tooltip"
              :content="INCLUDE_CHILDREN_TIP"
            >
              <el-icon class="footer-tip-icon"><info-filled /></el-icon>
            </el-tooltip>
          </template>
        </div>
        -->
        <!-- 右侧：操作按钮 -->
        <div class="footer-right">
          <el-button @click="handleCancel">取消</el-button>
          <el-button
            type="primary"
            @click="handleConfirm"
            :disabled="!hasSelection"
          >
            确定
          </el-button>
        </div>
      </div>
    </template>
  </el-dialog>
  <!-- 项目选择器组件 结束 -->
</template>

<script lang="ts" setup>
import { ref, computed, watch, nextTick, onMounted } from 'vue';
// InfoFilled 随「包含子节点」UI 暂时停用；恢复该 UI 时请一并恢复此导入
import { ArrowRight, ArrowUp, ArrowDown, CircleClose, Search } from '@element-plus/icons-vue';
import crmOrganizationApi, { requestGetNamesByIds } from '@/api/crm/index';
import PoolSelector from './pool-selector.vue';
import CommonSelector from './common-selector.vue';

// 项目数据类型定义
interface Project {
  id: number;
  name: string;
  type: 1 | 2 | 3;
  organizationStr?: string;
  businessId: number;
}

// 选择器类型
export type SelectorType = 'project' | 'projectGroup' | 'organization';

// 定义组件属性
const props = defineProps({
  // 是否显示弹窗
  visible: {
    type: Boolean,
    required: true,
    default: false
  },
  // 初始选中的项目ID（单选模式）
  modelValue: {
    type: Number,
    default: 0
  },
  // 初始选中的项目ID列表（多选模式）
  modelValueList: {
    type: Array as () => number[],
    default: () => []
  },
  // 选择器类型
  selectorType: {
    type: String as () => SelectorType,
    default: 'projectGroup'
  },
  // 是否显示类型选择器
  showTypeSelector: {
    type: Boolean,
    default: true
  },
  // 选择模式：single 单选，multiple 多选
  // 不传时按 selectorType 推导默认值：organization 默认 multiple，其余默认 single
  selectMode: {
    type: String as () => 'single' | 'multiple' | undefined,
    default: undefined
  },
  // 组织ID：传入时选择器直接以该集团为根展示其下项目组；不传时尝试取路径中的 groupId 参数，仍无则默认展示全部集团
  organizationId: {
    type: Number as () => number | undefined,
    default: undefined
  },
  queryProject: {
    type: Boolean,
    default: false
  },
  // 选择、确认和回显使用同一字段，默认 id
  valueField: {
    type: String as () => 'id' | 'businessId',
    default: undefined
  },
  // 未选中时的占位文本，使用者可自定义
  placeholder: {
    type: String,
    default: ''
  },
  // 是否显示 trigger 插槽默认内容
  showTrigger: {
    type: Boolean,
    default: false
  },
  // trigger 区域宽度，支持数字（px）或字符串（如 '200px'、'50%'）
  triggerWidth: {
    type: [Number, String],
    default: undefined
  },
  // 只可选集团：传入 true 时仅展示集团列表，且只能勾选集团本身，不可下钻到组织/项目
  onlyGroup: {
    type: Boolean,
    default: false
  },
  // 项目ID：传入时选择器直接以该项目为根展示其下商户
  projectId: {
    type: Number as () => number | undefined,
    default: undefined
  },
  // 「选择的父节点包含其子节点」初始值，支持 v-model:includeChildren
  includeChildren: {
    type: Boolean,
    default: false
  },
  // 是否展示「选择的父节点包含其子节点」开关（仅多选模式生效）
  showIncludeChildren: {
    type: Boolean,
    default: true
  }
});

// 定义组件事件
const emit = defineEmits([
  'update:visible',
  'update:modelValue',
  'update:modelValueList',
  'update:includeChildren',
  'confirm',
  'cancel'
]);

// 响应式数据
const isVisible = ref<boolean>(props.visible);
const searchKeyword = ref<string>('');
const selectedType = ref<SelectorType>(props.selectorType);
const selectedProjectId = ref<number>(props.modelValue);
const selectedProjectIds = ref<number[]>(props.modelValueList.map(Number));
const projectGroupList = ref<Project[]>([]);
const poolSelectorRef = ref<any>(null);
const commonSelectorRef = ref<any>(null);

// 已确认的项目列表（用于插槽展示）
const confirmedItems = ref<Project[]>([]);

// 标记是否正在走"确认后关闭"流程，避免关闭时反向清空 confirmedItems
const isClosingAfterConfirm = ref<boolean>(false);

// 「选择的父节点包含其子节点」开关当前值
const includeChildrenValue = ref<boolean>(props.includeChildren);

// 「选择的父节点包含其子节点」说明文案（随该 UI 暂时停用；恢复时一并取消注释）
// const INCLUDE_CHILDREN_TIP =
//   '开关开启后，已选组织节点均会包含其下级所有的组织节点；开关关闭后，已选节点仅为本级组织节点。本开关作用的组织节点为已选列表中的全部节点。';

// 同步外部传入的 includeChildren
watch(
  () => props.includeChildren,
  (newVal) => {
    includeChildrenValue.value = newVal;
  }
);

// 内部变更时同步给外部（支持 v-model:includeChildren）
watch(
  () => includeChildrenValue.value,
  (newVal) => {
    emit('update:includeChildren', newVal);
  }
);

// 组织ID取值优先级：组件传入的 organizationId > 路径中的 groupId 参数 > 默认全部集团
const effectiveOrganizationId = computed<number | undefined>(() => {
  // 只可选集团：需要展示全部集团列表，不能固定到某个集团
  // 指定项目：以项目为根加载其下商户，集团根无效
  if (props.onlyGroup || props.projectId) return undefined;
  if (props.organizationId) return props.organizationId;
  const groupId = new URLSearchParams(window.location.search).get('groupId');
  const id = groupId ? Number(groupId) : NaN;
  return Number.isFinite(id) && id > 0 ? id : undefined;
});

// 计算属性：placeholder 文本
const triggerPlaceholder = computed<string>(() => {
  if (props.placeholder) return props.placeholder;
  const typeMap = {
    project: '请选择项目',
    projectGroup: '请选择项目组',
    organization: '请选择组织架构'
  };
  return typeMap[selectedType.value] || '请选择';
});

// 计算属性：是否显示 trigger 默认内容
const isTriggerVisible = computed<boolean>(() => {
  return props.showTrigger;
});

// 监听visible属性变化
watch(
  () => props.visible,
  (newVal) => {
    isVisible.value = newVal;
    if ( newVal ) {
      if ( isSingleSelectMode.value ) {
        selectedProjectId.value = props.modelValue;
      } else {
        selectedProjectIds.value = props.modelValueList.map(Number);
      }
      // visible 为 true 时才获取列表并同步 confirmedItems

      // 根据类型获取列表数据
      if (props.selectorType === 'projectGroup') {
        getProjectPoolList();
      } else if ((props.modelValueList && props.modelValueList.length > 0) || props.modelValue) {
        getProjectListByIds();
      } else {
        // 没有预设值时，也获取空列表以便显示
        getProjectListByIds();
      }

      // 编辑场景回显：仅依赖外部传入的 modelValue / modelValueList，
      // 通过 getNamesByIds 拉取 id → name 映射，避免依赖 tree 路径接口。
      fetchConfirmedItemsByNames();

      nextTick(() => {
        syncConfirmedItems();
      });
    }
  }
);

/**
 * 同步 confirmedItems，根据选中的 ID 从列表中匹配项目
 * 说明：仅在数据源可用时同步，避免 destroy-on-close 期间
 * commonSelectorRef 失效导致 confirmedItems 被清空。
 */
function syncConfirmedItems() {
  // 关闭流程中（confirm 后关闭、外部关闭）不允许同步 confirmedItems，
  // 避免弹窗销毁时反向清空 trigger。
  if (isClosingAfterConfirm.value || !isVisible.value) {
    return;
  }
  // 复用右侧已选数据：保留名称接口的回显，待对应树节点加载后再补全。
  confirmedItems.value = [...selectedItems.value];
}

// 监听类型变化
watch(
  () => props.selectorType,
  (newVal) => {
    selectedType.value = newVal;
  }
);

// 监听 modelValueList 外部变化，用于反选功能
watch(
  () => props.modelValueList,
  (newVal) => {
    selectedProjectIds.value = newVal.map(Number);
    // 编辑场景：外部改变已选列表时，也重新拉取名称用于回显
    fetchConfirmedItemsByNames();
  },
  { deep: true }
);

// 监听 modelValue 外部变化（单选）
watch(
  () => props.modelValue,
  (newVal) => {
    selectedProjectId.value = newVal;
    // 编辑场景：外部改变已选项时，也重新拉取名称用于回显
    fetchConfirmedItemsByNames();
  }
);

onMounted(() => {
  // 组件挂载时，如果外部已经传入 modelValue / modelValueList，
  // 立即拉取 id → name 映射用于 trigger 回显。
  fetchConfirmedItemsByNames();
});

// 监听项目列表数据变化，同步 confirmedItems
watch(
  projectGroupList,
  () => {
    syncConfirmedItems();
  },
  { deep: true }
);

// 监听 commonSelector 的 organizationList 变化
watch(
  () => commonSelectorRef.value?.organizationList,
  () => {
    syncConfirmedItems();
  },
  { deep: true }
);

// 监听单选选中项目变化

// 监听多选选中项目变化

// 计算属性：对话框标题
const dialogTitle = computed<string>(() => {
  if (props.onlyGroup) return '选择集团';
  if (props.projectId) return '选择商户';
  const typeMap = {
    project: '选择项目',
    projectGroup: '选择项目组',
    organization: '选择组织架构'
  };
  return typeMap[selectedType.value];
});

// 计算属性：面板标题
const panelTitle = computed<string>(() => {
  if (props.onlyGroup) return '集团列表';
  if (props.projectId) return '商户列表';
  const typeMap = {
    project: '项目列表',
    projectGroup: '项目组列表',
    organization: '组织架构列表'
  };
  return typeMap[selectedType.value];
});

// 计算属性：搜索框占位符
const searchPlaceholder = computed<string>(() => {
  if (props.onlyGroup) return '集团名称搜索';
  if (props.projectId) return '商户名称搜索';
  const typeMap = {
    project: '项目名称搜索',
    projectGroup: '项目组名称搜索',
    organization: '组织架构名称搜索'
  };
  return typeMap[selectedType.value];
});

// 计算属性：实际生效的选择模式
// 兼容历史用法：organization 类型未显式传 select-mode 时仍保持多选
const effectiveSelectMode = computed<'single' | 'multiple'>(() => {
  if (props.selectMode) return props.selectMode;
  return selectedType.value === 'organization' ? 'multiple' : 'single';
});

// 计算属性：是否为单选模式
const isSingleSelectMode = computed<boolean>(() => {
  return effectiveSelectMode.value === 'single';
});

// 计算属性：实际使用的绑定值字段
// 显式传 valueField 时以显式值为准，否则使用 id
const resolvedValueField = computed<'id' | 'businessId'>(() => {
  if (props.valueField) return props.valueField;
  return 'id';
});

// 计算属性：是否展示「选择的父节点包含其子节点」开关（仅多选模式生效）（随该 UI 暂时停用；恢复时一并取消注释）
// const isIncludeChildrenVisible = computed<boolean>(() => {
//   return props.showIncludeChildren && !isSingleSelectMode.value;
// });

// 计算属性：触发器区域是否展示「已开启包含子节点」提示（随该 UI 暂时停用；恢复时一并取消注释）
// const isIncludeChildrenTipVisible = computed<boolean>(() => {
//   return isIncludeChildrenVisible.value && includeChildrenValue.value;
// });

// 计算属性：是否允许选中任意层级节点
// onlyGroup 场景下可选节点为集团（type === 1）；projectId 场景下可选节点为商户，
// 两种场景都不应再按 type === 3（项目）过滤已选项
const isAnyNodeSelectable = computed<boolean>(() => {
  // 组织架构选择器允许选择集团和项目，项目组仅支持下钻
  return props.onlyGroup || !!props.projectId || selectedType.value === 'organization';
});

const isNodeSelectable = (item: Project): boolean =>
  selectedType.value === 'projectGroup' ||
  (item.type !== 2 && (isAnyNodeSelectable.value || item.type === 3));

// 计算属性：过滤后的项目列表
const filteredProjects = computed<Project[]>(() => {
  // 根据选择类型确定要过滤的项目列表
  const sourceList = selectedType.value === 'projectGroup' ? projectGroupList.value : [];
  
  if (!searchKeyword.value.trim()) {
    return sourceList;
  }
  
  const keyword = searchKeyword.value.toLowerCase();
  return sourceList.filter(project =>
    project.name.toLowerCase().includes(keyword)
  );
});

// 计算属性：当前选中的项目（单选）
const selectedProject = computed<Project | undefined>(() => {
  let sourceList = selectedType.value === 'projectGroup' ? projectGroupList.value : [];
  
  if ( ['project', 'organization'].includes(selectedType.value)) {
    // console.log('_', commonSelectorRef.value.organizationList);
    sourceList = commonSelectorRef?.value?.organizationList
  }
  const field = resolvedValueField.value;
  const loaded = sourceList?.find(project => Number(project[field]) === Number(selectedProjectId.value));
  // 已加载的节点类型优先，防止无效节点通过回显兜底被选中。
  if (loaded) return isNodeSelectable(loaded) ? loaded : undefined;
  return confirmedItems.value.find(project =>
    isNodeSelectable(project) && Number(project[field]) === Number(selectedProjectId.value)
  );
});

// 计算属性：当前选中的项目列表（多选）
// 修复：
//  1) 弹窗打开即应展示"已选"——以 confirmedItems 作为主数据源（已含
//     fetchConfirmedItemsByNames 的回显，包含 projectGroup / 单选场景）。
//  2) 若 cumulativeList（已加载的树）中存在与 confirmedItems businessId 一致的
//     更完整对象（含 organizationStr 等），用它替换以保留更多上下文。
//  3) 兜底：累计列表中存在 selectedProjectIds 的项也要展示（确保手动勾选后
//     右侧立即可见，且左侧复选框 v-model 状态联动正确）。
const selectedItems = computed<Project[]>(() => {
  if (isSingleSelectMode.value) {
    return selectedProject.value ? [selectedProject.value] : [];
  }
  if (selectedType.value === 'projectGroup') {
    return projectGroupList.value.filter(project =>
      selectedProjectIds.value.map(String).includes(String(project[resolvedValueField.value]))
    );
  }

  if (['project', 'organization'].includes(selectedType.value)) {
    const _commonSelectorRef = commonSelectorRef.value;
    const cumulativeList: any[] = _commonSelectorRef?.organizationList || [];
    const field = resolvedValueField.value;
    const targetIds = new Set<any>(selectedProjectIds.value.map(Number));

    // 1) 以 confirmedItems 为基础（保证弹窗打开即显示）
    const baseList: any[] = confirmedItems.value.filter(item =>
      isNodeSelectable(item) && targetIds.has(Number(item[field]))
    );

    // 2) 用 cumulativeList 中更完整的对象替换 baseList 中相同 businessId 的项
    const enrichedFromBase = baseList.map(item => {
      const same = cumulativeList.find(
        p => Number(p[field]) === Number(item[field])
      );
      return same || item;
    }).filter(isNodeSelectable);

    // 3) 补全累计列表里 selectedProjectIds 命中但不在 baseList 的项（手动勾选同步）
    const baseIds = new Set(enrichedFromBase.map(i => Number(i[field])));
    const extraFromCumulative = cumulativeList.filter(p => {
      const id = Number(p[field]);
      if (!targetIds.has(id) || baseIds.has(id)) return false;
      return isNodeSelectable(p);
    });

    return [...enrichedFromBase, ...extraFromCumulative];
  }

  return [];
});

// 计算属性：是否有选中项
const hasSelection = computed<boolean>(() => selectedItems.value.length > 0);

// 计算属性：选中项文本显示
const selectedItemsText = computed<string>(() => {
  if (!hasSelection.value) {
    return '无';
  }
  if (isSingleSelectMode.value) {
    return selectedProject.value?.name || '无';
  }
  return `已选择 ${selectedItems.value.length} 项`;
});

// 计算属性：选择提示
const selectionTip = computed<string>(() => {
  if (isSingleSelectMode.value) {
    return '最多只能选择 1 项';
  }
  if (selectedType.value === 'organization') {
    return '请选择组织架构（可多选）';
  }
  return '请选择项目（可多选）';
});

// 方法定义
/**
 * 处理弹窗关闭
 */
const handleClose = () => {
  searchKeyword.value = '';
  // 若是"确认后关闭"流程，已通过 confirmedItems 保留显示，
  // 这里不能再清空 selectedProjectIds/Id，否则 destroy-on-close 期间
  // syncConfirmedItems 会把 confirmedItems 重置为空，导致 trigger 显示被清空。
  if (!isClosingAfterConfirm.value) {
    selectedProjectId.value = 0;
    selectedProjectIds.value = [];
  }
  emit('update:visible', false);
  // 关闭流程结束（destroy-on-close 完成）后再复位标志
  setTimeout(() => {
    isClosingAfterConfirm.value = false;
  }, 100);
};

/**
 * 处理取消按钮点击
 */
const handleCancel = () => {
  emit('cancel');
  handleClose();
};

/**
 * 处理确定按钮点击
 */
const handleConfirm = () => {
  if (!hasSelection.value) {
    return;
  }

  // 第二个参数为附加信息，当前包含「选择的父节点包含其子节点」开关值，
  // 由调用方一并提交给服务端
  const extra = { includeChildren: includeChildrenValue.value };

  // 先标记关闭流程，再同步绑定值，防止父组件更新期间覆盖已确认数据。
  isClosingAfterConfirm.value = true;

  if (isSingleSelectMode.value) {
    const item = selectedItems.value[0];
    confirmedItems.value = [item];
    emit('update:modelValue', Number(item[resolvedValueField.value]));
    emit('confirm', item, extra);
  } else {
    const items = [...selectedItems.value];
    confirmedItems.value = items;
    emit('update:modelValueList', items.map(item => Number(item[resolvedValueField.value])));
    emit('confirm', items, extra);
  }

  handleClose();
};

/**
 * 清空选中项
 */
const handleClearSelection = () => {
  if (poolSelectorRef.value) {
    poolSelectorRef.value.clearSelection();
  }
  if (commonSelectorRef.value) {
    commonSelectorRef.value.clearSelection();
  }
};

/**
 * 移除单个选中项（多选模式）
 */
const handleRemoveItem = (projectId: number) => {
  if (poolSelectorRef.value) {
    poolSelectorRef.value.removeItem(projectId);
  }
  if (commonSelectorRef.value) {
    console.log('projectId', projectId);
    
    commonSelectorRef.value.removeItem(projectId);
  }
};

/**
 * 处理common-selector变化事件
 * 仅在固定根节点场景下需要补充路径：
 * 传入 organizationId（直接选集团下项目/项目组）或 projectId（直接选项目下商户）时，
 * 左侧列表不是从集团逐级下钻出来的，节点自身缺少完整相对路径，
 * 这里调用 getNamesByIds 获取节点路径，补全右侧已选列表展示的所属集团 / 项目组信息；
 * 组织架构模式下路径已由面包屑逐级拼接，无需查询
 */
const handleCommonSelectorChange = async () => {
  // 未指定固定根节点（组织架构模式）时无需查询
  if (!props.organizationId && !props.projectId) return;

  const selector = commonSelectorRef.value;
  if (!selector) return;

  const vf = resolvedValueField.value;
  const sourceList: any[] = selector.organizationList || [];

  // 当前选中的绑定值集合（单选取 modelValue，多选取 modelValueList）
  const selectedValues: number[] = isSingleSelectMode.value
    ? (selectedProjectId.value ? [Number(selectedProjectId.value)] : [])
    : selectedProjectIds.value.map(Number).filter(v => !isNaN(v));
  if (selectedValues.length === 0) return;

  // 找出缺少完整路径的选中节点（organizationStr 含「/」说明已含上级路径，避免重复查询）
  const needFetchValues = selectedValues.filter(val => {
    const item = sourceList.find(p => Number(p[vf]) === val);
    if (!item) return false;
    return !(item.organizationStr || '').includes('/');
  });
  if (needFetchValues.length === 0) return;

  try {
    const apiParams = vf === 'businessId'
      ? { businessIds: needFetchValues }
      : { ids: needFetchValues };
    const res: any = await requestGetNamesByIds(apiParams);
    const nameList: any[] = Array.isArray(res?.data) ? res.data : [];
    if (nameList.length === 0) return;

    // 回写路径到选择器累计数据源（替换数组引用以触发 computed / watch 更新）
    sourceList.forEach(item => {
      const target = nameList.find(n => Number(n[vf]) === Number(item[vf]));
      if (target?.organizationStr) {
        item.organizationStr = target.organizationStr;
      }
    });
    selector.organizationList = [...sourceList];

    // 同步更新 confirmedItems，保证多选模式下右侧已选与 trigger 展示一致
    confirmedItems.value = confirmedItems.value.map(item => {
      const target = nameList.find(n => Number(n[vf]) === Number(item[vf]));
      return target?.organizationStr
        ? { ...item, organizationStr: target.organizationStr }
        : item;
    });
  } catch (error) {
    console.error('获取选中节点相对路径失败:', error);
  }
};


/**
 * 编辑场景：根据外部传入的 modelValue / modelValueList 调用
 * /organization/v2/getNamesByIds 拉取 id → name 映射，
 * 用于在没有选中列表（destroy-on-close / 还没加载）时回显 trigger。
 */
let namesRequestVersion = 0;

async function fetchConfirmedItemsByNames() {
  const requestVersion = ++namesRequestVersion;
  console.log('a====');
  
  // 不依赖 props.visible：编辑场景下需要在 mounted 时就拉取名称用于 trigger 回显。

  const ids: number[] = [];
  if (isSingleSelectMode.value) {
    if (props.modelValue) ids.push(Number(props.modelValue));
  } else {
    props.modelValueList.forEach(id => {
      const num = Number(id);
      if (!isNaN(num)) ids.push(num);
    });
  }

  // 去重
  const uniqueIds = Array.from(new Set(ids));
  if (uniqueIds.length === 0) {
    confirmedItems.value = [];
    return;
  }

  try {
    const apiParams = resolvedValueField.value === 'businessId'
      ? { businessIds: uniqueIds }
      : { ids: uniqueIds };
    const res: any = await requestGetNamesByIds(apiParams);
    // 清空或切换选择后，旧请求不得恢复先前的回显。
    if (requestVersion !== namesRequestVersion) return;
    const list: any[] = Array.isArray(res?.data) ? res.data : [];
    if (list.length === 0) {
      return;
    }

    // 已选列表（CommonSelector 中的所有已加载数据源）
    const sourceList: any[] =
      selectedType.value === 'projectGroup'
        ? projectGroupList.value
        : (commonSelectorRef.value?.organizationList || []);

    // 名称接口可用于独立回显，不要求对应节点已加载到左侧。
    const vf = resolvedValueField.value;
    const matched = list
      .map(item => {
        const targetValue = Number(item[vf]);
        const existing = sourceList.find(p => Number(p[vf]) === targetValue);
        if (existing) return existing;
        // 数据源里没有，但接口能确认到 name -> 构造一个最小可用对象用于回显
        return {
          id: Number(item.id),
          businessId: Number(item.businessId),
          name: item.name,
          organizationStr: item.organizationStr || '',
          // 名称接口可能不返回 type；项目选择场景按预选项目回显，
          // 若接口或已加载节点明确提供类型，仍按真实类型过滤。
          type: item.type ?? (props.onlyGroup ? 1 : selectedType.value === 'project' ? 3 : 2)
        };
      })
      .filter(isNodeSelectable);

    if (isSingleSelectMode.value) {
      confirmedItems.value = matched[0] ? [matched[0]] : [];
    } else {
      // 多选：合并已有 confirmedItems 中仍在选择范围内的项 + 接口回显项
      const stillValid = confirmedItems.value.filter(item =>
        isNodeSelectable(item) && uniqueIds.map(Number).includes(Number(item[vf]))
      );
      const existIds = new Set(stillValid.map(i => Number(i[vf])));
      confirmedItems.value = [
        ...stillValid,
        ...matched.filter(m => !existIds.has(Number(m[vf])))
      ];
    }
  } catch (error) {
    console.error('根据 IDs 拉取项目/组织名称失败:', error);
  }
}

/**
 * 通过项目ID列表获取项目信息，并自动定位到首个预选项所在的组织层级
 * 修复点：
 *  1) 保留接口返回的业务字段（businessId 等），确保右侧已选可被 selectedItems 匹配
 *  2) 解析 path 字段，自动跳转面包屑到预选项所在组织层级
 */
async function getProjectListByIds() {
  try {
    const ids = isSingleSelectMode.value ? [props.modelValue] : (props.modelValueList || []);
    const res: any = await crmOrganizationApi.requestGetOrganizationPath({
      ids,
      type: props.selectorType === 'organization' ? 1 : 3  // 1表示获取组织架构路径 3 代码查项目
    });

    if ( res.data && Array.isArray(res.data) && res.data.length > 0 ) {
      const _commonSelectorRef = commonSelectorRef.value

      // 构造回显数据：完整保留接口字段，避免丢失 businessId 导致右侧已选匹配失败
      const _data = res.data.map((item: any) => ({
        ...item,
        id: item.id,
        name: item.name,
        type: item.type ?? (props.onlyGroup ? 1 : selectedType.value === 'project' ? 3 : 2),
        organizationStr: item.path
      }));

      if ( _commonSelectorRef ) {
        _commonSelectorRef.setAllOrganizationList(_data)

        // 编辑回显：尝试定位到首个预选项所在的组织层级
        // 1) 优先匹配业务ID等于当前传入 ids[0] 的项（避免 path 解析偏差时定位失败）
        // 2) 解析 path（"/" 分隔）补全面包屑
        const firstId = ids[0];
        const targetItem =
          _data.find((it: any) => Number(it[resolvedValueField.value]) === Number(firstId)) ||
          _data[0];

        const pathStr: string = targetItem?.path || '';
        const segs = pathStr.split('/').map(s => s.trim()).filter(Boolean);

        // segs 通常形如 ["全部集团", "天下客1", "某组织", "博大·摩登1930"]
        // 面包屑需展示到目标项的父层级（不含目标项本身）
        const breadcrumbList: { id: string | number, name: string }[] = [];
        if ( segs.length > 1 ) {
          for ( let i = 1; i < segs.length - 1; i++ ) {
            breadcrumbList.push({ id: `path_${i}`, name: segs[i] });
          }
        }

        // 把接口返回的 _data 写入 organizationList，让左侧列表立即可见预选项
        // （即使没有 path 也能展示；保留面包屑原状态或回退到"全部集团"）
        if ( breadcrumbList.length > 0 ) {
          _commonSelectorRef.setBreadcrumbAndList(breadcrumbList, '', _data)
        } else {
          // 无 path 时：保持面包屑不动，仅替换 organizationList 让左侧可见
          _commonSelectorRef.setOrganizationListOnly(_data)
        }
      }
      // 数据加载完成后同步 confirmedItems
      nextTick(() => {
        syncConfirmedItems();
      });
    }
  } catch (error) {
    console.error('通过IDs获取项目列表失败:', error);
    projectGroupList.value = [];
  }
}

/**
 * 拉取项目组分页数据（10 条），失败置空并报错
 */
async function getProjectPoolList () {
  try {
    // const res: any = await crmOrganizationApi.getBusinessPoolPage();
    const res: any = await crmOrganizationApi.getBusinessPoolPage({ pageIndex: 1, pageSize: 100 });
    if ( res.data?.data ) {
      projectGroupList.value = res.data.data;
      // 数据加载完成后同步 confirmedItems
      nextTick(() => {
        syncConfirmedItems();
      });
    }
  } catch (error) {
    console.error('获取项目组列表失败:', error);
    projectGroupList.value = [];
  }
}

/**
 * 处理池选择器变化事件
 */
const handlePoolSelectorChange = (value: any) => {
  // 选择器变化时更新相关状态
  console.log('Pool selector changed:', value);
};

/**
 * 打开选择器弹窗（插槽使用）
 */
const openDialog = () => {
  emit('update:visible', true);
};

/**
 * 从已确认列表中移除项目（插槽使用）
 */
const handleTriggerRemove = (projectId: number) => {
  ++namesRequestVersion;
  const field = resolvedValueField.value;
  confirmedItems.value = confirmedItems.value.filter(item => String(item[field]) !== String(projectId));
  if (isSingleSelectMode.value) {
    selectedProjectId.value = confirmedItems.value[0] ? Number(confirmedItems.value[0][field]) : 0;
    emit('update:modelValue', selectedProjectId.value);
  } else {
    selectedProjectIds.value = selectedProjectIds.value.filter(id => String(id) !== String(projectId));
    emit('update:modelValueList', [...selectedProjectIds.value]);
  }
  emit(
    'confirm',
    isSingleSelectMode.value ? (confirmedItems.value[0] || null) : confirmedItems.value,
    { includeChildren: includeChildrenValue.value }
  );
};

/**
 * 上移切换已选项目（单选模式下切换到上一个，插槽使用）
 */
const handleMoveUp = () => {
  // 单选模式下，此功能预留给上层业务自定义实现
};

/**
 * 下移切换已选项目（单选模式下切换到下一个，插槽使用）
 */
const handleMoveDown = () => {
  // 单选模式下，此功能预留给上层业务自定义实现
};

// 暴露方法供外部使用
defineExpose({
  confirmedItems,
  includeChildren: includeChildrenValue,
  openDialog
});


</script>

<style scoped lang="scss">
/* 弹窗底部：左侧「包含子节点」+ 右侧操作按钮 */
.dialog-footer {
  display: flex;
  justify-content: flex-end;
  align-items: center;
}

.footer-left {
  display: flex;
  align-items: center;
  gap: 4px;
}

.footer-tip-icon {
  color: #909399;
  font-size: 14px;
  cursor: pointer;
}

.footer-right {
  display: flex;
  align-items: center;
  gap: 12px;
}

.type-selector {
  margin-bottom: 20px;
  text-align: center;
}

.project-selector-container {
  display: flex;
  align-items: center;
  gap: 20px;
  padding: 10px 0;
}

.project-list-panel,
.selected-projects-panel {
  flex: 1;
  height: 450px;
  border: 1px solid #e4e7ed;
  border-radius: 4px;
  padding: 15px;
  min-height: 240px;
  .selected-info {
    height: calc(100% - 50px);
    overflow-y: auto;
  }
}

.project-list-header {
  margin-bottom: 15px;
}

.panel-title {
  font-size: 16px;
  font-weight: 500;
  color: #1f2d3d;
  margin-bottom: 10px;
  padding-bottom: 5px;
  border-bottom: 2px solid #409eff;
  display: inline-block;
}

.search-input {
  width: 100%;
}

.project-checkbox-group {
  flex-direction: column;
}

.project-radio-group,
.project-checkbox-group {
  display: flex;
  align-items: flex-start;
  gap: 10px;
}

.project-radio,
.project-checkbox {
  display: flex;
  padding: 8px 5px;
  border-radius: 4px;
  transition: background-color 0.2s;
  
  &:hover {
    background-color: #f5f7fa;
  }
}

.project-icon {
  color: #409eff;
  margin-right: 8px;
}

.project-name {
  flex: 1;
}

.arrow-container {
  display: flex;
  justify-content: center;
}

.arrow-icon {
  color: #c0c4cc;
  font-size: 24px;
}

.selected-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 15px;
  padding-bottom: 5px;
  border-bottom: 1px solid #e4e7ed;
}

.selected-label {
  color: #606266;
  font-size: 14px;
}

.clear-btn {
  color: #409eff;
  padding: 0;
  
  &:disabled {
    color: #c0c4cc;
    cursor: not-allowed;
  }
}

.selected-info {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.selected-item {
  display: flex;
  flex-direction: column;
  width: 100%;
  // background-color: #f0f9ff;
 
  // border: 1px solid #e6f7ff;
  &-content {
    display: flex;
    padding: 8px 10px;
    border-radius: 4px;
    // background-color: #f0f9ff;
  }
  .selected-organization-str {
    margin-left: 40px;
    color: #000; 
    opacity: .4;
  }
  img {
    width: 20px;
    height: 20px;
  }
}

.selected-project-name {
  flex: 1;
  margin-left: 8px;
}

.remove-btn {
  width: 20px;
  height: 20px;
  color: #f56c6c;
  padding: 0;
  margin-left: 5px;
  
  &:hover {
    background-color: transparent;
    color: #f56c6c;
  }
}

.selection-tip {
  display: flex;
  justify-content: center;
  align-items: center;
  height: 100%;
}

.tip-content {
  background-color: #fef0f0;
  color: #e6a23c;
  padding: 8px 15px;
  border-radius: 4px;
  font-size: 14px;
}

// trigger 插槽默认样式 - 单选
.trigger-single {
  box-sizing: border-box;
  height: 32px;
  border: 1px solid #dcdfe6;
  border-radius: 4px;
  cursor: pointer;
  padding: 3px 12px;
  line-height: 24px;
  .trigger-single-item {
    display: flex;
    align-items: center;
    
    gap: 6px;

    .trigger-item-icon {
      width: 18px;
      height: 18px;
    }

    .trigger-item-name {
      flex: 1;
      font-size: 14px;
      color: #303133;
    }

    .trigger-item-close {
      cursor: pointer;
      color: #909399;
      font-size: 14px;
      &:hover {
        color: #f56c6c;
      }
    }

    .trigger-item-arrow {
      cursor: pointer;
      color: #909399;
      font-size: 14px;
      &:hover {
        color: #409eff;
      }
    }
  }
}

// trigger 插槽默认样式 - 多选
.trigger-multiple {
  box-sizing: border-box;
  height: 32px;
  overflow-y: auto;
  border: 1px solid #dcdfe6;
  border-radius: 4px;
  padding: 3px 8px;
  cursor: pointer;
  line-height: 22px;

  .trigger-multiple-inner {
    display: flex;
    min-height: 24px;
    flex-wrap: wrap;
    align-items: center;
    gap: 6px;
  }

  // 已开启「包含子节点」提示条，独占一行
  .trigger-include-tip {
    display: inline-flex;
    align-items: center;
    flex-basis: 100%;
    width: fit-content;
    padding: 4px 10px;
    background: #ecf5ff;
    border: 1px solid #d9ecff;
    border-radius: 4px;
    gap: 6px;

    .trigger-include-tip-icon {
      font-size: 14px;
      color: #409eff;
    }

    .trigger-include-tip-text {
      font-size: 13px;
      line-height: 20px;
      color: #409eff;
    }
  }

  .trigger-tag {
    display: inline-flex;
    align-items: center;
    padding: 0px 4px;
    background: #f4f4f5;
    border: 1px solid #e9e9eb;
    border-radius: 4px;
    gap: 4px;

    .trigger-tag-icon {
      width: 16px;
      height: 16px;
    }

    .trigger-tag-name {
      font-size: 13px;
      color: #303133;
    }

    .trigger-tag-close {
      cursor: pointer;
      color: #909399;
      font-size: 12px;
      &:hover {
        color: #f56c6c;
      }
    }
  }
}

// placeholder 样式
.trigger-placeholder {
  display: inline-block;
  // padding: 8px 12px;
  font-size: 14px;
  color: #a8abb2;
  cursor: pointer;
  user-select: none;
}
</style>

<!-- 全局样式：tooltip 弹层通过 teleport 渲染到 body，无法被 scoped 样式命中 -->
<style lang="scss">
.el-popper.include-children-tooltip {
  max-width: 320px;
  padding: 12px;
  background: #fff;
  border: 1px solid #e4e7ed;
  border-radius: 4px;
  box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
  font-size: 13px;
  font-weight: 400;
  line-height: 1.6;
  color: #606266;
  text-align: left;
  word-break: break-word;
  white-space: normal;

  .el-popper__arrow::before {
    background: #fff;
    border: 1px solid #e4e7ed;
  }
}
</style>
