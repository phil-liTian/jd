<!--
 * @Author: phil
 * @Date: 2026-02-02 15:50:00
-->

<template>
  <div class="advanced-modal-demo">
    <!-- 基础用法示例 -->
    <section class="demo-section">
      <h3>基础模态框</h3>
      <el-button 
        type="primary" 
        @click="showBasicModal = true"
      >
        打开基础模态框
      </el-button>
      
      <jd-modal
        v-model:show="showBasicModal"
        title="用户信息"
        width="500px"
        @cancel="handleBasicCancel"
        @ok="handleBasicOk"
      >
        <div class="modal-content">
          <p>这是一个基础的模态框示例，展示了JDModal的基本用法。</p>
          <el-form :model="userForm" label-width="80px">
            <el-form-item label="用户名">
              <el-input v-model="userForm.username" placeholder="请输入用户名" />
            </el-form-item>
            <el-form-item label="邮箱">
              <el-input v-model="userForm.email" placeholder="请输入邮箱" />
            </el-form-item>
          </el-form>
        </div>
      </jd-modal>
    </section>

    <!-- 自定义按钮文本示例 -->
    <section class="demo-section">
      <h3>自定义按钮文本</h3>
      <el-button 
        type="success" 
        @click="showCustomButtonModal = true"
      >
        打开自定义按钮模态框
      </el-button>
      
      <jd-modal
        v-model:show="showCustomButtonModal"
        title="确认操作"
        width="400px"
        confirm-button-txt="确定删除"
        cancel-button-txt="我再想想"
        @cancel="handleCustomButtonCancel"
        @ok="handleCustomButtonOk"
      >
        <div class="modal-content">
          <el-alert
            title="警告"
            type="warning"
            description="此操作将永久删除该数据，是否继续？"
            show-icon
          />
        </div>
      </jd-modal>
    </section>

    <!-- 隐藏底部按钮示例 -->
    <section class="demo-section">
      <h3>隐藏底部按钮</h3>
      <el-button 
        type="info" 
        @click="showNoFooterModal = true"
      >
        打开无底部按钮模态框
      </el-button>
      
      <jd-modal
        v-model:show="showNoFooterModal"
        title="信息展示"
        width="600px"
        :show-footer="false"
      >
        <div class="modal-content">
          <el-descriptions :column="2" border>
            <el-descriptions-item label="用户ID">10001</el-descriptions-item>
            <el-descriptions-item label="用户名">张三</el-descriptions-item>
            <el-descriptions-item label="手机号">13800138000</el-descriptions-item>
            <el-descriptions-item label="邮箱">zhangsan@example.com</el-descriptions-item>
            <el-descriptions-item label="部门">技术部</el-descriptions-item>
            <el-descriptions-item label="职位">前端工程师</el-descriptions-item>
          </el-descriptions>
          
          <div class="modal-actions">
            <el-button type="primary" @click="handleCloseNoFooterModal">
              关闭
            </el-button>
          </div>
        </div>
      </jd-modal>
    </section>

    <!-- 自定义按钮样式示例 -->
    <section class="demo-section">
      <h3>自定义按钮样式</h3>
      <el-button 
        type="warning" 
        @click="showStyledButtonModal = true"
      >
        打开自定义样式模态框
      </el-button>
      
      <jd-modal
        v-model:show="showStyledButtonModal"
        title="提交确认"
        width="450px"
        :cancel-button-options="{ type: 'info', size: 'large' }"
        :confirm-button-options="{ type: 'danger', size: 'large' }"
        @cancel="handleStyledButtonCancel"
        @ok="handleStyledButtonOk"
      >
        <div class="modal-content">
          <div class="confirm-icon">
            <el-icon size="48" color="#e6a23c">
              <Warning />
            </el-icon>
          </div>
          <p class="confirm-text">确定要提交这些更改吗？</p>
        </div>
      </jd-modal>
    </section>

    <!-- 事件处理结果展示 -->
    <section class="demo-section">
      <h3>事件处理结果</h3>
      <el-card>
        <template #header>
          <span>操作日志</span>
        </template>
        <div class="event-log">
          <div 
            v-for="(log, index) in eventLogs" 
            :key="index"
            class="log-item"
          >
            <el-tag :type="log.type" size="small">
              {{ log.timestamp }}
            </el-tag>
            <span class="log-message">{{ log.message }}</span>
          </div>
          <div v-if="eventLogs.length === 0" class="no-log">
            暂无操作记录
          </div>
        </div>
      </el-card>
    </section>
  </div>
