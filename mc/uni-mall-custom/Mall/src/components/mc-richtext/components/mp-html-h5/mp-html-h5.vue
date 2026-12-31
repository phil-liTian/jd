<template>
  <view v-html="content" class="mp-html-h5"></view>
</template>

<script>
  export default {
    name: 'MpHtmlH5',
    props: {
      content: String,
    },
    data() {
      return {}
    },
    created() {},
    mounted() {},
    methods: {},
  }
</script>

<style lang="scss" scoped>
  .mp-html-h5 ::v-deep {
    /* 适配老版编辑器 */
    overflow: hidden;
    // font-size: 14px;
    // line-height: 1.5;
    * {
      max-width: 100% !important;
    }
    pre {
      white-space: normal;
    }
    .pre,
    .p,
    .ol,
    .ul {
      margin: 14px 0;
    }
    .blockquote,
    .ol,
    .ul {
      margin-left: 10px !important;
    }
    .ol li {
      list-style-type: decimal;
    }
    .ul li {
      list-style-type: disc;
    }
    .em {
      font-style: italic;
    }
    .u {
      font-style: italic;
    }
    .a {
      color: rgb(0, 0, 238);
    }
    .h1 {
      margin: 18.76px 0;
      font-weight: bold;
      font-size: 28px;
    }
    .h2 {
      margin: 17.43px 0;
      font-weight: bold;
      font-size: 21px;
    }
    .h3 {
      margin: 16.38px 0;
      font-weight: bold;
      font-size: 16.38px;
    }
    .h4 {
      margin: 18.62px 0;
      font-weight: bold;
      font-size: 14px;
    }
    .h5 {
      margin: 20.04px 0;
      font-weight: bold;
      font-size: 12px;
    }
    .h6 {
      margin: 27.96px 0;
      font-weight: bold;
      font-size: 12px;
    }
    .table {
      border-collapse: collapse;
      border-spacing: 0;
      border: 1px solid #ddd;
      border-width: 1px 1px 0 0;
    }
    .th,
    .td {
      padding: 3px;
      border: 1px solid #ddd;
      border-width: 0 0 1px 1px;
    }
    img {
      vertical-align: top;
    }

    /* 适配新版编辑器 */
    .ql-size-10px {
      font-size: 10px;
    }
    .ql-size-12px {
      font-size: 12px;
    }
    .ql-size-14px {
      font-size: 14px;
    }
    .ql-size-16px {
      font-size: 16px;
    }
    .ql-size-18px {
      font-size: 18px;
    }
    .ql-size-20px {
      font-size: 20px;
    }
    .ql-size-24px {
      font-size: 24px;
    }
    .ql-direction-rtl {
      direction: rtl;
      text-align: inherit;
    }
    .ql-align-center {
      text-align: center;
    }
    .ql-align-justify {
      text-align: justify;
    }
    .ql-align-right {
      text-align: right;
    }

    node {
      min-width: 0;
    }
  }
</style>
