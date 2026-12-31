<template>
  <JDModal title="自定义数据范围" @ok="handleOk">
    <div>
      <RuleItem
        v-bind="props"
        :rules="item"
        v-for="(item, index) in fieldConditionDTOList"
        :key="item.id"
        @addAnd="handleAddAnd(index)"
      />

      <div class="add-btn" @click="handleAddOr">+ 或条件</div>
    </div>
  </JDModal>
</template>

<script setup>
  import JDModal from 'remoteApp/JDModal';
  import RuleItem from './RuleItem.vue';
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
      fieldConditionDTOList.value = list;
    }
  );

  const handleAddOr = () => {
    fieldConditionDTOList.value.push([{}]);
  };

  const handleAddAnd = index => {
    console.log('index', index);
    fieldConditionDTOList.value[index].push({});
  };

  const handleOk = () => {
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
