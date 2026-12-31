<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="服务类型">
                  <el-select v-model="searchData.ServiceType" clearable>
                    <el-option :label="'物品领取'" :value="1"></el-option>
                    <el-option :label="'礼品包装'" :value="2"></el-option>
                    <el-option :label="'广播服务'" :value="3"></el-option>
                    <el-option :label="'失物/拾捡'" :value="4"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="导出时间">
                  <custom-date-time
                    ref="customTime"
                    v-model="searchData"
                    beginKey="TimeStart"
                    endKey="TimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <!-- <div class="mg-operation-box">
          
        </div> -->

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
          <el-table-column prop="serviceTypeName" label="服务类型"></el-table-column>
           <el-table-column prop="creator" label="导出人"></el-table-column>
            <el-table-column prop="createTime" label="导出时间"></el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { getExportRecordList } from "@/api/hj-api";
import { mapGetters } from "vuex";
import customDateTime from "@/components/customDateTimeV2";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        StarLevel: "",
        LabelName: "",
        TimeStart: "",
        TimeEnd: "",
        pageIndex: 1,
        pageSize: 10
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      isShowEditDialog: false,
      dialogFormData: {
        Name: "",
        Id: "",
        Rank: "",
        IsModifyRank: false
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
  },
  methods: {
    async getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      getExportRecordList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d.data.data;
          this.table.total = response.d.data.totalCount;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    }
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
}
.max {
  width: 100%;
}
.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}
</style>
