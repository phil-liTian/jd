<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form :model="searchData" ref="searchREF" label-width="170px" size="large">
          <el-row>
            <el-col :span="8">
              <el-form-item label="公司名称" prop="CnName">
                <el-input placeholder="公司名称" v-model="searchData.CnName" clearable> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="英文名称" prop="EnName">
                <el-input placeholder="英文名称" v-model="searchData.EnName" clearable> </el-input>
              </el-form-item>
            </el-col>
            <!-- <el-col :span="8">
              <el-form-item label="状态" prop="IsEnable">
                <el-select
                  style="width: 100%"
                  v-model="searchData.IsEnable"
                  clearable
                  placeholder="全部"
                >
                  <el-option
                    v-for="item in typeStatus"
                    :key="item.v"
                    :value="item.v"
                    :label="item.k"
                  ></el-option>
                </el-select>
              </el-form-item>
            </el-col> -->
            <el-col :span="8">
              <el-form-item label="邮箱" prop="Email">
                <el-input placeholder="邮箱" v-model="searchData.Email" clearable> </el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="8">
              <el-form-item label="手机号" prop="Mobile">
                <el-input placeholder="手机号" v-model="searchData.Mobile" clearable> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="审核状态" prop="AuditStatus">
                <el-select
                  style="width: 100%"
                  v-model="searchData.AuditStatus"
                  clearable
                  placeholder="全部"
                >
                  <el-option
                    v-for="item in auditStatusArray"
                    :key="item.v"
                    :value="item.v"
                    :label="item.k"
                  ></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="会员卡级">
                <el-input placeholder="会员卡级" v-model="searchData.CardName" clearable>
                </el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="8">
              <el-form-item label="审核时间">
                <el-date-picker
                  style="width: 100%"
                  v-model="searchData.value2"
                  type="datetimerange"
                  @change="onAuditTime"
                  value-format="yyyy-MM-dd"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                >
                </el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="提交时间">
                <el-date-picker
                  style="width: 100%"
                  v-model="searchData.value1"
                  type="datetimerange"
                  value-format="yyyy-MM-dd HH:mm:ss"
                  @change="onCreateTime"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                >
                </el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
        <slot name="SearchBtn">
          <div class="top20">
            <el-button size="small" icon="el-icon-search" round @click="getList()">查询</el-button>
            <el-button size="small" round @click="reset">重 置</el-button>
          </div>
        </slot>
      </div>

      <!-- <div class="top20">
        <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
        <el-button size="small" round @click="reset">重 置</el-button>
      </div> -->

      <div class="mg-operation-box">
        <!-- <el-upload
          style="display: inline-block; margin-right: 10px"
          :action="uploadUrl"
          :on-success="excelSucc"
          :show-file-list="false"
        >
          <el-button v-if="checkPermission('YDGAuditImport')" plain size="small" type="primary"
            >导入</el-button
          >
        </el-upload> -->
        <el-button
          v-if="checkPermission('YDGAuditImport')"
          plain
          size="small"
          @click="exportAudit"
          type="primary"
          >导出</el-button
        >
        <el-button
          v-if="checkPermission('YDGReasonEdit')"
          plain
          size="small"
          @click="addEmployee"
          type="primary"
          >预设驳回原因</el-button
        >
        <!-- <el-button
          v-if="checkPermission('YDGBatchOp')"
          plain
          size="small"
          @click="btnBatchPass"
          type="primary"
          >批量通过</el-button
        > -->
        <!-- <el-button
          v-if="checkPermission('YDGBatchOp')"
          plain
          size="small"
          @click="btnBatchReject"
          type="primary"
          >批量驳回</el-button
        > -->
      </div>
      <div class="mg-result-box">
        <el-table :data="tableData" @selection-change="handleSelectionChange">
          <el-table-column type="selection" width="55"> </el-table-column>
          <el-table-column prop="ID" label="ID"></el-table-column>
          <el-table-column prop="Mobile" label="手机号"></el-table-column>
          <el-table-column prop="CardName" label="会员卡级"></el-table-column>
          <el-table-column prop="Company.CnName" label="公司名称"></el-table-column>
          <el-table-column prop="Email" min-width="120" label="邮箱"></el-table-column>
          <el-table-column prop="AuditStatus" label="审核结果">
            <template slot-scope="{ row }">
              <span
                ><label :class="`status status${row.AuditStatus}`">·</label>
                {{ auditStatus[row.AuditStatus] }}</span
              >
            </template>
          </el-table-column>
          <el-table-column prop="Reason.Name" label="驳回原因"></el-table-column>
          <el-table-column prop="AuditWay" label="审核方式">
            <template slot-scope="{ row }">
              <span> {{ auditWay[row.AuditWay] }}</span>
            </template>
          </el-table-column>

          <el-table-column prop="CreateTime" width="250" label="提交时间"> </el-table-column>
          <el-table-column prop="AuditTime" width="250" label="审核时间"> </el-table-column>
          <!-- <el-table-column prop="UpdateTime" min-width="250" label="最后修改">
            <template slot-scope="{ row }">
              <span>{{ row.UpdateTime }}&nbsp;{{ row.Updator }}</span>
            </template>
          </el-table-column> -->
          <!-- <el-table-column prop="Remark" min-width="100" label="备注"></el-table-column> -->
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <div v-if="checkPermission('YDGChangeAuditStatus')">
                <el-button type="text"
                v-if="row.AuditStatus==0"
                 size="small" @click="ChangeAuditStatus(row)">审核</el-button>
              </div>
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
    <el-dialog :title="'新增驳回原因'" :visible.sync="addVisible" width="600px">
      <el-form :model="addModel" :rules="rules" ref="addModel" label-width="120px" class="addModel">
        <el-form-item label="原因名称" prop="Name">
          <el-input v-model="addModel.Name" placeholder="原因名称"></el-input>
        </el-form-item>
        <el-form-item label="C端提示文案" prop="Tip">
          <el-input type="textarea" v-model="addModel.Tip" placeholder="C端提示文案"></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnsave">确 认</el-button>
      </div>
    </el-dialog>
    <el-dialog :title="'审核'" :visible.sync="auditVisible" width="600px">
      <el-form
        :model="auditModel"
        :rules="auditRules"
        ref="auditModel"
        label-width="120px"
        class="addModel"
      >
        <el-form-item label="审核" prop="AuditStatus">
          <el-radio-group @change="onAuditChange" v-model="auditModel.AuditStatus" size="medium">
            <el-radio border :label="1" name="AuditStatus">通过</el-radio>
            <el-radio border :label="2" name="AuditStatus">驳回</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="auditModel.AuditStatus == 2" label="驳回原因" prop="RID">
          <el-select style="width: 100%" v-model="auditModel.RID" clearable placeholder="驳回原因">
            <el-option
              v-for="item in reasons"
              :key="item.ID"
              :value="item.ID"
              :label="item.Name"
            ></el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnAudit">确 认</el-button>
      </div>
    </el-dialog>

    <el-dialog :title="'驳回原因'" :visible.sync="rejectVisible" width="600px">
      <el-button style="margin: 10px 0" plain size="small" @click="btnAddReject" type="primary"
        >新增</el-button
      >
      <el-table :data="tableRejectData">
        <el-table-column prop="ID" label="ID"></el-table-column>
        <el-table-column prop="Name" label="原因名称"></el-table-column>
        <el-table-column prop="Tip" label="C端提示文案"></el-table-column>
        <el-table-column prop="operation" label="操作">
          <template slot-scope="{ row }">
            <el-button type="text" size="small" @click="rejectEdit(row)">编辑</el-button>
            <el-button type="text" size="small" @click="rejecDel(row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-dialog>
  </div>
