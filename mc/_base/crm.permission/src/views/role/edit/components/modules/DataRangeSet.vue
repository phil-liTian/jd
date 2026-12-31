<!--
 * @Author: phil
 * @Date: 2026-01-04 16:50:45
-->
<template>
  <JDModal title="自定义数据范围" @ok="handleOk">
    <div>
      <RuleItem
        v-bind="props"
        :rules="item"
        v-for="(item, index) in fieldConditionDTOList"
        :key="item.id"
        @addAnd="handleAddAnd(index)"
        @deleteRule="handleDeleteRule(index, $event)"
        @deleteGroup="fieldConditionDTOList.splice(index, 1)"
      />

      <div class="add-btn" @click="handleAddOr">+ 或条件</div>
    </div>
  </JDModal>
</template>

<script setup>
  import JDModal from 'remoteApp/JDModal';
  import RuleItem from './RuleItem.vue';
  import { ElMessage } from 'element-plus';

  const props = defineProps({
    columns: {
      type: Array,
      default: () => [],
    },

    rangeList: {
      type: Array,
      default: () => [],
    },
  });

  const emits = defineEmits(['ok']);

  const fieldConditionDTOList = ref([[{}]]);

  watch(
    () => props.rangeList,
    list => {
      fieldConditionDTOList.value = JSON.parse(JSON.stringify(list));
    }
  );

  const handleAddOr = () => {
    fieldConditionDTOList.value.push([{}]);
  };

  const handleAddAnd = index => {
    fieldConditionDTOList.value[index].push({});
  };

  const handleDeleteRule = (groupIndex, ruleIndex) => {
    // 删除指定组中的指定规则
    fieldConditionDTOList.value[groupIndex].splice(ruleIndex, 1);

    // 如果该组没有任何规则了，删除整个组（除了最后一组）
    if (
      fieldConditionDTOList.value[groupIndex].length === 0 &&
      fieldConditionDTOList.value.length > 1
    ) {
      fieldConditionDTOList.value.splice(groupIndex, 1);
    }
  };

  /**
   * 校验fieldConditionDTOList中的空值
   * @returns {boolean} 是否通过校验
   */
  const validateFieldConditionList = () => {
    // 检查是否有空的数据组
    if (!fieldConditionDTOList.value || fieldConditionDTOList.value.length === 0) {
      ElMessage.error('请至少添加一条数据范围规则');
      return false;
    }

    // 遍历每个规则组
    for (let groupIndex = 0; groupIndex < fieldConditionDTOList.value.length; groupIndex++) {
      const group = fieldConditionDTOList.value[groupIndex];

      // 检查组是否为空
      if (!group || group.length === 0) {
        ElMessage.error(`第 ${groupIndex + 1} 组规则不能为空`);
        return false;
      }

      // 遍历组内的每个规则
      for (let ruleIndex = 0; ruleIndex < group.length; ruleIndex++) {
        const rule = group[ruleIndex];

        // 检查规则是否为空对象
        if (!rule || Object.keys(rule).length === 0) {
          ElMessage.error(`第 ${groupIndex + 1} 组第 ${ruleIndex + 1} 条规则不能为空`);
          return false;
        }

        // 检查必填字段
        if (!rule.fieldCode) {
          ElMessage.error(`第 ${groupIndex + 1} 组第 ${ruleIndex + 1} 条规则的字段不能为空`);
          return false;
        }

        if (!rule.operator) {
          ElMessage.error(`第 ${groupIndex + 1} 组第 ${ruleIndex + 1} 条规则的操作符不能为空`);
          return false;
        }

        // 检查值是否为空（根据操作符类型判断是否需要值）
        const operatorType = getOperatorType(rule.fieldCode, rule.operator);
        if (operatorType && operatorType !== 'none' && !rule.value && rule.value !== 0) {
          ElMessage.error(`第 ${groupIndex + 1} 组第 ${ruleIndex + 1} 条规则的值不能为空`);
          return false;
        }
      }
    }

    return true;
  };

  /**
   * 获取操作符类型
   * @param {string} fieldCode - 字段编码
   * @param {string} operator - 操作符
   * @returns {string} 操作符类型
   */
  const getOperatorType = (fieldCode, operator) => {
    if (!props.columns.length || !fieldCode || !operator) return '';

    const fieldItem = props.columns.find(v => v.fieldCode === fieldCode);
    if (!fieldItem) return '';

    const fieldType = fieldItem.fieldType;
    const FIELD_TYPE_MAP = {
      string: {
        options: [
          { value: 'equals', label: '等于', type: 'input' },
          { value: 'not_equals', label: '不等于', type: 'input' },
          { value: 'contains', label: '包含', type: 'input' },
          { value: 'not_contains', label: '不包含', type: 'input' },
          { value: 'starts_with', label: '开始于', type: 'input' },
          { value: 'ends_with', label: '结束于', type: 'input' },
          { value: 'in', label: '在...中', type: 'input' },
          { value: 'not_in', label: '不在...中', type: 'input' },
          { value: 'is_null', label: '为空', type: 'none' },
          { value: 'is_not_null', label: '不为空', type: 'none' },
        ],
      },
      number: {
        options: [
          { value: 'equals', label: '等于', type: 'input' },
          { value: 'not_equals', label: '不等于', type: 'input' },
          { value: 'greater_than', label: '大于', type: 'input' },
          { value: 'greater_than_or_equal', label: '大于等于', type: 'input' },
          { value: 'less_than', label: '小于', type: 'input' },
          { value: 'less_than_or_equal', label: '小于等于', type: 'input' },
          { value: 'between', label: '在...之间', type: 'input' },
          { value: 'not_between', label: '不在...之间', type: 'input' },
          { value: 'is_null', label: '为空', type: 'none' },
          { value: 'is_not_null', label: '不为空', type: 'none' },
        ],
      },
      date: {
        options: [
          { value: 'equals', label: '等于', type: 'date' },
          { value: 'not_equals', label: '不等于', type: 'date' },
          { value: 'greater_than', label: '大于', type: 'date' },
          { value: 'greater_than_or_equal', label: '大于等于', type: 'date' },
          { value: 'less_than', label: '小于', type: 'date' },
          { value: 'less_than_or_equal', label: '小于等于', type: 'date' },
          { value: 'between', label: '在...之间', type: 'date-range' },
          { value: 'not_between', label: '不在...之间', type: 'date-range' },
          { value: 'is_null', label: '为空', type: 'none' },
          { value: 'is_not_null', label: '不为空', type: 'none' },
        ],
      },
    };

    const fieldOptions = FIELD_TYPE_MAP[fieldType]?.options;
    if (!fieldOptions) return '';

    const operatorOption = fieldOptions.find(v => v.value === operator);
    return operatorOption?.type || '';
  };

  const handleOk = () => {
    // 先进行空值校验
    if (!validateFieldConditionList()) {
      return;
    }

    emits('ok', fieldConditionDTOList.value);
  };
</script>

<style scoped lang="less">
  .add-btn {
    display: block;
    width: 100px;
    height: 40px;
    background-color: #f6f6f6;
    line-height: 40px;
    text-align: center;
    margin-bottom: 10px;
    cursor: pointer;
    border-radius: 4px;
    transition: background-color 0.3s;

    &:hover {
      background-color: #e6e6e6;
    }
  }
</style>
