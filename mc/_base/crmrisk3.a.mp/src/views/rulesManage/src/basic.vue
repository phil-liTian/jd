<template>
  <div class="manage-main">
    <el-form :model="formData" label-width="260px" :rules="rules" ref="setFormModel">
      <el-row>
        <el-col :span="24">
          <div class="title">
            <strong>积分处理方式</strong>
            <span class="tips" style="padding-left: 10px">若同时触发积分超上限以及异常积分规则，并且选择了不同的配置时，以人工审核为准。</span>
          </div>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="12">
          <el-form-item v-if="isProject" :label="'使用项目独立配置'">
            <!-- 集团层"允许项目使用独立配置"开关关闭时，项目层"使用项目独立配置"开关不可编辑 -->
            <el-switch 
              v-model="formData.projectAloneSetting" 
              :active-value="1" 
              :inactive-value="0" 
              @change="changeswitch"
              :disabled="projectSets.parentProjectAloneSetting === 0"
            >
            </el-switch>
          </el-form-item>
          <el-form-item v-if="!isProject" :label="'允许项目使用独立配置'">
            <el-switch v-model="formData.projectAloneSetting" :active-value="1" :inactive-value="0"> </el-switch>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="24">
          <el-form-item label="消费积分超上限条件设置" prop="consBonusLimitSetting">
            <el-checkbox-group v-model="formData.consBonusLimitSetting" :disabled="disabledPointSettings">
              <el-row>
                <el-col :span="4" style="min-width: 230px">
                  <el-checkbox :label="1">以优先级最高的规则中积分额度上限进行剩余积分额度赋分</el-checkbox>
                </el-col>               
              </el-row>
            </el-checkbox-group>
          </el-form-item>
        </el-col>
      </el-row>

      <el-row>
        <el-col :span="12">
          <el-form-item label="超上限积分处理方式" prop="bonusLimitSetting">
            <el-radio-group v-model="formData.bonusLimitSetting" :disabled="disabledPointSettings">
              <el-radio :label="1">消费积分积0分，其他类型积分不允许积分</el-radio>
              <el-radio :label="2">人工审核</el-radio>
            </el-radio-group>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="12">
          <el-form-item label="异常积分处理方式" prop="bonusRiskSetting">
            <el-radio-group v-model="formData.bonusRiskSetting" :disabled="disabledPointSettings">
              <el-radio :label="1">消费积分积0分，其他类型积分不允许积分</el-radio>
              <el-radio :label="2">人工审核</el-radio>
            </el-radio-group>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="24">
          <el-form-item label="黑名单用户触发以下风控直接驳回" prop="blackRefuseRuleList">
            <el-checkbox-group v-model="formData.blackRefuseRuleList" :disabled="disabledPointSettings">
              <el-row>
                <el-col :span="4" style="min-width: 230px">
                  <el-checkbox :label="1">异常积分规则&积分上限规则</el-checkbox>
                </el-col>
                <el-col :span="16">
                  <span class="tips">勾选后，黑名单用户触发异常积分规则或积分上限规则直接驳回</span>
                </el-col>
              </el-row>
            </el-checkbox-group>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="24">
          <el-form-item label="白名单用户不受以下规则限制" prop="whiteRuleList">
            <el-checkbox-group v-model="formData.whiteRuleList" :disabled="disabledPointSettings">
              <el-row>
                <el-col :span="4" style="min-width: 230px">
                  <el-checkbox :label="1">异常积分规则&积分上限规则</el-checkbox>
                </el-col>
                <el-col :span="16">
                  <span class="tips">勾选后，白名单用户触发异常积分规则或积分上限规则时，积分可自动通过审核，正常增加</span>
                </el-col>
              </el-row>
            </el-checkbox-group>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="24">
          <div class="title">
            <strong>黑名单全局规则</strong>
            <span class="tips" style="padding-left: 10px">勾选配置的全局规则生效于所有管理有效期内的黑名单用户</span>
          </div>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="12">
          <el-form-item v-if="isProject" :label="'支持使用项目独立配置'">
            <!-- 集团层"允许项目使用独立配置"开关关闭时，项目层"使用项目独立配置"开关不可编辑 -->
            <el-switch 
              v-model="formData.projectAddSubRules" 
              :active-value="1" 
              :inactive-value="0" 
              @change="changeswitchrisk"
              :disabled="type === 'project' || projectSets.parentProjectAddSubRules === 0"
            >
            </el-switch>
          </el-form-item>
          <el-form-item v-if="!isProject" :label="'允许项目使用独立配置'">
            <el-switch v-model="formData.projectAddSubRules" :active-value="1" :inactive-value="0"> </el-switch>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="24">
          <el-form-item label="黑名单用户功能管理" prop="blackRuleList">
            <el-checkbox-group v-model="formData.blackRuleList" :disabled="disabledBlacklistSettings">
              <el-row>
                <el-col :span="4">
                  <el-checkbox :label="1">禁止开卡</el-checkbox>
                </el-col>
                <el-col :span="16">
                  <span class="tips">勾选后，黑名单用户不可以新开通会员卡</span>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="4">
                  <el-checkbox :label="2" :disabled="disabledBlacklistSettings || (formData.blackRuleList.length > 0 && formData.blackRuleList.findIndex((t) => t == 5) > -1)"
                    >禁止增加积分（消费）</el-checkbox
                  >
                </el-col>
                <el-col :span="16">
                  <span class="tips">勾选后，黑名单用户无法获得消费积分</span>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="4">
                  <el-checkbox :label="3" :disabled="disabledBlacklistSettings || (formData.blackRuleList.length > 0 && formData.blackRuleList.findIndex((t) => t == 5) > -1)"
                    >禁止增加积分（其他）</el-checkbox
                  >
                </el-col>
                <el-col :span="16">
                  <span class="tips">勾选后，黑名单用户无法获得积分（例：签到积分、游戏奖励积分等，不包含消费积分）</span>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="4">
                  <el-checkbox :label="4">禁止使用积分</el-checkbox>
                </el-col>
                <el-col :span="16">
                  <span class="tips">勾选后，黑名单用户无法使用积分</span>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="4">
                  <el-checkbox :label="5" :disabled="disabledBlacklistSettings || (formData.blackRuleList.length > 0 && formData.blackRuleList.findIndex((t) => t == 2 || t == 3) > -1)"
                    >积分需要审核</el-checkbox
                  >
                </el-col>
                <el-col :span="16">
                  <span class="tips">勾选后，黑名单用户获得的积分进审核列表</span>
                </el-col>
              </el-row>
            </el-checkbox-group>
          </el-form-item>
        </el-col>
      </el-row>

      <el-row style="margin-top: 20px" v-if="showSubmitButton()">
        <el-col :span="12">
          <el-form-item label>
            <el-button type="primary" :loading="submitLoading" @click="submitForm()" size="middel" v-if="checkPermission('RiskRuleBaseSettingEdit')"
              >提 交</el-button
            >
          </el-form-item>
        </el-col>
      </el-row>
    </el-form>
  </div>
