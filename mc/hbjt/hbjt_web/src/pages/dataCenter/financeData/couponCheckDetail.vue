<template>
  <div class="lz-pane">
    <el-form
      class="lz-query-criteria"
      :label-width="105"
      status-icon
      ref="listQuery"
      :model="listQuery">

      <el-form-item label="优惠券码ID" prop="id">
        <el-input v-clearEmoij v-model.trim="listQuery.id" placeholder="请输入优惠ID" maxlength="30" clearable />
      </el-form-item>

      <el-form-item label="用户手机号" prop="phone">
        <el-input v-clearEmoij v-model.trim="listQuery.phoneNumber" placeholder="请输入用户手机号" maxlength="30" clearable />
      </el-form-item>

      <el-form-item label="用户ID" prop="userId">
        <el-input v-clearEmoij v-model.trim="listQuery.userId" placeholder="请输入用户ID" maxlength="30" clearable />
      </el-form-item>

      <el-form-item label="门店" prop="shopId">
        <el-select v-model="listQuery.shopId" placeholder="请选择" clearable>
          <el-option :value="null" label="全部" />
          <el-option
            v-for="item in shopOptions"
            :key="item.id"
            :label="item.shopName"
            :value="item.id" />
        </el-select>
      </el-form-item>

      <el-form-item label="服务区" prop="serviceId">
        <el-select v-model="listQuery.serviceId" placeholder="请选择" clearable>
          <el-option :value="null" label="全部" />
          <el-option
            v-for="item in serviceOptions"
            :key="item.id"
            :label="item.serviceAreaName"
            :value="item.id" />
        </el-select>
      </el-form-item>

      <!--      <el-form-item label="券码状态" prop="checkStatus">-->
      <!--        <el-select v-model="listQuery.checkStatus" placeholder="请选择" clearable>-->
      <!--          <el-option :value="null" label="全部" />-->
      <!--          <el-option-->
      <!--            v-for="item in checkStatusOptions"-->
      <!--            :key="item.value"-->
      <!--            :label="item.label"-->
      <!--            :value="item.value" />-->
      <!--        </el-select>-->
      <!--      </el-form-item>-->

      <el-form-item label="订单状态" prop="orderStatus">
        <el-select v-model="listQuery.orderStatus" placeholder="请选择" clearable>
          <el-option :value="null" label="全部" />
          <el-option
            v-for="item in orderStatusOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value" />
        </el-select>
      </el-form-item>

      <el-form-item label="核销时间" prop="verificationTime" style="min-width: 470px">
        <el-date-picker
          style="width: 230px;"
          v-model="verificationTime"
          @change="verificationTimeChange"
          type="datetimerange"
          value-format="YYYY-MM-DD HH:mm:ss"
          range-separator="~"
          start-placeholder="开始日期"
          end-placeholder="结束日期" />
      </el-form-item>

      <div style="display: flex; margin-left: 20px">
        <el-button type="primary" @click="getTableData">查询</el-button>
        <el-button @click="reset">重置</el-button>
      </div>

    </el-form>

    <div style="margin: 10px 0"> {{ couponName }}</div>

    <el-table v-loading="tableLoading" :data="tableData" element-loading-text="正在查询中。。。" border fit highlight-current-row>
      <el-table-column align="center" label="优惠券码ID" prop="id" />
      <el-table-column align="center" label="用户ID" prop="userId" />
      <el-table-column align="center" label="用户手机号" prop="mobile" />
      <el-table-column align="center" label="领取时间" prop="acquireTime" />
      <!--      <el-table-column align="center" label="券码状态" prop="useStatus">-->
      <!--        <template v-slot="scope">-->
      <!--          <span v-if="Date.parse(scope.row.useEndTime) < new Date() && scope.row.useStatus == 1">已过期</span>-->
      <!--          <div v-else>-->
      <!--            <sapn v-for="item in checkStatusOptions" :key="item.value">-->
      <!--              <span v-if="scope.row.useStatus == item.value">{{ item.label }}</span>-->
      <!--            </sapn>-->
      <!--          </div>-->
      <!--        </template>-->
      <!--      </el-table-column>-->
      <el-table-column align="center" label="核销门店ID" prop="shopCode" />
      <el-table-column align="center" label="核销门店" prop="verificationShopName" />
      <el-table-column align="center" label="核销服务区" prop="serviceAreaName" />
      <el-table-column align="center" label="核销时间" prop="verificationTime" />
      <el-table-column align="center" label="关联订单ID" prop="orderId" >
        <template v-slot="scope">
          {{ scope.row.orderSource === 1 ? scope.row.otherOrderId : scope.row.orderId }}
        </template>
      </el-table-column>
      <el-table-column align="center" label="关联订单金额" prop="payAmt" />
      <el-table-column align="center" label="订单状态" prop="orderStatus">
        <template v-slot="scope">
          <sapn v-for="item in orderStatusOptions" :key="item.value">
            <span v-if="scope.row.orderStatus == item.value">{{ item.label }}</span>
          </sapn>
        </template>
      </el-table-column>

    </el-table>

    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNo"
      v-model:page-size="listQuery.pageSize"
      @pagination="getTableData" />

  </div>
