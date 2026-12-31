<template>
  <el-dialog
    :visible.sync="visible"
    width="80%"
    title="选择商品"
    :show-close="false"
    :close-on-click-modal="false"
    :close-on-press-escape="false"
    append-to-body
  >
    <el-form ref="form" label-width="100px" size="large">
      <el-row>
        <el-form-item label="商品名称：" class="wd-400">
          <el-input v-model="searchData.ProductName" clearable></el-input>
        </el-form-item>
      </el-row>
      <el-form-item>
        <el-button size="small" icon="el-icon-search" round @click="getList(1)">搜索</el-button>
      </el-form-item>
    </el-form>
    <el-table :data="tableData" style="width: 100%" v-loading="table.listLoading">
      <el-table-column prop="ID" label="商品Id" width="100" align="center"> </el-table-column>
      <el-table-column prop="Name" label="商品名称"> </el-table-column>
      <el-table-column prop="Code" label="商品编码" width="200"> </el-table-column>
      <el-table-column prop="StoreCount" label="库存数" width="100" align="center">
      </el-table-column>
      <el-table-column prop="Bonus" label="所需积分" width="100" align="center"> </el-table-column>
      <el-table-column prop="Price" label="所需金额" width="100" align="center"> </el-table-column>
      <el-table-column label="操作" align="center" width="100">
        <template slot-scope="{ row }">
          <el-link type="primary" @click="selectRow(row)">
            <i class="el-icon-edit"></i>选择</el-link
          >
        </template>
      </el-table-column>
    </el-table>
    <div class="mg-pagination-box">
      <pagination
        v-show="table.total > 0"
        :total="table.total"
        :page.sync="table.pageIndex"
        :limit.sync="table.pageSize"
        @pagination="paginationFunc"
      />
    </div>
    <span slot="footer" class="dialog-title">
      <el-button @click="close">关闭</el-button>
    </span>
  </el-dialog>
</template>
      
      <script>
import Pagination from "@/components/Pagination";
import { getProductList } from "@/api/common";
export default {
  name: "select-shopping",
  components: { Pagination },
  data() {
    return {
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      searchData: {
        PageIndex: 1,
        PageSize: 10,
        ProductName: ""
      },
      statusEnum: {
        "-1": "删除",
        0: "禁用",
        1: "启用"
      }
    };
  },
  props: ["visible"],
  watch: {
    visible(newValue, oldValue) {
      if(newValue){
        this.getList(1);
      }
    }
  },
  methods: {
    getList(pageIndex) {
      if (pageIndex) {
        this.searchData.PageIndex = pageIndex;
        this.table.pageIndex = pageIndex;
      }
      getProductList({ ...this.searchData }).then(response => {
        if (response.m == 1 && response.d) {
          this.table.total = response.d.TotalCount;
          this.table.listLoading = false;
          this.tableData = response.d.Data;
        } else {
          this.table.total = 0;
          this.table.listLoading = false;
          this.tableData = [];
        }
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.PageIndex = this.table.pageIndex;
      this.searchData.PageSize = this.table.pageSize;
      this.getList();
    },
    selectRow(row) {
      this.$emit("SelectRow", row);
    },
    close() {
      this.$emit("Close");
    }
  },
  mounted: function () {
    this.getList();
  }
};
</script>
      <style scoped>
.el-dialog__header {
  width: 100%;
}
</style>>
      