<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box" v-if="!loading">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>

      <div class="mg-con-box">
      <!-- 页面级字段区 -->
      <div class="page-config-section">
        <div class="section-title">页面配置</div>
        <el-form :model="pageConfig" label-width="100px" size="small">
          <el-form-item label="名称" required>
            <el-input v-model="pageConfig.pageName" placeholder="请输入名称" maxlength="10" show-word-limit style="width: 360px" />
          </el-form-item>
          <el-form-item label="轮播图" required>
            <customUpload :value="pageConfig" fKey="bannerUrls" :check="false" :multiplev2="true" />
          </el-form-item>
          <el-form-item label="参观须知">
            <el-input v-model="pageConfig.visitNotice" type="textarea" :rows="6" maxlength="5000" show-word-limit placeholder="请输入参观须知" style="width: 100%" />
          </el-form-item>
          <el-form-item label="购票须知">
            <el-input v-model="pageConfig.purchaseNotice" type="textarea" :rows="6" maxlength="5000" show-word-limit placeholder="请输入购票须知" style="width: 100%" />
          </el-form-item>
          <el-form-item label="页面地址">
            <el-input :value="pageUrl" readonly style="width: 360px" />
            <el-button type="text" style="margin-left: 8px" @click="copyPageUrl($event)">复制地址</el-button>
          </el-form-item>
        </el-form>
      </div>

      <!-- 栏目1/栏目2 平铺区块 -->
      <div v-for="(column, colIndex) in columns" :key="colIndex" class="column-section">
        <div class="column-header">
          <span class="column-title">栏目{{ colIndex + 1 }}</span>
        </div>
        <div class="column-body">
          <el-form label-width="100px" size="small">
            <el-form-item label="栏目名称" required>
              <el-input v-model="column.columnName" placeholder="最多10个字" maxlength="10" show-word-limit style="width: 360px" />
            </el-form-item>
          </el-form>

          <!-- 票种子表（含展开行：每个票种独立的时间段配置） -->
          <div class="sub-section">
            <div class="sub-header">
              <span class="sub-title">票种列表</span>
              <el-button type="primary" size="mini" icon="el-icon-plus" @click="addTicket(colIndex)">添加票种</el-button>
            </div>
            <el-table :data="column.tickets" border size="mini" style="width: 100%">
              <el-table-column type="expand">
                <template slot-scope="props">
                  <div class="ticket-timeslot-expand">
                    <div class="sub-header">
                      <span class="sub-title">「{{ props.row.ticketName }}」预约时间段</span>
                      <el-button type="primary" size="mini" icon="el-icon-plus" @click="addTimeSlot(colIndex, props.$index)">添加时间段</el-button>
                    </div>
                    <el-table :data="props.row.timeSlots" border size="mini" style="width: 100%">
                      <el-table-column label="时段" min-width="120" align="center">
                        <template slot-scope="{ row }">{{ row.startTime }}~{{ row.endTime }}</template>
                      </el-table-column>
                      <el-table-column label="开放日期" min-width="140">
                        <template slot-scope="{ row }">{{ formatOpenDays(row.openDays) }}</template>
                      </el-table-column>
                      <el-table-column label="限制方式" width="100" align="center">
                        <template slot-scope="{ row }">
                          <span v-if="row.limitType === 1">限{{ row.maxCapacity }}张</span>
                          <span v-else>不限</span>
                        </template>
                      </el-table-column>
                      <el-table-column label="调整位置" width="150" align="center">
                        <template slot-scope="{ $index }">
                          <el-button size="mini" :disabled="$index === 0" @click="moveTimeSlot(colIndex, props.$index, $index, -1)">上移</el-button>
                          <el-button size="mini" :disabled="$index === props.row.timeSlots.length - 1" @click="moveTimeSlot(colIndex, props.$index, $index, 1)">下移</el-button>
                        </template>
                      </el-table-column>
                      <el-table-column label="操作" width="120" align="center">
                        <template slot-scope="{ row, $index }">
                          <el-button type="text" size="mini" @click="editTimeSlot(colIndex, props.$index, row, $index)">编辑</el-button>
                          <el-button type="text" size="mini" style="color: #f56c6c" @click="removeTimeSlot(colIndex, props.$index, $index)">删除</el-button>
                        </template>
                      </el-table-column>
                      <template slot="empty">暂无时间段，请点击右上方「添加时间段」</template>
                    </el-table>
                  </div>
                </template>
              </el-table-column>
              <el-table-column label="票种名称" prop="ticketName" min-width="120" show-overflow-tooltip />
              <el-table-column label="图标" width="70" align="center">
                <template slot-scope="{ row }">
                  <el-image v-if="row.iconUrl" :src="formatImgUrl(row.iconUrl, 37, 41)" :preview-src-list="[formatImgUrl(row.iconUrl)]" fit="contain" style="width: 37px; height: 41px; vertical-align: middle;" />
                  <span v-else>-</span>
                </template>
              </el-table-column>
              <el-table-column label="价格" min-width="100" align="center">
                <template slot-scope="{ row }">
                  <span v-if="row.priceType === 1">¥{{ row.price }}</span>
                  <span v-else>免费</span>
                </template>
              </el-table-column>
              <el-table-column label="票种人数" prop="personCount" width="80" align="center" />
              <el-table-column label="时间段" width="80" align="center">
                <template slot-scope="{ row }">{{ row.timeSlots ? row.timeSlots.length : 0 }} 个</template>
              </el-table-column>
              <el-table-column label="调整位置" width="150" align="center">
                <template slot-scope="{ $index }">
                  <el-button size="mini" :disabled="$index === 0" @click="moveTicket(colIndex, $index, -1)">上移</el-button>
                  <el-button size="mini" :disabled="$index === column.tickets.length - 1" @click="moveTicket(colIndex, $index, 1)">下移</el-button>
                </template>
              </el-table-column>
              <el-table-column label="操作" width="120" align="center">
                <template slot-scope="{ row, $index }">
                  <el-button type="text" size="mini" @click="editTicket(colIndex, row, $index)">编辑</el-button>
                  <el-button type="text" size="mini" style="color: #f56c6c" @click="removeTicket(colIndex, $index)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
          </div>
        </div>
      </div>

      <!-- 添加栏目按钮 -->
      <!-- 底部固定保存按钮 -->
      <div class="save-bar">
        <el-button type="primary" :loading="saving" style="width: 200px" @click="handleSaveAll">保存</el-button>
      </div>
      </div>
    </div>

    <!-- 票种编辑弹窗 -->
    <el-dialog :title="ticketDialog.isEdit ? '编辑票种' : '新增票种'" :visible.sync="ticketDialog.visible" width="960px" custom-class="ticket-dialog">
      <el-form ref="ticketForm" :model="ticketDialog.form" label-width="100px">
        <el-form-item label="票种名称" prop="ticketName" :rules="[{ required: true, message: '请输入票种名称' }, { max: 10, message: '最多10个字' }]">
          <el-input v-model="ticketDialog.form.ticketName" placeholder="最多10个字" maxlength="10" />
        </el-form-item>
        <el-form-item label="图标">
          <customUpload :value="ticketDialog.form" fKey="iconUrl" :check="false" :width="74" :height="82" />
          <div style="color: #999; font-size: 12px; line-height: 1.4;">建议尺寸 74×82px</div>
        </el-form-item>
        <el-form-item label="人数" prop="personCount" :rules="[{ required: true, message: '请输入人数' }]">
          <el-input-number v-model="ticketDialog.form.personCount" :min="1" :max="999" />
        </el-form-item>
        <el-form-item label="价格类型">
          <el-radio-group v-model="ticketDialog.form.priceType">
            <el-radio :label="0">免费</el-radio>
            <el-radio :label="1">收费</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="ticketDialog.form.priceType === 1" label="价格" prop="price" :rules="[{ required: true, message: '请输入价格' }]">
          <el-input-number v-model="ticketDialog.form.price" :min="0.01" :precision="2" :step="1" />
          <span class="form-tip">单位：元</span>
        </el-form-item>
        <el-form-item label="服务内容">
          <quill-editor
            v-model="ticketDialog.form.serviceContent"
            class="myQuillEditor"
            style="width: 100%;"
            :height="300"
          />
        </el-form-item>
        <el-form-item label="状态">
          <el-radio-group v-model="ticketDialog.form.status">
            <el-radio :label="1">启用</el-radio>
            <el-radio :label="0">停用</el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <div slot="footer">
        <el-button @click="ticketDialog.visible = false">取消</el-button>
        <el-button type="primary" @click="confirmTicket">确定</el-button>
      </div>
    </el-dialog>

    <!-- 时间段编辑弹窗 -->
    <el-dialog :title="timeSlotDialog.isEdit ? '编辑时间段' : '新增时间段'" :visible.sync="timeSlotDialog.visible" width="500px">
      <el-form ref="timeSlotForm" :model="timeSlotDialog.form" label-width="100px">
        <el-form-item label="开始时间" prop="startTime" :rules="[{ required: true, message: '请选择开始时间' }]">
          <el-time-select v-model="timeSlotDialog.form.startTime" :picker-options="{ start: '00:00', step: '00:30', end: '23:30' }" placeholder="HH:mm" style="width: 100%" />
        </el-form-item>
        <el-form-item label="结束时间" prop="endTime" :rules="[{ required: true, message: '请选择结束时间' }]">
          <el-time-select v-model="timeSlotDialog.form.endTime" :picker-options="{ start: '00:00', step: '00:30', end: '23:30', minTime: timeSlotDialog.form.startTime }" placeholder="HH:mm" style="width: 100%" />
        </el-form-item>
        <el-form-item label="开放日期">
          <el-checkbox-group v-model="timeSlotDialog.form.openDaysArr">
            <el-checkbox v-for="d in weekDays" :key="d.value" :label="d.value">{{ d.label }}</el-checkbox>
          </el-checkbox-group>
        </el-form-item>
        <el-form-item label="限制方式">
          <el-radio-group v-model="timeSlotDialog.form.limitType">
            <el-radio :label="0">不限张数</el-radio>
            <el-radio :label="1">限制张数</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="timeSlotDialog.form.limitType === 1" label="张数上限" prop="maxCapacity" :rules="[{ required: true, message: '请输入张数上限' }]">
          <el-input-number v-model="timeSlotDialog.form.maxCapacity" :min="1" :max="9999" />
        </el-form-item>
        <el-form-item label="状态">
          <el-radio-group v-model="timeSlotDialog.form.status">
            <el-radio :label="1">启用</el-radio>
            <el-radio :label="0">停用</el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <div slot="footer">
        <el-button @click="timeSlotDialog.visible = false">取消</el-button>
        <el-button type="primary" @click="confirmTimeSlot">确定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { getReservationConfig, saveReservationPageConfig } from '@/api/njgh-api'
