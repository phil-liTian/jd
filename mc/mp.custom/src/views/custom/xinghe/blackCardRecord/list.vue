<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="200px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="手机号|昵称|会员卡号" prop="Keyword">
                  <el-input
                    placeholder="手机号|昵称|会员卡号"
                    v-model="searchData.Keyword"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getSearchList()"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box"></div>

        <div class="mg-result-box">
          <el-tabs type="card" v-model="activeName">
            <el-tab-pane :label="'待处理用户'" name="tab1">
              <el-table
                v-loading="table1.listLoading"
                :data="tableData1"
                ref="multipleTable"
                stripe
              >
                <el-table-column prop="NickName" label="昵称"></el-table-column>
                <el-table-column prop="Mobile" label="手机号"></el-table-column>
                <el-table-column prop="CardNo" label="会员卡号"></el-table-column>
                <el-table-column prop="CardTypeNameBefore" label="会员等级"></el-table-column>
                <el-table-column prop="CardOpenMallName" label="开卡项目"></el-table-column>
                <el-table-column label="昨日累计消费" prop="YesterdayConsume">
                  <template slot-scope="{ row }">
                    {{row.YesterdayConsume||"--"}}
                  </template>
                </el-table-column>
                <el-table-column label="截止昨日近一年内累计消费" prop="YearConsume">
                  <template slot-scope="{ row }">
                    {{row.YearConsume||"--"}}
                  </template>
                </el-table-column>
                <el-table-column label="最后一笔消费时间" prop="LastConsumeTime"></el-table-column>
                <el-table-column
                  fixed="right"
                  align="center"
                  prop="updator"
                  label="操作"
                  width="200"
                >
                  <template slot-scope="{ row }">
                    <template v-if="row.Status == 0">
                      <el-button type="text" size="small" @click="updateStatus(row, 2)"
                        >升级</el-button
                      >
                      <el-button type="text" size="small" @click="updateStatus(row, 1)"
                        >暂不处理</el-button
                      >
                      <el-button type="text" size="small" @click="updateStatus(row, 3)"
                        >不予处理</el-button
                      >
                    </template>
                    <template v-else-if="row.Status == 1">
                      <el-button type="text" size="small" @click="updateStatus(row, 2)"
                        >升级</el-button
                      >
                      <el-button type="text" size="small" @click="updateStatus(row, 3)"
                        >不予处理</el-button
                      >
                      <el-button type="text" size="small" @click="showRemarks(row)"
                        >备注</el-button
                      >
                    </template>
                  </template>
                </el-table-column>
              </el-table>
              <div class="mg-pagination-box">
                <pagination
                  v-show="table1.total > 0"
                  :total="table1.total"
                  :page.sync="table1.pageIndex"
                  :limit.sync="table1.pageSize"
                  @pagination="paginationFunc"
                />
              </div>
            </el-tab-pane>
            <el-tab-pane :label="'已处理用户'" name="tab2">
              <el-table
                v-loading="table2.listLoading"
                :data="tableData2"
                ref="multipleTable"
                stripe
              >
                <el-table-column prop="NickName" label="昵称"></el-table-column>
                <el-table-column prop="Mobile" label="手机号"></el-table-column>
                <el-table-column prop="CardNo" label="会员卡号"></el-table-column>
                <el-table-column prop="CardTypeNameAfter" label="会员等级"></el-table-column>
                <el-table-column prop="CardOpenMallName" label="开卡项目"></el-table-column>
                <el-table-column label="昨日累计消费" prop="YesterdayConsume">
                  <template slot-scope="{ row }">
                    {{row.YesterdayConsume||"--"}}
                  </template>
                </el-table-column>
                <el-table-column label="截止昨日近一年内累计消费" prop="YearConsume">
                  <template slot-scope="{ row }">
                    {{row.YearConsume||"--"}}
                  </template>
                </el-table-column>
                <el-table-column label="最后一笔消费时间" prop="LastConsumeTime"></el-table-column>
                <el-table-column label="处理时间" prop="OperatorTime">
                  <template slot-scope="{ row }">
                    {{row.OperateInfoList&&row.OperateInfoList.length>0?row.OperateInfoList[row.OperateInfoList.length-1].operatorTime:""}}
                  </template>
                </el-table-column>
                <el-table-column label="处理人" prop="OperatorName">
                  <template slot-scope="{ row }">
                    {{row.OperateInfoList&&row.OperateInfoList.length>0?row.OperateInfoList[row.OperateInfoList.length-1].operatorName:""}}
                  </template>
                </el-table-column>
                <!-- <el-table-column
                  fixed="right"
                  align="center"
                  prop="updator"
                  label="操作"
                  width="200"
                >
                  <template slot-scope="{ row }">
                    <template v-if="row.Status == 0">
                      <el-button type="text" size="small" @click="updateStatus(row, 2)"
                        >升级</el-button
                      >
                      <el-button type="text" size="small" @click="updateStatus(row, 1)"
                        >暂不处理</el-button
                      >
                      <el-button type="text" size="small" @click="updateStatus(row, 3)"
                        >不予处理</el-button
                      >
                    </template>
                    <template v-else-if="row.Status == 1">
                      <el-button type="text" size="small" @click="updateStatus(row, 2)"
                        >升级</el-button
                      >
                      <el-button type="text" size="small" @click="updateStatus(row, 3)"
                        >不予处理</el-button
                      >
                    </template>
                  </template>
                </el-table-column> -->
              </el-table>
              <div class="mg-pagination-box">
                <pagination
                  v-show="table2.total > 0"
                  :total="table2.total"
                  :page.sync="table2.pageIndex"
                  :limit.sync="table2.pageSize"
                  @pagination="paginationFunc2"
                />
              </div>
            </el-tab-pane>
          </el-tabs>
        </div>
      </div>
    </div>
    <el-dialog
      title="提示"
      :visible.sync="dialogLogVisible"
      :close-on-click-modal="false"
      width="30%"
    >
      <el-form label-position="right" label-width="140px" :model="updateStatusData">
        <el-form-item label="暂不升级原因" prop="Remarks">
          <el-input
            type="textarea"
            :rows="2"
            placeholder="请输入暂不升级原因"
            v-model="updateStatusData.Remarks"
          >
          </el-input>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogLogVisible = false">取 消</el-button>
        <el-button type="primary" @click="doUpdateStatus">保 存</el-button>
      </span>
    </el-dialog>

    <el-dialog title="查看备注" :visible.sync="showRemarksVisible" width="30%">
      <el-form label-position="right" label-width="140px" :model="remarksRow">
        <el-form-item label="暂不升级原因:" prop="Remarks">
          {{remarksRow.Remarks}}
        </el-form-item>
        <el-form-item label="操作人:" prop="OperatorName">
          {{remarksRow.OperatorName}}
        </el-form-item>
        <el-form-item label="操作时间:" prop="OperatorTime">
          {{remarksRow.OperatorTime}}
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="showRemarksVisible = false">取 消</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import {
  updatePreUpgradeBlackCardRecordStatus,
  getPreUpgradeBlackCardRecordList
} from "@/api/xinghe-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        Keyword: ""
      },
      updateStatusData: {},
      activeName: "tab1",
      dialogLogVisible: false,
      tableData1: [],
      tableData2: [],
      table1: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      table2: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      showRemarksVisible:false,
      remarksRow:{
            Remarks:"",
            OperatorName:"",
            OperatorTime:"",
        }
    };
  },
  mounted() {
    this.getList(1, 1, 10);
    this.getList(2, 1, 10);
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    getSearchList(){
      this.getList(1, 1, 10);
      this.getList(2, 1, 10);
    },
    showRemarks(row) {
      console.log(row,"row")
        var remarksRow={
            Remarks:row.Remarks,
            OperatorName:row.OperateInfoList&&row.OperateInfoList.length>0?row.OperateInfoList[0].operatorName:"",
            OperatorTime:row.OperateInfoList&&row.OperateInfoList.length>0?row.OperateInfoList[0].operatorTime:"",
        }
        this.remarksRow= _.cloneDeep(remarksRow)
        this.showRemarksVisible=true
    },
    updateStatus(row, status) {
      if (status == 1) {
        this.dialogLogVisible = true;
        this.updateStatusData = { Id: row.Id, Status: 1, Remarks: "" };
      } else {
        var messgae = "";
        if (status == 2) {
          messgae = "此操作将会升级该会员的等级为黑钻卡，确认操作吗？";
        } else if (status == 3) {
          messgae = "不予操作，是否操作？";
        }
        if (!messgae) {
          this.$message({
            type: "fail",
            message: "参数异常"
          });
          return;
        }
        this.$confirm(messgae, "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {
            updatePreUpgradeBlackCardRecordStatus({
              Id: row.Id,
              Status: status,
              MallID: this.mallId
            }).then(response => {
              if (response.m == 1 && response.d.bizCode == 1) {
                this.$message({
                  type: "success",
                  message: "操作成功!"
                });
                this.getList(1, 1, 10);
                this.getList(2, 1, 10);
              }
            });
          })
          .catch(() => {});
      }
    },
    doUpdateStatus() {
      updatePreUpgradeBlackCardRecordStatus({ ...this.updateStatusData, MallID: this.mallId }).then(
        response => {
          if (response.m == 1 && response.d.bizCode == 1) {
            this.$message({
              type: "success",
              message: "操作成功!"
            });
            this.getList(1, 1, 10);
            this.getList(2, 1, 10);
            this.dialogLogVisible = false;
          }
        }
      );
    },
    async getList(type, pageIndex, pageSize) {
      var searchData = { ...this.searchData };
      searchData.pageIndex = pageIndex;
      searchData.pageSize = pageSize;
      searchData.Type = type;
      getPreUpgradeBlackCardRecordList({ ...searchData, MallID: this.mallId }).then(response => {
        if (response.m == 1) {
          if (type == 1) {
            this.tableData1 = response.d.data.data;
            this.table1.total = response.d.data.totalCount;
            this.table1.listLoading = false;
            this.table1.pageIndex = pageIndex;
            console.log(this.table1, this.tableData1);
          } else if (type == 2) {
            this.tableData2 = response.d.data.data;
            this.table2.total = response.d.data.totalCount;
            this.table2.listLoading = false;
            this.table2.pageIndex = pageIndex;
            console.log(this.table1, this.tableData1);
          }
        }
      });
    },
    paginationFunc(e) {
      this.table1.pageIndex = e.page;
      this.table1.pageSize = e.limit;
      this.table1.listLoading = true;
      this.getList(1, this.table1.pageIndex, this.table1.pageSize);
    },
    paginationFunc2(e) {
      this.table2.pageIndex = e.page;
      this.table2.pageSize = e.limit;
      this.table2.listLoading = true;
      this.getList(2, this.table2.pageIndex, this.table2.pageSize);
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
