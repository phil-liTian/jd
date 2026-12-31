<template>
  <div class="lz-pane">
    <el-form
      :inline="true">
      <el-form-item>
        <el-input v-clearEmoij v-model.trim="searchParams.infoName" style="width: 200px" clearable placeholder="请输入标题" maxlength="30" show-word-limit />
      </el-form-item>
      <el-form-item>
        <el-select v-model="searchParams.jumpType" style="width: 200px" placeholder="跳转方式" clearable>
          <el-option value="2" label="小程序">小程序</el-option>
          <el-option value="1" label="链接">链接</el-option>
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-select clearable v-model="searchParams.activityStatus" style="width: 200px" placeholder="选择状态">
          <el-option value=null label="全部" />
          <el-option value="1" label="未开始" />
          <el-option value="2" label="进行中" />
          <el-option value="3" label="已结束" />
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
          @click="handleCreate">新建活动
        </el-button>
      </el-form-item>
    </el-form>

    <el-table v-loading="tableLoading" :data="tableData" element-loading-text="正在查询中。。。" border fit highlight-current-row>

      <el-table-column align="center" label="编号" prop="id" />
      <el-table-column align="center" label="活动标题" prop="infoName" />

      <el-table-column align="center" label="封面缩略图" prop="infoCover">
        <template v-slot="scope">
          <el-image v-if="scope.row.infoCover" :src="scope.row.infoCover" style="width: 100px; height: 60px" alt="" fit="cover" />
        </template>
      </el-table-column>

      <el-table-column align="center" label="跳转方式" prop="jumpType">
        <template v-slot="scope">
          <span v-if="scope.row.jumpType == 2">小程序</span>
          <span v-else-if="scope.row.jumpType == 1">链接</span>
        </template>
      </el-table-column>
      <el-table-column align="center" label="跳转链接">
        <template v-slot="scope">
          <span v-if="scope.row.jumpType == 2">{{scope.row.appPath}}</span>
          <span v-else-if="scope.row.jumpType == 1">{{scope.row.infoLink}}</span>
        </template>
      </el-table-column>
      <el-table-column align="center" label="开始时间" prop="startTime" />
      <el-table-column align="center" label="结束时间" prop="endTime">
        <template v-slot="scope">
          <div>{{scope.row.endTime ? scope.row.endTime : '--'}}</div>
        </template>
      </el-table-column>
      <el-table-column align="center" label="更新时间" prop="updateTime" />
      <el-table-column align="center" label="状态" prop="activityStatus">
        <template v-slot="scope">
          <el-tag v-if="scope.row.activityStatus === 1">未开始</el-tag>
          <el-tag v-else-if="scope.row.activityStatus === 2">进行中</el-tag>
          <el-tag v-else-if="scope.row.activityStatus === 3">已结束</el-tag>
        </template>
      </el-table-column>

      <el-table-column align="center" label="操作" width="200" class-name="small-padding fixed-width">
        <template v-slot="scope">
          <el-button
            type="primary"
            size="small"
            @click="handleEdit(scope.row, 'view')">查看
          </el-button>
          <el-button
            type="primary"
            size="small"
            v-permission="['POST /admin/informationManage/addOrUpdate']"
            @click="handleEdit(scope.row, 'edit')">编辑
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
import { getChannelList, getActivityList, upOrDownShelf } from '@/api/informationManage';

export default {
  name: 'informationManage',
  data() {
    return {
      channelSelectList: [],
      searchParams: { // 搜索条件参数
        channelCode: '3',
        infoName: '',
        jumpType: '',
        activityStatus: '',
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
          this.channelSelectList = res.data.data;
        })
        .catch((res) => {
          console.log('catch');
        });
    },
    getTableData() {
      this.tableLoading = true;
      getActivityList(this.searchParams)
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
      this.searchParams.jumpType = '';
      this.searchParams.activityStatus = '';
      this.getTableData();
    },
    handleCreate() {
      router.push({ path: '/contentCenter/createActivity' });
    },
    handleEdit(row, type) {
      router.push({
        path: '/contentCenter/createActivity',
        query: { id: row.id, type },
      });
    },
    handleChangeStatus(row, type) {
      upOrDownShelf(row, type)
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
    filterRow(val) {
      const newDate = new Date().getTime();
      const selectDate = new Date(val).getTime();
      if (newDate > selectDate) {
        return '进行中';
      }
      return '未开始';
    },
  },
};

</script>

<style scoped lang="scss">

</style>
