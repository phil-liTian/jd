<template>
  <view>
    <!-- #ifdef H5 -->
    <mp-html-h5 :content="content"></mp-html-h5>
    <!--  #endif -->
    <!-- #ifndef H5 -->
    <mp-html :content="content" :scroll-table="isScrollTable" :lazy-load="isLazyLoad" :copy-link="isCopyLink" :selectable="isSelectable" @linktap="handleLinkTap" @load="handleLoad" @ready="handleReady"></mp-html>
    <!--  #endif -->
  </view>
</template>

<script>
  import mpHtml from './components/mp-html/mp-html.vue'
  import mpHtmlH5 from './components/mp-html-h5/mp-html-h5.vue'
  import { trackAction } from '@/libs/sa/index'
  export default {
    props: {
      text: {
        type: String,
        default: '',
      },
      loading: {
        type: Boolean,
        default: false,
      },
    },
    watch: {
      text: {
        immediate: true,
        handler(val) {
          val = this.getfilterText(val)
          if (val !== '') {
            this.content = val
          }
        },
      },
    },
    components: {
      mpHtml,
      mpHtmlH5,
    },
    data() {
      return {
        content: '',
        isCopyLink: false,
        isLazyLoad: true,
        isSelectable: true,
        isScrollTable: true,
      }
    },
    methods: {
      getfilterText(str) {
        if (str === null) {
          return ''
        } else {
          // 修复style属性无法生效的bug
          str = str.replace(/style=[\\ \/=]+\"(.*?)[\\ \/=]\"/gi, 'style="$1"')
          return str
        }
      },
      handleLinkTap(e) {
        const { href, track_action } = e
        if (track_action) {
          try {
            const d = JSON.parse(track_action.replace(/'/g, '"'))
            trackAction(d)
          } catch (ex) {
            console.error(ex)
          }
        }
        if (href) {
          if (href.indexOf('tel:') !== -1) {
            uni.makePhoneCall({
              phoneNumber: href.replace(/tel:/g, ''),
              success: function () {},
            })
          } else {
            this.$common.goRoutePage({ url: href })
          }
        }
      },
      handleLoad() {
        if (this.loading) {
          uni.showLoading({
            title: '加载中',
            mask: true,
          })
        }
      },
      handleReady() {
        if (this.loading) {
          uni.hideLoading()
        }
      },
    },
  }
</script>

<style lang="scss" scoped></style>
