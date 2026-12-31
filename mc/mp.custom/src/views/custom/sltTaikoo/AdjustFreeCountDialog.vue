<template>
  <el-dialog
    title="调整会员免费次数"
    :visible.sync="visible"
    width="600px"
    :before-close="handleClose"
    @close="resetForm"
  >
    <el-form
      ref="form"
      :model="form"
      :rules="rules"
      label-width="120px"
      v-loading="loading"
    >
      <!-- 手机号查询 -->
      <el-form-item label="手机号" prop="mobile">
        <el-input
          v-model="form.mobile"
          placeholder="请输入手机号"
          maxlength="11"
          @blur="queryMemberInfo"
        >
          <el-button
            slot="append"
            type="primary"
            @click="queryMemberInfo"
            :loading="queryLoading"
          >查询</el-button>
        </el-input>
      </el-form-item>

      <!-- 会员信息显示 -->
      <div v-if="memberInfo.userId" class="member-info">
        <el-alert
          :title="`会员信息：用户ID ${memberInfo.userId}`"
          type="info"
          :closable="false"
          show-icon
        />
        
        <!-- 当前次数显示 -->
        <el-row :gutter="20" class="count-cards-row">
          <el-col :span="8">
            <div class="count-card">
              <div class="count-label">临时预约次数</div>
              <div class="count-value">{{ memberInfo.temporaryReservationFreeCount || 0 }}</div>
            </div>
          </el-col>
          <el-col :span="8">
            <div class="count-card">
              <div class="count-label">提前预约次数</div>
              <div class="count-value">{{ memberInfo.advanceReservationFreeCount || 0 }}</div>
            </div>
          </el-col>
          <el-col :span="8">
            <div class="count-card">
              <div class="count-label">下午茶次数</div>
              <div class="count-value">{{ memberInfo.freeAfternoonTeaCount || 0 }}</div>
            </div>
          </el-col>
        </el-row>

        <!-- 次数调整 -->
        <div class="adjust-section">
          <h4>调整次数（增加/减少）</h4>
          <el-row :gutter="20">
            <el-col :span="24">
              <el-form-item label="临时预约" prop="temporaryAdd">
                <el-input-number
                  v-model="form.temporaryAdd"
                  :min="-999"
                  :max="999"
                  controls-position="right"
                />
                <div class="result-text">
                  调整后：{{ (memberInfo.temporaryReservationFreeCount || 0) + (form.temporaryAdd || 0) }}
                </div>
              </el-form-item>
            </el-col>
            <el-col :span="24">
              <el-form-item label="提前预约" prop="advanceAdd">
                <el-input-number
                  v-model="form.advanceAdd"
                  :min="-999"
                  :max="999"
                  controls-position="right"
                />
                <div class="result-text">
                  调整后：{{ (memberInfo.advanceReservationFreeCount || 0) + (form.advanceAdd || 0) }}
                </div>
              </el-form-item>
            </el-col>
            <el-col :span="24">
              <el-form-item label="下午茶" prop="afternoonTeaAdd">
                <el-input-number
                  v-model="form.afternoonTeaAdd"
                  :min="-999"
                  :max="999"
                  controls-position="right"
                />
                <div class="result-text">
                  调整后：{{ (memberInfo.freeAfternoonTeaCount || 0) + (form.afternoonTeaAdd || 0) }}
                </div>
              </el-form-item>
            </el-col>
          </el-row>
        </div>
      </div>
    </el-form>

    <div slot="footer" class="dialog-footer">
      <el-button @click="handleClose">取消</el-button>
      <el-button
        type="primary"
        @click="handleSubmit"
        :disabled="!memberInfo.userId || (form.temporaryAdd === 0 && form.advanceAdd === 0 && form.afternoonTeaAdd === 0)"
        :loading="submitLoading"
      >确定调整</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { getUserFreeReservationCount, addUserFreeReservationCount } from '@/api/sltTaikoo/vicReservation'

