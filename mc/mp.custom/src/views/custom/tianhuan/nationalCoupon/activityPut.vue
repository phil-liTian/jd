<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ categoryInfo.Name }}-{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="100px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="活动名称">
                  <el-input placeholder="活动名称" v-model="searchData.ActivityName" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button plain size="small" @click="add()" type="primary">新增券活动</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe @sort-change="tabSort">
            <el-table-column prop="Id" label="编号" width="100" align="center"></el-table-column>
            <el-table-column prop="ActivityName" label="活动名称"></el-table-column>
            <el-table-column prop="ActivityStatusName" label="状态"></el-table-column>
            <el-table-column prop="ActivityRank" label="权重"></el-table-column>
            <el-table-column prop="StockCount" label="总库存"></el-table-column>
            <el-table-column prop="UsableCount" label="可用库存"></el-table-column>
            <el-table-column prop="CreateTime" label="操作人" width="250">
              <template slot-scope="{ row }">
                <span>{{ row.CreateTime }}</span><span v-if="row.Creator">/{{ row.Creator }}</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="200" align="center">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="updateStatus(row.Id, -1)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <!-- <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div> -->
      </div>
    </div>
    <el-dialog title="选择券活动" :visible.sync="dialogTableVisible" width="90%" v-if="dialogTableVisible">
      <el-table :data="dialogTableData" v-loading="dialogTable.listLoading">
        <el-table-column prop="Id" label="编号" width="50"></el-table-column>
        <el-table-column prop="Name" label="券名称"></el-table-column>
        <el-table-column prop="CardTypeNames" label="适用卡等级"> </el-table-column>
        <el-table-column prop="PaymentMethodName" label="支付方式" width="140"></el-table-column>
        <el-table-column prop="Bonus" label="所需积分" width="100"></el-table-column>
        <el-table-column prop="StockCount" label="总库存" width="100"></el-table-column>
        <el-table-column prop="UsableCount" label="可用库存" width="100"></el-table-column>
        <el-table-column label="操作" width="80" align="center">
          <template slot-scope="{ row }">
            <el-button type="text" size="small" @click="doSelect(row)">选择</el-button>
          </template>
        </el-table-column>
      </el-table>
      <div class="mg-pagination-box">
        <pagination v-show="dialogTable.total > 0" :total="dialogTable.total" :page.sync="dialogTable.pageIndex"
          :limit.sync="dialogTable.pageSize" @pagination="dialogTablePaginationFunc" />
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import {
  getNationalActivityPutList,
  activityPut,
  getActivitySelectPageList,
  updateActivityPutStatus,
  getCategory
} from "@/api/tianhuan-api";
import { mapGetters } from "vuex";
import { MemberCardConfig } from "@/api/common";
import moment from "moment";
export default {
  components: { Pagination },
  data() {
    return {
      categoryId: 0,
      categoryInfo: {
        Name: ""
      },
      searchData: {
        pageIndex: 1,
        pageSize: 10
      },
      dialogSearchData: {
        pageIndex: 1,
        pageSize: 10
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true
      },
      dialogTable: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true
      },
      updateFormData: {
        Name: ""
      },
      tableData: [],
      dialogTableData: [],
      dialogTableVisible: false,
      blackOrders: [],
      currentBlackID: 0,
      memberCardConfigData: []
    };
  },
  mounted() {
    this.categoryId = this.$route.query.id || 0;
    if (!this.categoryId) {
      this.$message({
        type: "fail",
        message: "页面异常",
        onClose: () => {
          this.$router.go(-1);
        }
      });
    } else {
      getCategory({ Id: this.categoryId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1 && res.d.data) {
            this.getList();
            this.categoryInfo = _.cloneDeep(res.d.data)
          } else {
            this.$message({
              type: "fail",
              message: res.d.msg || "",
              onClose: () => {
                this.$router.go(-1);
              }
            });
          }
        } else {
          this.$message({
            type: "fail",
            message: res.m,
            onClose: () => {
              this.$router.go(-1);
            }
          });
        }
      })

    }
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    doSelect(row) {
      activityPut({ MallID: this.mallId, CategoryId: this.categoryId, ActivityId: row.Id }).then(
        res => {
          if (res.m == 1) {
            if (res.d.bizCode == 1) {
              this.$message({
                message: "保存成功",
                type: "success",
                onClose: () => {
                  this.getList()
                  this.dialogTableVisible = false
                }
              });
            } else {
              //this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.m);
          }
        }
      );
    },
    updateStatus(id, status) {
      var message = "";
      if (status == 0) {
        message = "冻结";
      } else if (status == 1) {
        message = "解冻";
      } else if (status == -1) {
        message = "删除";
      }
      if (!message) {
        this.$message({
          type: "fail",
          message: "操作异常"
        });
        return;
      }
      this.$confirm("此操作将会" + message + "该券活动投放, 是否确认" + message + "?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateActivityPutStatus({ id: id, status: status }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "操作成功!"
              });
              this.getList(1);
            } else {
              this.$message({
                type: "fail",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => { });
    },
    getMemberCardConfig() {
      MemberCardConfig({}).then(res => {
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.memberCardConfigData = res.d.data.sort((a, b) => {
            return a.CardLevel - b.CardLevel;
          });
        }
      });
    },
    add() {
      this.dialogTable.listLoading = true;
      getActivitySelectPageList(this.dialogSearchData).then(response => {
        if (response.m == 1) {
          this.dialogTableData = response.d.data.data;
          this.dialogTable.total = response.d.data.totalCount;
        }
        this.dialogTable.listLoading = false;
      });
      this.dialogTableVisible = true;
    },
    doUpdateCategory() {
      this.$refs.updateFormData.validate(async valid => {
        if (valid) {
          updateActivityCategory({ ...this.updateFormData }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.getList();
                this.dialogUpdateCategoryVisible = false;
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        }
      });
    },
    tabSort(v1) {
      let sorttype = null;
      if (v1.order == "descending") {
        sorttype = 1;
      } else if (v1.order == "ascending") {
        sorttype = 2;
      }
      this.searchData.Sort = sorttype;
      this.getList(1);
    },
    async getList(c) {
      if (c) {
        this.table.pageIndex = 1;
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      this.searchData.ReserveTime_Start = null;
      this.searchData.ReserveTime_End = null;
      if (this.searchData.ReserveTime) {
        this.searchData.ReserveTime_Start = this.searchData.ReserveTime[0] + " 00:00:00";
        this.searchData.ReserveTime_End = this.searchData.ReserveTime[1] + " 23:59:59";
      }

      getNationalActivityPutList({ ...this.searchData, CategoryId: this.categoryId }).then(response => {
        if (response.m == 1) {
          this.tableData = response.d.data;
          //this.table.total = response.d.data.totalCount;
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
    },
    dialogTablePaginationFunc(e) {
      this.dialogTable.pageIndex = e.page;
      this.dialogTable.pageSize = e.limit;
      this.dialogTable.listLoading = true;
      this.dialogSearchData.pageIndex = this.dialogTable.pageIndex;
      this.dialogSearchData.pageSize = this.dialogTable.pageSize;
      this.dialogTable.listLoading = true;
      getActivitySelectPageList(this.dialogSearchData).then(response => {
        if (response.m == 1) {
          this.dialogTableData = response.d.data.data;
          this.dialogTable.total = response.d.data.totalCount;
        }
        this.dialogTable.listLoading = false;
      });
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
