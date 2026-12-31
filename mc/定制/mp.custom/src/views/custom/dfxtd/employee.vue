<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getEmployeePageListApi">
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
                <el-form-item label="状态">
                  <el-select style="width: 100%" v-model="searchData.IsEnable" clearable placeholder="全部">
                    <el-option v-for="item in typeStatus" :key="item.v" :value="item.v" :label="item.k"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="邮箱">
                  <el-input placeholder="邮箱" v-model="searchData.Email" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input placeholder="手机号" v-model="searchData.Mobile" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="认证状态">
                  <el-select style="width: 100%" v-model="searchData.AuditStatus">
                    <el-option v-for="item in auditStatusOptions" :key="item.v" :value="item.v"
                      :label="item.k"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-upload style="display: inline-block; margin-right: 10px" :action="uploadUrl" :on-success="excelSucc"
            :show-file-list="false">
            <el-button v-if="checkPermission('DFXTDEmployeeImport')" plain size="small" type="primary">导入</el-button>
          </el-upload>
          <el-button v-if="checkPermission('DFXTDEmployeeImport')" plain size="small" @click="exportEmployee"
            type="primary">导出</el-button>
          <el-button v-if="checkPermission('DFXTDEmployeeEdit')" plain size="small" @click="addEmployee"
            type="primary">新增员工</el-button>
        </template>
        <template #TableContent>
          <el-table-column prop="ID" label="ID"></el-table-column>
          <el-table-column prop="Mobile" label="手机号"></el-table-column>
          <el-table-column prop="CnName" label="公司名称"></el-table-column>
          <el-table-column prop="EnName" label="英文名称"></el-table-column>
          <el-table-column prop="Email" label="邮箱"></el-table-column>
          <el-table-column prop="CardTypeId" label="目标等级" width="150">
            <template slot-scope="{ row }">
              <span v-if="row.CardTypeId">
                {{ row.CardTypeTitle }} 【 {{ row.CardTypeId }} 】</span>
            </template>
          </el-table-column>
          <el-table-column prop="IsEnable" label="账号状态">
            <template slot-scope="{ row }">
              <span><label :class="`status status${row.IsEnable}`">·</label>
                {{ status[row.IsEnable] }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="AuditStatus" label="认证状态">
            <template slot-scope="{ row }">
              <span><label :class="`status status${row.AuditStatus}`">·</label>
                {{ auditStatus[row.AuditStatus] }}</span>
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
              <template style="display: inline-block" v-if="checkPermission('DFXTDChangeEmployeeStatus')">
                <el-button type="text" v-if="row.IsEnable == false" size="small"
                  @click="ChangeStatusDialog(row)">启用</el-button>
              </template>
              <template v-if="checkPermission('DFXTDChangeEmployeeStatus')">
                <el-button type="text" v-if="row.IsEnable == true" size="small"
                  @click="ChangeStatusDialog(row)">禁用</el-button>
              </template>

              <el-button v-if="checkPermission('DFXTDEmployeeEdit')" type="text" size="small"
                @click="endit(row)">编辑</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
    <el-dialog :title="dgTitle" :visible.sync="addVisible" width="600px">
      <el-form :model="addModel" :rules="rules" ref="addModel" label-width="100px" class="addModel">
        <el-form-item label="手机号" prop="Mobile">
          <el-input v-model="addModel.Mobile" placeholder="手机号"></el-input>
        </el-form-item>
        <el-form-item label="公司名称" prop="CompanyId">
          <el-select style="width: 100%" v-model="addModel.CompanyId" placeholder="公司" filterable>
            <el-option v-for="item in companies" :key="item.ID" :value="item.ID" :label="item.CnName"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="邮箱" prop="Email">
          <el-input v-model="addModel.Email" placeholder="邮箱"></el-input>
        </el-form-item>
        <el-form-item label="卡等级" prop="CardTypeId">
          <el-select v-model="addModel.CardTypeId" placeholder="请选择">
            <el-option v-for="item in memberCard" :key="item.ID" :label="item.Title" :value="item.ID">
            </el-option>
          </el-select>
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
  getEmployeePageListApi,
  employeeEditApi,
  getCompaniesApi,
  employeeExportApi,
  getReasonsApi,
  changeEmployeeStatusApi
} from "@/api/dfxtd";
import { getMemberCardConfig } from "@/api/common";
import { mapGetters } from "vuex";
import { export2Excel } from "@/utils/excel";
import Pagination from "@/components/Pagination";
export default {
  components: {
    customTable,
    customUpload,
    customDateTime,
    Pagination
  },
  data() {
    let that = this;
    var validateMobile = (rule, value, callback) => {
      if (!/^1[3-9]\d{9}$/.test(value)) {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    };
    return {
      status: {
        false: "禁用",
        true: "启用"
      },
      uploadUrl:
        process.env.VUE_APP_Custom +
        "/dfxtd/employeeImport?mallID=" +
        this.$route.query["mallID"],
      auditStatus: {
        0: "未认证",
        1: "已认证",
        2: "认证失败"
      },
      auditStatusOptions: [
        { k: "未认证", v: 0 },
        { k: "已认证", v: 1 },
        { k: "认证失败", v: 2 }
      ],
      rules: {
        Mobile: [{ validator: validateMobile, required: true, message: "手机号", trigger: "blur" }],
        Email: [{ required: true, message: "邮箱", trigger: "blur" }],
        CompanyId: [{ required: true, message: "公司", trigger: "blur" }]
      },
      datebeginend: [],
      addModel: {
        Mobile: "",
        Email: "",
        CompanyId: null,
        CardTypeId:null,
      },
      auditVisible: false,
      typeStatus: [
        { k: "禁用", v: 0 },
        { k: "启用", v: 1 }
      ],
      searchData: {
        CnName: null,
        EnName: null,
        IsEnable: null,
        Email: null,
        Mobile: null,
        AuditStatus: null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      },
      dgTitle:"新增员工",
      auditModel: {},
      addVisible: false,
      companies: [],
      reasons: [],
      auditRules: {
        AuditStatus: [{ required: true, message: "审核状态", trigger: "change" }],
        RID: [{ required: true, message: "驳回原因", trigger: "change" }]
      },  
      memberCard: [],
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
    getMemberCardConfig({ MallID: this.mallId }).then(res => {
      if (res.d && res.d.data) {
        this.memberCard = res.d.data || [];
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
    exportEmployee() {
      employeeExportApi(this.searchData).then(res => {
        export2Excel(res, "员工");
      });
    },
    endit(row) {
      this.dgTitle="编辑员工"
      this.addModel.Email = row.Email;
      this.addModel.CompanyId = row.CompanyId;
      this.addModel.Mobile = row.Mobile;
      this.addModel.ID = row.ID;
      this.addModel.CardTypeId=row.CardTypeId;
      this.addModel.CardTypeTitle=row.CardTypeTitle
      this.addVisible = true;
      let that = this;
    },
    addEmployee() {
      this.addModel.Email = "";
      this.addModel.Mobile = "";
      this.addModel.ID = 0;
      this.addModel.CompanyId = null;
      this.addModel.CardTypeId=null;
      this.addModel.CardTypeTitle=""
      this.addVisible = true;
    },
    btnsave() {
      this.$refs.addModel.validate(valid => {
        if (!valid) {
          return;
        }
        var param= this.addModel;
        param.CardTypeTitle=this.memberCard.find((element)=> element.ID==param.CardTypeId)?.Title??""
        employeeEditApi({...param}).then(res => {
          if (res.m == 1) {
            this.$refs.customTab.getList();
            this.$message.success("保存成功");
            this.addVisible = !this.addVisible;
          }
        });
      });
    },
    ChangeStatusDialog(row) {
      if (row.IsEnable == false) {
        this.$confirm("确定要启用吗?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        }).then(() => {
          changeEmployeeStatusApi({ ID: row.ID, IsEnable: true }).then(res => {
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
          changeEmployeeStatusApi(this.auditModel).then(res => {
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
    ChangeStatus(row) {
      let enable = false;
      if (row.IsEnable == true) {
        enable = false;
      } else {
        enable = true;
      }
      changeEmployeeStatusApi({ ID: row.ID, IsEnable: enable }).then(res => {
        if (res.m == 1) {
          this.$refs.customTab.getList();
        }
      });
    },
    getEmployeePageListApi: getEmployeePageListApi
  }
};
</script>
<style scoped>
.status {
  font-size: 28px;
  position: relative;
  top: 5px;
}

.status0 {
  color: rgb(255, 0, 0);
}

.status2 {
  color: rgb(132, 135, 138);
}

.statustrue {
  color: #00fb00;
}

.statusfalse {
  color: red;
}
</style>
