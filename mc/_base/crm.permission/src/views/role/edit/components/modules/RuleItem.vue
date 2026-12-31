<!--
 * @Author: phil
 * @Date: 2025-12-11 14:20:22
-->
<template>
  <div :class="['rule-item', isDetail ? 'rule-item-detail' : '']">
    <div v-if="isDetail && rules.length > 1" class="and-line">
      <span>且</span>
    </div>
    <div class="item" v-for="(item, index) in rules" :key="item.id">
      <el-select
        v-model="item.fieldCode"
        :disabled="isDetail"
        filterable
        :options="columns"
        @change="handleChangeFieldCode(item)"
        :props="{ label: 'fieldName', value: 'fieldCode' }"
      ></el-select>
      <el-select
        :options="computedOptions(item)"
        @change="handleChangeOperator(item)"
        v-model="item.operator"
        :props="{ label: 'name', value: 'code' }"
        :disabled="isDetail"
      ></el-select>
      <template v-if="computedOperator(item) !== 'none'">
        <!-- <el-select v-model="item.value" :disabled="isDetail"></el-select> -->
        <!-- 日期、日期时间 -->
        <el-date-picker
          :type="computedOperator(item)"
          placeholder="请选择时间"
          :disabled="isDetail"
          :style="{ width: '100%' }"
          v-if="computedOperator(item) && computedOperator(item).startsWith('date')"
          v-model="item.value"
        ></el-date-picker>

        <!-- 时间 -->
        <el-time-picker
          v-else-if="computedOperator(item) === 'time'"
          v-model="item.value"
          placeholder="请选择时间"
          :disabled="isDetail"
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
        <el-icon
          v-if="rules.length > 1 && !isDetail"
          size="large"
          @click="handleDeleteRule(index)"
          style="cursor: pointer;"
        >
          <CircleClose />
        </el-icon>
      </template>
    </div>

    <div v-if="!isDetail" class="add-btn" @click="handleAddAnd">+ 且条件</div>
    <div v-if="!isDetail" class="del-btn" @click="handleRemoveAnd"> <el-icon><Delete /></el-icon>删除 </div>
  </div>
</template>

<script setup>
  import { CircleClose, Delete } from '@element-plus/icons-vue';
  import { useRoleStoreWithOut } from '@s/modules/role';

  const roleStore = useRoleStoreWithOut();
  const emits = defineEmits(['addAnd', 'deleteRule', 'deleteGroup']);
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
      return roleStore.fieldTypeMap[fieldType]?.options;
    };
  });

  const computedOperator = computed(() => {
    return item => {
      if (!item.fieldCode) return;
      const fieldOptions = computedOptions.value(item);
      const _operatorItem = fieldOptions?.find(v => v.value === item.operator)

      return _operatorItem?.type;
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

  const handleDeleteRule = (index) => {
    // 获取当前rule项在数组中的索引
    // const index = props.rules.findIndex(rule => rule.fieldCode === ruleItem.fieldCode);
    if (index !== -1) {
      emits('deleteRule', index);
    }
  };

  const handleAddAnd = () => {
    emits('addAnd');
  };

  const handleRemoveAnd = () => {
    emits('deleteGroup');
  }
</script>

<style scoped lang="less">
  .rule-item {
    position: relative;
    background-color: #f6f6f6;
    padding: 16px 14px;
    border-radius: 4px;
    margin-bottom: 24px;
    &-detail {
      position: relative;
      background-color: #fff;
      padding: 0px 34px;

      .and-line {
        position: absolute;
        left: 8px;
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
      align-items: center;
      margin-bottom: 10px;

      .el-select {
        margin-right: 8px;
      }

      .el-icon {
        margin-left: 10px;
        cursor: pointer;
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

    .del-btn {
      position: absolute;
      right: 10px;
      margin-top: 10px;
      margin-left: auto;
      display: inline-flex;
      align-items: center;
      padding: 6px 14px;
      cursor: pointer;
      color: #F56C6C;

      .el-icon {
        margin-right: 4px;
      }
    }
  }
</style>
