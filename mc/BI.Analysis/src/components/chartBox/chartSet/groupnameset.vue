<template>
  <div class="groupnameset">
    <div class="popover-head">
      <h3>分组值格式化</h3>
      <i class="el-icon-close"></i>
    </div>
    <div class="popover-body">
      <span>分组值当中，以下关键词不可见：</span>
      <div class="groupname-box">
        <ul v-if="list && list.length > 0">
          <li v-for="(item, index) in list" :key="index">
            {{ item }}
            <span @click="del(index)">删除</span>
          </li>
        </ul>
        <el-input v-model="nameval" size="small" placeholder="输入后按Enter键" @change="changeval"></el-input>
      </div>
    </div>
    <div class="popover-foot">
      <el-button size="small" @click="cancel">取消</el-button>
      <el-button type="primary" size="small" @click="save">确定</el-button>
    </div>
  </div>
</template>

<script>
export default {
  props: ['groupprop'],
  data() {
    return {
      nameval: '',
      list: [],
    }
  },
  created() {
    this.list = this.groupprop.groupformat || []
  },
  methods: {
    changeval(val) {
      if (val) {
        this.list.push(val)
        this.nameval = ''
      }
    },
    del(idx) {
      this.list.splice(idx, 1)
    },
    cancel() {
      this.$emit('hidepopover')
    },
    save() {
      this.$emit('namesetchange', this.list)
      this.cancel()
    },
  },
}
</script>

<style lang="scss" scoped>
.groupnameset {
  .popover-head {
    display: flex;
    align-items: center;
    height: 32px;
    border-bottom: 1px solid #e9ecef;
    h3 {
      flex: 1;
    }
  }
  .popover-body {
    min-height: 80px;
    margin-top: 15px;
    .groupname-box {
      margin-top: 10px;
      margin-left: 10px;
      ul {
        display: flex;
        flex-wrap: wrap;
        margin-bottom: 5px;
        li {
          min-width: 90px;
          border-radius: 20px;
          background: #e9f3ff;
          border: 1px solid #cdd6e1;
          font-size: 14px;
          color: #666;
          position: relative;
          margin-right: 5px;
          margin-bottom: 5px;
          padding: 0 8px;
          overflow: hidden;
          text-overflow: ellipsis;
          white-space: nowrap;
          text-align: center;
          line-height: 28px;
          position: relative;
          cursor: pointer;
          span {
            display: none;
            position: absolute;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            background: #929daa;
            color: #fff;
            border-radius: 20px;
          }
          &:hover {
            span {
              display: block;
            }
          }
        }
      }
      .el-input {
        width: 200px;
      }
    }
  }
  .popover-foot {
    text-align: right;
    border-top: 1px solid #e9ecef;
    margin-top: 10px;
    padding-top: 10px;
    .el-button {
      width: 80px;
      border-radius: 20px;

      &.cancel {
        @include high_border1($highcolor-cheng);
        @include high_color1($highcolor-cheng);

        &:hover {
          @include high_border1($highcolor-cheng);
          @include high_color1($highcolor-cheng);
        }
      }
    }
  }
}
</style>
