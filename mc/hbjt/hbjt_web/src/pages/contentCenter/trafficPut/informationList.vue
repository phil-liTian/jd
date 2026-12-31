<template>
  <div class="lz-pane">
    <el-form
      :inline="true">
      <el-form-item>
        <el-input v-clearEmoij v-model.trim="searchParams.infoName" style="width: 200px" clearable placeholder="请输入标题" maxlength="30" show-word-limit />
      </el-form-item>
      <el-form-item>
        <el-select v-model="searchParams.channelCode" style="width: 200px" placeholder="请选择频道" clearable>
          <el-option value="6" label="产城开发">产城开发</el-option>
          <el-option value="5" label="交投文旅">交投文旅</el-option>
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-select clearable v-model="searchParams.infoStatus" style="width: 200px" placeholder="选择状态">
          <el-option value=null label="全部" />
          <el-option value="1" label="预发布" />
          <el-option value="2" label="已发布" />
          <el-option value="3" label="已下架" />
        </el-select>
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
          v-permission="['POST /admin/informationManage/addOrUpdate']"
          @click="handleCreate">新建内容
        </el-button>
      </el-form-item>
    </el-form>

    <el-table v-loading="tableLoading" :data="tableData" element-loading-text="正在查询中。。。" border fit highlight-current-row>

      <el-table-column align="center" label="编号" prop="id" />
      <el-table-column align="center" label="主标题" prop="infoName" />

      <el-table-column align="center" label="封面" prop="infoCover">
        <template v-slot="scope">
          <el-image v-if="scope.row.infoCover" :src="scope.row.infoCover" style="width: 100px; height: 60px" alt="" fit="cover" />
        </template>
      </el-table-column>

      <el-table-column align="center" label="频道" prop="channelCode">
        <template v-slot="scope">
          <span v-if="scope.row.channelCode == 6">产城开发</span>
          <span v-else-if="scope.row.channelCode == 5">交投文旅</span>
        </template>
      </el-table-column>

      <el-table-column align="center" label="发布时间" prop="releaseTime" />

      <el-table-column align="center" label="状态" prop="infoStatus">
        <template v-slot="scope">
          <el-tag v-if="scope.row.infoStatus === 1">已下架</el-tag>
          <el-tag v-else-if="filterRow(scope.row.releaseTime) === '已发布'">已发布</el-tag>
          <el-tag v-else-if="filterRow(scope.row.releaseTime) === '预发布'">预发布</el-tag>
        </template>
      </el-table-column>

      <el-table-column align="center" label="操作" width="200" class-name="small-padding fixed-width">
        <template v-slot="scope">
          <el-button
            v-if="scope.row.infoStatus == 1 || filterRow(scope.row.releaseTime) === '预发布'"
            v-permission="['POST /admin/informationManage/addOrUpdate']"
            type="primary"
            size="small"
            @click="handleEdit(scope.row, 'edit')">编辑
          </el-button>
          <el-button
            v-if="scope.row.infoStatus == 1"
            type="primary"
            size="small"
            v-permission="['POST /admin/informationManage/upOrDownShelf']"
            @click="handleChangeStatus(scope.row, 1)">上架
          </el-button>
          <div v-else-if=" filterRow(scope.row.releaseTime) === '已发布'">
            <el-button
              type="primary"
              size="small"
              @click="handleEdit(scope.row, 'view')">查看
            </el-button>
            <el-button
              type="danger"
              size="small"
              v-permission="['POST /admin/informationManage/upOrDownShelf']"
              @click="handleChangeStatus(scope.row, 0)">下架
            </el-button>
          </div>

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
import { getChannelList, getTrafficPutList, upOrDownShelf } from '@/api/informationManage';
import { ElMessageBox } from 'element-plus';

export default {
  name: 'informationList',
  data() {
    return {
      channelSelectList: [],
      searchParams: { // 搜索条件参数
        infoName: '',
        channelCode: '',
        infoStatus: '',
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
      getTrafficPutList(this.searchParams)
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
      this.searchParams.infoName = '';
      this.searchParams.channelCode = '';
      this.searchParams.infoStatus = '';
      this.getTableData();
    },
    handleCreate() {
      router.push({ path: '/contentCenter/trafficPutCreateInformation' });
    },
    handleEdit(row, type) {
      router.push({
        path: '/contentCenter/trafficPutCreateInformation',
        query: { id: row.id, type },
      });
    },
    takenOffTheShelves(row, type) {
      upOrDownShelf(row, type)
        .then((response) => {
          this.getTableData();
          ElMessage.success({
            title: '成功',
            message: '操作成功',
          });
        })
        .catch(() => {
          ElMessage.error('操作失败');
        });
    },
    handleChangeStatus(row, type) {
      if (type === 0) {
        ElMessageBox.confirm('是否确认下架?', '提示', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        })
          .then(() => {
            this.takenOffTheShelves(row, type);
          });
      } else {
        this.takenOffTheShelves(row, type);
      }
    },
    filterRow(val) {
      const newDate = new Date().getTime();
      const selectDate = new Date(val).getTime();
      if (newDate > selectDate) {
        return '已发布';
      }
      return '预发布';
    },
  },
};

</script>

<style scoped lang="scss">

</style>
