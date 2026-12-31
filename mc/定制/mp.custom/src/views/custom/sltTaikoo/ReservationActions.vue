<template>
  <div class="reservation-actions">
    <!-- 未使用状态：显示调整和取消按钮 -->
    <template v-if="reservation.status === 1">
      <el-button type="primary" @click="handleAdjust" class="action-btn adjust-btn" round>
        调整
      </el-button>
      <el-button
        type="cancel"
        @click="showCancelConfirmDialog(reservation)"
        class="action-btn cancel-btn"
        round
      >
        取消预约
      </el-button>
    </template>

    <!-- 使用中状态：显示标记出餐和标记离场按钮 -->
    <template v-if="reservation.status === 2">
      <el-button
        v-if="!reservation.isServed && reservation.afternoonTeaPackage"
        type="primary"
        @click="handleMarkServed(reservation)"
        class="action-btn served-btn"
        round
      >
        标记出餐
      </el-button>
      <el-button
        type="warning"
        @click="handleMarkLeave(reservation)"
        class="action-btn left-btn"
        round
      >
        标记离场
      </el-button>
    </template>
    
    <!-- 用户画像按钮，需要权限点TKLVICMemberProfile -->
    <el-button
      v-if="checkPermission('TKLVICMemberProfile')"
      @click="handleShowMemberProfile"
      class="action-btn profile-btn"
      round
    >
      用户画像
    </el-button>

    <!-- 统一预约弹窗组件 -->
    <reservation-form-dialog
      mode="edit"
      ref="reservationDialog"
      :visible.sync="dialogVisible"
      :reservation="currentReservation"
      @refresh="handleRefresh"
      @close="handleDialogClose"
    />
    
    <!-- 会员画像组件 -->
    <member-profile-component
      v-if="reservation && memberProfileVisible"
      :card-no="reservation.cardNo || ''" 
      :mobile="reservation.mobile || ''"
      :visible.sync="memberProfileVisible"
      @profile-loaded="handleProfileLoaded"
      @profile-error="handleProfileError"
      @close="handleMemberProfileClose"
    />
  </div>
</template>

<script>
import ReservationFormDialog from "./ReservationFormDialog";
import MemberProfileComponent from "./MemberProfileComponent";
import reservationCancelMixin from "./reservationCancelMixin";
import mixins from "./mixins";
export default {
  name: "ReservationActions",

  components: {
    ReservationFormDialog,
    MemberProfileComponent
  },

  mixins: [reservationCancelMixin, mixins],

  props: {
    // 预约数据
    reservation: {
      type: Object,
      required: true,
      default() {
        return {};
      }
    }
  },

  data() {
    return {
      // 弹窗控制
      dialogVisible: false,
      dialogType: "adjust", // 'adjust' 或 'cancel'
      
      // 会员画像弹窗控制
      memberProfileVisible: false,

      // 当前预约数据
      currentReservation: {}
    };
  },

  computed: {},

  mounted() {},

  methods: {
    // 处理调整按钮点击
    handleAdjust() {
      this.currentReservation = { ...this.reservation };
      this.dialogType = "adjust";
      this.dialogVisible = true;
    },

    // 处理弹窗刷新事件
    handleRefresh() {
      // 通知父组件刷新数据
      this.$emit("refresh");
    },

    // 处理弹窗关闭
    handleDialogClose() {
      this.currentReservation = null;
      this.dialogType = "adjust";
      this.dialogVisible = false;
    },

    // 处理显示会员画像
    handleShowMemberProfile() {
      this.memberProfileVisible = true;
    },

    // 处理会员画像加载成功
    handleProfileLoaded(profileData) {
      // 可以在这里处理会员画像数据
      console.log('会员画像加载成功:', profileData);
    },

    // 处理会员画像加载失败
    handleProfileError(error) {
      this.$message.error('会员画像加载失败: ' + error.message);
    },

    // 处理会员画像弹窗关闭
    handleMemberProfileClose() {
      this.memberProfileVisible = false;
    }
  }
};
</script>

<style scoped>
.reservation-actions {
  display: inline-flex;
  align-items: center;
  gap: 4px;
}

.action-btn {
  font-size: 12px;
}

.no-actions {
  color: #c0c4cc;
  font-size: 12px;
}

.dialog-footer {
  text-align: right;
}
</style>
