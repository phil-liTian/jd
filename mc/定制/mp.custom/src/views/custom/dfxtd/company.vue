<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getCompanyPageListApi">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="公司名称">
                  <el-input placeholder="公司名称" v-model="searchData.CnName" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="英文名称">
                  <el-input placeholder="英文名称" v-model="searchData.EnName" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="楼栋">
                  <el-input placeholder="楼栋" v-model="searchData.BuildName" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select style="width: 100%" v-model="searchData.IsEnable" clearable placeholder="全部">
                    <el-option v-for="item in typeStatus" :key="item.v" :value="item.v" :label="item.k"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="邮箱后缀">
                  <el-input placeholder="邮箱后缀" v-model="searchData.EmailSuffix" clearable>
                  </el-input>
                </el-form-item> </el-col></el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-upload style="display: inline-block; margin-right: 10px" :action="uploadUrl" :on-success="excelSucc"
            :show-file-list="false">
            <el-button v-if="checkPermission('DFXTDCompanyImport')" plain size="small" type="primary">导入</el-button>
          </el-upload>

          <el-button v-if="checkPermission('DFXTDCompanyImport')" plain size="small" @click="exportCompany"
            type="primary">导出</el-button>
          <el-button v-if="checkPermission('DFXTDCompanyEdit')" plain size="small" @click="addVisible = !addVisible"
            type="primary">新增公司</el-button>
        </template>
        <template #TableContent>
          <el-table-column prop="ID" label="ID"></el-table-column>
          <el-table-column prop="CnName" label="公司名称"></el-table-column>
          <el-table-column prop="EnName" label="英文名称"></el-table-column>
          <el-table-column prop="BuildName" label="楼栋"></el-table-column>
          <el-table-column prop="EmailSuffix" label="邮箱后缀"></el-table-column>
          <el-table-column prop="IsEnable" label="状态">
            <template slot-scope="{ row }">
              <span><label :class="`status status${row.IsEnable}`">·</label>
                {{ status[row.IsEnable] }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="CreateTime" width="250" label="创建时间">
            <template slot-scope="{ row }">
              <span>{{ row.CreateTime }}&nbsp;{{ row.Creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="UpdateTime" min-width="250" label="最后修改">
            <template slot-scope="{ row }">
              <span>{{ row.UpdateTime }}&nbsp;{{ row.Updator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="Remark" min-width="100" label="备注"></el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <template v-if="checkPermission('DFXTDChangeCompanyStatus')">
                <el-button type="text" v-if="row.IsEnable == false" size="small"
                  @click="ChangeStatusDialog(row)">启用</el-button>
              </template>
              <template v-if="checkPermission('DFXTDChangeCompanyStatus')">
                <el-button type="text" v-if="row.IsEnable == true" size="small"
                  @click="ChangeStatusDialog(row)">禁用</el-button>
              </template>
              <el-button v-if="checkPermission('DFXTDCompanyEdit')" type="text" size="small"
                @click="endit(row)">编辑</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
    <el-dialog :title="dgTitle" :visible.sync="addVisible" width="600px">
      <el-form :model="addModel" :rules="rules" ref="addModel" label-width="100px" class="addModel">
        <el-form-item label="公司名称" prop="CnName">
          <el-input v-model="addModel.CnName" placeholder="公司名称"></el-input>
        </el-form-item>
        <el-form-item label="英文名称" prop="EnName">
          <el-input v-model="addModel.EnName" placeholder="英文名称"></el-input>
        </el-form-item>
        <el-form-item label="楼栋" prop="BuildName">
          <el-input v-model="addModel.BuildName" placeholder="楼栋"></el-input>
        </el-form-item>
        <el-form-item label="邮箱后缀" prop="EmailSuffix">
          <el-input v-model="addModel.EmailSuffix" placeholder="邮箱后缀"></el-input>
        </el-form-item>
        <el-form-item label="备注" prop="Remark">
          <el-input v-model="addModel.Remark" placeholder="备注"></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnsave">确 认</el-button>
      </div>
    </el-dialog>
    <el-dialog :title="'禁用'" :visible.sync="auditVisible" width="600px">
      <el-form :model="auditModel" :rules="auditRules" ref="auditModel" label-width="120px" class="addModel">
        <el-form-item label="禁用" prop="AuditStatus">
          <el-radio-group v-model="auditModel.AuditStatus" size="medium">
            <!-- <el-radio border :label="1" name="AuditStatus">通过</el-radio> -->
            <el-radio border :label="2" name="AuditStatus">禁用</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="auditModel.AuditStatus == 2" label="禁用原因" prop="RID">
          <el-select style="width: 100%" v-model="auditModel.RID" clearable placeholder="驳回原因">
            <el-option v-for="item in reasons" :key="item.ID" :value="item.ID" :label="item.Name"></el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnAudit">确 认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTable";
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTime";
import {
  getCompanyPageListApi,
  companyEditApi,
  companyExportApi,
  getReasonsApi,
  changeCompanyStatusApi
} from "@/api/dfxtd";
import { mapGetters } from "vuex";
import { export2Excel } from "@/utils/excel";
export default {
  components: {
    customTable,
    customUpload,
    customDateTime
  },
  data() {
    return {
      addModel: {
        limit: false,
        Name: null,
        Logo: null,
        Begin: null,
        End: null,
        ImgPath: null,
        Content: null,
        IsEnable: true,
        buildId: 0,
        BuildName:null,
      },

      dgTitle: "新增公司",
      auditModel: {},
      auditVisible: false,
      searchData: {
        CnName: null,
        EnName: null,
        BuildName:null,
        IsEnable: null,
        EmailSuffix: null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      },
      addVisible: false
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    rules: function () {
      let validatelimit = (rule, value, callback) => {
        if (/[\u4e00-\u9fa5]/.test(value)) {
          callback(new Error(rule.message));
        } else {
          callback();
        }
      }
      return {
        CnName: [{ required: true, message: "公司名称不能为空", trigger: "blur" }],
        EnName: [{ validator: validatelimit, message: "英文名称", trigger: "blur" }],
        EmailSuffix: [{ required: true, message: "邮箱后缀不能为空", trigger: "blur" }],
        Remark: [{ required: false, message: "备注", trigger: "blur" }],
        //buildId: [{ required: true, message: "楼栋不能为空", trigger: "blur" }]
      }
    },
    auditRules: function () {
      return {
        AuditStatus: [{ required: true, message: "审核状态", trigger: "change" }],
        RID: [{ required: true, message: "驳回原因", trigger: "change" }]
      }
    },
    status: function () {
      return {
        false: "禁用",
        true: "启用"
      }
    },
    typeStatus: function () {
      return [
        { k: "禁用", v: 0 },
        { k: "启用", v: 1 }
      ]
    },
    uploadUrl: function () {
      return process.env.VUE_APP_Custom +
        "/dfxtd/CompanyImport?mallID=" +
        this.mallId
    }
  },
  created() {
    getReasonsApi({ mallid: this.mallId }).then(res => {
      if (res.m == 1 && res.d) {
        this.reasons = res.d;
      }
    });
  },
  methods: {
    excelSucc(res, file, fileList) {
      if (res.m == 1) {
        if (res.e) {
          this.$message.warning(res.e);
        } else {
          this.$message.success("导入成功");
        }
        this.$refs.customTab.getList();
      } else {
        this.$message.error(res.e);
      }
    },
    exportCompany() {
      companyExportApi(this.searchData).then(res => {
        export2Excel(res, "公司");
      });
    },
    endit(row) {
      this.dgTitle = "编辑公司";
      this.addModel = row;
      this.addVisible = true;
    },
    ChangeStatusDialog(row) {
      if (row.IsEnable == false) {
        this.$confirm("确定要启用吗?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        }).then(() => {
          changeCompanyStatusApi({ ID: row.ID, IsEnable: true }).then(res => {
            if (res.m == 1) {
              this.$refs.customTab.getList();
            }
          });
        });
      } else {
        this.auditModel.ID = row.ID;
        this.auditVisible = true;
      }
    },
    btnAudit() {
      this.$refs.auditModel.validate(valid => {
        if (valid) {
          this.auditModel.IsEnable = this.auditModel.AuditStatus == 1 ? true : false;
          changeCompanyStatusApi(this.auditModel).then(res => {
            if (res.m == 1) {
              this.$refs.customTab.getList();
              this.auditVisible = false;
            } else {
              this.$message.error(res.d);
            }
          });
        } else {
          return false;
        }
      });
    },
    btnsave() {
      this.$refs.addModel.validate(valid => {
        if (valid) {
          companyEditApi(this.addModel).then(res => {
            if (res.m == 1) {
              this.$refs.customTab.getList();
              this.$message.success("保存成功");
              this.addVisible = !this.addVisible;

              this.addModel = {
                limit: false,
                Name: null,
                Logo: null,
                Begin: null,
                End: null,
                ImgPath: null,
                Content: null,
                IsEnable: true
              }
            }
          });
        } else {
          return false;
        }
      });
    },
    ChangeStatus(row) {
      if (row.IsEnable == true) {
        row.IsEnable = false;
      } else {
        row.IsEnable = true;
      }
      changeCompanyStatusApi(row).then(res => {
        if (res.m == 1) {
          this.$refs.customTab.getList();
        }
      });
    },
    getCompanyPageListApi: getCompanyPageListApi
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
  color: rgb(24, 144, 255);
}

.statustrue {
  color: #00fb00;
}

.statusfalse {
  color: red;
}
</style>
