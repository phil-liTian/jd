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
                <el-form-item label="手机号">
                  <el-input v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="创建时间">
                  <el-date-picker
                    v-model="searchData.datetime"
                    type="datetimerange"
                    range-separator="至"
                    style="width: 100%"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    @change="dateChangeHandle"
                  ></el-date-picker>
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
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="mobile" label="手机号"></el-table-column>
            <el-table-column prop="fileName" label="文件名称" width="200">
            </el-table-column>
            <el-table-column prop="success" label="是否成功">
              <template slot-scope="{ row }">
                {{ row.success?"成功":row.failMessage }}
              </template>
            </el-table-column>
            <el-table-column prop="creator" label="创建人"></el-table-column>
            <el-table-column prop="updateTime" label="保级执行时间">
              <template slot-scope="{ row }">
                {{ $moment(row.updateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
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
import {
 getRelegationDetailed
} from "@/api/xtd-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
       pageIndex: 1,
          pageSize: 10,
        recordId: null,
        datetime: "",
        createTimeStart: "",
        createTimeEnd: "",
        mobile: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    if (this.$route.query.recordId && this.$route.query.recordId > 0) {
      this.searchData.recordId = this.$route.query.recordId;
    }
    this.getList();
  },
  methods: {
    dateChangeHandle(val) {
      if (val) {
        this.searchData.createTimeStart = val[0];
        this.searchData.createTimeEnd = val[1];
      } else {
        this.searchData.createTimeStart = "";
        this.searchData.createTimeEnd = "";
      }
    },
    getList(c) {
      if (c) {
         this.searchData.pageIndex =1;
         this.searchData.pageSize = 10;
      }
      getRelegationDetailed(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
            if(c){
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
      this.searchData.pageIndex =this.table.pageIndex;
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
