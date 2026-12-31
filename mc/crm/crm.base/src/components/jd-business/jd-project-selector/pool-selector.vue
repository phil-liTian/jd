<!--
 * @Author: phil
 * @Date: 2026-01-27 11:41:43
 * @Description: 项目池选择器组件 - 支持单选和多选模式的项目选择逻辑
-->
<template>
  <!-- 项目池选择器组件 开始 -->
  <div class="pool-selector-container">
    <!-- 单选模式 -->
    <el-radio-group
      v-if="isSingleSelectMode"
      v-model="selectedProjectId"
      class="project-radio-group"
    >
      <el-radio
        v-for="project in filteredProjects"
        :key="project.id"
        :label="project[valueField]"
        class="project-radio"
      >
        <!-- <el-icon class="project-icon"><folder /></el-icon> -->
         <img src="https://i1.mallcoo.cn/sp_mall/8b6by21c-f7d2-4734-8c35-f9508601a943.png" alt="" />
        <span class="project-name">{{ project.name }}</span>
      </el-radio>
    </el-radio-group>
    
    <!-- 多选模式 -->
    <el-checkbox-group
      v-else
      v-model="selectedProjectIds"
      class="project-checkbox-group"
    >
      <el-checkbox
        v-for="project in filteredProjects"
        :key="project.id"
        :label="project[valueField]"
        class="project-checkbox"
      >
        <el-icon class="project-icon"><folder /></el-icon>
        <span class="project-name">{{ project.name }}</span>
      </el-checkbox>
    </el-checkbox-group>
  </div>
  <!-- 项目池选择器组件 结束 -->
</template>

<script lang="ts" setup>
import { ref, computed, watch } from 'vue';
import { Folder } from '@element-plus/icons-vue';

// 项目数据类型定义
interface Project {
  id: number;
  name: string;
  businessId: number;
}

// 定义组件属性
const props = defineProps({
  // 项目列表数据
  projectList: {
    type: Array as () => Project[],
    required: true,
    default: () => []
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
  // 选择模式：single 单选，multiple 多选
  selectMode: {
    type: String as () => 'single' | 'multiple',
    default: 'single'
  },
  // 是否强制多选模式（如组织架构）
  forceMultiple: {
    type: Boolean,
    default: false
  },
  // 绑定值使用的字段：'id' 或 'businessId'，由父组件 resolvedValueField 传入
  valueField: {
    type: String as () => 'id' | 'businessId',
    required: true
  }
});

// 定义组件事件
const emit = defineEmits([
  'update:modelValue',
  'update:modelValueList',
  'change'
]);

// 响应式数据
const selectedProjectId = ref<number>(props.modelValue);
const selectedProjectIds = ref<number[]>(props.modelValueList);

// 监听单选选中项目变化
watch(
  () => selectedProjectId.value,
  (newVal) => {
    emit('update:modelValue', newVal);
    emit('change', newVal);
  }
);

// 监听多选选中项目变化
watch(
  () => selectedProjectIds.value,
  (newVal) => {
    emit('update:modelValueList', newVal);
    emit('change', newVal);
  }
);

// 计算属性：是否为单选模式
const isSingleSelectMode = computed<boolean>(() => {
  // 强制多选模式或组织架构强制多选
  if (props.forceMultiple) {
    return false;
  }
  return props.selectMode === 'single';
});

// 计算属性：过滤后的项目列表（这里可以扩展搜索功能）
const filteredProjects = computed<Project[]>(() => {
  return props.projectList;
});

// 计算属性：当前选中的项目（单选）
const selectedProject = computed<Project | undefined>(() => {
  return props.projectList.find(project => project[props.valueField] === selectedProjectId.value);
});

// 计算属性：当前选中的项目列表（多选）
const selectedItems = computed<Project[]>(() => {
  if (isSingleSelectMode.value) {
    return selectedProject.value ? [selectedProject.value] : [];
  }
  return props.projectList.filter(project =>
    selectedProjectIds.value.includes(project[props.valueField])
  );
});

// 计算属性：是否有选中项
const hasSelection = computed<boolean>(() => {
  if (isSingleSelectMode.value) {
    return !!selectedProjectId.value;
  }
  return selectedProjectIds.value.length > 0;
});

// 方法：清空选中项
const clearSelection = () => {
  if (isSingleSelectMode.value) {
    selectedProjectId.value = 0;
  } else {
    selectedProjectIds.value = [];
  }
};

// 方法：移除单个选中项（多选模式）
const removeItem = (projectId: number) => {
  if (isSingleSelectMode.value) {
    selectedProjectId.value = 0;
  } else {
    const index = selectedProjectIds.value.indexOf(projectId);
    if (index > -1) {
      selectedProjectIds.value.splice(index, 1);
    }
  }
};

// 暴露方法给父组件
defineExpose({
  clearSelection,
  removeItem,
  hasSelection,
  selectedProject,
  selectedItems
});
</script>

<style lang="scss">
.pool-selector-container {
  width: 100%;
  height: 320px;
  overflow-y: auto;
  padding-left: 10px;

  .project-radio-group,
  .project-checkbox-group {
    display: flex;
    align-items: flex-start;
    flex-direction: column;
    gap: 10px;
  }

  .project-radio,
  .project-checkbox {
    display: flex;
    align-items: center;
    border-radius: 4px;
    transition: background-color 0.2s;
    width: 100%;
    padding: 0 4px;

    .el-radio__label {
      display: flex;
      align-items: center;

      img {
        display: inline-block;
        width: 20px;
        height: 20px;
        margin-right: 10px;
      }
    }
    
    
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
}


</style>