</template>

<script>
import { serviceOptions } from '@/api/otherGoodsManage';
import { shopOptions } from '@/api/zbOrder';
import { getTableData } from '@/api/couponCheck';

export default {
  name: 'collectionRecord',
  data() {
    return {
      listQuery: {
        couponId: null,
        id: null,
        phoneNumber: '',
        userId: null,
        checkStartTime: '',
        checkEndTime: '',
        shopId: null,
        serviceId: null,
        checkStatus: null,
        orderStatus: null,
        pageNo: 1,
        pageSize: 20,
      },
      verificationTime: '',
      shopOptions: [],
      serviceOptions: [],
      checkStatusOptions: [{
        value: 1,
        label: '待使用',
      }, {
        value: 2,
        label: '已使用',
      }, {
        value: 3,
        label: '已过期',
      }],
      orderStatusOptions: [{
        value: 4,
        label: '已完成',
      }, {
        value: 6,
        label: '已退款',
      }],

      couponName: '',

      tableLoading: false,
      tableData: [],
      total: 0,
    };
  },
  created() {
    this.getCouponId();
    this.getServiceOptions();
    this.getShopOptions();
  },
  mounted() {
    this.getTableData();
  },
  methods: {
    getCouponId() {
      if (this.$route.query.id == null) {
        return;
      }
      this.listQuery.couponId = this.$route.query.id;
      this.couponName = this.$route.query.couponName;
    },

    verificationTimeChange(e) {
      this.listQuery.checkStartTime = e[0];
      this.listQuery.checkEndTime = e[1];
    },
    getShopOptions() {
      shopOptions({ type: 2 })
        .then((response) => {
          this.shopOptions = response.data.data;
        })
        .catch(() => {
          console.log('----请求失败----');
        });
    },
    getServiceOptions() {
      serviceOptions()
        .then((response) => {
          this.serviceOptions = response.data.data;
        })
        .catch(() => {
          console.log('----请求失败----');
        });
    },
    getTableData() {
      this.tableLoading = true;
      getTableData(this.listQuery)
        .then((response) => {
          this.tableData = response.data.data.records;
          this.total = response.data.data.total;
          this.tableLoading = false;
        })
        .catch(() => {
          this.tableData = [];
          this.total = 0;
          this.tableLoading = false;
        });
    },
    reset() {
      this.listQuery.id = null;
      this.listQuery.phoneNumber = '';
      this.listQuery.userId = null;
      this.listQuery.checkStartTime = '';
      this.listQuery.checkEndTime = '';
      this.listQuery.shopId = null;
      this.listQuery.serviceId = null;
      this.listQuery.checkStatus = null;
      this.listQuery.orderStatus = null;

      this.verificationTime = '';

      this.listQuery.pageNo = 1;
      this.getTableData();
    },

  },
};

</script>

<style lang="scss" scoped>
.pos-abs {
  position: absolute;
}

.pos-rlt {
  position: relative;
}

//水平居中
.center-horizontally {
  display: flex;
  align-items: center;
}

//垂直居中
.centre-horizontal {
  display: flex;
  flex-direction: column;
  align-items: center;
}

//水平垂直居中
.center-all {
  display: flex;
  align-items: center;
  justify-content: center;
}

//底部对齐
.bottom-align {
  display: flex;
  align-items: baseline;
}

.btns {
  margin: 20px;
}
</style>
