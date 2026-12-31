<template>
  <div class="caozuo">
    <el-tooltip effect="dark" content="编辑" :offset="20" :hide-after="0" placement="top-start">
      <el-icon v-if="$commJS._point('etl_manage')" class="icon_i" @click="edit(row)">
        <EditPen />
      </el-icon>
    </el-tooltip>
    <el-tooltip effect="dark" content="查看" :offset="20" :hide-after="0" placement="top-start">
      <el-icon class="icon_i" @click="jump(row)">
        <i class="iconfont icon-dakai" />
      </el-icon>
    </el-tooltip>
    <el-tooltip effect="dark" content="提交" :offset="20" :hide-after="0" placement="top-start">
      <el-icon v-if="row.auditStatus === 'TO_BE_SUBMIT'" class="icon_i" @click="openSubmit('submit')">
        <i class="iconfont icon-tijiao" />
      </el-icon>
    </el-tooltip>
    <el-tooltip effect="dark" content="审核" :offset="20" :hide-after="0" placement="top-start">
      <el-icon v-if="$commJS._point('etl_audit') && row.auditStatus === 'TO_BE_AUDITED'" class="icon_i" @click="openSubmit('check')">
        <i class="iconfont icon-check" />
      </el-icon>
    </el-tooltip>
    <el-popover placement="bottom" title="驳回原因" :width="400" trigger="hover" :content="row.rejectReason">
      <template #reference>
        <el-icon v-if="row.auditStatus === 'AUDIT_REJECT'" class="icon_i">
          <i class="iconfont icon-shenpibohui" />
        </el-icon>
      </template>
    </el-popover>
    <el-tooltip effect="dark" content="启用" :offset="20" :hide-after="0" placement="top-start">
      <el-icon v-if="$commJS._point('etl_audit') && !row.isEnabled" class="icon_i" @click="enable(row)">
        <i class="iconfont icon-qiyong" />
      </el-icon>
    </el-tooltip>
    <el-tooltip effect="dark" content="禁用" :offset="20" :hide-after="0" placement="top-start">
      <el-icon v-if="$commJS._point('etl_audit') && row.isEnabled" class="icon_i" @click="enable(row)">
        <i class="iconfont icon-jinyong" />
      </el-icon>
    </el-tooltip>
    <el-tooltip effect="dark" content="删除" :offset="20" :hide-after="0" placement="top-start">
      <el-icon v-if="$commJS._point('etl_audit')" class="icon_i" @click="del(row)">
        <Delete />
      </el-icon>
    </el-tooltip>
    <el-tooltip effect="dark" content="更新日志" :offset="20" :hide-after="0" placement="top-start">
      <el-icon class="icon_i" @click="auditlog(row)">
        <i class="iconfont icon-yulan" />
      </el-icon>
    </el-tooltip>
  </div>
  <!-- 提交 -->
  <el-dialog v-model="submitVisible" title="提交" :append-to-body="true" width="50%">
    <div class="dialog-main">
      <div class="item">
        <label>更新内容：</label>
        <div class="defbox" v-if="submitVisible">
          <pre :id="'compareLog'" v-html="preval"></pre>
        </div>
      </div>
      <div class="item">
        <label>更新描述：</label>
        <el-input type="textarea" v-model="updateDescription" maxlength="300" placeholder="300字以内" />
      </div>
      <div v-if="ischeck" class="versiondesc">
        <label>版本描述：</label>
        <el-radio-group v-model="approved">
          <el-radio :label="true">审核通过</el-radio>
          <el-radio :label="false">审核驳回</el-radio>
        </el-radio-group>
        <el-input v-if="!approved" type="textarea" v-model="rejectReason" maxlength="300" placeholder="请输入驳回原因（必填）" />
      </div>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="submitVisible = false">取 消</el-button>
        <el-button type="primary" @click="submit"> 保 存 </el-button>
      </span>
    </template>
  </el-dialog>
  <!-- 更新日志 -->
  <el-dialog v-model="logVisible" title="更新日志" :append-to-body="true" width="50%">
    <div class="dialog-main">
      <el-table :data="loglist" border max-height="400" style="width: 100%">
        <el-table-column prop="updateTime" label="更新时间" />
        <el-table-column prop="updateDescription" label="更新内容" />
        <el-table-column fixed="right" label="操作" width="100">
          <template #default="scope">
            <el-button type="text" @click="detail(scope.row)">详情</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="logVisible = false">关 闭</el-button>
      </span>
    </template>
  </el-dialog>
  <!--  查看详情 -->
  <el-dialog v-model="detailVisible" title="查看详情" :append-to-body="true" width="50%">
    <div class="dialog-main">
      <div class="defbox" v-if="detailVisible">
        <pre :id="'compareLog'" v-html="detailpreval"></pre>
      </div>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="detailVisible = false">关 闭</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, unref, reactive, onMounted } from 'vue'
