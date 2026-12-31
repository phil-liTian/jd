<template>
  <el-dialog
    :visible.sync="visible"
    width="60%"
    title="选择页面"
    :show-close="false"
    :close-on-click-modal="false"
    :close-on-press-escape="false"
  >
    <el-form ref="form" label-width="100px" size="large">
      <el-row>
        <el-form-item label="页面名称" class="wd-400">
          <el-input v-model="searchData.Name" clearable></el-input>
        </el-form-item>
      </el-row>
      <el-form-item>
        <el-button size="small" icon="el-icon-search" round @click="getList(1)">搜索</el-button>
      </el-form-item>
    </el-form>
    <el-table
      :data="tableData"
      style="width: 100%"
      v-loading="table.listLoading"
      @selection-change="handleSelectionChange"
    >
      <el-table-column type="selection" width="55"></el-table-column>
      <el-table-column prop="DraftPgaeID" label="ID" width="200" align="center"> </el-table-column>
      <el-table-column prop="Name" label="页面名称" width="200"> </el-table-column>
      <el-table-column
        prop="CreateTime"
        label="创建时间"
        width="250"
        align="center"
      ></el-table-column>
      <el-table-column prop="OperateTime" label="最后修改时间" align="center">
        <template slot-scope="{ row }"> {{ row.OperateTime }};{{ row.OperateName }} </template>
      </el-table-column>
      <!-- <el-table-column prop="address" label="操作" align="center">
        <template slot-scope="{ row }">
          <el-link type="primary" @click="selectRow(row)"> <i class="el-icon-edit"></i>选择</el-link>
        </template>
      </el-table-column> -->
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
      <el-button @click="save" type="primary">确定</el-button>
    </span>
  </el-dialog>
</template>

<script>
import Pagination from "@/components/Pagination";
import { getCustomPageList } from "@/api/common";
export default {
  name: "select-custom-page",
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
        Name: ""
      },
      multipleSelection: []
    };
  },
  props: ["visible"],
  methods: {
    getList(pageIndex) {
      if (pageIndex) {
        this.searchData.PageIndex = pageIndex;
        this.table.pageIndex = pageIndex;
      }
      getCustomPageList({ ...this.searchData }).then(res => {
        if (res.code == 1) {
          this.table.total = res.data.TotalCount;
          this.table.listLoading = false;
          this.tableData = res.data.Items;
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
    },
    handleSelectionChange(val) {
      this.multipleSelection = val;
    },
    save() {
      if (!this.multipleSelection.length) {
        this.$message.error("请选择页面");
        return;
      }
      this.$emit("SelectData", this.multipleSelection);
    }
  },
  mounted: function() {
    this.getList();
  }
};
</script>
<style scoped>
.el-dialog__header {
  width: 100%;
}
</style>
