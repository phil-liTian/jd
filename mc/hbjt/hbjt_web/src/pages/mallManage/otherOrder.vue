<template>
  <div class="lz-pane">
    <el-form
      class="lz-query-criteria"
      :label-width="100"
      status-icon
      ref="listQuery"
      :model="listQuery">
      <el-form-item label="订单ID" prop="orderId">
        <el-input v-clearEmoij v-model.trim="listQuery.orderId" oninput="value=value.replace(/[^\d]/g,'')" placeholder="请输入订单ID" maxlength="30" clearable />
      </el-form-item>
      <el-form-item label="支付渠道" prop="payChannel">
        <el-select
          v-model="listQuery.payChannel"
          placeholder="请选择支付渠道"
          clearable
        >
          <el-option
            v-for="item in payChannelOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="订单状态" prop="status">
        <el-select
          v-model="listQuery.status"
          placeholder="请选择订单状态"
          clearable
        >
          <el-option
            v-for="item in orderStatusOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="订单业态" prop="businessType">
        <el-select
          v-model="listQuery.businessType"
          placeholder="请选择订单业态"
          clearable
        >
          <el-option
            v-for="item in businessTypeOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="用户ID" prop="userId">
        <el-input v-clearEmoij v-model.trim="listQuery.userId" oninput="value=value.replace(/[^\d]/g,'')" placeholder="请输入用户ID" maxlength="30" clearable />
      </el-form-item>

      <el-form-item label="所属服务区" prop="serviceAreaId">
        <el-select :loading="serviceAreaLoading" v-model="listQuery.serviceAreaId" filterable @click="getServiceArea" placeholder="请选择服务区">
          <el-option
            v-for="item in serviceAreaOptions"
            :key="item.id"
            :label="item.serviceAreaName"
            :value="item.id" />
        </el-select>
      </el-form-item>
      <el-form-item label="所属门店" prop="serviceAreaId">
        <el-select :loading="shopLoading" v-model="listQuery.shopId" filterable @click="getShop" placeholder="请选择门店">
          <el-option
            v-for="item in shopOptions"
            :key="item.id"
            :label="item.shopName"
            :value="item.id" />
        </el-select>
      </el-form-item>
      <el-form-item label="订单支付时间" prop="payTime" style="min-width: 470px">
        <el-date-picker
          v-model="value1"
          type="datetimerange"
          range-separator="~"
          value-format="YYYY-MM-DD HH:mm:ss"
          start-placeholder="开始时间"
          @change='dateChange'
          end-placeholder="结束时间" />
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="search">查询</el-button>
        <el-button @click="reset">重置</el-button>
      </el-form-item>

      <el-table v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>
        <el-table-column type="expand">
          <template v-slot="scope">
            <el-table v-loading="listLoading" :data="scope.row.goodsList" element-loading-text="正在查询中。。。" border fit highlight-current-row>
              <el-table-column align="center" min-width="80" label="商品id" prop="goodsId" />
              <el-table-column align="center" label="商品名称" prop="goodsTitle" />
              <el-table-column align="center" label="应付单价" prop="goodsPrice" />
              <el-table-column align="center" label="商品数量" prop="goodsCount" />
              <el-table-column align="center" label="商品销售额" prop="goodsSalesAmt" />
              <el-table-column align="center" label="商品优惠额" prop="goodsDiscountAmt">
                <template v-slot="scope">
                  {{ scope.row.goodsDiscountAmt || '-' }}
                </template>
              </el-table-column>
              <el-table-column align="center" label="商品实付额" prop="goodsPayAmt" />
              <el-table-column align="center" label="实付单价" prop="goodsPayPrice" />
            </el-table>
          </template>
        </el-table-column>
        <el-table-column align="center" min-width="80" label="订单ID" prop="id" />
        <el-table-column align="center" label="订单来源" prop="orderSource">
          <template v-slot="scope">
            <span v-if="scope.row.orderSource === 0">
              楚道驿小程序
            </span>
            <span v-if="scope.row.orderSource === 1">
              线下优惠券核销
            </span>
          </template>
        </el-table-column>
        <el-table-column align="center" label="订单业态" prop="businessType">
          <template v-slot="scope">
            {{ scope.row.businessType == 5 ? '餐饮' : '--' }}
          </template>
        </el-table-column>
        <el-table-column align="center" label="用户ID" prop="userId" />
        <el-table-column align="center" label="订单金额" prop="orderAmt" />
        <el-table-column align="center" label="优惠金额" prop="discountAmt" />
        <el-table-column align="center" label="实付金额" prop="payAmt" />
        <el-table-column align="center" label="支付时间" prop="payTime">
          <template v-slot="scope">
            {{ scope.row.payTime || '-' }}
          </template>
        </el-table-column>
        <el-table-column align="center" label="完成时间" prop="completeTime">
          <template v-slot="scope">
            {{ scope.row.completeTime || '-' }}
          </template>
        </el-table-column>
        <el-table-column align="center" label="支付渠道" prop="payChannel">
          <template v-slot="scope">
            <span v-if="scope.row.payChannel === '' || scope.row.payChannel === null">
              -
            </span>
            <span v-if="scope.row.payChannel === 0">
              微信
            </span>
            <span v-if="scope.row.payChannel === 1">
              支付宝
            </span>
            <span v-if="scope.row.payChannel === 2">
              银联
            </span>
            <span v-if="scope.row.payChannel === 3">
              现金
            </span>
            <span v-if="scope.row.payChannel === 4">
              其他
            </span>
          </template>
        </el-table-column>
        <el-table-column align="center" label="订单状态" prop="status">
          <template v-slot="scope">
            <span v-if="scope.row.status === 0">
              待付款
            </span>
            <span v-if="scope.row.status === 1">
              已关闭
            </span>
            <span v-if="scope.row.status === 2">
              已支付
            </span>
            <span v-if="scope.row.status === 3">
              待使用
            </span>
            <span v-if="scope.row.status === 4">
              已完成
            </span>
            <span v-if="scope.row.status === 5">
              待退款
            </span>
            <span v-if="scope.row.status === 6">
              已退款
            </span>
            <span v-if="scope.row.status === 7">
              已拒绝退款
            </span>
          </template>
        </el-table-column>
        <el-table-column align="center" label="所属服务区" prop="serviceAreaName" />
        <el-table-column align="center" label="所属门店" prop="shopName" />
        <el-table-column align="center" label="操作" width="200" class-name="small-padding fixed-width">
          <template v-slot="scope">
            <el-button
              type="primary"
              size="small"
              @click="toDetail(scope.row)">详情
            </el-button>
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