</template>

<script>
import { setRisk, getRiskSetting } from '@/api/rules'
export default {
  name: 'basic',
  props: ['type'],
  data() {
    return {
      formData: {
        projectAloneSetting: 0, // 默认不开启项目独立配置
        projectAddSubRules: 0, // 默认不开启黑名单全局规则独立配置
        bonusLimitSetting: 0,
        consBonusLimitSetting: [],
        bonusRiskSetting: 0,
        blackRuleList: [],
        blackRefuseRuleList: [],
        whiteRuleList: [],
      },
      rules: {},
      submitLoading: false,
      disabled: true,

      // 是否项目层
      isProject: false,
      // 项目层配置
      projectSets: {
        parentProjectAloneSetting: 0,
        parentProjectAddSubRules: 0
      },
      // 存储集团层配置
      groupSets: {},
      // 存储项目层配置
      projectSettings: {},
    }
  },
  computed: {
    // 积分处理方式是否可编辑
    disabledPointSettings() {
      if (!this.isProject) {
        return this.disabled;
      }
      // 如果集团层不允许项目使用独立配置，则不可编辑
      if (this.projectSets.parentProjectAloneSetting === 0) {
        return true;
      }
      // 如果集团层允许项目使用独立配置，但项目层未开启独立配置，则不可编辑
      return this.formData.projectAloneSetting === 0;
    },
    disabledBlacklistSettings() {
      if (!this.isProject) {
        return this.disabled;
      }
      // 如果集团层不允许项目使用独立配置，则不可编辑
      if (this.projectSets.parentProjectAddSubRules === 0) {
        return true;
      }
      // 如果集团层允许项目使用独立配置，但项目层未开启独立配置，则不可编辑
      return this.formData.projectAddSubRules === 0;
    },
    canEditPointSettings() {
      return this.projectSets.parentProjectAloneSetting === 1 && this.formData.projectAloneSetting === 1;
    },
    canEditBlacklistSettings() {
      return this.projectSets.parentProjectAddSubRules === 1 && this.formData.projectAddSubRules === 1;
    },
  },
  watch: {},
  created() {
    // if (!this.$store.getters.groupId) return;
    this.isProject = this.$route.query.projectId
    if (this.type === 'project') {
      const _info = this.$store.getters._projectInfo
      if (_info.businessPoolType == 3 && _info.isMultiProject == 0) {
        this.disabled = false
      }
    } else {
      this.disabled = false
    }
    this.getMessage()
  },
  methods: {
    submitForm() {
      const { projectId } = this.$route.query;
      this.isProject = !!this.$route.query.projectId
      this.submitLoading = true;
      let _data = {
        projectAloneSetting: this.formData.projectAloneSetting,
        projectAddSubRules: this.formData.projectAddSubRules,
        bonusLimitSetting: this.formData.bonusLimitSetting,
        consBonusLimitSetting: this.formData.consBonusLimitSetting.length ? 1 : 0,
        bonusRiskSetting: this.formData.bonusRiskSetting,
        blackRuleList: this.formData.blackRuleList.length ? this.formData.blackRuleList : [0],
        blackRefuseRuleList: this.formData.blackRefuseRuleList.length ? this.formData.blackRefuseRuleList : [0],
        whiteRuleList: this.formData.whiteRuleList.length ? this.formData.whiteRuleList : [0],
        groupId: this.$store.getters.groupId,
        projectId: this.isProject?this.$store.getters.projectId:0,
      }
      
      setRisk(_data)
        .then((res) => {
          this.submitLoading = false
          if (res.bizCode == 1) {
            this.$message({
              type: 'success',
              message: '提交成功',
            })
            this.getMessage()
          } else {
            this.$message.error(res.msg)
          }
        })
        .catch((err) => {
          this.submitLoading = false
        })
    },
    getMessage() {
      const { projectId } = this.$route.query
      this.isProject = !!projectId
      
      if (this.isProject && this.type === 'project') {
        // 项目层，先获取集团层配置（getRiskSetting2），再获取项目层配置（getRiskSetting1）
        this.getRiskSetting2()
      } else {
        // 集团层，直接获取配置
        getRiskSetting({
          groupId: this.$store.getters.groupId,
          projectId,
        })
          .then((res) => {
            if (res.bizCode == 1) {
              let data = res.data || {}
              // 保存项目层配置信息
              this.projectSets = data
              const { parentProjectAloneSetting, parentProjectAddSubRules, projectAloneSetting, projectAddSubRules } = data
              
              // 设置开关状态
              this.formData.projectAloneSetting = projectAloneSetting
              this.formData.projectAddSubRules = projectAddSubRules
              this.formData.parentProjectAloneSetting = parentProjectAloneSetting
              this.formData.parentProjectAddSubRules = parentProjectAddSubRules
              
              this.setRiskFrom(data)
            }
          })
          .catch((err) => {})
      }
    },
    // 获取项目层配置 (projectId有值)
    getRiskSetting1() {
      const { projectId } = this.$route.query
      return getRiskSetting({
        groupId: this.$store.getters.groupId,
        projectId,
      })
        .then((res) => {
          if (res.bizCode == 1) {
            let data = res.data || {}
            // 保存项目层配置信息
            this.projectSets = data
            this.projectSettings = data
            const { parentProjectAloneSetting, parentProjectAddSubRules, projectAloneSetting, projectAddSubRules } = data
            
            // 设置开关状态
            this.formData.projectAloneSetting = projectAloneSetting
            this.formData.projectAddSubRules = projectAddSubRules
            this.formData.parentProjectAloneSetting = parentProjectAloneSetting
            this.formData.parentProjectAddSubRules = parentProjectAddSubRules
            
            return data
          }
          return null
        })
        .catch((err) => {
          return null
        })
    },
    // 获取集团层配置 (projectId为0)
    getRiskSetting2() {
      return getRiskSetting({
        groupId: this.$store.getters.groupId,
        projectId: 0, // 获取集团层配置
      })
        .then((res) => {
          if (res.bizCode == 1) {
            let data = res.data || {}
            // 保存集团层配置
            this.groupSets = data
            
            // 获取项目层配置
            this.getRiskSetting1().then(projectData => {
              if (projectData) {
                // 根据开关状态设置表单数据
                this.updateFormDataBasedOnSettings(projectData, data)
                
                // 当 type=project 时，直接从 getRiskSetting2 接口返回的 projectAddSubRules 值读取
                if (this.type === 'project') {
                  this.formData.projectAddSubRules = data.projectAddSubRules
                }
              }
            })
            
            return data
          }
          return null
        })
        .catch((err) => {
          return null
        })
    },
    // 根据开关状态更新表单数据
    updateFormDataBasedOnSettings(projectData, groupData) {
      // 处理黑名单全局规则配置
      if (projectData.parentProjectAddSubRules === 0) {
        // 集团层不允许项目使用独立配置，使用集团层配置且不可修改
        this.formData.projectAddSubRules = 0
        this.formData.blackRuleList = groupData.blackRuleList ? groupData.blackRuleList.filter((f) => f != 0) : []
      } else {
        // 集团层允许项目使用独立配置
        if (projectData.projectAddSubRules === 0) {
          // 项目层未开启独立配置，使用集团层配置且不可修改
          this.formData.blackRuleList = groupData.blackRuleList ? groupData.blackRuleList.filter((f) => f != 0) : []
        } else {
          // 项目层开启独立配置，使用项目层配置且可修改
          this.formData.blackRuleList = projectData.blackRuleList ? projectData.blackRuleList.filter((f) => f != 0) : []
        }
      }
      
      // 处理积分处理方式配置
      if (projectData.parentProjectAloneSetting === 0) {
        // 集团层不允许项目使用独立配置，使用集团层配置且不可修改
        this.formData.projectAloneSetting = 0
        this.formData.bonusLimitSetting = groupData.bonusLimitSetting || 1
        this.formData.consBonusLimitSetting = groupData.consBonusLimitSetting == 1 ? [1] : []
        this.formData.bonusRiskSetting = groupData.bonusRiskSetting || 2
        this.formData.blackRefuseRuleList = groupData.blackRefuseRuleList ? groupData.blackRefuseRuleList.filter((f) => f != 0) : []
        this.formData.whiteRuleList = groupData.whiteRuleList ? groupData.whiteRuleList.filter((f) => f != 0) : []
      } else {
        // 集团层允许项目使用独立配置
        if (projectData.projectAloneSetting === 0) {
          // 项目层未开启独立配置，使用集团层配置且不可修改
          this.formData.bonusLimitSetting = groupData.bonusLimitSetting || 1
          this.formData.consBonusLimitSetting = groupData.consBonusLimitSetting == 1 ? [1] : []
          this.formData.bonusRiskSetting = groupData.bonusRiskSetting || 2
          this.formData.blackRefuseRuleList = groupData.blackRefuseRuleList ? groupData.blackRefuseRuleList.filter((f) => f != 0) : []
          this.formData.whiteRuleList = groupData.whiteRuleList ? groupData.whiteRuleList.filter((f) => f != 0) : []
        } else {
          // 项目层开启独立配置，使用项目层配置且可修改
          this.formData.bonusLimitSetting = projectData.bonusLimitSetting || 1
          this.formData.consBonusLimitSetting = projectData.consBonusLimitSetting == 1 ? [1] : []
          this.formData.bonusRiskSetting = projectData.bonusRiskSetting || 2
          this.formData.blackRefuseRuleList = projectData.blackRefuseRuleList ? projectData.blackRefuseRuleList.filter((f) => f != 0) : []
          this.formData.whiteRuleList = projectData.whiteRuleList ? projectData.whiteRuleList.filter((f) => f != 0) : []
        }
      }
    },
    setRiskFrom(data) {
      // 设置表单数据
      this.formData.bonusLimitSetting = data.bonusLimitSetting || 1
      this.formData.consBonusLimitSetting = data.consBonusLimitSetting == 1 ? [1] : []
      this.formData.bonusRiskSetting = data.bonusRiskSetting || 2
      this.formData.blackRuleList = data.blackRuleList ? data.blackRuleList.filter((f) => f != 0) : []
      this.formData.blackRefuseRuleList = data.blackRefuseRuleList ? data.blackRefuseRuleList.filter((f) => f != 0) : []
      this.formData.whiteRuleList = data.whiteRuleList ? data.whiteRuleList.filter((f) => f != 0) : []
      if(this.projectSets.parentProjectAloneSetting === 0){
        this.formData.projectAloneSetting = 0
      }
      if(this.projectSets.parentProjectAddSubRules === 0){
        this.formData.projectAddSubRules = 0
      }
    },
    // 积分处理方式配置开关
    changeswitch(value) {
      this.formData.projectAloneSetting = value;
      
      if (this.isProject && this.type === 'project') {
        if (this.projectSets.parentProjectAloneSetting === 1) {
          if (value === 1) {
            // 集团层开关打开，项目层开关打开，使用项目层配置
            const projectData = this.projectSettings;
            this.formData.bonusLimitSetting = projectData.bonusLimitSetting || 1;
            this.formData.consBonusLimitSetting = projectData.consBonusLimitSetting == 1 ? [1] : [];
            this.formData.bonusRiskSetting = projectData.bonusRiskSetting || 2;
            this.formData.blackRefuseRuleList = projectData.blackRefuseRuleList ? projectData.blackRefuseRuleList.filter((f) => f != 0) : [];
            this.formData.whiteRuleList = projectData.whiteRuleList ? projectData.whiteRuleList.filter((f) => f != 0) : [];
          } else {
            // 集团层开关打开，项目层开关关闭，使用集团层配置
            const groupData = this.groupSets;
            this.formData.bonusLimitSetting = groupData.bonusLimitSetting || 1;
            this.formData.consBonusLimitSetting = groupData.consBonusLimitSetting == 1 ? [1] : [];
            this.formData.bonusRiskSetting = groupData.bonusRiskSetting || 2;
            this.formData.blackRefuseRuleList = groupData.blackRefuseRuleList ? groupData.blackRefuseRuleList.filter((f) => f != 0) : [];
            this.formData.whiteRuleList = groupData.whiteRuleList ? groupData.whiteRuleList.filter((f) => f != 0) : [];
          }
        } else {
          // 集团层开关关闭，直接读取集团层配置
          const groupData = this.groupSets;
          this.formData.bonusLimitSetting = groupData.bonusLimitSetting || 1;
          this.formData.consBonusLimitSetting = groupData.consBonusLimitSetting == 1 ? [1] : [];
          this.formData.bonusRiskSetting = groupData.bonusRiskSetting || 2;
          this.formData.blackRefuseRuleList = groupData.blackRefuseRuleList ? groupData.blackRefuseRuleList.filter((f) => f != 0) : [];
          this.formData.whiteRuleList = groupData.whiteRuleList ? groupData.whiteRuleList.filter((f) => f != 0) : [];
        }
      }
    },
    // 黑名单全局规则配置开关
    changeswitchrisk(value) {
      // 当 type=project 时，不允许修改 projectAddSubRules
      if (this.type === 'project') {
        return
      }
      this.formData.projectAddSubRules = value;
      
      if (this.isProject && this.type === 'project') {
        if (this.projectSets.parentProjectAddSubRules === 1) {
          if (value === 1) {
            // 集团层开关打开，项目层开关打开，使用项目层配置
            const projectData = this.projectSettings;
            this.formData.blackRuleList = projectData.blackRuleList ? projectData.blackRuleList.filter((f) => f != 0) : [];
          } else {
            // 集团层开关打开，项目层开关关闭，使用集团层配置
            const groupData = this.groupSets;
            this.formData.blackRuleList = groupData.blackRuleList ? groupData.blackRuleList.filter((f) => f != 0) : [];
          }
        } else {
          // 集团层开关关闭，直接读取集团层配置
          const groupData = this.groupSets;
          this.formData.blackRuleList = groupData.blackRuleList ? groupData.blackRuleList.filter((f) => f != 0) : [];
        }
      }
    },

    showSubmitButton() {
      if (!this.isProject) {
        // 集团层时始终显示
        return true;
      } else {
        // 项目层时只有当集团层的积分处理方式的开关和黑名单规则开关都关闭时当前页面的提交按钮才不显示
        return !(this.projectSets.parentProjectAloneSetting === 0 && this.projectSets.parentProjectAddSubRules === 0);
      }
    },
  },
}
</script>

<style lang="scss" scoped>
.manage-main {
  ::v-deep .el-radio__input.is-checked .el-radio__inner {
    background: #409eff !important;
    border-color: #409eff !important;
  }
  ::v-deep .el-radio__input.is-checked + .el-radio__label {
    color: #409eff !important;
  }
  ::v-deep .el-checkbox__input.is-disabled.is-checked .el-checkbox__inner {
    background: #409eff !important;
    border-color: #409eff !important;
  }
  ::v-deep .el-checkbox__input.is-checked + .el-checkbox__label {
    color: #409eff !important;
  }
}
</style>