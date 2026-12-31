<template>
  <div>
    <el-dialog
      title="消费积分作废"
      :show-close="false"
      :close-on-click-modal="false"
      :close-on-press-escape="false"
      :visible.sync="discardDialogVisible"
      width="700px"
    >
      <el-form ref="discardForm" :model="discardForm" :rules="discardRule">
        <el-form-item label="" label-width="0px">
          <div style="margin-left: 23px; font-weight: bold">
            确认需要作废本笔消费积分，消费积分作废后，这笔消费不参与积分判重。后续用户升、降级计算时，本笔消费不参与计算。
          </div>
        </el-form-item>
        <el-form-item label="当前会员等级" label-width="120px">
          <span>{{ discardForm.memberCardTitle }}</span>
        </el-form-item>
        <el-form-item label="调整会员等级" label-width="120px">
          <el-switch v-model="discardForm.changeGrade" />
          <span style="margin-left: 10px; color: #d5d5d4"
            >消费作废后，会员等级不会自动重算，如需调整会员等级，请手动选择。</span
          >
        </el-form-item>
        <el-form-item
          v-if="discardForm.changeGrade"
          label="调整会员等级为"
          label-width="120px"
          prop="memberCardConfigId"
        >
          <el-select v-model="discardForm.memberCardConfigId" placeholder="请选择会员等级">
            <el-option
              v-for="item in level"
              :key="item.value"
              :label="item.label"
              :value="item.value"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="作废原因" label-width="120px">
          <el-input
            v-model="discardForm.discardRemark"
            autocomplete="off"
            type="textarea"
            :rows="4"
            maxlength="200"
            show-word-limit
            placeholder="请填写备注"
          />
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="discardDialogClose">取 消</el-button>
        <el-button :disabled="discardDisabled" type="primary" @click="discardDialogSubmit"
          >确 定</el-button
        >
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { getMemberCardLevel, getMemberMsgByUserId, discard } from "@/api/memberpool";

const discardFormData = {
  id: null,
  memberId: null,
  memberCardConfigId: null,
  discardRemark: "",
  memberCardTitle: "",
  changeGrade: false
};

export default {
  name: "DiscardDialog",
  props: {
    visible: {
      type: Boolean,
      default: false,
      require: true
    },
    consBonusHistoryId: {
      type: Number,
      default: 0,
      require: true
    },
    projectId: {
      type: Number,
      default: 0,
      require: true
    },
    userId: {
      type: Number,
      default: 0,
      require: true
    },
    memberPoolId: {
      type: Number,
      default: 0,
      require: true
    }
  },
  data() {
    return {
      discardDialogVisible: this.visible,
      discardDisabled: false,
      discardForm: {
        id: null,
        memberId: null,
        memberCardConfigId: null,
        discardRemark: "",
        memberCardTitle: "",
        changeGrade: false
      },
      level: [],
      discardRule: {
        memberCardConfigId: [{ required: true, message: "请选择会员等级", trigger: "change" }]
      }
    };
  },
  computed: {},
  watch: {
    async visible(val) {
      this.discardDialogVisible = val;
      if (this.discardDialogVisible) {
        this.discardForm = discardFormData;
        await this.showDiscard(this.memberPoolId, this.projectId, this.userId);
      }
    }
  },
  activated() {},
  created() {},
  async mounted() {},
  methods: {
    discardDialogClose() {
      // 显示或隐藏
      this.$emit("dialogVisibleEvent", false);
    },
    refreshParentList() {
      // 调用父组件方法
      this.$emit("refreshListEven");
    },
    async showDiscard(memberPoolId, projectId, userId) {
      // 初始化作废表单
      this.discardForm = { ...discardFormData };

      let memberCardConfigId = null;
      const res = await getMemberMsgByUserId({ projectId, userId });
      if (res && res.bizCode == 1 && res.data) {
        this.discardForm.memberCardTitle = res.data.title;
        this.discardForm.memberId = res.data.id;
        memberCardConfigId = res.data.memberCardConfigId;
      } else if (res) {
        this.$message.error(res.msg);
      }

      // 会员等级列表
      const memberCardLevelRes = await getMemberCardLevel({
        businessPoolId: memberPoolId,
        bizStatus: 1
      });
      if (
        memberCardLevelRes &&
        memberCardLevelRes.bizCode == 1 &&
        memberCardLevelRes.data &&
        memberCardLevelRes.data.length
      ) {
        this.level = memberCardLevelRes.data
          .filter(m => m.id != memberCardConfigId)
          .map(m => {
            return {
              label: m.title,
              value: m.id
            };
          });
      } else if (memberCardLevelRes) {
        this.$message.error(memberCardLevelRes.msg);
      }

      this.discardForm.id = this.consBonusHistoryId;
      this.discardDialogVisible = true;
      this.discardDisabled = false;
    },
    discardDialogSubmit() {
      this.$refs["discardForm"].validate(valid => {
        if (!valid) {
          return false;
        }

        this.discardDisabled = true;

        const formData = {
          id: this.consBonusHistoryId,
          discardRemark: this.discardForm.discardRemark
        };

        if (this.discardForm.changeGrade) {
          formData.memberId = this.discardForm.memberId;
          formData.memberCardConfigId = this.discardForm.memberCardConfigId;
        }

        discard(formData)
          .then(res => {
            if (res && res.bizCode == 1) {
              this.$message({
                message: "提交成功",
                type: "success",
                duration: 2000,
                onClose: () => {
                  this.discardDialogClose();

                  // 调用父组件方法，刷新列表
                  this.refreshParentList();
                }
              });
            } else {
              this.$message({
                message: res.msg,
                type: "warning"
              });
              this.discardDialogClose();
            }
          })
          .catch(() => {
            this.discardDialogClose();
          });
      });
    }
  }
};
</script>
<style scoped>
</style>
