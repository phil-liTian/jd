<template>
  <div class="rule-item">
    <!-- 字段选择 -->
    <el-select
      v-model="selectData.field"
      placeholder="请选择字段"
      class="rule-item-select"
      @change="handleFieldChange"
    >
      <el-option
        v-for="item in fieldOptions"
        :key="item.fieldKey"
        :label="item.displayName"
        :value="item.fieldKey"
      />
    </el-select>

    <!-- 操作符选择 -->
    <el-select
      v-model="selectData.operator"
      placeholder="操作符"
      class="rule-item-select"
      :disabled="!selectData.field"
      @change="handleOperatorChange"
    >
      <el-option
        v-for="item in operatorOptions"
        :key="item.value"
        :label="item.label"
        :value="item.value"
      />
    </el-select>

    <!-- 值输入组件 -->
    <div v-if="showValueInput" class="rule-item-value">
      <!-- 风险等级选择器 -->
      <el-select
        v-if="currentField?.fieldKey === 'INTERNAL_RISK_LEVEL'"
        v-model="selectData.value"
        placeholder="请选择风险等级"
        class="rule-item-select"
        @change="handleValueChange"
      >
        <el-option
          v-for="(label, value) in riskLevelMap"
          :key="value"
          :label="label"
          :value="value"
        />
      </el-select>

      <!-- 普通输入框 -->
      <el-input
        v-else
        v-model="selectData.value"
        :placeholder="`请输入${currentField?.displayName || '值'}`"
        class="rule-item-select"
        v-input.int
        @input="handleValueChange"
      >
        <template v-if="currentField?.unit" #append>{{ currentField.unit }}</template>
      </el-input>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { reactive, computed, watch } from 'vue';

  // 风险等级枚举
  enum RiskLevel {
    SAFE = 1,
    LOW = 2,
    MEDIUM = 3,
    HIGH = 4,
    CRITICAL = 5,
  }

  // 风险等级映射
  const riskLevelMap: Record<number, number> = {
    [RiskLevel.SAFE]: 1,
    [RiskLevel.LOW]: 2,
    [RiskLevel.MEDIUM]: 3,
    [RiskLevel.HIGH]: 4,
    [RiskLevel.CRITICAL]: 5,
  };

  // 字段选项类型
  interface FieldOption {
    fieldKey: string;
    displayName: string;
    unit: string | null;
    operators: string[];
  }

  // Props 定义
  interface Props {
    modelValue: {
      field: string;
      operator: string;
      value: any;
    };
    ruleOptions: FieldOption[];
  }

  const props = defineProps<Props>();
  const emit = defineEmits<{
    'update:modelValue': [value: { field: string; operator: string; value: any }];
  }>();

  // 操作符映射
  const operatorMap: Record<string, string> = {
    LT: '小于',
    LTE: '小于等于',
    GT: '大于',
    GTE: '大于等于',
    EQ: '等于',
    NE: '不等于',
    IS_NULL: '为空',
  };

  const fieldOptions = computed(() => {
    return props.ruleOptions;
  });

  const selectData = reactive({
    field: '',
    operator: '',
    value: '' as any,
  });

  // 当前选中的字段
  const currentField = computed(() => {
    return fieldOptions.value.find(item => item.fieldKey === selectData.field);
  });

  // 操作符选项
  const operatorOptions = computed(() => {
    if (!currentField.value) return [];
    return currentField.value.operators.map(item => ({
      label: operatorMap[item],
      value: item,
    }));
  });

  // 是否显示值输入框
  const showValueInput = computed(() => {
    return selectData.operator !== 'IS_NULL';
  });

  

  // 字段变化处理
  const handleFieldChange = () => {
    selectData.operator = '';
    selectData.value = '';
    emitUpdate();
  };

  // 操作符变化处理
  const handleOperatorChange = () => {
    if (selectData.operator === 'IS_NULL') {
      selectData.value = null;
    } else {
      selectData.value = '';
    }
    emitUpdate();
  };

  // 值变化处理
  const handleValueChange = () => {
    emitUpdate();
  };

  // 触发更新事件
  const emitUpdate = () => {
    const result = {
      field: selectData.field,
      operator: selectData.operator,
      value: selectData.value,
    };
    emit('update:modelValue', result);
  };

  // 监听外部值变化
  watch(
    () => props.modelValue,
    val => {
      if (val) {
        selectData.field = val.field || '';
        selectData.operator = val.operator || '';
        selectData.value = val.value ?? '';
      }
    },
    { immediate: true, deep: true }
  );
</script>

<style lang="scss" scoped>
  .rule-item {
    display: flex;
    align-items: center;
    gap: 8px;
    flex: 1;

    .rule-item-select {
      width: 200px;
    }

    .rule-item-value {
      display: flex;
      align-items: center;
      flex: 1;
      min-width: 0;
    }
  }
</style>