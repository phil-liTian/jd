<template>
  <div class="box">
    <el-button type="text" @click="open">联想配置</el-button>
    <el-dialog
      :close-on-click-modal="false"
      title="联想配置"
      append-to-body
      custom-class="assocication_dialog"
      :visible.sync="dialogVisible"
      :destroy-on-close="true"
      :before-close="close"
      width="30%"
    >
      <div>
        <div class="item">
          <span>开启联想</span>
          <el-switch size="small" v-model="isEnable" />
        </div>
        <div class="item">
          <span>{{ isEnable ? config.remark : '' }}</span>
        </div>
        <div class="item" v-if="config.status == 3">
          <span>添加选择项</span>
          <div style="width:100%">
            <el-input size="small" v-model="unionInput" placeholder="输入后按回车键" @keyup.enter.native="keyup1" />
            <div class="list">
              <div v-for="(p, i) in unionList" :key="i" class="apply-item">
                <span class="wordellipsis">{{ p }}<i @click="del1(i)"/></span>
              </div>
            </div>
          </div>
        </div>
        <div class="item" v-if="config.status == 3">
          <span>删除选择项</span>
          <div style="width:100%">
            <el-input size="small" v-model="excludeInput" placeholder="输入后按回车键" @keyup.enter.native="keyup2" />
            <div class="list">
              <div v-for="(p, i) in excludeList" :key="i" class="apply-item">
                <span class="wordellipsis">{{ p }}<i @click="del2(i)"/></span>
              </div>
            </div>
          </div>
        </div>
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button size="small" @click="close">取 消</el-button>
        <el-button size="small" type="primary" @click="save">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { autocompletepropertyconfig } from './../../api/api'
export default {
  name: 'autocompleteConfig',
  props: {
    config: {
      type: Object,
    },
  },
  data() {
    return {
      dialogVisible: false,
      isEnable: true,
      unionInput: '',
      excludeInput: '',
      unionList: [],
      excludeList: [],
    }
  },

  computed: {},
  created() {},

  methods: {
    open() {
      this.dialogVisible = true
      this.isEnable = true
      this.unionList = [...this.config.unionValues]
      this.excludeList = [...this.config.excludeValues]
    },
    close() {
      this.dialogVisible = false
      this.unionList = []
      this.excludeList = []
    },
    async save() {
      let param = {
        unionValues: this.unionList,
        excludeValues: this.excludeList,
        entity: this.config.entity,
        field: this.config.field,
        event: this.config.event,
        category: this.config.category,
        metaSource: this.config.metaSource,
        status: this.config.status,
      }
      if (this.config.status == 1 && this.isEnable) {
        param.status = 2
      } else if (!this.isEnable) {
        //关闭联想
        param.status = 1
      }
      await autocompletepropertyconfig(param)
      this.dialogVisible = false
      this.$emit('save')
      this.$message.success('保存成功!')
    },
    keyup1() {
      if (this.unionInput && this.unionInput.trim().length > 0 && !this.unionList.includes(this.unionInput)) {
        this.unionList.unshift(this.unionInput)
      }
      this.unionInput = ''
    },
    keyup2() {
      if (this.excludeInput && this.excludeInput.trim().length > 0 && !this.excludeList.includes(this.excludeInput)) {
        this.excludeList.unshift(this.excludeInput)
      }
      this.excludeInput = ''
    },
    del1(i) {
      this.unionList.splice(i, 1)
    },
    del2(i) {
      this.excludeList.splice(i, 1)
    },
  },
}
</script>
<style lang="scss" scoped>
.box {
  margin-left: 10px;
  margin-right: 10px;
}
</style>
<style lang="scss">
.assocication_dialog {
  .item {
    display: flex;
    &:nth-of-type(2) {
      margin-bottom: 40px;
      > span {
        display: inline-flex;
        margin-left: 95px;
        margin-top: 5px;
        width: 100%;
        color: red;
      }
    }
    &:nth-of-type(n + 3) {
      margin-bottom: 40px;
      > span {
        margin-top: 5px;
      }
    }
    > span {
      display: block;
      width: 88px;
      text-align: right;
      margin-right: 10px;
      flex-shrink: 0;
    }
    .el-switch {
      display: inline-block;
    }
    .el-input {
      width: 60%;
    }
    .el-select {
      width: 60%;
    }
    .lianxiang {
      display: flex;
      flex-direction: column;
      > span {
        margin-top: 10px;
        color: red;
      }
    }
  }
  .list {
    display: flex;
    flex-wrap: wrap;
    margin-top: 10px;
    overflow-y: auto;
    .apply-item {
      display: inline-block;
      margin-right: 10px;
      span {
        display: inline-block;
        margin-bottom: 5px;
        border-radius: 20px;
        background: #e9f3ff;
        border: 1px solid #cdd6e1;
        font-size: 14px;
        color: #666;
        padding: 0 10px;
        height: 32px;
        line-height: 30px;
        position: relative;
        cursor: pointer;
        max-width: 161px;
        text-overflow: ellipsis;
        i {
          display: none;
          position: absolute;
          top: 0;
          left: 0;
          width: 100%;
          height: 100%;
          text-align: center;
          line-height: 100%;
          border-radius: 30px;
          background: #929daa;
          border: 1px solid #929daa;
          color: #fff;
          &::before {
            content: '删除';
            line-height: 30px;
            font-size: 14px;
          }
        }
        &:hover {
          i {
            display: block;
          }
        }
      }
    }
    .addInput {
      display: inline-block;
      width: 330px;
      margin-right: 10px;
    }
    max-height: 200px;
  }
}
</style>
