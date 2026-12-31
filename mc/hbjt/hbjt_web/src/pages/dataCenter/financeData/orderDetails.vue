<template>
  <div class="lz-pane">
    <el-form :inline="true" class="lz-query-criteria" :label-width="90" @submit.prevent>

      <el-form-item label="订单ID" prop="orderId">
        <el-input v-clearEmoij v-model.trim="listQuery.orderId" oninput="value=value.replace(/[^\d]/g,'')" placeholder="请输入订单id" maxlength="20" clearable />
      </el-form-item>
      <el-form-item label="用户ID" prop="userId">
        <el-input v-clearEmoij v-model.trim="listQuery.userId" oninput="value=value.replace(/[^\d]/g,'')" placeholder="请输入用户id" maxlength="30" clearable />
      </el-form-item>
      <el-form-item label="门店" prop="shopId">
        <el-select :loading="shopLoading" v-clearEmoij v-model.trim="listQuery.shopId" filterable @click="getShop" placeholder="请选择门店">
          <el-option
            v-for="item in shopOptions"
            :key="item.id"
            :label="item.shopName"
            :value="item.id" />
        </el-select>
      </el-form-item>
      <el-form-item label="服务区" prop="serviceAreaId">
        <el-select :loading="serviceAreaLoading" v-clearEmoij v-model.trim="listQuery.serviceAreaId" filterable @click="getServiceArea" placeholder="请选择服务区">
          <el-option
            v-for="item in serviceAreaOptions"
            :key="item.id"
            :label="item.serviceAreaName"
            :value="item.id" />
        </el-select>
      </el-form-item>
      <el-form-item label="订单来源" prop="orderSource">
        <el-select v-model="listQuery.orderSource">
          <el-option label="全部" value='' />
          <el-option label="楚道驿小程序" value='0' />
          <el-option label="线下优惠券核销" value='1' />
        </el-select>
      </el-form-item>
      <el-form-item label="订单业态" prop="businessType">
        <el-select v-model="listQuery.businessType">
          <el-option label="全部" value='' />
          <el-option label="自营商超" value='2' />
          <el-option label="能源" value='1' />
          <el-option label="餐饮" value='5' />
          <el-option label="住宿" value='6' />
        </el-select>
      </el-form-item>
      <el-form-item label="订单状态" prop="orderStatus">
        <el-select v-model="listQuery.orderStatus">
          <el-option label="全部" value='' />
          <el-option label="待付款" value='0' />
          <el-option label="已关闭" value='1' />
          <el-option label="已支付" value='2' />
          <el-option label="待使用" value='3' />
          <el-option label="已完成" value='4' />
          <el-option label="待退款" value='5' />
          <el-option label="已退款" value='6' />
        </el-select>
      </el-form-item>

      <el-form-item label="支付渠道" prop="payChannel">
        <el-select v-model="listQuery.payChannel">
          <el-option label="全部" value='' />
          <el-option label="微信" value='0' />
          <el-option label="支付宝" value='1' />
          <el-option label="银联" value='2' />
          <el-option label="现金" value='3' />
          <el-option label="其他" value='4' />
        </el-select>
      </el-form-item>
      <el-form-item label="支付时间" prop="payTime" style="min-width: 470px">
        <el-date-picker
          v-model="value1"
          type="datetimerange"
          range-separator="~"
          value-format="YYYY-MM-DD HH:mm:ss"
          start-placeholder="开始时间"
          @change='dateChange'
          end-placeholder="结束时间" />
      </el-form-item>
      <div style="display: flex; margin-left: 20px">
        <el-button type="primary" @click="search">查询</el-button>
        <el-button @click="reset">重置</el-button>
        <el-button type="primary" @click="exportData" :loading="exportLoading" v-permission="['POST /admin/order/orderDetailsExport']">导出</el-button>
      </div>

    </el-form>

    <!--    销售额数据展示卡片-->
    <div style="display: flex; height: 150px;margin-top: 20px">
      <el-card class="box-card" shadow="hover">
        <div style="float: right">
          <el-popover
            placement="top"
            trigger="hover"
            content="已支付、待使用、已完成的订单的应付金额之和">
            <template #reference>
              <el-icon size="20" color="gray">
                <QuestionFilled />
              </el-icon>
            </template>
          </el-popover>
        </div>
        <div class="box-card-in">
          <h1>{{ this.orderAmtSum }}元</h1>
          <h3>订单总销售额</h3>
        </div>
      </el-card>

      <el-card class="box-card" shadow="hover">
        <div style="float: right">
          <el-popover
            placement="top"
            trigger="hover"
            content="已支付、待使用、已完成的订单的优惠金额之和">
            <template #reference>
              <el-icon size="20" color="gray">
                <QuestionFilled />
              </el-icon>
            </template>
          </el-popover>
        </div>
        <div class="box-card-in">
          <h1>{{ this.orderDiscountAmtSum }}元</h1>
          <h3>订单总优惠额</h3>
        </div>
      </el-card>
      <el-card class="box-card" shadow="hover">
        <div style="float: right">
          <el-popover
            placement="top"
            trigger="hover"
            content="已支付、待使用、已完成的订单的实付金额之和">
            <template #reference>
              <el-icon size="20" color="gray">
                <QuestionFilled />
              </el-icon>
            </template>
          </el-popover>
        </div>
        <div class="box-card-in">
          <h1>{{ this.orderPayAmtSum }}元</h1>
          <h3>订单总实付额</h3>
        </div>
      </el-card>
    </div>

    <el-table style="margin-top: 20px" v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>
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
          <span v-if="scope.row.businessType === 1">
            能源加油站
          </span>
          <span v-if="scope.row.businessType === 2">
            自营商超
          </span>
          <span v-if="scope.row.businessType === 5">
            餐饮
          </span>
          <span v-if="scope.row.businessType === 6">
            住宿
          </span>
        </template>
      </el-table-column>
      <el-table-column align="center" label="服务区" prop="serviceAreaName" />
      <el-table-column align="center" label="门店" prop="shopName" />
      <el-table-column align="center" label="用户ID" prop="userId" />
      <el-table-column align="center" label="订单金额" prop="orderAmt" />
      <el-table-column align="center" label="订单优惠金额" prop="discountAmt">
        <template v-slot="scope">
          {{ scope.row.discountAmt || '-' }}
        </template>
      </el-table-column>
      <el-table-column align="center" label="优惠券名称" prop="couponTitle">
        <template v-slot="scope">
          {{ scope.row.couponTitle || '-' }}
        </template>
      </el-table-column>
      <el-table-column align="center" label="优惠券码ID" prop="couponId">
        <template v-slot="scope">
          {{ scope.row.couponId || '-' }}
        </template>
      </el-table-column>
      <el-table-column align="center" label="订单实付金额" prop="payAmt" />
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
    </el-table>

    <!--    分页模块-->
    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNum"
      v-model:page-size="listQuery.pageSize"
      @pagination="getList" />
  </div>

