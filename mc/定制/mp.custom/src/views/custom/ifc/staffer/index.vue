<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="100px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="关键字">
                  <el-input
                    placeholder="请输入员工编号，员工卡号，员工名称，用户id"
                    v-model="searchData.Keywords"
                    clearable
                  >
                  </el-input>
                </el-form-item>
              </el-col>

              <el-col :span="6">
                <el-form-item label="状态">
                  <el-select v-model="searchData.DutyStatus" clearable placeholder="全部">
                    <el-option :value="1" label="在职"></el-option>
                    <el-option :value="0" label="离职"></el-option>
                  </el-select>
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

        <div class="mg-operation-box">
          <!-- <el-button
            plain
            size="small"
            v-if="checkPermission('ReserveBlackList')"
            @click="exportdata"
            type="primary"
            >导出</el-button
          > -->
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="UserId" label="UID" width="120"></el-table-column>
            <el-table-column prop="StafferNo" label="员工编号" min-width="160"></el-table-column>
            <el-table-column prop="StafferCardNo" label="卡号" width="100"></el-table-column>
            <el-table-column prop="StafferName" label="员工姓名" min-width="160"></el-table-column>
            <el-table-column prop="CompanyName" label="所属公司" min-width="160"></el-table-column>
            <el-table-column
              prop="Department"
              label="所属部门机构"
              min-width="160"
            ></el-table-column>
            <el-table-column prop="GenderStr" label="性别" min-width="160"></el-table-column>
            <el-table-column prop="Position" label="职务" min-width="160"></el-table-column>
            <el-table-column prop="IDCard" label="证件号码" min-width="160"></el-table-column>
            <el-table-column prop="Birthday" label="出生日期" min-width="160"></el-table-column>
            <el-table-column prop="Mobile" label="联系⽅式 " min-width="160"></el-table-column>
            <el-table-column prop="Address" label="联系地址 " min-width="160"></el-table-column>
            <el-table-column prop="Remarks" label="备注 " min-width="160"></el-table-column>
            <el-table-column prop="DutyStatusStr" label="在职状态" width="120"></el-table-column>
            <el-table-column prop="UpdateTime" label="更新时间" width="120"></el-table-column>
            <!-- <el-table-column fixed="right" align="center" label="操作" width="160">
              <template slot-scope="{ row }">
                <el-button
                  type="text"
                  size="small"
                  v-if="row.IsEnabled && checkPermission('ReserveBlackList')"
                  @click="releaseBlack(row)"
                  >解除黑名单</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="checkPermission('ReserveBlackList')"
                  @click="blackDetail(row)"
                  >违约明细</el-button
                >
              </template>
            </el-table-column> -->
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
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import {
 getStafferPageList
} from "@/api/ifc-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
          pageIndex: 1,
          pageSize: 10
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true
      },
      tableData: [],
      dialogOrderVisible: false,
      blackOrders: [],
      currentBlackID: 0
    };
  },
  mounted() {
    this.getList();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    async getList(c) {
      if (c) {
         this.table.pageIndex = 1;
        this.searchData.pageIndex =1
        this.searchData.pageSize = 10
      }
      this.searchData.ReserveTime_Start = null;
      this.searchData.ReserveTime_End = null;
      if (this.searchData.ReserveTime) {
        this.searchData.ReserveTime_Start = this.searchData.ReserveTime[0] + " 00:00:00";
        this.searchData.ReserveTime_End = this.searchData.ReserveTime[1] + " 23:59:59";
      }

      getStafferPageList(this.searchData).then(response => {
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
      this.searchData.pageIndex = this.table.pageIndex
        this.searchData.pageSize = this.table.pageSize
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
