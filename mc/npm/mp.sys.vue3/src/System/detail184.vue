<template>
  <div>
    <div class="dialog-search-box">
      <el-form ref="form" size="large" class="mg-b-20">
        <el-row :gutter="24" class="mg-b-10">
          <el-col :span="8">
            <el-form-item label="商品名称/编号" label-width="120px">
              <el-input
                v-model="searchData.keyword"
                placeholder="请输入"
                clearable
              ></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="商户" label-width="80px">
              <el-select
                v-model="searchData.shopId"
                filterable
                clearable
                placeholder="请选择"
                class="mg-l-10"
              >
                <el-option
                  v-for="item in shopsData"
                  :key="item.ID"
                  :value="item.ID"
                  :label="`[${item.ID}]${item.ShopName}`"
                >
                </el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="商品库" label-width="90px">
              <el-select
                v-model="searchData.channelId"
                filterable
                clearable
                placeholder="请选择"
                class="mg-l-10"
              >
                <el-option
                  v-for="item in channelData"
                  :key="item.ID"
                  :value="item.ID"
                  :label="item.Name"
                >
                </el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label-width="120px">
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
        :span-method="spanMethod"
        class="el-msg-table"
      >
        <el-table-column
          prop="ProductCode"
          label="商品编号"
          width="180"
        ></el-table-column>
        <el-table-column
          prop="ProductName"
          label="商品名称"
          width="180"
        ></el-table-column>
        <el-table-column
          prop="ShopName"
          label="商户名称"
          width="180"
        ></el-table-column>
        <el-table-column
          prop="ChannelName"
          label="商品库"
          width="180"
        ></el-table-column>
        <el-table-column prop="Name" label="售价" width="150">
          <template v-slot="scope">
            <p v-for="(item, index) in scope.row.productSkus" :key="index">
              <span class="product-span wd-150"
                >{{ item.Price ? `${item.Price}元` : ""
                }}{{ item.Price && item.Points ? "+" : ""
                }}{{ item.Points ? `${item.Points}积分` : "" }}</span
              >
              <span class="product-span wd-200">{{
                item.PropertyValueNames
              }}</span>
              <span class="product-span wd-150">{{ item.StoreCount }}</span>
            </p>
          </template>
        </el-table-column>
        <el-table-column prop="Name" label="规格" width="200"></el-table-column>
        <el-table-column prop="Name" label="库存" width="180"></el-table-column>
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
        :limit.sync="page.pageSize"
        layout="total, prev, pager, next,jumper"
        @pagination="paginationFunc"
      />
    </div>
  </div>
</template>
<script>
import Pagination from "./components/Pagination/index.vue";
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
      type: [Number, String],
      default: "",
    },
  },
  data() {
    return {
      searchData: { keyword: "", shopId: "", channelId: "" },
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
    this.getShops();
    this.getChannels();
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
:deep(.product-span) {
  display: inline-block;
}
</style>