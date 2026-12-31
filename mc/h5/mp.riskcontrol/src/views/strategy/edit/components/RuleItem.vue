<template>
  <div class="metric-selector">
    <!-- 第一级：指标选择（树形结构） -->
    <el-tree-select
      v-model="selectData.field"
      :data="metricTreeData"
      placeholder="请选择指标"
      clearable
      filterable
      default-expand-all
      :props="treeProps"
      class="metric-select"
      @change="handleFieldChange"
    />

    <!-- 第二级：时间条件选择 -->
    <el-select
      v-if="showTimeSelect"
      v-model="selectData.fieldTime"
      placeholder="请选择时间条件"
      class="time-select"
      @change="handleFieldTimeChange"
    >
      <el-option
        v-for="item in currentTimeOptions"
        :key="item.value"
        :label="item.label"
        :value="item.value"
      />
    </el-select>

    <!-- 第三级：操作符选择 -->
    <el-select
      v-if="selectData.field"
      v-model="selectData.operator"
      placeholder="请选择操作符"
      clearable
      class="operator-select"
      @change="handleOperatorChange"
    >
      <el-option
        v-for="item in operatorOptions"
        :key="item.value"
        :label="item.label"
        :value="item.value"
      />
    </el-select>

    <!-- 第四级：值选择 -->
    <template v-if="selectData.field">
      <el-input-tag
        v-if="selectData.operator === 'IN' || selectData.operator === 'NIN'"
        v-model="selectData.value"
        placeholder="输入后按enter键支持输入多个"
        @change="handleValueChange"
        v-input.int
        class="value-select"
      />
      <el-input
        v-else
        v-model="selectData.value"
        placeholder="请输入"
        clearable
        @change="handleValueChange"
        v-input.int
        class="value-select"
      ></el-input>
    </template>
  </div>
</template>

<script setup lang="ts">
  import { ref, reactive, computed, watch } from 'vue';
  import type { MetricItem, CascaderOption } from '@/utils/metricDataTransform';

  /**
   * 时间条件选项映射
   */
  const TIME_OPTIONS = {
    current: '当前',
    '30d': '近1个月',
    '90d': '近3个月',
    '365d': '近1年',
    all: '全部时间',
  };

  interface TimeOption {
    value: string;
    label: string;
  }

  interface Props {
    modelValue: {
      field: string;
      operator: string;
      value: any;
    };
    // 指标选项数据（树形结构）
    metricOptions: CascaderOption[];
  }

  const props = withDefaults(defineProps<Props>(), {
    metricOptions: () => [],
  });

  const emit = defineEmits<{
    (e: 'update:modelValue', value: { field: string; operator: string; value: any }): void;
  }>();

  const selectData = reactive<any>({
    field: '',
    fieldTime: '',
    operator: '',
    value: '',
  });

  // 当前指标可用的时间选项
  const currentTimeOptions = ref<TimeOption[]>([]);

  // 树形组件属性配置
  const treeProps = {
    label: 'label',
    value: 'value',
    children: 'children',
    disabled: 'disabled',
  };

  // 树形数据（用于 el-tree-select）
  const metricTreeData = computed(() => {
    return props.metricOptions;
  });

  // 操作符选项
  const operatorOptions = ref([
    { label: '等于', value: 'EQ' },
    // { label: '不等于', value: 'NE' },
    { label: '大于', value: 'GT' },
    { label: '大于等于', value: 'GTE' },
    { label: '小于', value: 'LT' },
    { label: '小于等于', value: 'LTE' },
    // { label: '包含', value: 'IN' },
    // { label: '不包含', value: 'NIN' },
  ]);

  // 是否显示时间选择器
  const showTimeSelect = computed(() => {
    return !!selectData.field && currentTimeOptions.value.length > 0;
  });

  const formatTimeLabel = (time: string): string => {
    return TIME_OPTIONS[time as keyof typeof TIME_OPTIONS] ||
      (time.endsWith('h') ? `近${time.slice(0, -1)}小时` :
      time.endsWith('d') ? `近${time.slice(0, -1)}天` : time);
  };

  // 渲染value选项
  const getValueItems = (field: string) => {
    // 查找对应的指标数据
    let metricData: MetricItem | null = null;

    for (const group of props.metricOptions) {
      if (group.children) {
        const found = group.children.find(item => item.value === field);
        if (found?.metricData) {
          metricData = found.metricData;
          break;
        }
      }
    }

    // 生成该指标的可用时间选项
    if (metricData?.availableTimes && metricData.availableTimes.length > 0) {
      currentTimeOptions.value = metricData.availableTimes.map(time => ({
        value: time,
        label: formatTimeLabel(time),
      }));
    }
  };

  /**
   * 处理指标选择变化
   */
  const handleFieldChange = (value: string) => {
    getValueItems(value);

    if (value === '') {
      selectData.fieldTime = '';
    } else {
      selectData.fieldTime = currentTimeOptions.value[0]?.value || '';
    }

    selectData.operator = '';
    selectData.value = '';

    emitValue();
  };

  const handleFieldTimeChange = () => {
    emitValue();
  };

  /**
   * 处理操作符变化
   */
  const handleOperatorChange = value => {
    if (['IN', 'NIN'].includes(value)) {
      selectData.value = [];
    } else {
      selectData.value = '';
    }
    emitValue();
  };

  /**
   * 处理值条件变化
   */
  const handleValueChange = () => {
    emitValue();
  };

  /**
   * 发送值变化
   */
  const emitValue = () => {
    const result = {
      field: selectData.field,
      operator: selectData.operator,
      value: selectData.value,
    };
    if (result.field && selectData.fieldTime && selectData.fieldTime !== 'current') {
      result.field = `${result.field}#${selectData.fieldTime}`;
    }
    // 更新结果
    emit('update:modelValue', result);
  };

  /**
   * 解析modelValue并设置各选择器的值
   */
  const parseModelValue = (value: { field: string; operator: string; value: any }) => {
    const fromValue: any = { ...value };
    if (value.field?.includes('#')) {
      fromValue.field = value.field.split('#')[0];
      fromValue.fieldTime = value.field.split('#')[1] || '';
    }
    getValueItems(fromValue.field);
    Object.assign(selectData, fromValue);
  };

  // 监听外部modelValue变化
  watch(
    () => props.modelValue,
    newValue => {
      if (newValue) {
        parseModelValue(newValue);
      }
    },
    { immediate: true, deep: true }
  );
</script>

<style scoped lang="less">
  .metric-selector {
    display: flex;
    align-items: center;
    gap: 8px;

    .metric-select {
      flex: 2;
      min-width: 200px;
    }

    .time-select {
      min-width: 150px;
      width: 150px;
    }

    .operator-select {
      flex: 1;
      min-width: 100px;
    }

    .value-select {
      width: 250px;
    }
  }
</style>
