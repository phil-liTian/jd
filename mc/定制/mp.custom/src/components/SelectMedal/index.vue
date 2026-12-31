<template>
  <el-dialog :visible.sync="visible" width="60%" title="选择勋章" :show-close="false" :close-on-click-modal="false" :close-on-press-escape="false">
    <el-form ref="form" label-width="100px" size="large">
      <el-row>
        <el-form-item label="勋章名称：" class="wd-400">
          <el-input v-model="searchData.name" clearable></el-input>
        </el-form-item>
      </el-row>
      <el-form-item>
        <el-button size="small" icon="el-icon-search" round @click="getList(1)">搜索</el-button>
      </el-form-item>
    </el-form>
    <el-table :data="tableData" style="width: 100%" v-loading="table.listLoading">
      <el-table-column prop="id" label="编号" width="100" align="center"> </el-table-column>
      <el-table-column prop="name" label="勋章名称"> </el-table-column>
      <el-table-column prop="showType" label="展示类型" width="200"> 
          <template slot-scope="{ row }">
            {{ showTypeEnum[row.showType] }}
          </template>
      </el-table-column>
      <el-table-column prop="type" label="勋章类型" width="100" align="center">
        <template slot-scope="{ row }">
            {{ typeEnum[row.type] }}
          </template>
      </el-table-column>
      <el-table-column prop="status" label="状态" align="center" width="100"> 
        <template slot-scope="{ row }">
            {{ statusEnum[row.status] }}
          </template>
      </el-table-column>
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
import { getMedalList } from "@/api/common";
import { mapGetters } from "vuex";
export default {
  name: "select-medal",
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
        pageIndex: 1,
        pageSize: 10,
        name: ""
      },
      showTypeEnum: {
        1: "短期",
        2: "长期"
      },
      statusEnum:{
        0:"禁用",
        1:"启用"
      },
      typeEnum:{
        0:"标准勋章",
        1:"升降级勋章"
      }
    };
  },
  props: ["visible"],
  methods: {
    getList(pageIndex) {
      if (pageIndex) {
        this.searchData.pageIndex = pageIndex;
        this.table.pageIndex = pageIndex;
      }
      getMedalList({ ...this.searchData, mallID: this.mallId }).then(response => {
        if (response.m == 1) {
          this.table.total = response.d.totalCount;
          this.table.listLoading = false;
          this.tableData = response.d.data;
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
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    },
    selectRow(row) {
      this.$emit("SelectRow", row);
    },
    close() {
      this.$emit("Close");
    }
  },
  computed: {
    ...mapGetters(["mallId"])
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
</style>
    