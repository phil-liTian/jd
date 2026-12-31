<template>
  <el-dialog :title="'用户明细'" :visible.sync="detaildialogVisible" width="70%">
    <div class="mg-con-box">
      <div class="mg-result-box">
        <el-tabs>
          <el-tab-pane label="任务">
            <div>
              <UserMission ref="UserMissionRef" :userID="this.userID"></UserMission>
            </div>
          </el-tab-pane>
          <el-tab-pane label="勋章">
            <div><UserMedal ref="UserMedalRef" :userID="this.userID"></UserMedal></div>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
    <div slot="footer" class="dialog-footer">
      <el-button @click="closeDialog">关 闭</el-button>
    </div>
  </el-dialog>
</template>
<script>
import UserMission from "../medaluser/usermission.vue";
import UserMedal from "../medaluser/usermedal.vue";
export default {
  components: { UserMission, UserMedal },
  data() {
    return {
      detaildialogVisible: false
    };
  },
  props: {
    userID: Number
  },
  created() {},
  methods: {
    showDialog() {
      this.detaildialogVisible = true;
    },
    closeDialog() {
      this.$refs.UserMissionRef.closeDialog();
      this.detaildialogVisible = false;
    }
  }
};
</script>
