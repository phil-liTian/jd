<template>
  <div class="lz-pane">
    <!--    查找条件及按钮模块-->
    <el-form :inline="true" class="lz-query-criteria" :label-width="90" @submit.prevent>

      <el-form-item label="商品ID" prop="goodsId">
        <el-input v-clearEmoij v-model.trim="listQuery.goodsId" placeholder="请输入商品ID" maxlength="20" clearable />
      </el-form-item>

      <el-form-item label="商品编码" prop="goodsCode">
        <el-input v-clearEmoij v-model.trim="listQuery.goodsCode" placeholder="请输入商品编码" maxlength="30" clearable />
      </el-form-item>

      <el-form-item label="商品名称" prop="goodsTitle">
        <el-input v-clearEmoij v-model.trim="listQuery.goodsTitle" placeholder="请输入商品名称" maxlength="30" clearable />
      </el-form-item>

      <el-form-item label="所属业态" prop="goodsType">
        <el-select placeholder="请选择商品状态" v-model.trim="listQuery.goodsType" style="width: 250px">
          <el-option
            v-for="item in goodsTypeOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>

      <el-form-item label="所属类目" prop="goodsCategoryId">
        <el-select filterable placeholder="请选择所属类目" v-model.trim="listQuery.goodsCategoryId">
          <el-option
            v-for="item in categoryOptions"
            :key="item.id"
            :label="item.name"
            :value="item.id"
          />
        </el-select>
      </el-form-item>

      <div style="display: flex; margin-left: 20px">
        <el-button type="primary" @click="search" v-permission="['POST /admin/order/getGoodsSalesDetails']">查询</el-button>
        <el-button @click="reset">重置</el-button>
        <el-button type="primary" @click="exportData" :loading="exportLoading" v-permission="['POST /admin/order/goodsSalesDetailsExport']">导出</el-button>
      </div>

    </el-form>

    <!--    销售额数据展示卡片-->
    <div style="display: flex; height: 150px;margin-top: 20px" v-loading="showTotalDataLoading">
      <el-card class="box-card" shadow="hover">
        <div style="float: right">
          <el-popover
            placement="top"
            trigger="hover"
            content="已完成订单的应付金额之和">
            <template #reference>
              <el-icon size=20 color="gray">
                <QuestionFilled />
              </el-icon>
            </template>
          </el-popover>
        </div>
        <div class="box-card-in">
          <h1 v-if="this.showTotalData.goodsSalesAmtData != null">{{ this.showTotalData.goodsSalesAmtData }}元</h1>
          <h1 v-else>0元</h1>
          <h3>商品总销售额</h3>
        </div>
      </el-card>

      <el-card class="box-card" shadow="hover">
        <div style="float: right">
          <el-popover
            placement="top"
            trigger="hover"
            content="已完成订单的优惠金额之和">
            <template #reference>
              <el-icon size=20 color="gray">
                <QuestionFilled />
              </el-icon>
            </template>
          </el-popover>
        </div>
        <div class="box-card-in">
          <h1 v-if="this.showTotalData.discountTotalData != null">{{ this.showTotalData.discountTotalData }}元</h1>
          <h1 v-else>0元</h1>
          <h3>商品总优惠额</h3>
        </div>
      </el-card>
      <el-card class="box-card" shadow="hover">
        <div style="float: right">
          <el-popover
            placement="top"
            trigger="hover"
            content="已完成订单的实付金额之和">
            <template #reference>
              <el-icon size=20 color="gray">
                <QuestionFilled />
              </el-icon>
            </template>
          </el-popover>
        </div>
        <div class="box-card-in">
          <h1 v-if="this.showTotalData.goodsPayAmtData != null">{{ this.showTotalData.goodsPayAmtData }}元</h1>
          <h1 v-else>0元</h1>
          <h3>商品总实付额</h3>
        </div>
      </el-card>
    </div>

    <div style="margin: 10px 0; color: red"> *仅显示订单状态为已完成的商品明细</div>

    <!-- 查询结果 -->
    <el-table class="tableData" v-loading="tableLoading" :data="tableData" element-loading-text="正在查询中。。。" border fit highlight-current-row>

      <el-table-column align="center" width="80px" label="商品ID" prop="goodsId" />

      <el-table-column align="center" show-overflow-tooltip="" label="商品名称" prop="goodsTitle" />

      <el-table-column align="center" label="商品编码" prop="goodsCode" />

      <el-table-column align="center" label="品牌名称" prop="goodsBrand" />

      <el-table-column align="center" label="所属业态" prop="goodsType">
        <template v-slot="scope">
          <template v-for="item in goodsTypeOptions" :key="item.value">
            <template v-if="scope.row.goodsType === item.value">{{ item.label }}</template>
          </template>
        </template>
      </el-table-column>

      <el-table-column align="center" label="所属类目" prop="goodsCategory" />

      <el-table-column align="center" label="商品售价" prop="goodsPrice" />

      <el-table-column align="center" label="销售数量" prop="goodsCountTotal" />

      <el-table-column align="center" label="商品销售额" prop="goodsSalesAmtTotal" />

      <el-table-column align="center" label="商品优惠额" prop="discountTotal" />

      <el-table-column align="center" label="商品实付额" prop="goodsPayAmtTotal" />

      <el-table-column align="center" label="销项税率" prop="discountTotal" />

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
import { getGoodsCategoryOptions, getList, getShowTotalData, salesDetailsExportData } from '@/api/goodsSalesDetails';
import { downloadBlob } from '@/api/exportUtil';

