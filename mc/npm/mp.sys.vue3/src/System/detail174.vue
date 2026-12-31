<template>
  <div>
    <div class="dialog-search-box">
      <el-form ref="form" size="large" class="mg-b-20">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="">
              <el-input
                v-model="searchData.keyword"
                placeholder="请输入"
                clearable
              ></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item>
              <el-button
                size="middle"
                type="primary"
                round
                @click="searchHandle"
                >搜索</el-button
              >
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </div>
    <div class="dialog-result-box">
      <el-table
        v-loading="table.loading"
        :data="table.data"
        ref="multipleTable"
        stripe
        class="el-msg-table"
      >
        <el-table-column prop="ID" label="编号" width="180"></el-table-column>
        <el-table-column
          prop="Name"
          label="礼品名称"
          width="180"
        ></el-table-column>
        <el-table-column
          prop="GiftCategoryName"
          label="归属分类"
          width="180"
        ></el-table-column>
        <el-table-column
          prop="StockCount"
          label="剩余库存数"
          width="180"
        ></el-table-column>
        <el-table-column
          prop="GiftTypeName"
          label="库存来源"
          width="180"
        ></el-table-column>
        <el-table-column
          prop="PayTypeName"
          label="支付方式"
          width="180"
        ></el-table-column>
        <el-table-column
          prop="Bonus"
          label="所需积分"
          width="180"
        ></el-table-column>
        <el-table-column
          prop="PayMoney"
          label="需支付金额"
          width="180"
        ></el-table-column>
        <el-table-column
          prop="ExpressTypeName"
          label="物流方式"
          width="180"
        ></el-table-column>
        <el-table-column
          prop="StatusName"
          label="状态"
          width="180"
        ></el-table-column>
        <el-table-column prop="Operation" label="操作" fixed="right">
          <template v-slot="scope">
            <el-button
              type="text"
              size="small"
              @click="selectHandle(scope.row)"
              icon="el-icon-edit"
              >选择</el-button
            >
          </template>
        </el-table-column>
      </el-table>
    </div>
    <div class="dialog-pagination-box">
      <pagination
        v-show="table.total > 0"
        :total="table.total"
        :page.sync="page.pageIndex"
        layout="total, prev, pager, next,jumper"
        :limit.sync="page.pageSize"
        @pagination="paginationFunc"
      />
    </div>
  </div>
</template>
<script>
import Pagination from "./components/Pagination/index.vue";
import { getDetail } from "./api";
export default {
  //商户详情
  name: "ShopDetail",
  components: { Pagination },
  props: {
    iscross: {
      type: Boolean,
      default: false,
    },
    detailType: {
      type: Number,
      default: 0,
    },
    mallId: {
      type: [Number, String],
      default: "",
    },
  },
  data() {
    return {
      searchData: { keyword: "" },
      table: {
        loading: true,
        data: [],
        total: 0,
      },
      page: { pageIndex: 1, pageSize: 10 },
    };
  },
  mounted() {
    this.getDetail();
  },
  methods: {
    searchHandle() {
      this.page.pageIndex = 1;
      this.getDetail();
    },
    getDetail() {
      let { detailType: type, mallId, iscross } = this;
      let data = { ...this.searchData, ...this.page, type, mallId, iscross };

      this.table.loading = true;
      getDetail(data).then((res) => {
        let data = res.d?.DataList || [];
        this.table.total = res.d?.TotalCount || 0;
        this.table.data = data || [];
        this.table.loading = false;
      });
    },
    paginationFunc(data) {
      let { page } = data;
      this.page.pageIndex = page;
      this.getDetail();
    },
    selectHandle(row) {
      this.$emit("selectDetailHandle", row);
    },
  },
};
</script>