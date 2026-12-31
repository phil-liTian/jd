<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
        <div class="mg-tit-actions">
          <el-button type="primary" size="small" @click="goConfigPage">认证页配置</el-button>
          <el-button size="small" @click="goBuildingPage">楼宇管理</el-button>
        </div>
      </div>
      <customTable
        ref="customTab"
        v-model="searchData"
        :SearchFun="queryAuthPage"
        :ResetFun="resetFun"
      >
        <template #SearchContent>
          <el-form ref="form" label-width="120px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="关键词">
                  <el-input
                    placeholder="用户名/手机号/公司"
                    v-model="searchData.Keyword"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="审核状态">
                  <el-select
                    v-model="searchData.Status"
                    clearable
                    placeholder="全部"
                    class="full-width"
                  >
                    <el-option label="审核中" :value="1"></el-option>
                    <el-option label="已认证" :value="2"></el-option>
                    <el-option label="已驳回" :value="3"></el-option>
                    <el-option label="已解除" :value="4"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #TableContent>
          <el-table-column label="用户名" width="120">
            <template slot-scope="{ row }">{{ row.userName || '-' }}</template>
          </el-table-column>
          <el-table-column label="手机号" width="140">
            <template slot-scope="{ row }">{{ maskMobile(row.mobile) }}</template>
          </el-table-column>
          <el-table-column prop="companyName" label="公司" min-width="160" show-overflow-tooltip></el-table-column>
          <el-table-column prop="officeBuilding" label="办公楼宇" width="160" show-overflow-tooltip></el-table-column>
          <el-table-column label="审核状态" width="100">
            <template slot-scope="{ row }">
              <el-tag v-if="row.status === 1" type="warning">审核中</el-tag>
              <el-tag v-else-if="row.status === 2" type="success">已认证</el-tag>
              <el-tag v-else-if="row.status === 3" type="danger">已驳回</el-tag>
              <el-tag v-else-if="row.status === 4" type="info">已解除</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="rejectReason" label="拒绝原因" min-width="160" show-overflow-tooltip></el-table-column>
          <el-table-column prop="applyTime" label="申请时间" width="170"></el-table-column>
          <el-table-column prop="auditTime" label="审核时间" width="170"></el-table-column>
          <el-table-column label="操作" fixed="right" width="220">
            <template slot-scope="{ row }">
              <el-button
                v-if="row.status === 1"
                type="primary"
                size="small"
                @click="handleAudit(row)"
              >审核</el-button>
              <el-button
                v-if="row.status === 2"
                type="danger"
                size="small"
                @click="handleRevoke(row)"
              >解除认证</el-button>
              <el-button
                type="text"
                size="small"
                @click="handleDetail(row)"
              >详情</el-button>
              <el-button
                type="text"
                size="small"
                @click="handleLog(row)"
              >操作日志</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <!-- 审核对话框 -->
    <el-dialog
      title="社区身份认证审核"
      :visible.sync="auditDialogVisible"
      width="560px"
      :before-close="handleAuditDialogClose"
    >
      <el-form ref="auditForm" :model="auditForm" label-width="100px" :rules="auditRules">
        <el-form-item label="用户名">
          <el-input v-model="auditForm.userName" disabled></el-input>
        </el-form-item>
        <el-form-item label="手机号">
          <el-input :value="maskMobile(auditForm.mobile)" disabled></el-input>
        </el-form-item>
        <el-form-item label="公司">
          <el-input v-model="auditForm.companyName" disabled></el-input>
        </el-form-item>
        <el-form-item label="办公楼宇">
          <el-input v-model="auditForm.officeBuilding" disabled></el-input>
        </el-form-item>
        <el-form-item v-if="auditForm.cardImage" label="名片">
          <el-image
            class="card-thumb"
            :src="formatImgUrl(auditForm.cardImage, 240, 160)"
            :preview-src-list="[formatImgUrl(auditForm.cardImage)]"
            fit="cover"
          ></el-image>
        </el-form-item>
        <el-form-item label="审核结果" prop="status">
          <el-radio-group v-model="auditForm.status">
            <el-radio :label="2">通过</el-radio>
            <el-radio :label="3">拒绝</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="auditForm.status === 3" label="拒绝原因" prop="rejectReason">
          <el-input
            type="textarea"
            :rows="3"
            v-model="auditForm.rejectReason"
            placeholder="请输入拒绝原因"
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

    <!-- 详情对话框 -->
    <el-dialog
      title="认证详情"
      :visible.sync="detailDialogVisible"
      width="560px"
    >
      <el-descriptions :column="1" border>
        <el-descriptions-item label="用户名">{{ detailData.userName || '-' }}</el-descriptions-item>
        <el-descriptions-item label="手机号">{{ maskMobile(detailData.mobile) }}</el-descriptions-item>
        <el-descriptions-item label="公司">{{ detailData.companyName }}</el-descriptions-item>
        <el-descriptions-item label="办公楼宇">{{ detailData.officeBuilding }}</el-descriptions-item>
        <el-descriptions-item label="名片">
          <el-image
            v-if="detailData.cardImage"
            class="card-thumb"
            :src="formatImgUrl(detailData.cardImage, 240, 160)"
            :preview-src-list="[formatImgUrl(detailData.cardImage)]"
            fit="cover"
          ></el-image>
          <span v-else>无</span>
        </el-descriptions-item>
        <el-descriptions-item label="审核状态">{{ detailData.statusText }}</el-descriptions-item>
        <el-descriptions-item label="拒绝原因">{{ detailData.rejectReason || '-' }}</el-descriptions-item>
        <el-descriptions-item label="申请时间">{{ detailData.applyTime || '-' }}</el-descriptions-item>
        <el-descriptions-item label="审核时间">{{ detailData.auditTime || '-' }}</el-descriptions-item>
        <el-descriptions-item v-if="detailData.revokeTime" label="解除时间">{{ detailData.revokeTime }}</el-descriptions-item>
      </el-descriptions>
      <span slot="footer" class="dialog-footer">
        <el-button @click="detailDialogVisible = false">关 闭</el-button>
      </span>
    </el-dialog>

    <!-- 操作日志对话框 -->
    <el-dialog
      title="操作日志"
      :visible.sync="logDialogVisible"
      width="780px"
    >
      <el-table :data="logData" border size="small" v-loading="logLoading">
        <el-table-column prop="operationTime" label="时间" width="170"></el-table-column>
        <el-table-column label="操作" width="100">
          <template slot-scope="{ row }">{{ row.operationTypeText }}</template>
        </el-table-column>
        <el-table-column label="操作人" width="120">
          <template slot-scope="{ row }">{{ row.operatorName }}</template>
        </el-table-column>
        <el-table-column label="角色" width="100">
          <template slot-scope="{ row }">{{ row.operatorTypeText }}</template>
        </el-table-column>
        <el-table-column prop="remark" label="备注" min-width="160" show-overflow-tooltip></el-table-column>
      </el-table>
      <el-pagination
        v-if="logTotal > logPageSize"
        layout="prev, pager, next"
        :total="logTotal"
        :page-size="logPageSize"
        :current-page.sync="logPageIndex"
        @current-change="loadLog"
        class="log-pagination"
      ></el-pagination>
      <span slot="footer" class="dialog-footer">
        <el-button @click="logDialogVisible = false">关 闭</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import customTable from '@/components/customTableV2'
