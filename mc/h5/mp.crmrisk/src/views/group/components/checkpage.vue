<template>
  <div class="public-table">
    <div class="m-tabs">
      <div class="set-main">
        <el-form
          :model="formData"
          label-width="140px"
          :rules="rules"
          ref="formData"
        >
          <el-row>
            <el-col :span="24" class="flex-box">
              <div class="title">
                <strong>用户信息</strong>
              </div>
              <el-button
                type="text"
                @click="
                  $router.push(
                    `/member/detail?userId=${member.userId}&memberId=${member.id}&orgId=${$store.getters.groupId}&projectId=${$store.getters.projectId}`
                  )
                "
                >查看会员信息</el-button
              >
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="24">
              <el-form-item label="用户ID：">
                <span>{{ 23333 }}</span>
                <span class="mg-l-10">({{ "黑名单用户" }})</span>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="24">
              <el-form-item label="会员卡号：">
                <span>{{ member.cardNo }}</span>
                <span v-show="member.cardTitle">({{ member.cardTitle }})</span>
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
                <span>{{ "张三" }}</span>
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
                <span>{{
                  message.bonusAction
                    ? bonusActionFilter(message.bonusAction)
                    : ""
                }}</span>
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
                <div style="height: 8px"></div>
                <el-radio-group
                  v-model="formData.auditStatus"
                  @change="changeStatus"
                >
                  <div class="inenr-check-item">
                    <el-radio :label="1">通过</el-radio>
                  </div>
                  <div class="inenr-check-item">
                    <el-radio :label="2">
                      关闭
                      <span class="error"
                        >（关闭后，此笔积分无法重新审核）</span
                      >
                    </el-radio>
                  </div>
                </el-radio-group>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row v-if="formData.auditStatus == 1">
            <el-col :span="24">
              <el-form-item label="最终获得积分：" prop="bonus">
                <div style="height: 8px"></div>
                <el-radio-group v-model="formData.handle" @change="changeBonus">
                  <div class="inenr-check-item">
                    <el-radio :label="0">按应得积分</el-radio>
                  </div>
                  <div class="inenr-check-item">
                    <el-radio :label="1">手动调整</el-radio>
                    <el-input
                      size="small"
                      style="width: 160px"
                      v-model="formData.bonus"
                      maxlength="9"
                    ></el-input>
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
          <el-row>
            <el-col :span="24">
              <el-form-item label="用户处理：">
                <el-input
                  type="textarea"
                  v-model="formData.remark"
                  maxlength="150"
                ></el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row style="margin-top: 14px">
            <el-col :span="24">
              <el-form-item label="备注：">
                <el-input
                  type="textarea"
                  v-model="formData.remark"
                  maxlength="150"
                ></el-input>
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: "public-page",
  props: ["message", "member", "bonusTypes"],
  data() {
    return {
      formData: {
        auditStatus: 1,
        handle: 0,
        bonus: "",
        remark: "",
      },
      rules: {
        bonus: [
          {
            trigger: "blur",
            validator: (rule, value, callback) => {
              if (this.formData.auditStatus == 1 && this.formData.handle == 1) {
                if (!value) {
                  callback(new Error("请输入积分"));
                } else if (Number(value) <= 0) {
                  callback(new Error("请输入正确的积分值"));
                }
                callback();
              }
              callback();
            },
          },
        ],
      },
    };
  },
  methods: {
    getFormData() {
      if (this.formData.handle == 0) this.formData.bonus = "";
      let _data = { ...this.formData };
      if (_data.handle == 0) _data.bonus = this.message.bonus;
      _data.id = this.message.id;
      return new Promise((resolve, reject) => {
        this.$refs.formData.validate((val) => {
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
      let obj = this.bonusTypes.find((f) => f.code == val);
      return obj ? obj.desc : "";
    },
  },
};
</script>

<style lang="scss" scoped>
@import "./index.scss";
.error {
  color: #f56c6c;
}
.inenr-check-item {
  margin-bottom: 10px;
}
.flex-box {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 10px;
}
</style>