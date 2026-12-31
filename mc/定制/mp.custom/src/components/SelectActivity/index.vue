<template>
  <el-dialog :visible.sync="visible" width="80%" title="选择活动" :show-close="false" :close-on-click-modal="false" :close-on-press-escape="false">
    <el-form ref="form" label-width="100px" size="large">
      <el-row>
        <el-form-item label="活动名称：" class="wd-400">
          <el-input v-model="searchData.Name" clearable></el-input>
        </el-form-item>
      </el-row>
      <el-form-item>
        <el-button size="small" icon="el-icon-search" round @click="getList(1)">搜索</el-button>
      </el-form-item>
    </el-form>
    <el-table :data="tableData" style="width: 100%" v-loading="table.listLoading">
      <el-table-column prop="ID" label="编号" width="100" align="center"> </el-table-column>
      <el-table-column prop="Name" label="活动名称" width="180"> </el-table-column>
      <el-table-column prop="address" label="活动时间" align="center">
        <template slot-scope="{ row }">
          {{ $moment(row.StartTime).format("YYYY-MM-DD HH:mm") }}
          <br />
          {{ $moment(row.EndTime).format("YYYY-MM-DD HH:mm") }}
        </template>
      </el-table-column>
      <!-- <el-table-column prop="address" label="展示时间">
        <template slot-scope="{ row }">
          {{ $moment(row.ShowStartTime).format("YYYY-MM-DD HH:mm") }}
          <br/>
          {{
            $moment(row.ShowEndTime).format("YYYY-MM-DD HH:mm")
          }}
        </template>
         </el-table-column> -->
      <el-table-column prop="address" label="需报名" align="center">
        <template slot-scope="{ row }">
          {{ row.IsNeedSign ? "是" : "否" }}
        </template>
      </el-table-column>
      <el-table-column prop="address" label="最后修改">
        <template slot-scope="{ row }">
          {{ $moment(row.UpdateTime).format("YYYY-MM-DD HH:mm") }}
          ,
          {{ row.Updator }}
        </template>
      </el-table-column>
      <el-table-column prop="address" label="状态" align="center">
        <template slot-scope="{ row }">
          <span
            style="
              background-color: #3cc051;
              font-size: 12px;
              padding: 1px 4px 1px 4px;
              color: #fff;
            "
            >{{ statusEnum[row.Status] }}</span
          >
        </template>
      </el-table-column>
      <el-table-column prop="address" label="操作" align="center">
        <template slot-scope="{ row }">
          <el-link type="primary" @click="selectRow(row)"> <i class="el-icon-edit"></i>选择</el-link>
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
import { getActivityList } from "@/api/common";
export default {
  name: "select-activity",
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
        UsedForType: 1,
        Name:""
      },
      statusEnum: {
        "-1": "删除",
        0: "禁用",
        1: "启用"
      }
    };
  },
  props: ["visible"],
  methods: {
    getList(pageIndex) {
      if(pageIndex){
        this.searchData.PageIndex = pageIndex;
        this.table.pageIndex = pageIndex;
      }
      getActivityList({ ...this.searchData }).then(response => {
        if (response.m == 1) {
          this.table.total = response.d.Count;
          this.table.listLoading = false;
          this.tableData = response.d.PromotionList;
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
    selectRow(row){
      this.$emit("SelectRow",row);
    },
    close(){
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
  