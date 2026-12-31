<script setup lang="ts">

import { ColumnProps, IPageInfo } from '@/components/CustomizeComponents/types';
import { getHighwayConditionsList } from '@/api/contentCenter';
import { upOrDownShelf } from '@/api/informationManage';
import { ElMessage, ElMessageBox } from 'element-plus';

const router = useRouter();
const searchParams = reactive({
  infoName: '',
  channelCode: '',
  infoStatus: '',
});

const searchLoading = ref(false);

const paginationOptions = {
  small: false,
  background: true,
  layout: 'total, sizes, prev, pager, next, jumper',
};
const paginationInfo = reactive<IPageInfo>({
  pageSize: 10,
  pageNum: 1,
  total: 0,
});

const tableData = ref<any>([]);

// 表格配置项
const columns = reactive<ColumnProps[]>([
  {
    prop: 'id',
    label: '编号',
  },
  {
    prop: 'infoName',
    label: '标题',
  },
  {
    prop: 'channelCode',
    label: '频道',
  },
  {
    prop: 'infoSource',
    label: '信息来源',
  },
  {
    prop: 'releaseTime',
    label: '发布时间',
  },
  {
    prop: 'infoStatus',
    label: '状态',
  },
  { prop: 'operation', label: '操作' },
]);

const channelCodeMap = {
  3: '活动专区',
  4: '路况头条',
  5: '文旅专区',
  6: '产城开发',
  7: '景区推荐',
  8: '住宿推荐',
  9: '餐饮推荐',
};

const infoSourceMap = {
  1: '手动创建',
  2: '系统同步',
};

const onSearch = (pageNum?:number) => {
  paginationInfo.pageNum = pageNum || paginationInfo.pageNum;
  const params = {
    infoName: searchParams.infoName,
    channelCode: searchParams.channelCode, // 3.活动专区，4.路况头条，5.文旅专区，6.产城开发，7.景区推荐，8.住宿推荐，9.餐饮推荐
    infoStatus: searchParams.infoStatus, // 资讯状态（默认0，非已下架；1，已下架）
    pageNum: pageNum || paginationInfo.pageNum,
    pageSize: paginationInfo.pageSize,
  };
  getHighwayConditionsList(params)
    .then((res) => {
      tableData.value = res.data.data.records ?? [];
      paginationInfo.total = res.data.data.total;
      paginationInfo.pageSize = res.data.data.size;
      paginationInfo.pageNum = res.data.data.current;
    }).catch(() => {
      tableData.value = [];
      paginationInfo.total = 0;
      paginationInfo.pageSize = 10;
      paginationInfo.pageNum = 1;
    })
    .finally(() => {
      searchLoading.value = false;
    });
  searchLoading.value = true;
};

const handlerSizeChange = (currentSize: number) => {
  paginationInfo.pageSize = currentSize;
  onSearch(1);
};

const handlerCurrentChange = (currentPage: number) => {
  paginationInfo.pageNum = currentPage;
  onSearch();
};

const reset = () => {
  searchParams.infoName = '';
  searchParams.channelCode = '';
  searchParams.infoStatus = '';
  onSearch(1);
};

const handleCreate = () => {
  router.push({ path: '/contentCenter/createHighwayCondition', query: { type: 'create' } });
};

const onEdit = (id:number) => {
  router.push({
    path: '/contentCenter/createHighwayCondition',
    query: { id, type: 'edit' },
  });
};

const onView = (id:number) => {
  router.push({
    path: '/contentCenter/createHighwayCondition',
    query: { id, type: 'view' },
  });
};

const takenOffTheShelves = (row:any, type:0|1) => {
  upOrDownShelf(row, type)
    .then(() => {
      ElMessage.success('操作成功');
      onSearch();
    }).catch(() => {
      ElMessage.error('操作失败');
    });
};

const onDel = (row:any, type:0|1) => {
  if (type === 0) {
    ElMessageBox.confirm('是否确认下架?', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
      .then(() => {
        takenOffTheShelves(row, type);
      });
  } else {
    takenOffTheShelves(row, type);
  }
};

const filterRow = (val:string) => {
  const newDate = new Date().getTime();
  const selectDate = new Date(val).getTime();
  if (newDate > selectDate) {
    return '已发布';
  }
};
onSearch(1);

</script>

<template>
  <div class="lz-pane">
    <el-form :inline="true">
      <el-form-item>
        <el-input v-clearEmoij v-model.trim="searchParams.infoName" style="width: 200px" clearable placeholder="请输入标题" maxlength="30" show-word-limit />
      </el-form-item>
      <el-form-item>
        <el-select v-model="searchParams.channelCode" style="width: 200px" placeholder="请选择频道" clearable>
          <el-option :value="4" label="路况头条" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-select clearable v-model="searchParams.infoStatus" style="width: 200px" placeholder="选择状态">
          <el-option value=null label="全部" />
          <el-option :value="2" label="已发布" />
          <el-option :value="3" label="已下架" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button
          class="filter-item"
          type="primary"
          @click="onSearch(1)">查询
        </el-button>
        <el-button
          @click="reset">重置
        </el-button>
        <el-button
          type="primary"
          v-permission="['POST /admin/informationManage/addOrUpdate']"
          @click="handleCreate">新建路况信息
        </el-button>
      </el-form-item>
    </el-form>
    <customize-table
      element-loading-text="正在查询中。。。"
      v-loading="searchLoading"
      :pagination-options="paginationOptions"
      :columns="columns"
      :data="tableData"
      :pagination="true"
      @handle-size-change="handlerSizeChange"
      @handle-current-change="handlerCurrentChange"
      :pagination-info="paginationInfo"
    >
      <template #operation="{ row }">
        <el-button v-if="filterRow(row.releaseTime) === '已发布' && row.infoStatus !== 1" type="primary" size="small" @click="onView(row.id)">查看</el-button>
        <el-button v-if="filterRow(row.releaseTime) === '已发布' && row.infoStatus !== 1" type="danger" size="small" @click="onDel(row, 0)">下架</el-button>
        <el-button v-if="row.infoStatus === 1 && row.infoSource !== 2 " type="primary" size="small" @click="onEdit(row.id)">编辑</el-button>
        <el-button v-if="row.infoStatus === 1" type="primary" size="small" @click="onDel(row, 1)">上架</el-button>
      </template>
      <template #infoStatus="{ row }">
        <el-tag v-if="row.infoStatus === 1">已下架</el-tag>
        <el-tag v-else-if="filterRow(row.releaseTime) === '已发布'">已发布</el-tag>
      </template>
      <template #channelCode="{ row }">
        <div>{{channelCodeMap[row.channelCode]}}</div>
      </template>
      <template #infoSource="{ row }">
        <div>{{infoSourceMap[row.infoSource]}}</div>
      </template>
    </customize-table>
  </div>

</template>

<style scoped lang="scss">

</style>
