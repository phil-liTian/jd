<template>
  <div class="lz-pane">
    <!--    查找条件及按钮模块-->
    <el-form :inline="true" class="lz-query-criteria" :label-width="100" @submit.prevent>

      <el-form-item label="优惠券名称" prop="couponName">
        <el-input v-clearEmoij v-model.trim="listQuery.couponName" placeholder="请输入优惠券名称" maxlength="30" clearable />
      </el-form-item>

      <el-form-item label="优惠券批次ID" prop="couponId">
        <el-input v-clearEmoij v-model.trim="listQuery.couponId" placeholder="请输入优惠券批次ID" maxlength="20" clearable />
      </el-form-item>

      <el-form-item label="可用业态" prop="businessType">
        <el-select placeholder="请选择商品状态" v-model.trim="listQuery.businessType" style="width: 250px">
          <el-option
            v-for="item in businessTypeOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>

      <el-form-item label="优惠方式" prop="couponType">
        <el-select placeholder="请选择商品状态" v-model.trim="listQuery.couponType" style="width: 250px">
          <el-option
            v-for="item in couponTypeOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>

      <el-form-item label="核销方式" prop="checkType">
        <el-select placeholder="请选择商品状态" v-model.trim="listQuery.checkType" style="width: 250px">
          <el-option
            v-for="item in checkTypeOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>

      <div style="display: flex; margin-left: 20px">
        <el-button type="primary" @click="search">查询</el-button>
        <el-button @click="reset">重置</el-button>
        <el-button type="primary" @click="exportData" :loading="exportLoading">导出</el-button>
      </div>

    </el-form>

    <!--    销售额数据展示卡片-->
    <div style="display: flex; height: 150px;margin-top: 20px" v-loading="showTotalDataLoading">
      <el-card class="box-card" shadow="hover">
        <div style="float: right">
          <el-popover
            placement="top"
            trigger="hover"
            content="已经发放出去 的优惠券成本总额">
            <template #reference>
              <el-icon size=20 color="gray">
                <QuestionFilled />
              </el-icon>
            </template>
          </el-popover>
        </div>
        <div class="box-card-in">
          <h1 v-if="showTotalData.budgetAmount != null">{{ showTotalData.budgetAmount }}元</h1>
          <h1 v-else>0元</h1>
          <h3>优惠券预算总额</h3>
        </div>
      </el-card>

      <el-card class="box-card" shadow="hover">
        <div style="float: right">
          <el-popover
            placement="top"
            trigger="hover"
            content="实际被使用的优惠总额，包括已完成订单">
            <template #reference>
              <el-icon size=20 color="gray">
                <QuestionFilled />
              </el-icon>
            </template>
          </el-popover>
        </div>
        <div class="box-card-in">
          <h1 v-if="showTotalData.totalCost != null">{{ showTotalData.totalCost }}元</h1>
          <h1 v-else>0元</h1>
          <h3>优惠券实际成本额</h3>
        </div>
      </el-card>
      <el-card class="box-card" shadow="hover">
        <div style="float: right">
          <el-popover
            placement="top"
            trigger="hover"
            content="已使用优惠券的订单总额，包括已完成订单">
            <template #reference>
              <el-icon size=20 color="gray">
                <QuestionFilled />
              </el-icon>
            </template>
          </el-popover>
        </div>
        <div class="box-card-in">
          <h1 v-if="showTotalData.totalLinkedOrder != null">{{ showTotalData.totalLinkedOrder }}元</h1>
          <h1 v-else>0元</h1>
          <h3>实际关联订单额</h3>
        </div>
      </el-card>
    </div>

    <!-- 查询结果 -->
    <el-table style="margin-top: 20px" v-loading="tableLoading" :data="tableData" element-loading-text="正在查询中。。。" border fit highlight-current-row>

      <el-table-column align="center" label="优惠券名称" prop="couponName" />

      <el-table-column align="center" label="优惠券批次ID" prop="couponId" />

      <el-table-column align="center" label="可用业态" prop="businessType" />

      <el-table-column align="center" label="优惠方式" prop="couponType" />

      <el-table-column align="center" label="核销方式" prop="checkType" />

      <el-table-column align="center" label="优惠券门槛" prop="min" />

      <el-table-column align="center" label="优惠券面额/折扣" prop="discountOrOnSale" />

      <el-table-column align="center" label="预算总额" prop="budgetAmount" />

      <el-table-column align="center" label="实际成本" prop="sumPayAmt" />

      <el-table-column align="center" label="成本归属1" prop="costId1Name" />

      <el-table-column align="center" label="归属1分摊比例" prop="costId1Ratio" />

      <el-table-column align="center" label="归属1分摊金额" prop="costId1Money" />

      <el-table-column align="center" label="成本归属2" prop="costId2Name" />

      <el-table-column align="center" label="归属2分摊比例" prop="costId2Ratio" />

      <el-table-column align="center" label="归属2分摊金额" prop="costId2Money" />

      <el-table-column align="center" label="关联订单额" prop="sumDiscountAmt" />

      <el-table-column align="center" label="操作" prop="">
        <template v-slot="scope">
          <el-button type="primary" size="small" @click="toCheckDetail(scope.row)">核销明细</el-button>
        </template>
      </el-table-column>

    </el-table>

    <!--    分页模块-->
    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNo"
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