import _ from 'lodash'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
const Diff = require('diff')
import { postEventRunStatus, gettEtlEventUpdateinfo, postEventCommitAudit, postEventCommitUpdate, gettEtlEventAuditLogs, deleteEtlEvent } from '@/api/etl'
const router = useRouter()

const props = defineProps<{
  row: any
}>()
const emit = defineEmits(['edit', 'cancle', 'submit', 'changerow'])

// 编辑
const edit = (row: any) => {
  emit('edit')
}
// 查看
const jump = (item: any) => {
  router.push({ path: '/baseevent/etl/edit', query: { id: item.baseEvent, islookup: 'true' } })
}
// 提交
let submitVisible = ref(false)
let preval = ref('')
let updateDescription = ref('')
const approved = ref(true)
const rejectReason = ref('')
const ischeck = ref(false)
const openSubmit = (type: string) => {
  submitVisible.value = true
  gettEtlEventUpdateinfo(props.row.baseEvent).then((v) => {
    preval.value = v.definition
    updateDescription.value = v.updateDescription || ''
  })
  if (type === 'submit') {
    ischeck.value = false
  } else if (type === 'check') {
    ischeck.value = true
  }
}
const submit = () => {
  if (ischeck.value) {
    if (!approved.value && !rejectReason.value) {
      ElMessage.error('驳回原因不能为空！')
      return
    }
    const param = {
      approved: approved.value,
      baseEvent: props.row.baseEvent,
      rejectReason: rejectReason.value,
    }
    postEventCommitAudit(param).then((v) => {
      ElMessage.success('审核成功')
      submitVisible.value = false
      emit('changerow')
    })
  } else {
    const param = {
      baseEvent: props.row.baseEvent,
      updateDescription: updateDescription.value,
    }
    postEventCommitUpdate(param).then((v) => {
      ElMessage.success('更新成功')
      submitVisible.value = false
      emit('changerow')
    })
  }
}

// 启用禁用
const enable = (row: any) => {
  postEventRunStatus(row.baseEvent, { isEnable: !row.isEnabled }).then((v) => {
    ElMessage.success(row.isEnabled ? '禁用成功' : '启用成功')
    emit('changerow')
  })
}
// 更新日志
const logVisible = ref(false)
const loglist = ref([])
const auditlog = (row: any) => {
  logVisible.value = true
  gettEtlEventAuditLogs(row.baseEvent).then((v) => {
    loglist.value = v || []
  })
}
// 查看详情
const detailVisible = ref(false)
const detailpreval = ref('')
const detail = (row: any) => {
  detailVisible.value = true
  detailpreval.value = row.newDefinition
}

// 删除
const del = (row: any) => {
  ElMessageBox.confirm(`确认删除该DB事件：${row.name}？`)
    .then(async () => {
      deleteEtlEvent(row.baseEvent).then((v: any) => {
        ElMessage.success('删除成功')
        emit('changerow')
      })
    })
    .catch(() => {})
}
</script>

<style lang="scss" scoped>
.caozuo {
  display: flex;
}
.icon_i {
  color: #5f99ff;
  cursor: pointer;
  margin-right: 10px;
}
.dialog-main {
  label {
    display: block;
    margin-bottom: 5px;
  }
  .defbox {
    max-height: 300px;
    overflow: auto;
    margin-bottom: 10px;
    #compareLog {
      white-space: break-spaces;
    }
  }
  .versiondesc {
    margin-top: 10px;
    label {
      display: inline-block;
    }
    .el-textarea {
      display: block;
      width: 100%;
    }
  }
}
</style>