</template>

<style lang="scss" scoped>
.box-card {
  width: 300px;
  margin-left: 10px;

  .box-card-in {
    text-align: center;
  }

}
</style>

<script>
import { getList, orderDetailsExportData } from '@/api/orderDetails';
import { downloadBlob } from '@/api/exportUtil';
import { serviceAreaOptions, shopOptions } from '../../../api/zbOrder';

export default {
  name: 'goodsSalesDetails',
  data() {
    return {
      listQuery: {
        pageNum: 1,
        pageSize: 20,
        orderId: null,
        userId: null,
        shopId: null,
        serviceAreaId: null,
        orderSource: '',
        businessType: '',
        orderStatus: '',
        payTimeStart: null,
        payTimeEnd: null,
        payChannel: '',
      },
      value1: [],
      serviceAreaLoading: false,
      shopLoading: false,
      serviceAreaOptions: [],
      shopOptions: [],
      list: [],
      total: 0,
      listLoading: false,
      orderAmtSum: 0.00,
      orderDiscountAmtSum: 0.00,
      orderPayAmtSum: 0.00,
      exportLoading: false,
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
          this.orderAmtSum = response.data.data.orderAmtSum;
          this.orderDiscountAmtSum = response.data.data.orderDiscountAmtSum;
          this.orderPayAmtSum = response.data.data.orderPayAmtSum;
          this.list = response.data.data.orderList.records;
          this.total = response.data.data.orderList.total;
          this.listLoading = false;
        })
        .catch(() => {
          this.list = [];
          this.total = 0;
          this.listLoading = false;
        });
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
      shopOptions({ type: 0 })
        .then((response) => {
          this.shopOptions = response.data.data;
        })
        .finally(() => {
          this.shopLoading = false;
        });
    },
    dateChange(e) {
      this.listQuery.payTimeStart = e[0].toString();
      this.listQuery.payTimeEnd = e[1].toString();
    },
    search() {
      this.listQuery.pageNum = 1;
      this.getList();
    },
    reset() {
      this.listQuery.orderId = null;
      this.listQuery.userId = null;
      this.listQuery.shopId = '';
      this.listQuery.serviceAreaId = '';
      this.listQuery.orderSource = '';
      this.listQuery.businessType = '';
      this.listQuery.orderStatus = '';
      this.listQuery.payTimeStart = null;
      this.listQuery.payTimeEnd = null;
      this.value1 = [];
      this.listQuery.payChannel = '';
      this.listQuery.pageNum = 1;
      this.getList();
    },
    exportData() {
      this.exportLoading = true;
      orderDetailsExportData(this.listQuery)
        .then((response) => {
          downloadBlob(response.data, response);
          this.exportLoading = false;
        })
        .catch(() => {
          this.exportLoading = false;
          console.log('失败');
        });
    },

  },
};

</script>
