<template>
  <div class="lz-pane">
    <el-form
      :inline="true">
      <el-form-item>
        <el-input v-clearEmoij v-model.trim="searchParams.tittle" style="width: 200px" clearable placeholder="请输入关键字" maxlength="30" show-word-limit />
      </el-form-item>
      <el-form-item>
        <el-button
          class="filter-item"
          type="primary"
          @click="getTableData">查询
        </el-button>
        <el-button
          @click="reset">重置
        </el-button>
        <el-button
          type="primary"
          v-permission="['POST /admin/lostFoundManager/add']"
          @click="handleCreate">发布失物招领
        </el-button>
      </el-form-item>
    </el-form>

    <el-table v-loading="tableLoading" :data="tableData" element-loading-text="正在查询中。。。" border fit highlight-current-row>

      <el-table-column align="center" label="标题" prop="tittle" />

      <el-table-column align="center" label="封面" prop="img">
        <template v-slot="scope">
          <el-image v-if="scope.row.img" :src="scope.row.img" style="width: 100px; height: 60px" alt="" fit="cover" />
        </template>
      </el-table-column>

      <el-table-column align="center" label="发布时间" prop="createTime" />

      <el-table-column align="center" label="状态" prop="infoStatus">
        <template v-slot="scope">
          <el-tag v-if="scope.row.status == 1">已发布</el-tag>
          <el-tag v-else>已下架</el-tag>
        </template>
      </el-table-column>

      <el-table-column align="center" label="操作" width="200" class-name="small-padding fixed-width">
        <template v-slot="scope">
          <el-button
            v-if="scope.row.status == 0"
            type="primary"
            size="small"
            v-permission="['POST /admin/lostFoundManager/processing']"
            @click="handleChangeStatus(scope.row, 1)">上架
          </el-button>
          <el-button
            v-if="scope.row.status == 0 "
            v-permission="['POST /admin/lostFoundManager/processing']"
            type="primary"
            size="small"
            @click="handleEdit(scope.row)">编辑
          </el-button>
          <el-button
            v-if="scope.row.status == 1"
            type="danger"
            size="small"
            v-permission="['POST /admin/lostFoundManager/processing']"
            @click="handleChangeStatus(scope.row, 0)">下架
          </el-button>
        </template>
      </el-table-column>
    </el-table>

    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="searchParams.pageNum"
      v-model:page-size="searchParams.pageSize"
      @pagination="getTableData" />
  </div>
</template>

<script>
import router from '@/router';
import { editList, getChannelList, getList, lostFoundselect, upOrDownShelf } from '@/api/informationManage';

export default {
  name: 'informationManage',
  data() {
    return {
      channelSelectList: [],
      searchParams: { // 搜索条件参数
        tittle: '',
        pageNum: 1,
        pageSize: 10,
      },
      tableData: [],
      tableLoading: false,
      total: 0,
    };
  },

  created() {
    this.channelSelect();
    console.log('[\'POST /admin/informationManage/upOrDownShelf\']', ['POST /admin/informationManage/upOrDownShelf']);
    this.getTableData();
  },

  methods: {
    channelSelect() {
      getChannelList()
        .then((res) => {
          console.log(res);
          this.channelSelectList = res.data.data;
        })
        .catch((res) => {
          console.log('catch');
        });
    },
    getTableData() {
      this.tableLoading = true;
      lostFoundselect(this.searchParams)
        .then((response) => {
          this.tableData = response.data.data.records;
          this.total = response.data.data.total;
          this.tableLoading = false;
        })
        .catch(() => {
          console.log('catch');
          this.tableData = [];
          this.total = 0;
          this.tableLoading = false;
        });
    },
    reset() {
      this.searchParams.tittle = '';
      this.getTableData();
    },
    handleCreate() {
      router.push({ path: '/memberCenter/loseCreate' });
    },
    handleEdit(row) {
      localStorage.setItem('loseItem', encodeURIComponent(JSON.stringify(row)));
      router.push({
        path: '/memberCenter/loseEdit',
        query: { id: row.id },
      });
    },
    handleChangeStatus(row, status) {
      editList({ id: row.id, status })
        .then((response) => {
          this.getTableData();
          ElMessage.success({
            title: '成功',
            message: '操作成功',
          });
        })
        .catch(() => {
          console.log('catch');
        });
    },
  },
};

</script>

<style scoped lang="scss">

</style>
