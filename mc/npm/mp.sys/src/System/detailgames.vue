<template>
  <div>
    <div class="dialog-search-box">
      <el-form ref="form" size="large" class="mg-b-20">
        <el-row :gutter="24" class="mg-b-10">
          <el-col :span="6">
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
        <el-table-column
          prop="TypeStr"
          label="类型"
        ></el-table-column>
        <el-table-column
          prop="ID"
          label="编号"
        ></el-table-column>
        <el-table-column
          prop="Name"
          label="名称"
        ></el-table-column>
        <el-table-column
          prop="IsDailyCleared"
          label="是否次日清零"
        >
          <template slot-scope="{ row }">
            {{ row.IsDailyCleared ? '是' : '否' }}
          </template>
        </el-table-column>
        <el-table-column prop="" label="有效期"  width="160">
          <template slot-scope="{ row }">
            <span>{{ row.StartTime + '-' + row.EndTime }}</span>
          </template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="120">
          <template slot-scope="{ row }">
            <el-button
              type="text"
              size="small"
              @click="selectHandle(row)"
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
        :limit.sync="page.pageSize"
        layout="total, prev, pager, next,jumper"
        @pagination="paginationFunc"
      />
    </div>
  </div>
</template>
<script>
import Pagination from "./components/Pagination";
import { getShops, getChannels, getDetail } from "./api";
export default {
  //商品详情
  name: "ProductDetail",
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
      type: Number | String,
      default: "",
    },
  },
  data() {
    return {
      searchData: { keyword: "" },
      shopsData: [],
      channelData: [],
      table: {
        loading: true,
        data: [],
        total: 0,
      },
      page: {
        pageIndex: 1,
        pageSize: 10,
      },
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
    getShops() {
      let { mallId, iscross } = this;
      getShops({ mallId, iscross }).then((res) => {
        this.shopsData = res?.d || [];
      });
    },
    getChannels() {
      let { iscross } = this;
      getChannels({ iscross }).then((res) => {
        this.channelData = res?.d || [];
      });
    },
    spanMethod({ columnIndex }) {
      if ([4].includes(columnIndex)) {
        return {
          rowspan: 1,
          colspan: 3,
        };
      } else if ([5, 6].includes(columnIndex)) {
        return {
          rowspan: 0,
          colspan: 0,
        };
      }
    },
    optionCategoryHandle() {},
    selectHandle(row) {
      this.$emit("selectDetailHandle", row, this.detailType);
    },
  },
};
</script>
<style scoped>
::v-deep.product-span {
  display: inline-block;
}
</style>