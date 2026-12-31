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
                <el-form-item label="规则名称">
                  <el-input v-model="searchData.RuleName" clearable placeholder="规则名称"></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="有效期">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="StartTime"
                    endKey="EndTime"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.Status" placeholder="请选择" clearable style="width: 100%;">
                    <el-option :label="value" :value="key" v-for="(value,key) in statusEnum" :key="key"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="所属功能">
                  <el-select v-model="searchData.Module" placeholder="请选择" clearable style="width: 100%;">
                    <el-option :label="value" :value="key" v-for="(value,key) in moduleEnum" :key="key"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="功能">
                  <el-input v-model="searchData.BusinessTitle" clearable placeholder="功能名称或功能ID" ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="关联勋章">
                   <el-input v-model="searchData.MedalName" clearable placeholder="勋章名称或者勋章编号"></el-input>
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
          <el-button size="small" type="primary" plain @click="addRule()">新增规则</el-button>
          <el-button size="small" type="primary" plain @click="orderRecord()">抵扣记录</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="Id" label="规则ID" width="100" align="center"></el-table-column>
            <el-table-column prop="RuleName" label="规则名称" width="260"> </el-table-column>
            <el-table-column label="活动有效期" width="180">
              <template slot-scope="{ row }">
                {{row.StartTime }}
                <br />
                {{ row.EndTime }}
              </template>
            </el-table-column>
            <el-table-column prop="Module" label="对应功能" width="120">
              <template slot-scope="{ row }">
                {{ moduleEnum[row.Module] }}
              </template>
            </el-table-column>
            <el-table-column prop="BusinessTitle" label="功能名称【功能ID】">
              <template slot-scope="{ row }">
                {{ row.BusinessTitle }}【{{ row.BusinessId }}】
              </template>
            </el-table-column>

            <el-table-column prop="MedalDiscounts" label="关联勋章" width="200">
              <template slot-scope="{ row }">
                <!-- <div v-if="row.MedalDiscounts && row.MedalDiscounts.length > 2" @click="toogleExpand(row)" style="cursor: pointer;">
                  <span v-for="item in row.MedalDiscounts.slice(0,2)" :key="item.Id"
                    >{{ item.MedalName }}<br
                  /></span>
                  <el-button type="text">展开更多</el-button>               
                 </div> -->
                <div @click="toogleExpand(row)" style="cursor: pointer">
                  <span v-for="item in row.MedalDiscounts" :key="item.Id"
                    >{{ item.MedalName }}<br
                  /></span>
                </div>
              </template>
            </el-table-column>
            <el-table-column type="expand" width="1">
              <template slot-scope="{ row }">
                <el-table :data="row.MedalDiscounts" border style="width: 80%; margin: 0 auto">
                  <el-table-column prop="Id" label="权益编号"> </el-table-column>
                  <el-table-column prop="MedalId" label="勋章ID"> </el-table-column>
                  <el-table-column prop="MedalName" label="勋章名称"> </el-table-column>
                  <el-table-column prop="Bonus" label="抵扣积分"> </el-table-column>
                </el-table>
              </template>
            </el-table-column>
            <el-table-column label="状态" width="100">
              <template slot-scope="{ row }">
                {{ statusEnum[row.Status] }}
              </template>
            </el-table-column>
            <el-table-column prop="operation" width="200" label="操作" align="center">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="editRule(row.Id)">编辑</el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="offRule(row.Id, row.RuleName)"
                  v-if="row.Status == 1"
                  >禁用</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="onlineRule(row.Id, row.RuleName)"
                  v-if="row.Status == 0"
                  >启用</el-button
                >
                <el-button type="text" size="small" @click="orderRecord(row.Id)"
                  >抵扣记录</el-button
                >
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
import customDateTime from "@/components/customDateTimeV2";
import { getMedalDiscountRuleList, updateMedalDiscountRuleStatus } from "@/api/ifs-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        RuleName: "",
        RuleId: "",
        Status: "",
        StartTime:"",
        EndTime:"",
        BusinessTitle:""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      statusEnum: {
        1: "启用",
        0: "禁用"
      },
      moduleEnum: {
        3: "活动报名",
        4: "积分换礼"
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
    toogleExpand(row) {
      let $table = this.$refs.multipleTable;
      $table.toggleRowExpansion(row);
    },
    addRule() {
      this.$router.push(`ruleEdit?mallid=${this.mallId}`);
    },
    editRule(id) {
      this.$router.push(`ruleEdit?mallid=${this.mallId}&id=${id}`);
    },
    orderRecord(id) {
      if (id) {
        this.$router.push(`order?mallid=${this.mallId}&ruleName=${id}`);
      } else {
        this.$router.push(`order?mallid=${this.mallId}`);
      }
    },
    offRule(id, name) {
      this.$confirm(`将对【${name}】执行禁用操作, 是否确认?`, "禁用", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateMedalDiscountRuleStatus({ id: id, status: 0 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("禁用成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => {});
    },
    onlineRule(id, name) {
      this.$confirm(`将对【${name}】执行启用操作, 是否确认?`, "启用", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateMedalDiscountRuleStatus({ id: id, status: 1 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("启用成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => {});
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      getMedalDiscountRuleList(this.searchData).then(response => {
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
.mg-result-box /deep/ .el-table__cell .el-icon-arrow-right:before {
  content: "";
}
</style>
  