export default {
  name: 'AdjustFreeCountDialog',
  props: {
    visible: {
      type: Boolean,
      default: false
    },
    mallId: {
      type: Number,
      required: true
    }
  },
  data() {
    return {
      loading: false,
      queryLoading: false,
      submitLoading: false,
      form: {
        mobile: '',
        temporaryAdd: 0,
        advanceAdd: 0,
        afternoonTeaAdd: 0
      },
      memberInfo: {},
      rules: {
        mobile: [
          { required: true, message: '请输入手机号', trigger: 'blur' },
          { pattern: /^1[3-9]\d{9}$/, message: '请输入正确的手机号', trigger: 'blur' }
        ],
        temporaryAdd: [
          { type: 'number', min: -999, max: 999, message: '调整次数必须在-999到999之间', trigger: 'change' }
        ],
        advanceAdd: [
          { type: 'number', min: -999, max: 999, message: '调整次数必须在-999到999之间', trigger: 'change' }
        ],
        afternoonTeaAdd: [
          { type: 'number', min: -999, max: 999, message: '调整次数必须在-999到999之间', trigger: 'change' }
        ]
      }
    }
  },
  methods: {
    // 查询会员信息
    async queryMemberInfo() {
      if (!this.form.mobile) {
        this.$message.warning('请输入手机号')
        return
      }
      
      if (!/^1[3-9]\d{9}$/.test(this.form.mobile)) {
        this.$message.error('请输入正确的手机号')
        return
      }

      this.queryLoading = true
      try {
        const response = await getUserFreeReservationCount({
          mobile: this.form.mobile
        })
        
        if (response.d.bizCode === 1) {
          this.memberInfo = response.d.data || {}
          if (!this.memberInfo.userId) {
            this.$message.warning('未找到该手机号对应的会员信息')
          } else {
            this.$message.success('查询成功')
          }
        } else {
          this.$message.error(response.msg || '查询失败')
          this.memberInfo = {}
        }
      } catch (error) {
        console.error('查询会员信息失败:', error)
        this.$message.error('查询失败，请稍后重试')
        this.memberInfo = {}
      } finally {
        this.queryLoading = false
      }
    },

    // 提交调整
    async handleSubmit() {
      if (!this.memberInfo.userId) {
        this.$message.warning('请先查询会员信息')
        return
      }

      const hasAnyChange = this.form.temporaryAdd !== 0 || this.form.advanceAdd !== 0 || this.form.afternoonTeaAdd !== 0
      if (!hasAnyChange) {
        this.$message.warning('请至少调整一种类型的次数')
        return
      }

      this.submitLoading = true
      try {
        const response = await addUserFreeReservationCount({
          mobile: this.form.mobile,
          temporaryReservationFreeCount: this.form.temporaryAdd || 0,
          advanceReservationFreeCount: this.form.advanceAdd || 0,
          freeAfternoonTeaCount: this.form.afternoonTeaAdd || 0
        })

        if (response.d.bizCode === 1) {
          this.$emit('success')
          this.handleClose()
        } else {
          this.$message.error(response.msg || '调整失败')
        }
      } catch (error) {
        console.error('调整失败:', error)
        this.$message.error('调整失败，请稍后重试')
      } finally {
        this.submitLoading = false
      }
    },

    // 关闭对话框
    handleClose() {
      this.$emit('update:visible', false)
    },

    // 重置表单
    resetForm() {
      this.form = {
        mobile: '',
        temporaryAdd: 0,
        advanceAdd: 0,
        afternoonTeaAdd: 0
      }
      this.memberInfo = {}
      this.$refs.form && this.$refs.form.resetFields()
    }
  }
}
</script>

<style scoped>
.member-info {
  margin-top: 20px;
  padding: 20px;
  background-color: #f8f9fa;
  border-radius: 4px;
}

.count-cards-row {
  margin-top: 20px;
}

.adjust-section {
  margin-top: 30px;
}

.count-card {
  text-align: center;
  padding: 15px;
  background: white;
  border-radius: 4px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.count-label {
  font-size: 14px;
  color: #666;
  margin-bottom: 8px;
}

.count-value {
  font-size: 24px;
  font-weight: bold;
  color: #409EFF;
}

.result-text {
  font-size: 16px;
  text-align: center;
  display: inline-block;
  margin-left: 10px;
}

.dialog-footer {
  text-align: right;
}

h4 {
  margin: 0 0 15px 0;
  color: #333;
}
.el-input{
  width: 400px;
}
</style>