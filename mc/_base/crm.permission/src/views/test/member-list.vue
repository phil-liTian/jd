<template>
  <JDPage class="member-page" :title="config.name">
    <JDTable
      :form-config="memberFormConfig"
      :columns="memberTableColumns"
      :api="memberReq.requestPostMemberQuery"
      @btnClick="handleBtnClick"
      @register="register"
    >
      <template #toolBar>
        <JDButton type="primary" plain @click="handleAdd">添加成员</JDButton>
      </template>
    </JDTable>

    <MemberAdd v-model:show="showMemberEdit" @refresh="reload" />
  </JDPage>
</template>

<script setup>
  import { JDTable, useTable } from 'remoteApp/JDTable';
  import JDButton from 'remoteApp/JDButton';
  import MemberAdd from './components/MemberAdd.vue';
  import { useMessage } from 'remoteApp/JDHooks';
  import JDPage from 'remoteApp/JDPage';
  import { memberFormConfig, memberTableColumns } from './data.config';
  import { router } from '@/router';
  import memberReq from '@a/member/index';
  import config from './page';
  defineOptions({ name: 'MemberList' });
  const { createConfirmModal, createMessage } = useMessage();
  const showMemberEdit = ref(false);

  const [register, { reload }] = useTable();

  const handleAdd = () => {
    showMemberEdit.value = true;
  };

  const handleBtnClick = async ({ item, row }) => {
    const memberId = row.id;

    if (item.key === 'view') {
      router.push({
        name: 'member-view',
        query: { memberId },
      });
    } else if (item.key === 'remove') {
      createConfirmModal('确定要移除该成员吗？')
        .then(async () => {
          await memberReq.requestPostMemberRemove({ memberId });
          createMessage('移除成功');
          reload();
        })
        .catch(() => {
          createMessage('操作已取消', 'info');
        });
    }
  };
</script>

<style scoped lang="less">
  .member-page {
    .jd-table {
      padding: 20px;
      padding-bottom: 60px;
    }
  }
</style>
