<template>
  <div class="lz-pane">
    <el-form
      class="lz-query-criteria"
      :label-width="105"
      status-icon
      ref="listQuery"
      :model="listQuery">

      <el-form-item label="优惠券码：" prop="userId">
        <el-input v-clearEmoij v-model.trim="listQuery.cardId" oninput="value=value.replace(/[^\d]/g,'')" placeholder="请输入优惠券码" maxlength="10" clearable/>
      </el-form-item>

      <el-form-item label="用户手机号：" prop="phone">
        <el-input v-clearEmoij v-model.trim="listQuery.phoneNumber" oninput="value=value.replace(/[^\d]/g,'')" placeholder="请输入用户手机号" maxlength="11" clearable/>
      </el-form-item>

      <el-form-item label="核销状态：" prop="status">
        <el-select v-model="listQuery.checkStatus" placeholder="请选择" clearable>
          <el-option
            v-for="item in checkStatusOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"/>
        </el-select>
      </el-form-item>
      <el-form-item label="领取时间：" prop="collectionTime" style="min-width: 470px">
        <el-date-picker
          v-model="collectionTime"
          @change="collectionTimeChange"
          type="datetimerange"
          value-format="YYYY-MM-DD HH:mm:ss"
          range-separator="~"
          start-placeholder="开始日期"
          end-placeholder="结束日期"/>
      </el-form-item>

      <el-form-item label="核销时间：" prop="verificationTime" style="min-width: 470px">
        <el-date-picker
          v-model="verificationTime"
          @change="verificationTimeChange"
          type="datetimerange"
          value-format="YYYY-MM-DD HH:mm:ss"
          range-separator="~"
          start-placeholder="开始日期"
          end-placeholder="结束日期"/>
      </el-form-item>

      <div style="display: flex; margin-left: 20px">
        <el-button type="primary" @click="getTableData">查询</el-button>
        <el-button @click="reset">重置</el-button>
      </div>

    </el-form>

    <el-table class="tableData" v-loading="tableLoading" :data="tableData" element-loading-text="正在查询中。。。" border fit highlight-current-row>
      <el-table-column align="center" label="优惠券码ID" prop="cardId"/>
      <el-table-column align="center" label="用户ID" prop="userId"/>
      <el-table-column align="center" label="用户手机号" prop="mobile"/>
      <el-table-column align="center" label="领取时间" prop="acquireTime" min-width="150"/>
      <el-table-column align="center" label="优惠券码状态" prop="useStatus">
        <template v-slot="scope">
          <template v-if="Date.parse(scope.row.useEndTime) < new Date() && scope.row.useStatus == 1">已过期</template>
          <template v-else>
            <template v-for="item in checkStatusOptions" :key="item.value">
              <template v-if="scope.row.useStatus == item.value">{{ item.label }}</template>
            </template>
          </template>
        </template>
      </el-table-column>
      <el-table-column align="center" label="核销门店ID" prop="verificationShopId">
        <template v-slot="scope"> {{ scope.row.verificationShopId ? scope.row.verificationShopId : '--' }}</template>
      </el-table-column>
      <el-table-column align="center" label="核销门店名称" prop="verificationShopName">
        <template v-slot="scope"> {{ scope.row.verificationShopName ? scope.row.verificationShopName : '--' }}</template>

      </el-table-column>
      <el-table-column align="center" label="核销时间" prop="verificationTime" min-width="150">
        <template v-slot="scope"> {{ scope.row.verificationTime ? scope.row.verificationTime : '--' }}</template>

      </el-table-column>
      <el-table-column align="center" label="关联订单ID" prop="orderId">
        <template v-slot="scope"> {{ scope.row.orderId ? scope.row.orderId : '--' }}</template>

      </el-table-column>
      <el-table-column align="center" label="订单状态" prop="orderStatus">
        <template v-slot="scope">
          <template v-for="item in orderStatusOptions" :key="item.value" v-if="scope.row.orderStatus">
            <template v-if="scope.row.orderStatus == item.value">{{ item.label }}</template>
          </template>
          <template v-else>--</template>
        </template>
      </el-table-column>

    </el-table>

    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNo"
      v-model:page-size="listQuery.pageSize"
      @pagination="getTableData"/>

  </div>
</template>

<script>
import { getTableData, getThreeCouponRecord } from '@/api/coupon';

export default {
  name: 'collectionRecord',
  data() {
    return {
      listQuery: {
        cardCode: null,
        couponId: null,
        userId: null,
        phoneNumber: '',
        getStartTime: '',
        getEndTime: '',
        checkStatus: null,
        checkStartTime: '',
        checkEndTime: '',
        pageNo: 1,
        pageSize: 20,
      },
      checkStatusOptions: [{
        value: null,
        label: '全部',
      }, {
        value: 1,
        label: '待使用',
      }, {
        value: 2,
        label: '已使用',
      }, {
        value: 3,
        label: '已过期',
      }],
      collectionTime: '',
      verificationTime: '',

      // categoryOptions: [],
      // serviceOptions: [],
      // otherShopOptions: [],
      tableLoading: false,
      tableData: [],
      total: 0,
      orderStatusOptions: [{
        value: 0,
        label: '待付款',
      }, {
        value: 1,
        label: '已关闭',
      }, {
        value: 2,
        label: '已支付',
      }, {
        value: 3,
        label: '待使用',
      }, {
        value: 4,
        label: '已完成',
      }, {
        value: 5,
        label: '待退款',
      }, {
        value: 6,
        label: '已退款',
      }, {
        value: 7,
        label: '已拒绝退款',
      }],
    };
  },
  created() {
    this.getCouponId();
  },
  mounted() {
    this.getTableData();
  },
  methods: {
    getCouponId() {
      if (this.$route.query.id == null) {
        return;
      }
      this.listQuery.cardCode = this.$route.query.id;
    },

    collectionTimeChange(e) {
      this.listQuery.getStartTime = e[0];
      this.listQuery.getEndTime = e[1];
    },
    verificationTimeChange(e) {
      this.listQuery.checkStartTime = e[0];
      this.listQuery.checkEndTime = e[1];
    },
    getTableData() {
      this.tableLoading = true;
      getThreeCouponRecord(this.listQuery)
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
      this.listQuery.userId = null;
      this.listQuery.phoneNumber = '';
      this.collectionTime = '';
      this.listQuery.getStartTime = '';
      this.listQuery.getEndTime = '';
      this.listQuery.checkStatus = null;
      this.verificationTime = '';
      this.listQuery.checkStartTime = '';
      this.listQuery.checkEndTime = '';
      this.listQuery.pageNo = 1;
      this.listQuery.cardId = null;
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
