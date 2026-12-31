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
                <el-form-item label="项目名称">
                  <el-input v-model="searchData.ProjectName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input v-model="searchData.Mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡号">
                  <el-input v-model="searchData.CardNo" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="捐赠时间">
                  <custom-date-time
                    ref="showTimeStr"
                    v-model="searchData"
                    beginKey="CreateTimeStart"
                    endKey="CreateTimeEnd"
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
        <div class="mg-operation-box"></div>
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column label="捐赠人信息" align="center">
              <el-table-column prop="Mobile" label="手机号" align="center"></el-table-column>
              <el-table-column prop="CardNo" label="会员卡号"> </el-table-column>
            </el-table-column>
            <el-table-column label="捐赠项目信息" align="center">
              <el-table-column prop="ProjectId" label="项目ID" align="center"></el-table-column>
              <el-table-column prop="ProjectName" label="项目名称"> </el-table-column>
            </el-table-column>
            <el-table-column label="捐赠信息" align="center">
              <el-table-column prop="Integral" label="捐赠绿心"> </el-table-column>
              <el-table-column prop="CreateTime" label="捐赠时间">
                <template slot-scope="{ row }">
                  {{ $moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
                </template>
              </el-table-column>
            </el-table-column>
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
import customDateTime from "@/components/customDateTimeV2";
import { getDonationRecordList } from "@/api/xtd-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        ProjectId:"",
        ProjectName:"",
        Mobile:"",
        CardNo:"",
        CreateTimeStart: "",
        CreateTimeEnd: "",
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      statusEnum: {
        1: "已上线",
        0: "已下线"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.searchData.ProjectId = this.$route.query.projectId || "";
    this.getList();
  },
  methods: {
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }

      getDonationRecordList(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
            if (c) {
              this.table.pageIndex = 1;
              this.table.pageSize = 10;
            }
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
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
.upload-demo {
  display: inline-block;
  margin-left: 10px;
}
</style>
