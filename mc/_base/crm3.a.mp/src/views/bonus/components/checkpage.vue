<template>
  <div class="public-table">
    <div class="m-tabs">
      <div class="set-main">
        <el-form ref="formData" :model="formData" label-width="140px" :rules="rules">
          <el-row>
            <el-col :span="24" class="flex-box">
              <div class="title">
                <strong>用户信息</strong>
              </div>
              <span v-if="isGroup" class="view-userdetail">
                <router-link
                  target="_blank"
                  :to="{
                    path: '/user/detail',
                    query: { userId: member.userId, orgId: $store.getters.groupId }
                  }"
                  >查看用户信息</router-link
                >
              </span>
              <el-link v-else type="primary" class="mg-l-10" @click="viewUserHandle"
                >查看用户信息</el-link
              >
            </el-col>
          </el-row>
          <!-- <el-row>
            <el-col :span="24">
              <el-form-item label="用户ID：">
                <span>{{ member.userId }}</span>
                <span v-show="member.blackOrWhite">({{ memberType[member.blackOrWhite] }})</span>
              </el-form-item>
            </el-col>
          </el-row> -->
          <el-row>
            <el-col :span="24">
              <el-form-item label="会员卡号：">
                <span>{{ member.cardNo }}</span>
                <span v-show="member.title">({{ member.title }})</span>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="24">
              <el-form-item label="手机号：">
                <span>{{ member.mobile }}</span>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="24">
              <el-form-item label="姓名：">
                <span>{{ member.userName }}</span>
              </el-form-item>
            </el-col>
          </el-row>

          <el-row style="margin-top: 40px">
            <el-col :span="24" class="flex-box">
              <div class="title">
                <strong>积分信息</strong>
              </div>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="24">
              <el-form-item label="积分类型：">
                <span>{{ message.bonusAction ? bonusActionFilter(message.bonusAction) : "" }}</span>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="24">
              <el-form-item label="应得积分：">
                <span>{{ message.bonus }}</span>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="24">
              <el-form-item label="异常原因：">
                <span>{{ message.exceedLimitReason }}</span>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="24">
              <el-form-item label="审核结果：" prop="auditStatus">
                <div style="height: 8px" />
                <el-radio-group v-model="formData.auditStatus" @change="changeStatus">
                  <div class="inenr-check-item">
                    <el-radio :label="1">通过</el-radio>
                  </div>
                  <div class="inenr-check-item">
                    <el-radio :label="2">
                      关闭
                      <span class="error">（关闭后，此笔积分无法重新审核）</span>
                    </el-radio>
                  </div>
                </el-radio-group>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row v-if="formData.auditStatus == 1">
            <el-col :span="24">
              <el-form-item label="最终获得积分：" prop="bonus">
                <div style="height: 8px" />
                <el-radio-group v-model="formData.handle" @change="changeBonus">
                  <div class="inenr-check-item">
                    <el-radio :label="0">按应得积分</el-radio>
                  </div>
                  <div class="inenr-check-item">
                    <el-radio :label="1">手动调整</el-radio>
                    <el-input
                      v-model="formData.bonus"
                      size="small"
                      style="width: 160px"
                      maxlength="9"
                      :disabled="formData.handle != 1"
                    />
                    <span style="color: #999; font-size: 12px">
                      按积分上限规则，本次最多可得
                      <span class="error">{{ message.maxBonus }}</span
                      >积分
                    </span>
                  </div>
                </el-radio-group>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row v-if="checkPermission('RiskUserRecordEdit')">
            <el-col :span="24">
              <el-form-item label="用户处理：" prop="userProcessType">
                <div style="height: 8px" />
                <el-radio-group v-model="formData.userProcessType">
                  <div class="inenr-check-item">
                    <el-radio :label="0">不处理</el-radio>
                  </div>
                  <div class="inenr-check-item">
                    <el-radio :label="1" :disabled="member.blackOrWhite == 1">移入黑名单</el-radio>
                  </div>
                  <div class="inenr-check-item">
                    <el-radio :label="2" :disabled="member.blackOrWhite == 2">移入白名单</el-radio>
                  </div>
                </el-radio-group>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row style="margin-top: 14px">
            <el-col :span="24">
              <el-form-item label="备注：">
                <el-input v-model="formData.remark" type="textarea" maxlength="150" />
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { memberType } from "@/utils/enum";
export default {
  name: "PublicPage",
  props: ["message", "member", "bonusTypes", "isGroup"],
  data() {
    return {
      formData: {
        auditStatus: 1,
        handle: 0,
        userProcessType: 0,
        bonus: "",
        remark: ""
      },
      rules: {
        bonus: [
          {
            trigger: "blur",
            validator: (rule, value, callback) => {
              if (this.formData.auditStatus == 1 && this.formData.handle == 1) {
                if (!value) {
                  callback(new Error("请输入积分"));
                } else if (Number(value) < 0) {
                  callback(new Error("请输入正确的积分值"));
                } else if (!/^[0-9]*$/.test(value)) {
                  callback(new Error("请输入整数"));
                }
                callback();
              }
              callback();
            }
          }
        ]
      },
      memberType
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId", "env"])
  },
  methods: {
    getFormData() {
      if (this.formData.handle == 0) this.formData.bonus = "";
      const _data = { ...this.formData };
      if (_data.handle == 0) _data.bonus = this.message.bonus;
      _data.id = this.message.id;
      return new Promise((resolve, reject) => {
        this.$refs.formData.validate(val => {
          if (val) {
            resolve({ ..._data });
          } else {
            reject();
          }
        });
      });
    },
    changeStatus(e) {
      if (e == 2) {
        this.formData.handle = "";
        this.formData.bonus = "";
      } else {
        this.formData.handle = 0;
      }
    },
    changeBonus(e) {
      if (e == 0) {
        this.formData.bonus = "";
      }
    },
    bonusActionFilter(val) {
      if (!val) return "";
      const obj = this.bonusTypes.find(f => f.code == val);
      return obj ? obj.desc : "";
    },
    viewUserHandle() {
      //跳 CRM 用户详情页，按 userId 查询（mobile 加密脱敏后按手机号查不到，且私有化无 user.mp 权限）
      let { member, groupId } = this,
        { host } = window.MallcooApi;

      if (!member.userId) {
        this.$message.warning("未获取到用户信息，无法查看用户详情");
        return;
      }

      let url = `${host}/user/detail?userId=${member.userId}&orgId=${groupId}`;
      if (member.projectId) {
        url += `&projectId=${member.projectId}`;
      }
      window.open(url, "_blank");
    }
  }
};
</script>

<style lang="scss" scoped>
@import "./index.scss";
.public-table {
  height: 650px;
  overflow: scroll;
}
.error {
  color: #f56c6c;
}
.inenr-check-item {
  margin-bottom: 10px;
}
.flex-box {
  display: flex;
  justify-content: space-between;
}
.view-userdetail {
  a {
    color: #409eff;
    font-size: 12px;
  }
}
</style>
