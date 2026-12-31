<template>
  <div class="lz-pane">
    <el-form
      :inline="true">
      <el-form-item>
        <el-input v-clearEmoij v-model.trim="searchParams.infoName" style="width: 200px" clearable placeholder="请输入关键字" maxlength="30" show-word-limit />
      </el-form-item>
      <el-form-item>
        <el-select v-model="searchParams.channelCode" style="width: 200px" placeholder="请选择内容频道" clearable>
          <el-option value="0" label="出行常识">出行常识</el-option>
          <el-option value="1" label="本地资讯">本地资讯</el-option>
          <el-option value="2" label="其他资讯">其他资讯</el-option>
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-select clearable v-model="searchParams.infoStatus" style="width: 200px" placeholder="选择状态">
          <el-option value=null label="全部" />
          <el-option value="1" label="待发布" />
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
          @click="handleCreate">新建资讯
        </el-button>
      </el-form-item>
    </el-form>

    <el-table v-loading="tableLoading" :data="tableData" element-loading-text="正在查询中。。。" border fit highlight-current-row>

      <el-table-column align="center" label="标题" prop="infoName" />

      <el-table-column align="center" label="封面" prop="infoCover">
        <template v-slot="scope">
          <el-image v-if="scope.row.infoCover" :src="scope.row.infoCover" style="width: 100px; height: 60px" alt="" fit="cover" />
        </template>
      </el-table-column>

      <el-table-column align="center" label="频道" prop="channelCode">
        <template v-slot="scope">
          <span v-if="scope.row.channelCode == 0">出行常识</span>
          <span v-else-if="scope.row.channelCode == 1">本地资讯</span>
          <span v-else>其他资讯</span>
        </template>
      </el-table-column>

      <el-table-column align="center" label="覆盖地域" prop="coverArea" />

      <el-table-column align="center" label="类型" prop="infoType">
        <template v-slot="scope">
          <el-tag v-if="scope.row.infoType === 0">自定义</el-tag>
          <el-tag v-else>外链</el-tag>
        </template>
      </el-table-column>

      <el-table-column align="center" label="发布时间" prop="releaseTime" />

      <el-table-column align="center" label="状态" prop="infoStatus">
        <template v-slot="scope">
          <el-tag v-if="scope.row.infoStatus === 1">已下架</el-tag>
          <el-tag v-else-if="filterRow(scope.row.releaseTime) === '已发布'">已发布</el-tag>
          <el-tag v-else-if="filterRow(scope.row.releaseTime) === '待发布'">待发布</el-tag>
        </template>
      </el-table-column>

      <el-table-column align="center" label="操作" width="200" class-name="small-padding fixed-width">
        <template v-slot="scope">
          <el-button
            v-if="scope.row.infoStatus == 1"
            type="primary"
            size="small"
            v-permission="['POST /admin/informationManage/upOrDownShelf']"
            @click="handleChangeStatus(scope.row, 1)">上架
          </el-button>
          <el-button
            v-if="scope.row.infoStatus == 1 || filterRow(scope.row.releaseTime) === '待发布'"
            v-permission="['POST /admin/informationManage/addOrUpdate']"
            type="primary"
            size="small"
            @click="handleEdit(scope.row)">编辑
          </el-button>
          <el-button
            v-else-if=" filterRow(scope.row.releaseTime) === '已发布'"
            type="danger"
            size="small"
            v-permission="['POST /admin/informationManage/upOrDownShelf']"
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
import { getChannelList, getList, upOrDownShelf } from '@/api/informationManage';
import { ElMessage, ElMessageBox } from 'element-plus';

export default {
  name: 'informationManage',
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
      getList(this.searchParams)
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
      router.push({ path: '/contentCenter/createInformation' });
    },
    handleEdit(row) {
      router.push({
        path: '/contentCenter/createInformation',
        query: { id: row.id },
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
      return '待发布';
    },
  },
};

</script>

<style scoped lang="scss">

</style>
