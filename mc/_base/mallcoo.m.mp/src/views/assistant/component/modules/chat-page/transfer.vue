<template>
  <view style="height: 100%">
    <!-- template对应的原始代码，为保证正常显示，已对其进行隐藏。 -->
    <block name="chat-transfer" v-if="false">
      <view class="li_type li_type6">
        <view class="transfer_bottom_img">
          <image src="https://i1.mallcoo.cn/sp_mall/7dm2lc3f-34f1-467a-b224-e951852c6b7c.png" mode="scaleToFill" />
        </view>
        <view class="li_text">
          <view v-if="ui.content">
            <text :decode="true">{{ ui.content }}</text>
          </view>
        </view>
      </view>
    </block>
  </view>
</template>

<style></style>
