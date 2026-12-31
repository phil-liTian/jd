<!--管理账户-->
<template>
  <div>
    <div class="filter-container">
      <el-button
        type="danger"
        :disabled="multiple"
        @click="handleUserDelete"
      >删除</el-button
      >
    </div>

    <el-table
      v-loading="loading"
      :data="userList"
      border
      @selectionChange="handleSelectionChange"
      element-loading-text="正在查询中。。。"
    >
      <el-table-column type="selection" width="50" align="center" />
      <el-table-column
        label="管理账户"
        prop="userName"
        :show-overflow-tooltip="true"
      />
      <el-table-column
        label="角色"
        prop="roleName"
      />
      <el-table-column label="操作" width="150">
        <template #default="scope">
          <el-button
            v-if="scope.row.userId !== 1"
            size="small"
            type="danger"
            @click="handleUserDelete(scope.row)"
          >删除</el-button
          >
        </template>
      </el-table-column>
    </el-table>
    <lz-pagination
      v-bind="pager"
      @change="userListChange"
    />
  </div>
</template>

<script setup lang="ts">
import { BasePager } from 'types/global';

const props = defineProps({
  deptCode: {
    type: String,
    default: '',
  },
});

const pager = ref<BasePager>({ pageNum: 1, pageSize: 10, total: 0 });
const loading = ref(false);
const userList = ref<any[]>([]);
const ids = ref<any[]>([]);
const multiple = ref(true);

const mockUserListData = reactive([
  {
    userId: 11,
    userName: 'zs001',
    roleName: '管理员',
  },
  {
    userId: 22,
    userName: 'zs002',
    roleName: '运营经理',
  },
]);

/** 查询用户列表 */
const getList = () => {
  loading.value = true;
  // listUser({ ...pager.value, deptId}).then((res: any) => {
  //   loading.value = false;
  //   userList.value = res.rows;
  //   pager.value.total = res.total;
  // });
  loading.value = false;
  userList.value = mockUserListData;
  pager.value.total = mockUserListData.length;
};

const userListChange = ({ pageNum, pageSize }: {pageNum: number, pageSize: number}) => {
  pager.value = { ...pager.value, pageNum, pageSize };
  getList();
};

/** 选择条数  */
function handleSelectionChange(selection: any[]) {
  ids.value = selection.map((item) => item.userId);
  multiple.value = !selection.length;
}

/** 删除用户按钮操作 */
const handleUserDelete = (row: any) => {
  const userIds = row.userId || ids.value;
  ElMessageBox.confirm(
    '确认将账户移除部门？',
    '删除账户',
    {
      confirmButtonText: '确认',
      cancelButtonText: '取消',
      type: 'warning',
    },
  )
    .then(() => {
      // todo 调用批量删除接口
      ElMessage.success('操作成功');
      // 刷新用户列表
      getList();
    });
};
// 查询会员列表
const search = () => {
  pager.value.pageNum = 1;
  getList();
};

watch(() => props.deptCode, () => {
  search();
}, { immediate: true });
</script>

<style lang="scss" scoped>

</style>