import handleClipboard from '@/utils/clipboard'
import customUpload from '@/components/customUpload/index.vue'
import QuillEditor from '@/components/QuillEditor'
import { formatImgUrl } from '@/utils'
import { mapGetters } from 'vuex'

const WEEK_DAYS = [
  { value: 1, label: '周一' },
  { value: 2, label: '周二' },
  { value: 3, label: '周三' },
  { value: 4, label: '周四' },
  { value: 5, label: '周五' },
  { value: 6, label: '周六' },
  { value: 7, label: '周日' }
]

const buildEmptyTicket = () => ({ id: null, ticketName: '', personCount: 1, priceType: 0, price: null, serviceContent: '', iconUrl: '', sortWeight: 0, status: 1, timeSlots: [] })
const buildEmptyTimeSlot = () => ({ id: null, startTime: '', endTime: '', limitType: 0, maxCapacity: null, openDays: '', openDaysArr: [], sortWeight: 0, status: 1 })
const buildEmptyColumn = (columnName = '') => ({ id: null, columnName, sortWeight: 0, status: 1, tickets: [] })

export default {
  name: 'NJGHReservationConfig',
  components: { customUpload, QuillEditor },
  data() {
    return {
      loading: false,
      saving: false,
      pageConfig: {
        id: null,
        pageName: '',
        bannerUrls: [],
        visitNotice: '',
        purchaseNotice: ''
      },
      columns: [buildEmptyColumn('自主游览'), buildEmptyColumn('金牌讲解')],
      weekDays: WEEK_DAYS,
      ticketDialog: { visible: false, isEdit: false, colIndex: -1, editIndex: -1, form: buildEmptyTicket() },
      timeSlotDialog: { visible: false, isEdit: false, colIndex: -1, ticketIndex: -1, editIndex: -1, form: buildEmptyTimeSlot() }
    }
  },
  computed: {
    ...mapGetters(['mallId']),
    pageUrl() {
      return `${process.env.VUE_APP_MHost}a/custom/${this.mallId}/visitorBuilding/reservation`
    }
  },
  created() {
    this.fetchConfig()
  },
  methods: {
    formatImgUrl(path, w, h) {
      return formatImgUrl(path, w, h)
    },
    copyPageUrl(event) {
      handleClipboard(this.pageUrl, event)
    },
    // 数据加载
    async fetchConfig() {
      this.loading = true
      try {
        const mallID = this.$store.getters.mallID
        const res = await getReservationConfig({ mallID })
        if (res && res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          const data = res.d.data
          if (data.pageConfig) {
            this.pageConfig = {
              id: data.pageConfig.id || null,
              pageName: data.pageConfig.pageName || '',
              bannerUrls: Array.isArray(data.pageConfig.bannerUrls) ? data.pageConfig.bannerUrls : [],
              visitNotice: data.pageConfig.visitNotice || '',
              purchaseNotice: data.pageConfig.purchaseNotice || ''
            }
          }
          if (Array.isArray(data.columns) && data.columns.length > 0) {
            this.columns = data.columns.map(col => {
              // 兼容旧数据：若栏目下有时间段但票种内无时间段，将栏目时间段复制到每个票种
              const colTimeSlots = (col.timeSlots || []).map(s => ({
                ...s,
                id: s.id || null,
                openDaysArr: s.openDays ? s.openDays.split(',').map(Number) : []
              }))
              const tickets = (col.tickets || []).map(t => {
                const srcSlots = (t.timeSlots && t.timeSlots.length > 0) ? t.timeSlots : colTimeSlots
                return {
                  ...t,
                  id: t.id || null,
                  timeSlots: srcSlots.map(s => ({
                    ...s,
                    id: s.id || null,
                    openDaysArr: s.openDays ? s.openDays.split(',').map(Number) : []
                  }))
                }
              })
              return {
                id: col.id || null,
                columnName: col.columnName || '',
                sortWeight: col.sortWeight || 0,
                status: col.status != null ? col.status : 1,
                tickets
              }
            })
          } else {
            // 接口无栏目数据时重置为带默认名的空栏目
            this.columns = [buildEmptyColumn('自主游览'), buildEmptyColumn('金牌讲解')]
          }
          // 按排序权重 + id 升序兜底排序（自主游览在前、金牌讲解在后）
          this.columns.sort((a, b) => {
            const sa = a.sortWeight || 0
            const sb = b.sortWeight || 0
            if (sa !== sb) return sa - sb
            return (a.id || 0) - (b.id || 0)
          })
          // 栏目固定为 2 个，不支持删除；不足时补空栏目；名称为空时按索引回填默认名
          const DEFAULT_COLUMN_NAMES = ['自主游览', '金牌讲解']
          while (this.columns.length < 2) {
            this.columns.push(buildEmptyColumn(DEFAULT_COLUMN_NAMES[this.columns.length]))
          }
          for (let i = 0; i < 2; i++) {
            if (!this.columns[i].columnName) {
              this.columns[i].columnName = DEFAULT_COLUMN_NAMES[i]
            }
          }
        }
      } catch (e) {
        this.$message.error('获取配置失败')
      } finally {
        this.loading = false
      }
    },

    // 票种操作
    addTicket(colIndex) {
      this.ticketDialog = { visible: true, isEdit: false, colIndex, editIndex: -1, form: buildEmptyTicket() }
    },
    editTicket(colIndex, row, editIndex) {
      this.ticketDialog = { visible: true, isEdit: true, colIndex, editIndex, form: { ...row } }
    },
    confirmTicket() {
      this.$refs.ticketForm.validate(valid => {
        if (!valid) return
        const { colIndex, editIndex, form } = this.ticketDialog
        if (form.priceType === 1 && (!form.price || form.price <= 0)) {
          this.$message.warning('收费票种价格必须大于0')
          return
        }
        if (this.ticketDialog.isEdit && editIndex >= 0) {
          // 原地合并以保留 el-table expand 行的展开状态（$set 替换整个对象会导致展开丢失）
          Object.assign(this.columns[colIndex].tickets[editIndex], { ...form })
        } else {
          this.columns[colIndex].tickets.push({ ...form })
        }
        this.ticketDialog.visible = false
      })
    },
    removeTicket(colIndex, index) {
      this.$confirm('确定删除该票种？', '删除确认', { type: 'warning' })
        .then(() => {
          this.columns[colIndex].tickets.splice(index, 1)
        })
        .catch(() => {})
    },
    moveTicket(colIndex, index, dir) {
      const tickets = this.columns[colIndex].tickets
      const target = index + dir
      if (target < 0 || target >= tickets.length) return
      const temp = tickets[index]
      this.$set(tickets, index, tickets[target])
      this.$set(tickets, target, temp)
    },

    // 时间段操作（按票种维度管理，每个票种拥有独立的时间段列表）
    addTimeSlot(colIndex, ticketIndex) {
      this.timeSlotDialog = { visible: true, isEdit: false, colIndex, ticketIndex, editIndex: -1, form: buildEmptyTimeSlot() }
    },
    editTimeSlot(colIndex, ticketIndex, row, editIndex) {
      const form = { ...row }
      form.openDaysArr = form.openDays ? form.openDays.split(',').map(Number) : []
      this.timeSlotDialog = { visible: true, isEdit: true, colIndex, ticketIndex, editIndex, form }
    },
    confirmTimeSlot() {
      this.$refs.timeSlotForm.validate(valid => {
        if (!valid) return
        const { colIndex, ticketIndex, editIndex, form } = this.timeSlotDialog
        if (form.limitType === 1 && (!form.maxCapacity || form.maxCapacity <= 0)) {
          this.$message.warning('限制张数时必须填写张数上限')
          return
        }
        // 重叠校验：同一票种下，已有时间段与本次提交存在「星期交集 + 时间区间相交」即视为重复
        // 空开放日期 = 全周开放（与列表展示"全周开放"语义一致），编辑时跳过自身
        const ALL_DAYS = [1, 2, 3, 4, 5, 6, 7]
        const newDays = form.openDaysArr.length > 0 ? form.openDaysArr : ALL_DAYS
        const ticketTimeSlots = this.columns[colIndex].tickets[ticketIndex].timeSlots
        const hasOverlap = ticketTimeSlots.some((slot, idx) => {
          if (this.timeSlotDialog.isEdit && idx === editIndex) return false
          const existDays = slot.openDays ? slot.openDays.split(',').map(Number) : ALL_DAYS
          const dayHit = newDays.some(d => existDays.indexOf(d) !== -1)
          if (!dayHit) return false
          // HH:mm 字符串零填充，可直接按字典序比较区间相交
          return form.startTime < slot.endTime && slot.startTime < form.endTime
        })
        if (hasOverlap) {
          this.$alert('该票种已存在相同时间段，请重新选择', '提示', {
            type: 'warning',
            confirmButtonText: '知道了'
          })
          return
        }
        const submitForm = { ...form, openDays: form.openDaysArr.sort((a, b) => a - b).join(',') }
        if (this.timeSlotDialog.isEdit && editIndex >= 0) {
          this.$set(ticketTimeSlots, editIndex, submitForm)
        } else {
          ticketTimeSlots.push(submitForm)
        }
        this.timeSlotDialog.visible = false
      })
    },
    removeTimeSlot(colIndex, ticketIndex, index) {
      this.$confirm('确定删除该时间段？', '删除确认', { type: 'warning' })
        .then(() => {
          this.columns[colIndex].tickets[ticketIndex].timeSlots.splice(index, 1)
        })
        .catch(() => {})
    },
    moveTimeSlot(colIndex, ticketIndex, index, dir) {
      const timeSlots = this.columns[colIndex].tickets[ticketIndex].timeSlots
      const target = index + dir
      if (target < 0 || target >= timeSlots.length) return
      const temp = timeSlots[index]
      this.$set(timeSlots, index, timeSlots[target])
      this.$set(timeSlots, target, temp)
    },
    formatOpenDays(openDays) {
      if (!openDays) return '全周开放'
      const map = { 1: '周一', 2: '周二', 3: '周三', 4: '周四', 5: '周五', 6: '周六', 7: '周日' }
      return openDays.split(',').map(d => map[d] || d).join('、')
    },

    // 整体保存
    handleSaveAll() {
      // 前端校验
      if (!this.pageConfig.pageName || !this.pageConfig.pageName.trim()) {
        this.$message.warning('请输入页面名称')
        return
      }
      if (!this.pageConfig.bannerUrls || this.pageConfig.bannerUrls.length === 0) {
        this.$message.warning('请上传轮播图')
        return
      }
      for (let i = 0; i < this.columns.length; i++) {
        const col = this.columns[i]
        if (!col.columnName || !col.columnName.trim()) {
          this.$message.warning(`请输入栏目${i + 1}的名称`)
          return
        }
        for (const t of col.tickets) {
          if (t.priceType === 1 && (!t.price || t.price <= 0)) {
            this.$message.warning(`栏目${i + 1}中票种「${t.ticketName}」价格必须大于0`)
            return
          }
          for (const s of (t.timeSlots || [])) {
            if (!s.startTime || !s.endTime) {
              this.$message.warning(`栏目${i + 1}中票种「${t.ticketName}」存在未填写完整的时间段`)
              return
            }
            if (s.limitType === 1 && (!s.maxCapacity || s.maxCapacity <= 0)) {
              this.$message.warning(`栏目${i + 1}中票种「${t.ticketName}」的「${s.startTime}~${s.endTime}」必须填写张数上限`)
              return
            }
          }
        }
      }

      this.saving = true
      const mallID = this.$store.getters.mallID
      const payload = {
        mallID,
        pageName: this.pageConfig.pageName.trim(),
        bannerUrls: this.pageConfig.bannerUrls,
        visitNotice: this.pageConfig.visitNotice,
        purchaseNotice: this.pageConfig.purchaseNotice,
        columns: this.columns.map(col => ({
          id: col.id || 0,
          columnName: col.columnName.trim(),
          sortWeight: col.sortWeight || 0,
          status: col.status != null ? col.status : 1,
          tickets: col.tickets.map((t, tIdx) => ({
            id: t.id || 0,
            ticketName: t.ticketName,
            personCount: t.personCount,
            priceType: t.priceType,
            price: t.priceType === 1 ? t.price : null,
            serviceContent: t.serviceContent || '',
            iconUrl: t.iconUrl || '',
            sortWeight: tIdx,
            status: t.status != null ? t.status : 1,
            timeSlots: (t.timeSlots || []).map((s, sIdx) => ({
              id: s.id || 0,
              startTime: s.startTime,
              endTime: s.endTime,
              limitType: s.limitType,
              maxCapacity: s.limitType === 1 ? s.maxCapacity : null,
              openDays: s.openDays || '',
              sortWeight: sIdx,
              status: s.status != null ? s.status : 1
            }))
          }))
        }))
      }

      saveReservationPageConfig(payload)
        .then(res => {
          if (res && res.m == 1 && res.d && res.d.bizCode == 1) {
            this.$message.success('保存成功')
            this.fetchConfig()
          } else {
            this.$message.error((res && res.e) || '保存失败')
          }
        })
        .catch(() => {
          this.$message.error('保存失败')
        })
        .finally(() => {
          this.saving = false
        })
    }
  }
}
</script>

