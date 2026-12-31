<template>
  <div class="labelRename">
    <el-dialog title="确定" :append-to-body="true" :modal="false" :close-on-click-modal="false" :visible="true" width="40%" :before-close="handleClose">
      <div class="header">
        重置的{{ resetcategory }}中使用的以下自定义标签与当前项目标签名称重复，用户可在该弹框修改重复的自定义标签名称，否则系统将自动重命名。
      </div>
      <div class="content" style="overflow-y: auto; height: 400px;">
        <div v-for="(x, i) in stateLabels" :key="i">
          <h3 class="labelcategory">{{ x.category }}</h3>
          <el-table :data="x.labels" border style="width: 100%">
            <el-table-column prop="name" label="重复标签" />
            <el-table-column prop="newName" label="重命名的标签">
              <template slot-scope="scope">
                <el-input v-model="scope.row.newName" size="small" placeholder="请输入重复标签的名称" />
              </template>
            </el-table-column>
          </el-table>
        </div>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button size="small" @click="handleClose">取 消</el-button>
        <el-button size="small" type="primary" @click="onOk">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
export default {
  name: 'LabelRename',
  props: {
    labels: {
      type: Object,
      default: function() {
        return {}
      },
    },
    resetcategory: {
      type: String,
      default: function() {
        return ''
      },
    },
  },
  data() {
    return {}
  },
  computed: {
    stateLabels: function() {
      let labelWithSameNames = []
      if (this.labels.user) {
        labelWithSameNames.push({
          category: '用户标签',
          labels: this.labels.user,
        })
      }
      if (this.labels.shop) {
        labelWithSameNames.push({
          category: '店铺标签',
          labels: this.labels.shop,
        })
      }
      return labelWithSameNames
    },
  },
  methods: {
    handleClose() {
      this.$emit('onClose')
    },
    onOk() {
      this.$emit('onSave')
    },
  },
}
</script>
<style lang="scss" scoped>
.labelRename {
  .labelcategory {
    margin: 8px 0px;
  }
  .content {
    height: 491px;
    overflow-y: auto;
  }
  .header {
    margin-bottom: 10px;
  }
}
</style>
