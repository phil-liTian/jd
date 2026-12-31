<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable
        ref="customTab"
        v-model="searchData"
        :SearchFun="hotelCertAuditList"
        :ResetFun="resetFun"
      >
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <!-- <el-col :span="8">
                <el-form-item label="姓名">
                  <el-input
                    placeholder="请输入姓名"
                    v-model="searchData.userName"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col> -->
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input
                    placeholder="请输入手机号"
                    v-model="searchData.mobile"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="审核状态">
                  <el-select
                    v-model="searchData.status"
                    clearable
                    placeholder="全部"
                    style="width: 100%"
                  >
                    <el-option label="待审核" :value="0"></el-option>
                    <el-option label="已通过" :value="2"></el-option>
                    <el-option label="已拒绝" :value="3"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="申请时间">
                  <custom-date-time-v2
                    ref="applyTime"
                    v-model="searchData"
                    beginKey="applyStartTime"
                    endKey="applyEndTime"
                  ></custom-date-time-v2>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template> 
        
        <template #ActionBtn>
          <el-button plain size="small" @click="Export()" type="primary" icon="el-icon-download">导出</el-button>
        </template> 
        
        <template #TableContent>
          <el-table-column prop="userId" label="用户ID"></el-table-column>
          <el-table-column prop="userName" width="120" label="姓名"></el-table-column>
          <el-table-column prop="mobile" label="手机号" />
         
          <el-table-column prop="status" label="审核状态" width="100" >
            <template slot-scope="{ row }">
              <el-tag v-if="row.status === -1" type="danger">已取消</el-tag>
              <el-tag v-if="row.status === 0" type="warning">待审核</el-tag>
              <el-tag v-if="row.status === 2" type="success">已通过</el-tag>
              <el-tag v-if="row.status === 3" type="danger">已拒绝</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="auditRemark" label="审核备注"></el-table-column>
          <el-table-column prop="applyTime" label="申请时间"></el-table-column>
          <el-table-column prop="auditTime" label="审核时间"></el-table-column>
          <el-table-column label="操作" fixed="right">
            <template slot-scope="{ row }">
              <el-button
                v-if="row.status === 0"
                type="primary"
                size="small"
                @click="handleAudit(row)"
              >
                审核
              </el-button>
              <el-button
                v-if="row.status === 2"
                type="text"
                size="small"
                style="color: #f56c6c;"
                @click="handleDelete(row)"
              >
                取消认证
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <!-- 审核对话框 -->
    <el-dialog
      title="酒店认证审核"
      :visible.sync="auditDialogVisible"
      width="500px"
      :before-close="handleAuditDialogClose"
    >
      <el-form ref="auditForm" :model="auditForm" label-width="100px" :rules="auditRules">
        <el-form-item label="姓名">
          <el-input v-model="auditForm.name" disabled></el-input>
        </el-form-item>
        <el-form-item label="手机号">
          <el-input v-model="auditForm.mobile" disabled></el-input>
        </el-form-item>
        
        <el-form-item label="审核结果" prop="auditResult">
          <el-radio-group v-model="auditForm.auditResult">
            <el-radio :label="0">通过</el-radio>
            <el-radio :label="1">拒绝</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="审核备注" prop="auditRemark">
          <el-input
            type="textarea"
            :rows="3"
            v-model="auditForm.auditRemark"
            placeholder="请输入审核备注"
            maxlength="200"
            show-word-limit
          ></el-input>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="auditDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="submitAudit" :loading="auditLoading">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTimeV2 from "@/components/customDateTimeV2";
import { hotelCertAuditList, hotelCertAudit, hotelCertExport, exportHotelCertList, deleteCertification } from "@/api/hangtiankej";

export default {
  components: {
    customTable,
    customDateTimeV2
  },
  data() {
    return {
      searchData: {
        name: null,
        mobile: null,
        status: null,
        applyStartTime: null,
        applyEndTime: null
      },
      auditDialogVisible: false,
      auditLoading: false,
      auditForm: {
        certId: null,
        userId: null,
        name: '',
        mobile: '',
        auditResult: 0,
        auditRemark: ''
      },
      auditRules: {
        auditResult: [
          { required: true, message: '请选择审核结果', trigger: 'change' }
        ],
        auditRemark: [
          { required: true, message: '请输入审核备注', trigger: 'blur' }
        ]
      }
    };
  },
  methods: {
    hotelCertAuditList,
    resetFun() {
      this.searchData = {
        name: null,
        mobile: null,
        status: null,
        applyStartTime: null,
        applyEndTime: null
      };
      this.$refs.customTab.getList();
    },
    handleAudit(row) {
      this.auditForm = {
        certId: row.certId,
        userId: row.userId,
        name: row.userName,
        mobile: row.mobile,
        auditResult: 0,
        auditRemark: ''
      };
      this.auditDialogVisible = true;
      this.$nextTick(() => {
        this.$refs.auditForm.clearValidate();
      });
    },
    handleAuditDialogClose() {
      this.$refs.auditForm.resetFields();
      this.auditDialogVisible = false;
    },
    submitAudit() {
      this.$refs.auditForm.validate(valid => {
        if (valid) {
          this.auditLoading = true;
          hotelCertAudit(this.auditForm).then(res => {
            this.auditLoading = false;
            if (res.d.bizCode === 1) {
              this.$message.success('审核成功');
              this.auditDialogVisible = false;
              this.$refs.customTab.getList();
            } else {
              this.$message.error(res.message || '审核失败');
            }
          }).catch(err => {
            this.auditLoading = false;
            this.$message.error(err.message || '审核失败');
          });
        }
      });
    },
    
    Export() {
      const params = {
        MallID: this.$store.getters.mallId,
        name: this.searchData.name,
        mobile: this.searchData.mobile,
        status: this.searchData.status
      };
      
      if (this.searchData.applyStartTime) {
        params.startTime = this.searchData.applyStartTime;
      }
      if (this.searchData.applyEndTime) {
        params.endTime = this.searchData.applyEndTime;
      }
      
      // 导出时移除分页参数，获取所有符合条件的数据
      delete params.pageIndex;
      delete params.pageSize;
      
      this.$confirm('确定要导出当前筛选条件下的数据吗？', '导出确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        exportHotelCertList(params).then(res => {
          if (res.d.bizCode === 1) {
            this.$message.success('导出任务已创建，请到下载中心查看');
          } else {
            this.$message.error(res.message || '导出失败');
          }
        }).catch(err => {
          this.$message.error(err.message || '导出失败');
        });
      }).catch(() => {
        // 取消导出
      });
    },
    handleDelete(row) {
      this.$confirm('确定要取消该酒店认证记录吗？', '删除确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        const params = {
          mallID: this.$store.getters.mallId,
          id: row.certId,
          type: 2 // 2表示酒店认证
        };
        
        deleteCertification(params).then(res => {
          if (res.d.bizCode === 1) {
            this.$message.success('删除成功');
            this.$refs.customTab.getList(); // 刷新列表
          } else {
            this.$message.error(res.message || '删除失败');
          }
        }).catch(err => {
          this.$message.error(err.message || '删除失败');
        });
      }).catch(() => {
        // 取消删除
      });
    }
  }
};
</script>

<style scoped lang="scss">
.app-container {
}

.dialog-footer {
  text-align: right;
}
</style>