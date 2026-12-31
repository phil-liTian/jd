<template>
  <div class="lz-pane">
    <el-form
      class="lz-query-criteria"
      :label-width="100"
      status-icon
      ref="listQuery"
      :model="listQuery">
      <el-form-item label="门店名称" prop="shopName">
        <el-input v-clearEmoij v-model.trim="listQuery.shopName" placeholder="请输门店名称" maxlength="30" clearable />
      </el-form-item>
      <el-form-item label="服务区名称" prop="serviceAreaName">
        <el-input v-clearEmoij v-model.trim="listQuery.serviceAreaName" placeholder="请输入服务区名称" maxlength="30" clearable />
      </el-form-item>
      <el-form-item label="提供服务" prop="offerService">
        <el-input v-clearEmoij v-model.trim="listQuery.offerService" placeholder="请输入提供服务" maxlength="30" clearable />
      </el-form-item>
      <el-form-item label="管理员姓名" prop="realName">
        <el-input v-clearEmoij v-model.trim="listQuery.realName" placeholder="请输入管理员姓名" maxlength="30" clearable />
      </el-form-item>
      <el-form-item label="管理员电话" prop="phone">
        <el-input v-clearEmoij v-model.trim="listQuery.phone" placeholder="请输入管理员电话" @blur="listQuery.phone = $event.target.value" onkeyup="value=value.replace(/[^0-9]/g,'')" maxlength="11" clearable />
      </el-form-item>
      <div style="display: flex; margin: 0 20px">
        <el-button type="primary" @click="search">查询</el-button>
        <el-button @click="reset">重置</el-button>
      </div>
      <div style="color:red;line-height: 32px;height: 32px">说明：一个门店只可添加一个管理员，一个管理员可管理多家门店</div>

      <el-table style="margin-top: 10px" v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>
        <el-table-column align="center" min-width="80" label="门店ID" prop="id" />
        <el-table-column align="center" min-width="80" label="商业ERP编码" prop="shopCode" />
        <el-table-column align="center" label="门店名称" prop="shopName" />
        <el-table-column align="center" label="门店电话" prop="phone" />
        <el-table-column align="center" label="经营方式" prop="">自营</el-table-column>
        <el-table-column align="center" label="门店类型" prop="serviceTypeName" />
        <el-table-column align="center" label="合作单位" prop="cooperator">
          <template v-slot="scope">
            {{ scope.row.cooperator || '-' }}
          </template>
        </el-table-column>
        <el-table-column align="center" label="所在服务区名称" prop="serviceAreaName" />
        <el-table-column align="center" label="门店提供服务" prop="offerService" />
        <el-table-column align="center" label="营业时间" prop="openingHours" />
        <el-table-column align="center" label="是否24小时" prop="isAllDay">
          <template v-slot="scope">
            <span>
              {{ scope.row.isAllDay == 0 ? '否' : '是' }}
            </span>
          </template>
        </el-table-column>
        <el-table-column align="center" label="门店简介" prop="introduction">
          <template v-slot="scope">
            {{ scope.row.introduction || '-' }}
          </template>
        </el-table-column>
        <el-table-column align="center" label="门店管理员" prop="username">
          <template #header>
            <div style="background-color: #d9011c;color: #ffffff">门店管理员</div>
          </template>
        </el-table-column>
        <el-table-column align="center" label="真实姓名" prop="realName">
          <template #header>
            <div style="background-color: #d9011c;color: #ffffff">真实姓名</div>
          </template>
        </el-table-column>
        <el-table-column style="background-color: #2d2d2d" align="center" label="联系电话" prop="phone">
          <template #header>
            <div style="background-color: #d9011c;color: #ffffff">联系电话</div>
          </template>
        </el-table-column>
      </el-table>
    </el-form>
    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNum"
      v-model:page-size="listQuery.pageSize"
      @pagination="getList" />
  </div>
</template>

<style scoped></style>

<script>
import { getList } from '../../api/shopManager';

export default {
  name: 'shopManager',
  data() {
    return {
      list: [],
      total: 0,
      listLoading: true,
      listQuery: {
        pageNum: 1,
        pageSize: 20,
        shopName: '',
        serviceAreaName: '',
        offerService: '',
        realName: '',
        phone: '',
        shopIds: [],
      },
    };
  },
  created() {
    this.getList();
  },
  methods: {
    getList() {
      this.listLoading = true;
      getList(this.listQuery)
        .then((response) => {
          this.list = response.data.data.records;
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
      this.listQuery.pageNum = 1;
      this.getList();
    },
    reset() {
      this.listQuery.shopName = '';
      this.listQuery.serviceAreaName = '';
      this.listQuery.offerService = '';
      this.listQuery.realName = '';
      this.listQuery.phone = '';
      this.getList();
    },
  },
};
</script>
