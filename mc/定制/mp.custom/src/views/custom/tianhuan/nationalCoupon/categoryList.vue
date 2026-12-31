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
                <el-form-item label="分类名称">
                  <el-input placeholder="分类名称" v-model="searchData.Name" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="创建日期">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="TimeStart"
                    endKey="TimeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button plain size="small" @click="add()" type="primary">新增</el-button>
          <el-button plain size="small" @click="goActivity()" type="primary">券活动管理</el-button>
          <el-button plain size="small" @click="goRuleList()" type="primary">库存释放</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe @sort-change="tabSort">
            <el-table-column prop="Id" label="编号" width="50"></el-table-column>
            <el-table-column prop="Name" label="分类名称"></el-table-column>
            <el-table-column prop="CreateTime" label="创建时间"></el-table-column>
            <el-table-column prop="StatusName" label="状态" width="100"></el-table-column>
            <el-table-column label="操作" width="300" align="center">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="edit(row.Id)">编辑</el-button>
                <el-button type="text" size="small" @click="updateStatus(row.Id, 0)"
                  v-if="row.Status == 1">冻结</el-button>
                <el-button type="text" size="small" @click="updateStatus(row.Id, 1)"
                  v-if="row.Status == 0">解冻</el-button>
                <el-button type="text" size="small" @click="goActivityPut(row.Id)">配置活动</el-button>
                <el-button type="text" size="small" @click="goBanner(row.Id)">配置轮播图</el-button>
                <el-button type="text" size="small" @click="clipboard(row, $event)">复制链接</el-button>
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
    <el-dialog title="标签展示配置" :visible.sync="dialogUpdateCategoryVisible" width="30%"
      v-if="dialogUpdateCategoryVisible">
      <el-form :model="updateFormData" ref="updateFormData">
        <el-form-item label="分类名称" prop="Name" :rules="[{ required: true, message: '请填写分类名称', trigger: 'blur' }]">
          <el-input v-model="updateFormData.Name"></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogUpdateCategoryVisible = false">取 消</el-button>
        <el-button type="primary" @click="doUpdateCategory">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { getActivityCategoryPageList, updateActivityCategory, updateActivityCategoryStatus, getCategory } from "@/api/tianhuan-api";
import { mapGetters } from "vuex";
import { MemberCardConfig } from "@/api/common";
import moment from "moment";
import handleClipboard from "@/utils/clipboard";
import customDateTime from "@/components/customDateTimeV2";
export default {
  components: { Pagination,customDateTime },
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
      memberCardConfigData: []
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
    goRuleList(){
      this.$router.push(`stockRuleList?mallid=${this.mallId}`);
    },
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
      getCategory({ Id: id }).then(response => {
        if (response.m == 1 && response.d.bizCode == 1) {
          this.updateFormData = _.cloneDeep(response.d.data)
          this.dialogUpdateCategoryVisible = true;
        } else {
          this.$message({
            type: "fail",
            message: response.e || response.d.msg
          });
        }
      })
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
      this.$confirm("此操作将会" + message + "该活动分类, 是否确认" + message + "?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateActivityCategoryStatus({ id: id, status: status }).then(response => {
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
      this.updateFormData = _.cloneDeep({
        Name: ""
      })
      this.dialogUpdateCategoryVisible = true;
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

      getActivityCategoryPageList(this.searchData).then(response => {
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