</template>

<script>
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTime";
import Pagination from "@/components/Pagination";
import {
  getAuditPageListApi,
  getCompaniesApi,
  reasonEditApi,
  getReasonsApi,
  changeAuditStatusApi,
  auditExportApi,
  batchOpApi,
  getReasonPageListApi
} from "@/api/yidifangCompany";
import { mapGetters } from "vuex";
import { export2Excel } from "@/utils/excel";
export default {
  components: {
    customUpload,
    customDateTime,
    Pagination
  },
  data() {
    let that = this;
    var validatelimit = (rule, value, callback) => {
      if (that.addModel.limit && !value) {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    };
    return {
      reasons: [],
      tableRejectData: [],
      rejectVisible: false,
      status: {
        false: "禁用",
        true: "启用"
      },
      uploadUrl:
        process.env.VUE_APP_Custom + "/yidigang/auditImport?mallID=" + this.$route.query["mallID"],
      auditWay: {
        0: "人工",
        1: "自动"
      },
      auditStatus: {
        0: "待审核",
        1: "审核通过",
        2: "审核驳回"
      },
      auditStatusArray: [
        { k: "待审核", v: 0 },
        { k: "审核通过", v: 1 },
        { k: "审核驳回", v: 2 }
      ],
      rules: {
        Name: [{ required: true, message: "原因名称", trigger: "blur" }],
        Tip: [{ required: true, message: "C端提示文案", trigger: "blur" }]
      },
      auditRules: {
        AuditStatus: [{ required: true, message: "审核状态", trigger: "change" }],
        RID: [{ required: true, message: "驳回原因", trigger: "change" }]
      },
      datebeginend: [],
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      addModel: {
        ID: 0,
        Name: "",
        Tip: ""
      },
      auditModel: {
        AuditStatus: 1,
        RID: null,
        Name: "",
        ID: 0
      },
      typeStatus: [
        { k: "禁用", v: 0 },
        { k: "启用", v: 1 }
      ],
      searchData: {
        CnName: null,
        EnName: null,
        IsEnable: null,
        PageIndex: 1,
        PageSize: 10,
        Email: "",
        Mobile: "",
        AuditStatus: ""
      },
      addVisible: false,
      auditVisible: false,
      companies: [],
      selectedItemIndexs: [],
      value1: "",
      value2: "",
      isBatch: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  created() {
    getCompaniesApi({ mallid: this.mallId }).then(res => {
      if (res.m == 1 && res.d) {
        this.companies = res.d;
      }
    });
    getReasonsApi({ mallid: this.mallId }).then(res => {
      if (res.m == 1 && res.d) {
        this.reasons = res.d;
      }
    });
    this.getList();
  },
  methods: {
    onCreateTime(val) {
      if (val && val.length == 2) {
        this.searchData.CreateStartTime = val[0];
        this.searchData.CreateEndTime = val[1];
      } else {
        this.searchData.CreateStartTime = null;
        this.searchData.CreateEndTime = null;
      }
    },
    onAuditTime(val) {
      if (val && val.length == 2) {
        this.searchData.AuditStartTime = val[0];
        this.searchData.AuditEndTime = val[1];
      } else {
        this.searchData.AuditStartTime = null;
        this.searchData.AuditEndTime = null;
      }
    },
    btnBatchPass() {
      if (this.selectedItemIndexs.length > 0) {
        this.$confirm("确定要批量通过吗?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        }).then(() => {
          batchOpApi({ IDS: this.selectedItemIndexs, AuditStatus: 1 }).then(res => {
            this.getList();
          });
        });
      } else {
        this.$message.warning("请选中数据");
      }
    },
    btnBatchReject() {
      this.auditVisible = true;
      this.isBatch = true;
    },
    btnBatchRejectOP() {
      if (this.selectedItemIndexs.length > 0) {
        this.$confirm("确定要批量驳回吗?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        }).then(() => {
          batchOpApi({
            IDS: this.selectedItemIndexs,
            AuditStatus: 2,
            RID: this.auditModel.RID
          }).then(res => {
            this.getList();
            this.auditVisible = false;
          });
        });
      } else {
        this.$message.warning("请选中数据");
      }
    },
    handleSelectionChange(val) {
      let ids = [];
      val.map(item => {
        ids.push(item.ID);
      });
      this.selectedItemIndexs = ids;
    },
    getList() {
      getAuditPageListApi(this.searchData).then(res => {
        this.tableData = res.d;
        this.table.total = res.c;
      });
    },
    excelSucc(res, file, fileList) {
      if (res.m == 1) {
        if (res.e) {
          this.$message.warning(res.e);
        } else {
          this.$message.success("导入成功");
        }
        this.getList();
      } else {
        this.$message.error(res.e);
      }
    },
    exportAudit() {
      auditExportApi(this.searchData).then(res => {
        export2Excel(res, "审核");
      });
    },
    onAuditChange(e) {
      if (e == 2) {
      }
    },
    endit(row) {
      this.addModel = row;
      this.addVisible = true;
      let that = this;
    },
    addEmployee() {
      this.addModel.Name = "";
      this.addModel.Tip = "";
      getReasonPageListApi({}).then(res => {
        this.tableRejectData = res.d;
        this.rejectVisible = true;
      });
    },
    rejecDel(row) {
      reasonEditApi({ ID: row.ID, Name: row.Name, Tip: row.Tip, IsDel: true }).then(res => {
        getReasonPageListApi({}).then(re => {
          this.tableRejectData = re.d;
        });
      });
    },
    rejectEdit(row) {
      this.addModel = row;
      this.addVisible = true;
    },
    btnAddReject() {
      this.addModel.Name = "";
      this.addModel.Tip = "";
      this.addVisible = true;
    },

    btnsave() {
      reasonEditApi(this.addModel).then(res => {
        if (res.d) {
          // this.$refs.customTab.getList();
          this.$message.success("保存成功");
          getReasonPageListApi({}).then(res => {
            this.tableRejectData = res.d;
          });
          this.addVisible = !this.addVisible;
        } else {
          this.$message.error(res.e);
        }
      });
    },
    ChangeAuditStatus(row) {
      this.auditVisible = true;
      this.auditModel.ID = row.ID;
      this.isBatch = false;
    },
    btnAudit() {
      this.$refs.auditModel.validate(valid => {
        if (valid) {
          if (!this.isBatch) {
            changeAuditStatusApi(this.auditModel).then(res => {
              if (res.m == 1) {
                this.getList();
                this.auditVisible = false;
              } else {
                this.$message.error(res.d);
              }
            });
          } else {
            this.btnBatchRejectOP();
          }
        } else {
          return false;
        }
      });
    },
    getAuditPageListApi: getAuditPageListApi,
    paginationFunc(e) {
      ;
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.searchData.PageIndex = e.page;
      this.searchData.PageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    reset(formName) {
      this.$refs.searchREF.resetFields();
    }
  }
};
</script>
<style scoped>
.status {
  font-size: 28px;
  position: relative;
  top: 5px;
}
.status2 {
  color: rgb(255, 0, 0);
}
.status1 {
  color: rgb(132, 135, 138);
}
.status1 {
  color: #00fb00;
}
.statusfalse {
  color: red;
}
.top20 {
  margin-top: 20px;
  margin-left: 60px;
  margin-bottom: 20px;
}
</style>