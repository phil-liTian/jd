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
                  <el-input placeholder="任务名称、活动名称、活动Id" v-model="searchData.Keyword" clearable> </el-input>
                </el-form-item>
              </el-col>
              <!-- <el-col :span="8">
                <el-form-item label="创建日期">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="TimeStart"
                    endKey="TimeEnd"></custom-date-time>
                </el-form-item>
              </el-col> -->
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button plain size="small" @click="add()" type="primary">新增</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe @sort-change="tabSort">
            <el-table-column prop="RuleName" label="任务名称"></el-table-column>
            <el-table-column prop="ActivityName" label="券活动名称【券活动ID】">
              <template slot-scope="{ row }">
                {{ row.ActivityName }}【{{ row.ActivityId }}】
              </template>
            </el-table-column>
            <el-table-column label="任务规则">
              <template slot-scope="{ row }">
                <template v-if="row.RuleType == 1">
                  每年：{{ row.Years.join(",") }}
                </template>
                <template v-if="row.RuleType == 2">
                  每月：{{row.Months.map(num => num + "日").join(",")}}
                </template>
                <template v-if="row.RuleType == 3">
                  每周：{{row.Weeks.map(num => weekMap[num]).join(",")}}
                </template>
                <template v-if="row.RuleType == 4">
                  {{ row.FixedTimes.join(",") }}
                </template>
              </template>
            </el-table-column>
            <el-table-column prop="ExecuteTime" label="执行时间" width="100"></el-table-column>
            <el-table-column prop="AllStockCount" label="释放总数" width="100"></el-table-column>
            <el-table-column prop="AllRemainStockCount" label="剩余释放总数" width="120">
              <template v-slot="scope">
                <el-link type="primary" @click="changeStock(scope.row)">
                  <i class="el-icon-edit">{{ scope.row.AllRemainStockCount }}</i></el-link>
              </template>
            </el-table-column>
            <el-table-column prop="StatusName" label="状态" width="100"></el-table-column>
            <el-table-column label="操作" width="300" align="center">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="edit(row.Id)">编辑</el-button>
                <el-button type="text" size="small" @click="updateStatus(row.Id, 0)"
                  v-if="row.Status == 1">停止</el-button>
                <el-button type="text" size="small" @click="updateStatus(row.Id, 1)"
                  v-if="row.Status == 0">运行</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex"
            :limit.sync="table.pageSize" @pagination="paginationFunc" />
        </div>
      </div>
    </div>
    <!--修改库存-->
    <el-dialog :visible.sync="IsShowChangeStock" title="修改库存" width="800px" v-if="IsShowChangeStock">
      <el-form ref="formDataRef" :model="changeStockFormData" label-width="200px">
        <el-form-item label="任务名称：" prop="RuleName">
          {{ changeStockFormData.RuleName }}
        </el-form-item>
        <el-form-item label="剩余释放总数：" prop="AllRemainStockCount">
          {{ changeStockFormData.AllRemainStockCount }}
        </el-form-item>
        <el-form-item label="调整释放总数：">
          <el-input-number v-model="changeStockFormData.UpdateStockCount" :min="-(changeStockFormData.AllRemainStockCount ?? 0)"
            style="width: 300px" placeholder="正数为增加数量,负数为减少数量" :precision="0" />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" plain @click="IsShowChangeStock = !IsShowChangeStock">取消</el-button>
          <el-button type="primary" @click="doChangeStock()">确认</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { getStockRulePageList, updateStockRuleStatus ,updateRemainStockCount} from "@/api/tianhuan-api";
import { mapGetters } from "vuex";
import { MemberCardConfig } from "@/api/common";
import moment from "moment";
import handleClipboard from "@/utils/clipboard";
import customDateTime from "@/components/customDateTimeV2";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        TimeStart: moment(new Date())
          .subtract(3, "month")
          .format("YYYY-MM-DD 00:00:00"),
        TimeEnd: moment(new Date())
          .add(1, "day")
          .format("YYYY-MM-DD 00:00:00"),
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true
      },
      updateFormData: {
        Name: ""
      },
      tableData: [],
      dialogUpdateCategoryVisible: false,
      blackOrders: [],
      currentBlackID: 0,
      memberCardConfigData: [],
      weekMap: {
        1: '周一',
        2: '周二',
        3: '周三',
        4: '周四',
        5: '周五',
        6: '周六',
        7: '周日',
      },
      IsShowChangeStock: false,
      changeStockFormData: null,
    };
  },
  mounted() {
    this.getList();
    //this.getMemberCardConfig();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    goActivity() {
      this.$router.push(`activityList?mallid=${this.mallId}`);
    },
    clipboard(row, event) {
      handleClipboard(`https://m.mallcoo.cn/a/custom/${this.mallId}/qmVoucher/list?CategoryId=${row.Id}`, event);
    },
    goActivityPut(id) {
      this.$router.push(`activityPut?mallid=${this.mallId}&id=${id}`);
    },
    goBanner(id) {
      this.$router.push(`categoryBanner?mallid=${this.mallId}&id=${id}`);
    },
    edit(id) {
      this.$router.push(`stockRuleEdit?mallid=${this.mallId}&id=${id}`);
    },
    changeStock(row) {
      this.changeStockFormData = _.cloneDeep(row)
      this.IsShowChangeStock = true
    },
    doChangeStock() {
      console.log("此操作")
      this.$confirm("此操作将会改变该规则释放库存总数，是否确认操作?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          console.log("444444444444444444444")
          updateRemainStockCount({ Id: this.changeStockFormData.Id, StockCount: this.changeStockFormData.UpdateStockCount }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "操作成功!"
              });
              this.getList(1);
              this.IsShowChangeStock = false
            } else {
              this.$message({
                type: "fail",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => { debugger });
    },
    updateStatus(id, status) {
      var message = "";
      if (status == 0) {
        message = "停止";
      } else if (status == 1) {
        message = "运行";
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
      this.$confirm("此操作将会" + message + "该释放库存规则, 是否确认" + message + "?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateStockRuleStatus({ id: id, status: status }).then(response => {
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
      this.$router.push(`stockRuleEdit?mallid=${this.mallId}`);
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

      getStockRulePageList(this.searchData).then(response => {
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
