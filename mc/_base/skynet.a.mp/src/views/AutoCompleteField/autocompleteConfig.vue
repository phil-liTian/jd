<template>
  <div class="box">
    <el-button type="text" @click="open">联想配置</el-button>
    <el-dialog
      :close-on-click-modal="false"
      title="联想配置"
      append-to-body
      custom-class="assocication_dialog"
      v-model="visible"
      :destroy-on-close="true"
      :before-close="close"
      width="30%">
      <div>
        <div class="item">
          <span>开启联想：</span>
          <el-switch :disabled="hasEnum" v-model="isEnable" />
        </div>
        <div class="item">
          <span>{{ isEnable ? config.remark : '' }}</span>
        </div>
        <div class="item" v-if="config.status == 3">
          <span>添加选择项：</span>
          <div style="width: 100%">
            <el-input v-model="unionInput" placeholder="输入后按回车键" @keyup.enter="keyup1" />
            <div class="list">
              <div v-for="(p, i) in unionList" :key="i" class="apply-item">
                <span class="wordellipsis">{{ p }}<i @click="del1(i)" /></span>
              </div>
            </div>
          </div>
        </div>
        <div class="item" v-if="config.status == 3">
          <span>删除选择项：</span>
          <div style="width: 100%">
            <el-input v-model="excludeInput" placeholder="输入后按回车键" @keyup.enter="keyup2" />
            <div class="list">
              <div v-for="(p, i) in excludeList" :key="i" class="apply-item">
                <span class="wordellipsis">{{ p }}<i @click="del2(i)" /></span>
              </div>
            </div>
          </div>
        </div>
      </div>

      <template #footer>
        <span class="dialog-footer">
          <el-button size="small" @click="close">取 消</el-button>
          <el-button size="small" type="primary" @click="save">确 定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox, ElTreeV2, ElLoading } from 'element-plus'
import { configure } from '@/api/autoCompleteField'
export default defineComponent({
  name: 'autocompleteConfig',
  components: {},
  props: ['config', 'hasEnum'],
  setup(props, context) {
    let visible = ref(false)
    let isEnable = ref(false)
    let unionInput = ref('')
    let excludeInput = ref('')
    let unionList: any = reactive([])
    let excludeList: any = reactive([])

    const open = () => {
      visible.value = true
      isEnable.value = true

      unionList.push(...props.config.unionValues)
      excludeList.push(...props.config.excludeValues)
    }
    const save = async () => {
      let param = {
        unionValues: unionList,
        excludeValues: excludeList,
        entity: props.config.entity,
        field: props.config.field,
        event: props.config.event,
        category: props.config.category,
        status: props.config.status,
      }
      if (props.config.status == 1 && isEnable.value) {
        param.status = 2
      } else if (!isEnable.value) {
        //关闭联想
        param.status = 1
      }
      await configure(param)
      visible.value = false
      context.emit('save')
      ElMessage.success('保存成功')
    }
    const close = () => {
      visible.value = false
      isEnable.value = false
      unionList.splice(0)
      excludeList.splice(0)
    }
    const keyup1 = () => {
      if (unionInput.value && unionInput.value.trim().length > 0 && !unionList.includes(unionInput.value)) {
        unionList.unshift(unionInput.value)
      }
      unionInput.value = ''
    }
    const keyup2 = () => {
      if (excludeInput.value && excludeInput.value.trim().length > 0 && !excludeList.includes(excludeInput.value)) {
        excludeList.unshift(excludeInput.value)
      }
      excludeInput.value = ''
    }
    const del1 = (i: number) => {
      unionList.splice(i, 1)
    }
    const del2 = (i: number) => {
      excludeList.splice(i, 1)
    }
    return {
      visible,
      isEnable,
      unionInput,
      excludeInput,
      unionList,
      excludeList,
      open,
      close,
      keyup1,
      keyup2,
      del1,
      del2,
      save,
    }
  },
})
</script>

<style lang="scss" scoped>
.box {
  margin-right: 10px;
}
</style>
<style lang="scss">
.assocication_dialog {
  .item {
    display: flex;
    &:nth-of-type(2) {
      margin-bottom: 20px;
      > span {
        display: inline-flex;
        margin-left: 95px;
        margin-top: 5px;
        width: 100%;
        color: red;
      }
    }
    &:nth-of-type(n + 3) {
      margin-bottom: 20px;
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
        border-radius: 10px;
        background: #eee;
        font-size: 14px;
        color: #666;
        padding: 0 3px;
        line-height: 25px;
        position: relative;
        cursor: pointer;
        max-width: 140px;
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
          border-radius: 10px;
          background: #929daa;
          color: #fff;
          &::before {
            content: '删除';
            line-height: 25px;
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
    max-height: 150px;
  }
}
</style>
