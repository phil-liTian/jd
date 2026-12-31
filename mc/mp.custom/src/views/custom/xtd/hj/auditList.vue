<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable
        ref="customTab"
        v-model="searchData"
        :ResetFun="resetFun"
        :SearchFun="getAuditRecordPageList"
      >
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="手机号" prop="Mobile">
                  <el-input placeholder="手机号" v-model="searchData.Mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="原会籍商场">
                  <el-select
                    v-model="searchData.OriginalHJMallId"
                    placeholder="原会籍商场"
                    style="width: 100%"
                    clearable
                  >
                    <el-option
                      v-for="item in mallList"
                      :key="item.MallID"
                      :label="item.MallName"
                      :value="item.MallID"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #TableContent>
          <el-table-column prop="NickName" label="用户昵称"></el-table-column>
          <el-table-column prop="Mobile" label="会员手机号"></el-table-column>
          <el-table-column prop="CardTitle" label="等级"></el-table-column>
          <el-table-column prop="OriginalHJMallName" label="原会籍"></el-table-column>
          <el-table-column prop="ApplyTime" label="申请时间"></el-table-column>
          <el-table-column label="审核状态">
            <template slot-scope="{ row }">
              {{ getAuditStatusText(row.AuditStatus) }}
            </template>
          </el-table-column>
          <el-table-column label="处理人账号">
            <template slot-scope="{ row }">
              {{ row.auditInfo?.operatorName || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="审核时间">
            <template slot-scope="{ row }">
              {{ row.auditInfo?.operatorTime || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="审核备注">
            <template slot-scope="{ row }">
              <el-tooltip
                v-if="row.auditInfo?.remarks"
                :content="row.auditInfo.remarks"
                placement="top"
                :disabled="row.auditInfo.remarks.length <= 10"
              >
                <span>{{ row.auditInfo.remarks.length > 10 ? row.auditInfo.remarks.substring(0, 10) + '...' : row.auditInfo.remarks }}</span>
              </el-tooltip>
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column label="操作" fixed="right">
            <template slot-scope="{ row }">
              <el-button v-if="row.AuditStatus === 0" type="text" size="small" @click="openAuditDialog(row)">审核</el-button>
              <span v-else>-</span>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <!-- 审核对话框 -->
    <el-dialog
      :visible.sync="auditDialogVisible"
      title="会籍审核"
      width="30%"
      v-if="auditDialogVisible"
    >
      <el-form
        :model="auditForm"
        label-position="right"
        label-width="100px"
        ref="auditForm"
      >
        <el-form-item label="审核状态" prop="AuditStatus">
          <el-radio-group v-model="auditForm.AuditStatus">
            <el-radio :label="1">审核通过</el-radio>
            <el-radio :label="-1">审核不通过</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="审核备注" prop="Remark">
          <el-input
            type="textarea"
            :rows="4"
            placeholder="请输入审核备注"
            v-model="auditForm.Remark"
          >
          </el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="auditDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="submitAudit">确认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import { mapGetters } from "vuex";
import { getAuditRecordPageList, updateAuditRecord } from "@/api/xtd-api";
import { getGroupMallList } from "@/api/common";
import moment from "moment";

export default {
  components: {
    customTable
  },
  data() {
    return {
      searchData: {
        Mobile: null,
        OriginalHJMallId: null
      },
      mallList: [],
      auditDialogVisible: false,
      auditForm: {
        AuditStatus: 1,
        Remark: ""
      },
      currentAuditRow: null
    };
  },
  computed: {
    ...mapGetters(["mallId", "mgroupID"])
  },
  created() {
    if (this.$route.path.includes("group")) {
      this.searchData.GroupId = this.$route.query.mgroupID;
    } else {
      this.searchData.MallID = this.mallId;
    }
    
    // 获取商场列表
    getGroupMallList({ GroupID: this.searchData.GroupId, MallID: this.searchData.MallID }).then(
      res => {
        this.mallList = res.d.data ?? [];
      }
    );
  },
  methods: {
    getAuditRecordPageList,
    resetFun() {
      this.searchData = {
        Mobile: null,
        OriginalHJMallId: null
      };
      if (this.$route.path.includes("group")) {
        this.searchData.GroupId = this.$route.query.mgroupID;
      } else {
        this.searchData.MallID = this.mallId;
      }
    },
    getAuditStatusText(status) {
      const statusMap = {
        0: '待审核',
        1: '审核通过',
        '-1': '审核人不通过'
      };
      return statusMap[status] || '未知';
    },
    openAuditDialog(row) {
      this.currentAuditRow = row;
      this.auditForm = {
        AuditStatus: 1,
        Remark: ""
      };
      this.auditDialogVisible = true;
    },
    submitAudit() {
      if (!this.auditForm.AuditStatus && this.auditForm.AuditStatus !== -1) {
        this.$message.error('请选择审核状态');
        return;
      }
      
      const auditData = {
        Id: this.currentAuditRow.Id,
        MallID: this.mallId,
        AuditStatus: this.auditForm.AuditStatus,
        Remark: this.auditForm.Remark
      };

      updateAuditRecord(auditData).then(response => {
        if (response.m == 1) {
          if (response.d.bizCode == 1) {
            this.$message({
              message: '审核操作成功',
              type: 'success',
              onClose: () => {
                this.auditDialogVisible = false;
                this.$refs.customTab.getList();
              }
            });
          } else {
            this.$message.error(response.d.msg || '审核操作失败');
          }
        } else {
          this.$message.error(response.e || '审核操作失败');
        }
      }).catch(error => {
        this.$message.error('审核操作失败');
      });
    }
  }
};
</script>
<style lang="scss" scoped></style>