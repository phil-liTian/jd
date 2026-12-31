<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-result-box">
          <el-form :model="form" ref="alarmconfigForm" label-width="70px">
            <el-form-item>
              <el-col :span="2">
                <div class="title">预警对象：</div>
              </el-col>
              <el-col :span="10">
                <div>
                  <el-radio-group v-model="form.alarmTarget">
                    <el-radio :label="1">手机号</el-radio>
                    <el-radio :label="2">电子邮箱</el-radio>
                  </el-radio-group>
                </div>
                <el-form-item>
                  <el-input v-model="form.mobile" v-if="form.alarmTarget == 1" style="width: 220px"
                    placeholder="请输出商管人员手机号"></el-input>
                  <el-input v-model="form.email" v-else style="width: 220px" placeholder="请输出商管人员电子邮箱"></el-input>
                </el-form-item>
                <div style="color: #999">若通过短信通知，则必须填写运营人员手机号</div>
                <div style="color: #999">
                  若通过微信模板消息通知，则必须关注微信公众号，同时填写注册手机号
                </div>
              </el-col>
            </el-form-item>
            <el-form-item>
              <el-col :span="2">
                <div class="title">预警渠道：</div>
              </el-col>
              <el-col :span="20"><a @click="msgdrawer = true" style="color: #409eff"> 配置消息</a>
              </el-col>
            </el-form-item>
            <el-form-item>
              <el-col :span="2">
                <div class="title">状态：</div>
              </el-col>
              <el-col :span="20">
                <div>
                  <el-radio-group v-model="form.status">
                    <el-radio :label="1">启用</el-radio>
                    <el-radio :label="0">禁用</el-radio>
                  </el-radio-group>
                </div>
              </el-col>
            </el-form-item>
            <el-row justify="end">
              <el-col :offset="3"><el-button type="primary" @click="saveBaseConfig()">保存</el-button></el-col>
            </el-row>
          </el-form>
        </div>
      </div>
    </div>
    <el-drawer custom-class="subscribeDrawer" title="订阅渠道" :visible.sync="msgdrawer" :modal="false"
      :wrapperClosable="false" direction="rtl" size="70%">
      <MsgComponent v-if="msgdrawer" class="subscribeMsg" :ispage="false" :iscross="true"
        @confirmhandler="confirmhandler" @cancelhandler="cancelhandler" :mallID="mallId" :mopts="mopts" />
    </el-drawer>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { getConfig, saveConfig } from "@/api/alarm";
import System from "mp.sys";
import { getRes, updateRes } from "@/api/system";
import MsgComponent from "@mcmidend/mp-msg";
export default {
  components: { System, MsgComponent },
  data () {
    return {
      form: {
        id: 0,
        alarmTarget: 1,
        mobile: null,
        email: null,
        status: 0,
        mallId: null
      },
      mallID: this.mallId,
      msgdrawer: false,
      mopts: {
        eventLabel: "MissionAlarm",
        route: null,
        eventId: null
      }
    };
  },
  created () {
    this.getBaseConfig();
  },
  computed: {
    ...mapGetters(["mallId", "mallInfo"])
  },
  mounted () {
    this.form.mallId = this.mallId;
    this.mopts.route = this.mallId;
  },
  methods: {
    cancelhandler (param) {
      this.msgdrawer = false;
    },
    confirmhandler (param) {
      this.msgdrawer = false;
      this.mopts.eventId = param.eventId;
    },
    saveBaseConfig () {
      if (this.form.alarmTarget == 1 && this.form.mobile == null) {
        this.$message.error("请输入手机号");
        return;
      }
      if (this.form.alarmTarget == 2 && this.form.email == null) {
        this.$message.error("请输入邮箱");
        return;
      }
      if (this.form.id == 0 && this.mopts.eventId == null) {
        this.$message.error("请添加预警渠道");
        return;
      }
      saveConfig(this.form).then(res => {
        if (res.m == 1 && res.d) {
          this.$message.success("操作成功");
        }
      });
    },
    async getBaseConfig () {
      var res = await getConfig({
        mallID: this.mallId
      });
      if (res.m == 1 && res.d != null) {
        this.form = res.d;
      }
    }
  }
};
</script>
