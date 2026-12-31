<!--
 * @Descripttion: 
 * @Author: yangbinbin
 * @Date: 2024-03-06 14:38:04
 * @LastEditors: yangbinbin
 * @LastEditTime: 2024-03-08 14:57:43
-->
<template>
  <view style="height: 100%">
    <template name="chat-time">
      <text v-if="showTime" class="chat-list-time-style">{{ time }}</text>
    </template>
  </view>
</template>

<style>
.chat-list-time-style {
  margin-top: r2p(30px);
  font-family: PingFangSC-Regular;
  font-size: 12px;
  color: #999999;
  text-align: center;
  font-weight: 400;
  line-height: 20rpx;
}
</style>
