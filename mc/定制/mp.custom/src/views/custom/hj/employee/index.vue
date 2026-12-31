<template>
  <customLayout>
    <customTable ref="customTab" v-model="searchData" :SearchFun="queryList">
      <template #SearchContent>
        <el-form ref="form" label-width="170px" size="large">
          <el-row>
            <el-col :span="8">
              <el-form-item label="会员手机号">
                <el-input placeholder="会员手机号" v-model="searchData.mobile" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="姓名">
                <el-input placeholder="姓名" v-model="searchData.userName" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="邮箱">
                <el-input placeholder="邮箱" v-model="searchData.email" clearable></el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="8">
              <el-form-item label="办公楼">
                <el-input placeholder="办公楼" v-model="searchData.office" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="公司">
                <el-input placeholder="公司" v-model="searchData.company" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="状态">
                <el-select style="width: 100%;" v-model="searchData.status" clearable placeholder="请选择">
                  <el-option v-for="item in statusList" :key="item.status" :label="item.txt" :value="item.status">
                  </el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="8">
              <el-form-item label="审核时间">
                <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="timeStart"
                  endKey="timeEnd"></custom-date-time>
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
      </template>
      <template #ActionBtn>
        <el-button plain size="small" @click="dialogOfficeConfig = true" type="primary">办公楼配置</el-button>
        <el-button plain size="small" @click="Export()" type="primary">导出</el-button>
      </template>

      <template #TableContent>
        <el-table-column prop="id" label="id"></el-table-column>
        <el-table-column prop="userId" label="用户id"></el-table-column>
        <el-table-column prop="userName" label="用户名"></el-table-column>
        <el-table-column prop="mobile" label="手机号"></el-table-column>
        <el-table-column prop="createTime" label="提交时间"></el-table-column>
        <el-table-column prop="email" label="邮箱"></el-table-column>
        <el-table-column prop="office" label="办公楼"></el-table-column>
        <el-table-column prop="company" label="公司"></el-table-column>
        <el-table-column prop="gender" label="性别"></el-table-column>
        <el-table-column prop="status" label="审核状态">
          <template slot-scope="{ row }">
            {{ statusList.find(x => x.status == row.status).txt }}
          </template>
        </el-table-column>
        <el-table-column prop="status" label="审核人">
          <template slot-scope="{ row }">
            <span v-if="row.status != 0">{{ `${row.approvaler}(${row.approvalerId})` }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="reviewComments" label="审核意见">
          <template slot-scope="{ row }">
            <el-tooltip class="item" effect="dark" :content="row.reviewComments" placement="top">
              <span v-if="row.status == -1">{{ formatEllipsis(row.reviewComments + "", 10) }}</span>
            </el-tooltip>
          </template>
        </el-table-column>
        <el-table-column prop="approvalTime" label="审核时间">
          <template slot-scope="{ row }">
            <span v-if="row.status != 0">{{ `${row.approvalTime}` }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="operation" label="操作">
          <template slot-scope="{ row }">
            <el-button v-if="row.status == 0" type="text" size="small" @click="Approval(row)">审核</el-button>
            <el-button v-if="row.status != 0" type="text" size="small" @click="Approval(row, true)">查看</el-button>
            <el-button v-if="row.status == 1" type="text" size="small" @click="revoke(row)">解除认证</el-button>
          </template>
        </el-table-column>
      </template>
    </customTable>

    <el-dialog @open="queryHJOfficeConfigList(officeNameSearchData)" :visible.sync="dialogOfficeConfig" title="办公楼配置">
      <customTable ref="OfficeConfigTab" :hasSearchBtn="false" v-model="officeNameSearchData"
        :SearchFun="queryHJOfficeConfigList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="16">
                <el-form-item label="办公楼名称">
                  <el-input placeholder="办公楼名称" v-model="officeNameSearchData.officeName" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>
        <template #ActionBtn>
          <el-button plain size="small" @click="addOfficeConfig" type="primary">新增</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" label="id"></el-table-column>
          <el-table-column prop="officeName" label="办公楼名称">
            <template slot-scope="{ row }">
              <el-input placeholder="办公楼名称" v-model="row.officeName" clearable></el-input>
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="saveOfficeName(row)">保存</el-button>
              <el-button type="text" size="small" @click="delOfficeName(row)">删除</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </el-dialog>

    <el-dialog :visible.sync="dialogApproval" title="审核信息">
      <el-descriptions title="认证信息">
        <el-descriptions-item label="用户id">{{ ApprovalData.userId }}</el-descriptions-item>
        <el-descriptions-item label="用户名">{{ ApprovalData.userName }}</el-descriptions-item>
        <el-descriptions-item label="手机号">{{ ApprovalData.mobile }}</el-descriptions-item>
        <el-descriptions-item label="邮箱">{{ ApprovalData.email }}</el-descriptions-item>
        <el-descriptions-item label="办公楼">{{ ApprovalData.office }}</el-descriptions-item>
        <el-descriptions-item label="公司">{{ ApprovalData.company }}</el-descriptions-item>
        <el-descriptions-item label="性别">{{ ApprovalData.gender }}</el-descriptions-item>
      </el-descriptions>

      <el-form :model="ApprovalData" ref="ApprovalData" label-width="120px">
        <el-form-item label="审核" prop="AuditStatus">
          <el-radio-group v-model="ApprovalData.status" size="medium">
            <el-radio border :label="1" name="status">通过</el-radio>
            <el-radio border :label="-1" name="status">驳回</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="ApprovalData.status == -1" label="驳回原因" prop="RID">
          <el-input type="textarea" :rows="2" placeholder="请输入内容" v-model="ApprovalData.reviewComments">
          </el-input>
        </el-form-item>
      </el-form>
      <div v-if="!dialogApprovalLook" slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnAudit">确 认</el-button>
      </div>
    </el-dialog>
  </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout";
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { formatEllipsis } from "@/utils/formatEllipsis";
import { getHJEmployee, ApprovalHJEmployee, revokeAuthentication, getHJOfficeConfig, saveHJOfficeConfig, delHJOfficeConfig, ExportHJEmployee } from "@/api/hj-api";

import { mapGetters } from "vuex";

export default {
  components: {
    customTable,
    customLayout,
    customDateTime
  },
  mounted: function () {

  },
  data() {
    return {
      searchData: {
        mobile: null,
        userName: null,
        email: null,
        office: null,
        company: null,
        status: null,
        timeStart: "",
        timeEnd: ""
      },
      dialogOfficeConfig: false,
      officeNameSearchData: {
        officeName: null
      },
      OfficeConfigData: [],
      dialogApproval: false,
      ApprovalData: {},
      statusList: [
        {
          status: 0,
          txt: "未审核"
        },
        {
          status: 1,
          txt: "审核通过"
        },
        {
          status: -1,
          txt: "驳回"
        },
        {
          status: -2,
          txt: "解除绑定"
        }
      ],
      dialogApprovalLook: true
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    queryList: getHJEmployee,
    formatEllipsis: formatEllipsis,
    async queryHJOfficeConfigList(searchD) {
      if (this.dialogOfficeConfig) {
        let res1 = await getHJOfficeConfig(searchD)
        this.OfficeConfigData = res1.d.data.data
      }
      return {
        "m": 1,
        "e": "",
        "d": {
          "bizCode": 1,
          "msg": "",
          "data": {
            "pageIndex": 1,
            "pageSize": 10,
            "totalCount": 0,
            "data": this.OfficeConfigData
          }
        }
      }
    },
    addOfficeConfig: function () {
      this.$refs.OfficeConfigTab.tableData.unshift({ id: 0, officeName: "" })
    },
    saveOfficeName(row) {
      if (!row.officeName) {
        this.$message.error("请填写办公楼名称")
        return
      }
      saveHJOfficeConfig({ id: row.id, value: row.officeName }).then(res => {
        if (res.d.data) {
          this.$message.success("保存成功")
          this.$refs.OfficeConfigTab.getList();
        } else {
          this.$message.error(res.d.msg)
        }
      })
    },
    delOfficeName(row) {
      this.$confirm("此操作将会删除该办公楼信息, 是否确认删除?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          delHJOfficeConfig({ id: row.id }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1 && response.d.data) {
              this.$message({
                type: "success",
                message: "删除成功!"
              });
              this.$refs.OfficeConfigTab.getList();
            } else {
              this.$message({
                type: "fail",
                message: response.e
              });
            }
          });
        })
        .catch(() => { });
    },
    Approval(row, look) {
      this.dialogApproval = true
      this.dialogApprovalLook = look
      this.ApprovalData = row;
    },
    btnAudit() {
      ApprovalHJEmployee({ reviewComments: this.ApprovalData.reviewComments, status: this.ApprovalData.status, id: this.ApprovalData.id }).then(res => {
        if (res.d.data) {
          this.$message.success("操作成功")
          this.$refs.customTab.getList();
          this.dialogApproval = false;
        } else {
          this.$message.error(res.d.msg)
        }
      })
    },
    revoke(row) {
      this.$confirm(`确定解除${row.userName}的认证身份吗?`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          revokeAuthentication({ id: row.id }).then(response => {
            if (response.m == 1&&response.d.bizCode==1) {
              this.$message({
                type: "success",
                message: "解除成功!"
              });
              this.$refs.customTab.getList();
            } else {
              this.$message({
                type: "fail",
                message: response.e
              });
            }
          });
        })
        .catch(() => { });
    },
    Export() {
      let data = { ...this.searchData };
      let dataList = Object.entries(data);
      let _resResult = dataList.map(item => {
        if (item[1]) {
          return item[0] + "=" + item[1];
        } else {
          return "";
        }
      });
      _resResult = _resResult.filter(item => item);
      let parm = _resResult.join("&");
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/HJ/ExportHJEmployee?${parm}`;
    }
  },
  filters: {

  }
};
</script>


<style scoped>
.upload-demo {
  display: inline-block;
  margin: 0 10px;
}
</style>
