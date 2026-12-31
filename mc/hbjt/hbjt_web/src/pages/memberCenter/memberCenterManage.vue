<template>
  <div class="lz-pane">
    <el-form
      class="lz-query-criteria"
      :label-width="100"
      status-icon
      ref="listQuery"
      :model="listQuery">
      <el-form-item label="用户ID" prop="userId">
        <el-input v-clearEmoij v-model.trim="listQuery.userId" placeholder="请输入用户ID" maxlength="30" clearable />
      </el-form-item>
      <el-form-item label="CRM-ID" prop="crmId">
        <el-input v-clearEmoij v-model.trim="listQuery.crmId" placeholder="请输入CRM-ID" maxlength="30" clearable />
      </el-form-item>
      <el-form-item label="用户手机号" prop="mobile">
        <el-input v-clearEmoij v-model.trim="listQuery.mobile" placeholder="请输入用户手机号" @blur="listQuery.mobile = $event.target.value" onkeyup="value=value.replace(/[^0-9]/g,'')" maxlength="11" clearable />
      </el-form-item>
      <el-form-item label="用户性别" prop="gender">
        <el-select
          v-model="listQuery.gender"
          placeholder="请选择用户性别"
          clearable
        >
          <el-option
            v-for="item in genderOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="注册渠道" prop="gender">
        <el-select
          v-model="listQuery.channel"
          placeholder="请选择注册渠道"
          clearable
        >
          <el-option value="" label="全部" />
          <el-option
            v-for="item in channelOptions"
            :key="item.dictCode"
            :label="item.dictLable"
            :value="item.dictValue"
          />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="search">查询</el-button>
        <el-button @click="reset">重置</el-button>
      </el-form-item>
    </el-form>
    <!-- 查询结果 -->
    <el-table v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>

      <el-table-column align="center" min-width="80" label="用户ID" prop="id" />
      <el-table-column align="center" min-width="80" label="CRM-ID" prop="crmId">
        <template #default="scope">
          {{ formatValue(scope.row.crmId) }}
        </template>
      </el-table-column>

      <el-table-column align="center" label="头像" prop="avatar">
        <template v-slot="scope">
          <img v-if="scope.row.avatar" :src="scope.row.avatar" height="40" width="40" alt="" />
          <img v-else src="https://hbjt-test.oss-cn-beijing.aliyuncs.com/DefaultPicture/morentouxiang.png" height="40" width="40" alt="" />
        </template>
      </el-table-column>

      <el-table-column align="center" label="昵称" prop="nickname">
        <template #default="scope">
          {{ formatValue(scope.row.nickname) }}
        </template>
      </el-table-column>
      <el-table-column align="center" label="用户手机号" prop="mobile" />
      <el-table-column align="center" label="注册时间" prop="addTime" />
      <el-table-column align="center" label="注册渠道" prop="channel">
        <template #default="scope">
          <span v-if="scope.row.channel === '1'">交投小程序</span>
          <span v-if="scope.row.channel === '2'">油管公众号</span>
        </template>
      </el-table-column>
      <el-table-column align="center" label="性别" prop="gender">
        <template #default="scope">
          <span v-if="scope.row.gender === 0">未知</span>
          <span v-if="scope.row.gender === 1">男</span>
          <span v-if="scope.row.gender === 2">女</span>
        </template>
      </el-table-column>
      <el-table-column align="center" label="年龄" prop="age">
        <template #default="scope">
          {{ formatValue(scope.row.age) }}
        </template>
      </el-table-column>
      <el-table-column align="center" label="生日" prop="birthday">
        <template #default="scope">
          {{ formatValue(scope.row.birthday) }}
        </template>
      </el-table-column>
      <el-table-column align="center" label="操作" width="200" class-name="small-padding fixed-width">
        <template v-slot="scope">
          <el-button
            type="primary"
            size="small"
            v-permission="['GET /admin/memberCenter/getMyLoveCarList']"
            @click="toDetail(scope.row)">详情
          </el-button>
        </template>
      </el-table-column>
    </el-table>
    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNo"
      v-model:page-size="listQuery.pageSize"
      @pagination="getList" />
  </div>
</template>

<style scoped></style>

<script>
import { getList, getSelectInfo } from '@/api/memberCenterManage';

export default {
  name: 'memberCenterManage',
  data() {
    return {
      list: [],
      total: 0,
      selectType: 'registration_channel',
      listLoading: true,
      listQuery: {
        pageNo: 1,
        pageSize: 20,
        userId: null,
        crmId: null,
        mobile: '',
        gender: null,
        channel: '',
      },
      genderOptions: [
        {
          value: null,
          label: '全部',
        },
        {
          value: 0,
          label: '未知',
        }, {
          value: 1,
          label: '男',
        }, {
          value: 2,
          label: '女',
        }],
      channelOptions: [],
      detailDialogVisible: false,
      goodsDetail: '',
      orderDialogVisible: false,
      orderDetail: {
        orderDetailList: [],
      },
      refundDialogVisible: false,
      serveDialogVisible: false,
      logisticsDialogVisible: false,
      downloadLoading: false,
      shopDict: {},
      rowDetail: {},
      afterSaleType: 1,
      refundLoading: false,
    };
  },
  created() {
    this.getList();
    this.getSelectInfo();
  },
  methods: {
    toDetail(row) {
      this.$router.push({ path: '/memberCenter/memberCenterManageDetail', query: { userId: row.id } });
    },
    getList() {
      this.listLoading = true;
      getList(this.listQuery)
        .then((response) => {
          this.list = response.data.data.list;
          this.total = response.data.data.total;
          this.listLoading = false;
        })
        .catch(() => {
          this.list = [];
          this.total = 0;
          this.listLoading = false;
        });
    },
    search() {
      this.listQuery.pageNo = 1;
      this.getList();
    },
    getSelectInfo() {
      getSelectInfo({ dictType: this.selectType })
        .then((response) => {
          this.channelOptions = response.data.data;
        });
    },
    reset() {
      this.listQuery.userId = null;
      this.listQuery.crmId = null;
      this.listQuery.mobile = '';
      this.listQuery.gender = null;
      this.listQuery.channel = '';
      this.getList();
    },
    formatValue(val) {
      return !val ? '--' : val;
    },
  },
};
</script>
