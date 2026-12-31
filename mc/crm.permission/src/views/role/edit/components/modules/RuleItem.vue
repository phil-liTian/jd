<!--
 * @Author: phil
 * @Date: 2025-12-11 14:20:22
-->
<template>
  <div :class="['rule-item', isDetail ? 'rule-item-detail' : '']">
    <div v-if="isDetail && rules.length > 1" class="and-line">
      <span>且</span>
    </div>
    <div class="item" v-for="item in rules" :key="item.id">
      <el-select
        v-model="item.fieldCode"
        :disabled="isDetail"
        :options="columns"
        @change="handleChangeFieldCode(item)"
        :props="{ label: 'fieldName', value: 'fieldCode' }"
      ></el-select>
      <el-select
        :options="computedOptions(item)"
        @change="handleChangeOperator(item)"
        v-model="item.operator"
        :disabled="isDetail"
      ></el-select>
      <template v-if="computedOperator(item) !== 'none'">
        <!-- <el-select v-model="item.value" :disabled="isDetail"></el-select> -->
        <!-- 日期、日期时间 -->
        <el-date-picker
          :type="computedOperator(item)"
          placeholder="请选择时间"
          :style="{ width: '100%' }"
          v-if="computedOperator(item) && computedOperator(item).startsWith('date')"
          v-model="item.value"
        ></el-date-picker>

        <!-- 时间 -->
        <el-time-picker
          v-else-if="computedOperator(item) === 'time'"
          v-model="item.value"
          placeholder="请选择时间"
          :style="{ width: '100%' }"
        />

        <el-select
          v-else-if="enumDTOList(item)?.length"
          v-model="item.value"
          :options="enumDTOList(item)"
          :props="{ label: 'displayName', value: 'realValue' }"
          :disabled="isDetail"
        />

        <!-- 数字、整数、浮点数 -->
        <el-input
          v-else
          placeholder="请配置字段"
          v-model="item.value"
          :disabled="isDetail"
        ></el-input>

        <!-- <component
          :is="`el-${computedOperator(item).Component || 'input'}`"
          placeholder="请配置字段"
          v-model="item.value"
          :disabled="isDetail"
        /> -->
      </template>
    </div>

    <div v-if="!isDetail" class="add-btn" @click="handleAddAnd">+ 且条件</div>
  </div>
</template>

<script setup>
  import { FIELD_TYPE_MAP } from './rangeConfig';

  const emits = defineEmits(['addAnd']);
  const props = defineProps({
    rules: {
      type: Array,
      default: () => [],
    },
    columns: {
      type: Array,
      default: () => [],
    },
    type: {
      type: String,
      default: 'edit',
      validator: val => {
        return ['edit', 'detail'].includes(val);
      },
    },
  });

  const computedOptions = computed(() => {
    return item => {
      const fieldType = props.columns.find(v => v.fieldCode === item.fieldCode)?.fieldType;
      return FIELD_TYPE_MAP[fieldType]?.options;
    };
  });

  const computedOperator = computed(() => {
    return item => {
      if (!item.fieldCode) return;
      const fieldOptions = computedOptions.value(item);
      return fieldOptions?.find(v => v.value === item.operator)?.type;
    };
  });
  const isDetail = computed(() => props.type === 'detail');

  const enumDTOList = computed(() => {
    return item => {
      if (!props.columns.length) return [];
      return props.columns.find(v => v.fieldCode === item.fieldCode)?.enumDTOList || [];
    };
  });

  const handleChangeFieldCode = item => {
    // item.fieldName = item.fieldName;
    const fieldItem = props.columns.find(v => v.fieldCode === item.fieldCode);
    item.fieldName = fieldItem.fieldName;
    item.fieldType = fieldItem.fieldType;

    item.operator = '';
    item.value = '';
  };

  const handleChangeOperator = item => {
    item.value = '';
  };

  const handleAddAnd = () => {
    emits('addAnd');
  };
</script>

<style scoped lang="less">
  .rule-item {
    background-color: #f6f6f6;
    padding: 16px 14px;
    border-radius: 4px;
    margin-bottom: 24px;
    &-detail {
      position: relative;
      background-color: #fff;
      padding: 0px 14px;

      .and-line {
        position: absolute;
        left: -14px;
        width: 1px;
        height: 100%;
        background-color: #409eff;

        span {
          position: absolute;
          top: 50%;
          left: 50%;
          transform: translate(-50%, -50%);
          background-color: #e6f2ff;
          width: 20px;
          height: 20px;
          text-align: center;
          border-radius: 2px;
          color: #3aa0ff;
          font-size: 12px;
        }
      }
    }

    .item {
      position: relative;
      display: flex;
      margin-bottom: 10px;

      .el-select {
        margin-right: 8px;
      }
    }

    .add-btn {
      margin-top: 10px;
      display: inline-block;
      padding: 6px 14px;
      border-radius: 4px;
      border: 1px solid #ccc;
      cursor: pointer;
    }
  }
</style>
