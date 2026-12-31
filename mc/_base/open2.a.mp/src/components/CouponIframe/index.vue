<template>
  <el-dialog :visible.sync="showModel" :title="title" width="80%" :before-close="handleCancel" :show-close="true">
    <iframe v-loading="loading" id="iframeCouponID" style="width: 100%; min-height: 900px; border: 0 none; overflow-y: auto" :src="iframeUrl" @load="iframeLoad"></iframe>
  </el-dialog>
</template>

<script>
import config from '@/utils/config'
export default {
  props: {
    mallId: {
      type: [Number, String],
      default: 0
    }
  },
  data() {
    return {
      showModel: false,
      title: '选择券',
      loading: true,
      iframeUrl: ''
    }
  },
  created() {
    // 初始化时不构建URL，在showData时构建以确保获取最新的mallId
  },
  methods: {
    handleEvent(e) {
      console.log('CouponIframe收到消息:', e.data);
      const { returnItem } = e.data || {};
      console.log('提取的returnItem:', returnItem);
      if (returnItem) {
        console.log('发送confirm事件:', e.data);
        this.$emit('confirm', e.data);
        this.showModel = false;
      } else {
        console.log('没有returnItem，不处理消息');
      }
    },
    handleCancel() {
      this.showModel = false;
    },
    showData(selectedCoupons = []) {
      // 在显示对话框时构建iframe URL，确保能获取到最新的mallId
      console.log('显示券选择对话框，mallId:', this.mallId);
      console.log('已选择的券数据:', selectedCoupons);
      
      const baseUrl = config.couponUrl;
      let iframeUrl = `${baseUrl}/CVRuleTemp/SelCVRule/ListMultipleWhole?mallid=${this.mallId}&platformsToShow="1,3"&orgurl=${document.location.origin}`;
      
      // 如果有已选择的券，将其添加到URL参数中
      if (selectedCoupons && selectedCoupons.length > 0) {
        const selectedIds = selectedCoupons.map(coupon => coupon.ID).filter(id => id).join(',');
        if (selectedIds) {
          iframeUrl += `&selectedIds=${encodeURIComponent(selectedIds)}`;
        }
      }
      
      this.iframeUrl = iframeUrl;
      console.log('构建的iframe URL:', this.iframeUrl);
      this.showModel = true;
    },
    iframeLoad() {
      console.log('iframe加载完成，添加消息监听器');
      window.removeEventListener('message', this.handleEvent);
      window.addEventListener('message', this.handleEvent);
      this.loading = false;
    }
  },
  beforeDestroy() {
    window.removeEventListener('message', this.handleEvent);
  }
}
</script>

<style lang="scss" scoped></style>