<style scoped>

</style>

<script>
import { getList, serviceAreaOptions, shopOptions } from '../../api/otherOrder';

export default {
  name: 'shopManager',
  data() {
    return {
      list: [],
      total: 0,
      listLoading: true,
      serviceAreaLoading: false,
      shopLoading: false,
      listQuery: {
        pageNum: 1,
        pageSize: 20,
        orderType: 2,
        orderId: null,
        payChannel: null,
        status: null,
        userId: null,
        payTimeStart: null,
        payTimeEnd: null,
        orderSource: null,
        businessType: null,
        serviceAreaId: null,
        shopId: null,
      },
      serviceAreaOptions: [],
      shopOptions: [],
      value1: [],
      payChannelOptions: [
        {
          value: null,
          label: '全部',
        },
        {
          value: 0,
          label: '微信',
        }, {
          value: 1,
          label: '支付宝',
        }, {
          value: 2,
          label: '银联',
        }, {
          value: 3,
          label: '现金',
        }, {
          value: 4,
          label: '其他',
        }],
      orderStatusOptions: [
        {
          value: null,
          label: '全部',
        },
        {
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
        }],
      orderSourceOptions: [
        {
          value: null,
          label: '全部',
        },
        {
          value: 0,
          label: '楚道驿小程序',
        }, {
          value: 1,
          label: '线下优惠券核销',
        }],
      businessTypeOptions: [
        {
          value: null,
          label: '全部',
        },
        {
          value: 5,
          label: '餐饮',
        }],
    };
  },
  created() {
    this.getList();
  },
  methods: {
    toDetail(row) {
      this.$router.push({
        path: '/mallManage/otherOrderDetail',
        query: { id: row.id },
      });
    },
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
      this.listQuery.orderId = null;
      this.listQuery.payChannel = null;
      this.listQuery.status = null;
      this.listQuery.userId = null;
      this.listQuery.payTimeStart = null;
      this.listQuery.payTimeEnd = null;
      this.value1 = [];
      this.listQuery.orderSource = null;
      this.listQuery.businessType = null;
      this.listQuery.serviceAreaId = null;
      this.listQuery.shopId = null;
      this.getList();
    },
    dateChange(e) {
      this.listQuery.payTimeStart = e[0].toString();
      this.listQuery.payTimeEnd = e[1].toString();
    },
    getServiceArea() {
      this.serviceAreaLoading = true;
      serviceAreaOptions()
        .then((response) => {
          this.serviceAreaOptions = response.data.data;
        })
        .finally(() => {
          this.serviceAreaLoading = false;
        });
    },
    getShop() {
      this.shopLoading = true;
      shopOptions({ type: 5 })
        .then((response) => {
          this.shopOptions = response.data.data;
        })
        .finally(() => {
          this.shopLoading = false;
        });
    },
  },
};
</script>