import { downloadBlob } from '@/api/exportUtil';
import { couponDetailsExportData, getCouponTotal, getList } from '@/api/couponDetails';
import router from '@/router';

export default {
  name: 'couponDetails',
  data() {
    return {
      businessTypeOptions: [
        {
          value: null,
          label: '全部',
        }, {
          value: 1,
          label: '自营商超',
        }, {
          value: 2,
          label: '能源加油',
        }, {
          value: 101,
          label: '能源便利店',
        }],
      couponTypeOptions: [
        {
          value: null,
          label: '全部',
        }, {
          value: 0,
          label: '满减券',
        }, {
          value: 1,
          label: '满折券',
        }],
      checkTypeOptions: [
        {
          value: null,
          label: '全部',
        }, {
          value: 1,
          label: '线上',
        }, {
          value: 2,
          label: '线下',
        }],
      listQuery: {
        pageNum: 1,
        pageSize: 20,
        couponId: '',
        couponName: '',
        businessType: null,
        couponType: null,
        checkType: null,
      },

      tableData: [],
      total: 0,
      tableLoading: false,

      showTotalDataLoading: false,
      showTotalData: {
        budgetAmount: 0,
        totalCost: 0,
        totalLinkedOrder: 0,
      },

      exportLoading: false,

    };
  },
  created() {
    this.search();
  },
  methods: {
    search() {
      this.getShowTotalData();
      this.getList();
    },
    getList() {
      this.tableLoading = true;
      getList(this.listQuery)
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
      this.listQuery.couponName = '';
      this.listQuery.couponId = '';
      this.listQuery.businessType = null;
      this.listQuery.couponType = null;
      this.listQuery.checkType = null;
      this.listQuery.pageNum = 1;
      this.search();
    },
    exportData() {
      this.exportLoading = true;
      couponDetailsExportData(this.listQuery)
        .then((response) => {
          downloadBlob(response.data, response);
          this.exportLoading = false;
        })
        .catch(() => {
          this.exportLoading = false;
          console.log('失败');
        });
    },

    getShowTotalData() {
      this.showTotalDataLoading = true;
      getCouponTotal(this.listQuery)
        .then((response) => {
          if (response.data.data === null) {
            this.resetShowData();
          } else {
            this.showTotalData = response.data.data;
          }
          this.showTotalDataLoading = false;
        })
        .catch(() => {
          console.log('----catch------');
        });
    },
    resetShowData() {
      this.showTotalData.budgetAmount = 0;
      this.showTotalData.totalCost = 0;
      this.showTotalData.totalLinkedOrder = 0;
    },

    toCheckDetail(row) {
      router.push({
        path: '/dataCenter/couponCheckDetail',
        query: {
          id: row.couponId,
          couponName: row.couponName,
        },
      });
    },

  },
};

</script>