<style scoped>
.page-config-section {
  background: #fff;
  border: 1px solid #ebeef5;
  border-radius: 4px;
  padding: 16px;
  margin-bottom: 16px;
}
.section-title {
  font-size: 15px;
  font-weight: 600;
  margin-bottom: 12px;
  color: #303133;
}
.column-section {
  background: #fff;
  border: 1px solid #ebeef5;
  border-radius: 4px;
  margin-bottom: 16px;
}
.column-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px 16px;
  border-bottom: 1px solid #ebeef5;
  background: #fafafa;
}
.column-title {
  font-size: 15px;
  font-weight: 600;
}
.column-body {
  padding: 16px;
}
.sub-section {
  margin-top: 12px;
}
.ticket-timeslot-expand {
  padding: 12px 16px 4px 48px;
  background: #fafafa;
}
.sub-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 8px;
}
.sub-title {
  font-size: 14px;
  font-weight: 600;
}
.add-column-bar {
  margin-bottom: 16px;
}
.save-bar {
  position: sticky;
  bottom: 0;
  background: #fff;
  padding: 12px 0;
  text-align: center;
  border-top: 1px solid #ebeef5;
  z-index: 10;
}
.form-tip {
  margin-left: 8px;
  color: #999;
  font-size: 12px;
}
</style>