</template>

<script setup>
  import { ref, reactive } from 'vue';
  import { ElMessage } from 'element-plus';
  import JdModal from '@c/jd-modal/BasicModal.vue';
  import { Warning } from '@element-plus/icons-vue';

  // 模态框显示状态
  const showBasicModal = ref(false);
  const showCustomButtonModal = ref(false);
  const showNoFooterModal = ref(false);
  const showStyledButtonModal = ref(false);

  // 表单数据
  const userForm = reactive({
    username: '',
    email: ''
  });

  // 事件日志
  const eventLogs = ref([]);

  /**
   * 添加事件日志
   * @param {string} message - 日志消息
   * @param {string} type - 日志类型
   */
  const addEventLog = (message, type = 'info') => {
    const timestamp = new Date().toLocaleTimeString();
    eventLogs.value.unshift({
      timestamp,
      message,
      type
    });
    
    // 只保留最近10条日志
    if (eventLogs.value.length > 10) {
      eventLogs.value = eventLogs.value.slice(0, 10);
    }
  };

  // 基础模态框事件处理
  const handleBasicCancel = () => {
    addEventLog('基础模态框：取消操作', 'warning');
    ElMessage.info('已取消操作');
  };

  const handleBasicOk = () => {
    addEventLog(`基础模态框：确认操作 - 用户名: ${userForm.username}, 邮箱: ${userForm.email}`, 'success');
    ElMessage.success('操作成功！');
    showBasicModal.value = false;
    
    // 重置表单
    userForm.username = '';
    userForm.email = '';
  };

  // 自定义按钮模态框事件处理
  const handleCustomButtonCancel = () => {
    addEventLog('自定义按钮模态框：用户选择"我再想想"', 'info');
    ElMessage.info('已取消删除操作');
    showCustomButtonModal.value = false;
  };

  const handleCustomButtonOk = () => {
    addEventLog('自定义按钮模态框：用户确认删除', 'success');
    ElMessage.success('数据删除成功！');
    showCustomButtonModal.value = false;
  };

  // 无底部按钮模态框事件处理
  const handleCloseNoFooterModal = () => {
    addEventLog('无底部按钮模态框：用户点击关闭按钮', 'info');
    showNoFooterModal.value = false;
  };

  // 自定义样式模态框事件处理
  const handleStyledButtonCancel = () => {
    addEventLog('自定义样式模态框：用户取消操作', 'warning');
    ElMessage.info('已取消提交');
    showStyledButtonModal.value = false;
  };

  const handleStyledButtonOk = () => {
    addEventLog('自定义样式模态框：用户确认提交', 'success');
    ElMessage.success('更改已成功提交！');
    showStyledButtonModal.value = false;
  };
</script>

<style scoped lang="less">
  .advanced-modal-demo {
    padding: 20px;
    
    .demo-section {
      margin-bottom: 30px;
      
      h3 {
        margin-bottom: 15px;
        color: #333;
        font-size: 16px;
        font-weight: 500;
      }
    }
    
    .modal-content {
      padding: 10px 0;
      
      .confirm-icon {
        text-align: center;
        margin-bottom: 15px;
      }
      
      .confirm-text {
        text-align: center;
        font-size: 16px;
        color: #333;
      }
      
      .modal-actions {
        margin-top: 20px;
        text-align: center;
      }
    }
    
    .event-log {
      max-height: 300px;
      overflow-y: auto;
      
      .log-item {
        display: flex;
        align-items: center;
        margin-bottom: 8px;
        padding: 5px 0;
        
        .el-tag {
          margin-right: 10px;
          min-width: 80px;
          text-align: center;
        }
        
        .log-message {
          flex: 1;
          color: #666;
        }
      }
      
      .no-log {
        text-align: center;
        color: #999;
        padding: 20px;
      }
    }
  }
</style>