export default {
  name: 'goodsSalesDetails',
  data() {
    return {
      listQuery: {
        userId: null,
        pageNum: 1,
        pageSize: 20,
        goodsId: null,
        goodsCode: '',
        goodsTitle: '',
        goodsType: null,
        goodsCategoryId: null,
      },
      goodsTypeOptions: [
        {
          value: null,
          label: '全部',
        }, {
          value: 2,
          label: '自营商超',
        }, {
          value: 5,
          label: '餐饮',
        }, {
          value: 6,
          label: '住宿',
        }],
      categoryOptions: [],

      tableData: [],
      total: 0,
      tableLoading: false,

      showTotalDataLoading: false,
      showTotalData: {
        goodsSalesAmtData: 0,
        discountTotalData: 0,
        goodsPayAmtData: 0,
      },

      exportLoading: false,

    };
  },
  created() {
    const userInfo = JSON.parse(localStorage.getItem('user'));
    this.listQuery.userId = userInfo.user.id;
  },
  mounted() {
    this.getGoodsCategoryOptions();
    this.search();
  },
  methods: {
    getGoodsCategoryOptions() {
      getGoodsCategoryOptions({})
        .then((response) => {
          this.categoryOptions = response.data.data;
          this.categoryOptions.unshift({
            id: null,
            name: '全部',
          });
        })
        .catch(() => {
          this.categoryOptions = [];
        });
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
    getShowTotalData() {
      this.showTotalDataLoading = true;
      getShowTotalData(this.listQuery)
        .then((response) => {
          if (response.data.data == null) {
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
      this.showTotalData.goodsSalesAmtData = 0;
      this.showTotalData.discountTotalData = 0;
      this.showTotalData.goodsPayAmtData = 0;
    },
    search() {
      this.getShowTotalData();
      this.getList();
    },
    reset() {
      this.listQuery.goodsId = null;
      this.listQuery.goodsCode = '';
      this.listQuery.goodsTitle = '';
      this.listQuery.goodsType = null;
      this.listQuery.goodsCategoryId = null;
      this.listQuery.pageNum = 1;
      this.getList();
      this.getShowTotalData();
    },
    exportData() {
      this.exportLoading = true;
      salesDetailsExportData(this.listQuery)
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