import { queryAuthPage, auditAuth, getAuthDetail, revokeAuth, queryAuthLog } from '@/api/xtd3-auth-api'
import { mapGetters } from 'vuex'
import { formatImgUrl } from '@/utils'

export default {
  components: { customTable },
  computed: {
    ...mapGetters(['mallId'])
  },
  data() {
    return {
      searchData: {
        Keyword: null,
        Status: null
      },
      // 审核
      auditDialogVisible: false,
      auditLoading: false,
      auditForm: {
        id: null,
        userName: '',
        mobile: '',
        companyName: '',
        officeBuilding: '',
        cardImage: '',
        status: 2,
        rejectReason: ''
      },
      auditRules: {
        status: [{ required: true, message: '请选择审核结果', trigger: 'change' }],
        rejectReason: [{ required: true, message: '请输入拒绝原因', trigger: 'blur' }]
      },
      // 详情
      detailDialogVisible: false,
      detailData: {},
      // 操作日志
      logDialogVisible: false,
      logLoading: false,
      logData: [],
      logTotal: 0,
      logPageIndex: 1,
      logPageSize: 20,
      logAuthId: null
    }
  },
  created() {
    this.searchData.MallID = this.mallId
  },
  methods: {
    queryAuthPage,
    /**
     * 手机号脱敏：前3位 + **** + 后4位，如 138****5678
     * 空值或已脱敏的值原样返回占位 '-'
     */
    maskMobile(mobile) {
      if (!mobile) return '-'
      const str = String(mobile)
      if (str.includes('*')) return str
      if (/^\d{11}$/.test(str)) {
        return str.slice(0, 3) + '****' + str.slice(-4)
      }
      return str
    },
    resetFun() {
      this.searchData = { Keyword: null, Status: null, MallID: this.mallId }
      this.$refs.customTab.getList()
    },
    handleAudit(row) {
      this.auditForm = {
        id: row.id,
        userName: row.userName,
        mobile: row.mobile,
        companyName: row.companyName,
        officeBuilding: row.officeBuilding,
        cardImage: row.cardImage,
        status: 2,
        rejectReason: ''
      }
      this.auditDialogVisible = true
      this.$nextTick(() => {
        this.$refs.auditForm.clearValidate()
      })
    },
    handleAuditDialogClose() {
      this.$refs.auditForm.resetFields()
      this.auditDialogVisible = false
    },
    submitAudit() {
      this.$refs.auditForm.validate(valid => {
        if (!valid) return
        this.auditLoading = true
        const params = {
          MallID: this.$store.getters.mallId,
          ID: this.auditForm.id,
          Status: this.auditForm.status,
          RejectReason: this.auditForm.status === 3 ? this.auditForm.rejectReason : ''
        }
        auditAuth(params).then(res => {
          this.auditLoading = false
          if (res.d.bizCode === 1) {
            this.$message.success('审核成功')
            this.auditDialogVisible = false
            this.$refs.customTab.getList()
          } else {
            this.$message.error(res.d.msg || '审核失败')
          }
        }).catch(err => {
          this.auditLoading = false
          this.$message.error(err.message || '审核失败')
        })
      })
    },
    goConfigPage() {
      this.$router.push({ path: '/a/custom/xtd/communityConfig/index', query: this.$route.query })
    },
    goBuildingPage() {
      this.$router.push({ path: '/a/custom/xtd/communityConfig/building', query: this.$route.query })
    },
    handleDetail(row) {
      const params = {
        MallID: this.$store.getters.mallId,
        ID: row.id
      }
      getAuthDetail(params).then(res => {
        if (res.d.bizCode === 1) {
          this.detailData = res.d.data
          this.detailDialogVisible = true
        } else {
          this.$message.error(res.d.msg || '获取详情失败')
        }
      }).catch(err => {
        this.$message.error(err.message || '获取详情失败')
      })
    },
    handleLog(row) {
      this.logAuthId = row.id
      this.logPageIndex = 1
      this.logDialogVisible = true
      this.loadLog()
    },
    loadLog() {
      this.logLoading = true
      const params = {
        MallID: this.$store.getters.mallId,
        AuthID: this.logAuthId,
        PageIndex: this.logPageIndex,
        PageSize: this.logPageSize
      }
      queryAuthLog(params).then(res => {
        this.logLoading = false
        if (res.d.bizCode === 1) {
          const data = res.d.data || {}
          this.logData = data.list || []
          this.logTotal = data.total || 0
        } else {
          this.$message.error(res.d.msg || '获取操作日志失败')
        }
      }).catch(err => {
        this.logLoading = false
        this.$message.error(err.message || '获取操作日志失败')
      })
    },
    handleRevoke(row) {
      this.$confirm(
        `确定要解除「${row.userName || ''}」的认证吗？解除后该用户将失去认证身份，可重新提交申请。`,
        '解除认证',
        {
          confirmButtonText: '确定解除',
          cancelButtonText: '取消',
          type: 'warning'
        }
      ).then(() => {
        const params = {
          MallID: this.$store.getters.mallId,
          ID: row.id
        }
        revokeAuth(params).then(res => {
          if (res.d.bizCode === 1) {
            this.$message.success('解除认证成功')
            this.$refs.customTab.getList()
          } else {
            this.$message.error(res.d.msg || '解除认证失败')
          }
        }).catch(err => {
          this.$message.error(err.message || '解除认证失败')
        })
      }).catch(() => {})
    }
  }
}
</script>

<style scoped lang="scss">
.mg-tit-bar {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
.mg-tit-actions {
  display: flex;
  gap: 8px;
}
.full-width {
  width: 100%;
}
.card-thumb {
  width: 120px;
  height: 80px;
}
.dialog-footer {
  text-align: right;
}
.log-pagination {
  margin-top: 12px;
  text-align: right;
}
</style>
