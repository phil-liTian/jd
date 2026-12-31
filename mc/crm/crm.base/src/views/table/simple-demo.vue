<!--
 * @Author: phil
 * @Date: 2025-10-15 20:09:44
-->
<template>
  <div class="simple-demo">
    <JDTable
      :columns="columns"
      :api="loadUserList"
      :form-config="formConfig"
      @btnClick="handleBtnClick"
    >
      <template #toolBar>
        <jd-button>添加</jd-button>
      </template>
    </JDTable>
  </div>
</template>

<script setup>
  import { ref, onMounted } from 'vue';
  import JDTable from '@c/jd-table/BasicTable.vue';
  import JdButton from '@c/jd-button/BasicButton.vue';
  import { simpleColumns, simpleData, formConfig } from '@/views/table/data.config';
  import { getUserList } from '@/api/user';
  import { useMessage } from '@hooks/index';
  const { createConfirmModal } = useMessage();

  const columns = ref(simpleColumns);
  const data = ref(simpleData);

  // 加载用户列表数据
  const loadUserList = async data => {
    try {
      const response = await getUserList(data);
      console.log('response', response);
      data.value = response.list;
      return response;
    } catch (error) {
      console.error('加载用户列表失败:', error);
    }
  };

  const handleBtnClick = ({ item, row }) => {
    console.log('item', item, row);
    createConfirmModal('确认删除吗').then(res => {
      console.log('res', res);
    });
  };

  // onMounted(() => {
  //   loadUserList({ c: 1 });
  // });
</script>

<style scoped lang="less">
  .simple-demo {
    padding: 20px;
  }
</style>
