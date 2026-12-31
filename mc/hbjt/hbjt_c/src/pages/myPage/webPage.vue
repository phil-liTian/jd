<template>
  <view>
    <web-view :src="url"></web-view>
  </view>
</template>

<script>
export default {
  data() {
    return {
      url: '',
      pageFrom:'',
      infoName:'',
      imageUrl:''
    }
  },

  onLoad(option) {
    this.url = decodeURIComponent(option.url)
    if(decodeURIComponent(option.pageFrom) === 'informationList'){
      this.pageFrom = decodeURIComponent(option.pageFrom);
      this.infoName = decodeURIComponent(option.infoName);
      this.imageUrl = decodeURIComponent(option.imageUrl);
    }else{
      wx.hideShareMenu();
    }
  },
  onShareAppMessage(){
    return {
      title: this.infoName,
      path: `/pages/myPage/webPage?url=${encodeURIComponent(this.url)}&pageFrom=informationList&infoName=${encodeURIComponent(this.infoName)}`,
      imageUrl:this.imageUrl,
    }
  }
}
</script>

<style>

</style>
