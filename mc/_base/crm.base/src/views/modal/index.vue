<!--
 * @Author: phil
 * @Date: 2026-02-02 16:00:00
-->

<template>
  <div class="modal-examples">
    <div class="page-header">
      <h1>JDModal 示例</h1>
      <p class="page-description">展示 JDModal 组件的各种用法和配置选项</p>
    </div>

    <div class="examples-grid">
      <div 
        v-for="example in modalExamples" 
        :key="example.id"
        class="example-card"
      >
        <div class="card-header">
          <h3>{{ example.title }}</h3>
          <p class="card-description">{{ example.description }}</p>
        </div>
        
        <div class="card-features">
          <h4>主要特性：</h4>
          <ul>
            <li v-for="feature in example.features" :key="feature">
              {{ feature }}
            </li>
          </ul>
        </div>
        
        <div class="card-actions">
          <el-button 
            type="primary" 
            @click="navigateToExample(example.route)"
          >
            查看示例
          </el-button>
        </div>
      </div>
    </div>

    <div class="usage-guide">
      <el-card>
        <template #header>
          <h3>使用指南</h3>
        </template>
        
        <div class="guide-content">
          <h4>基本用法</h4>
          <pre><code><jd-modal
  v-model:show="showModal"
  title="模态框标题"
  width="500px"
  @cancel="handleCancel"
  @ok="handleOk"
>
  <!-- 模态框内容 -->
</jd-modal></code></pre>

          <h4>主要属性</h4>
          <ul>
            <li><strong>show</strong>: 控制模态框显示状态</li>
            <li><strong>title</strong>: 模态框标题</li>
            <li><strong>width</strong>: 模态框宽度</li>
            <li><strong>showFooter</strong>: 是否显示底部按钮</li>
            <li><strong>confirmButtonTxt</strong>: 确认按钮文本</li>
            <li><strong>cancelButtonTxt</strong>: 取消按钮文本</li>
          </ul>

          <h4>主要事件</h4>
          <ul>
            <li><strong>@ok</strong>: 确认按钮点击事件</li>
            <li><strong>@cancel</strong>: 取消按钮点击事件</li>
          </ul>
        </div>
      </el-card>
    </div>
  </div>
</template>

<script setup>
  import { ref, onMounted } from 'vue';
  import { useRouter } from 'vue-router';
  import { ElMessage } from 'element-plus';
  import { getModalExamples } from './data.config';

  const router = useRouter();
  const modalExamples = ref([]);

  onMounted(() => {
    modalExamples.value = getModalExamples();
  });

  /**
   * 导航到示例页面
   * @param {string} route - 路由路径
   */
  const navigateToExample = (route) => {
    try {
      router.push(route);
    } catch (error) {
      ElMessage.error('导航失败，请检查路由配置');
      console.error('Navigation error:', error);
    }
  };
</script>

<style scoped lang="less">
  .modal-examples {
    padding: 20px;
    
    .page-header {
      text-align: center;
      margin-bottom: 30px;
      
      h1 {
        color: #333;
        font-size: 24px;
        margin-bottom: 10px;
      }
      
      .page-description {
        color: #666;
        font-size: 14px;
      }
    }
    
    .examples-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(350px, 1fr));
      gap: 20px;
      margin-bottom: 30px;
      
      .example-card {
        background: #fff;
        border: 1px solid #e5e5e5;
        border-radius: 8px;
        padding: 20px;
        transition: all 0.3s ease;
        
        &:hover {
          box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
          transform: translateY(-2px);
        }
        
        .card-header {
          margin-bottom: 15px;
          
          h3 {
            color: #333;
            font-size: 18px;
            margin-bottom: 8px;
          }
          
          .card-description {
            color: #666;
            font-size: 14px;
            line-height: 1.5;
          }
        }
        
        .card-features {
          margin-bottom: 20px;
          
          h4 {
            color: #333;
            font-size: 14px;
            margin-bottom: 8px;
          }
          
          ul {
            margin: 0;
            padding-left: 20px;
            
            li {
              color: #666;
              font-size: 13px;
              margin-bottom: 4px;
            }
          }
        }
        
        .card-actions {
          text-align: right;
        }
      }
    }
    
    .usage-guide {
      margin-top: 30px;
      
      .guide-content {
        h4 {
          color: #333;
          font-size: 16px;
          margin: 20px 0 10px 0;
        }
        
        pre {
          background: #f5f5f5;
          border: 1px solid #e5e5e5;
          border-radius: 4px;
          padding: 15px;
          overflow-x: auto;
          
          code {
            font-family: 'Monaco', 'Consolas', monospace;
            font-size: 13px;
            color: #333;
          }
        }
        
        ul {
          margin: 0;
          padding-left: 20px;
          
          li {
            color: #666;
            font-size: 14px;
            margin-bottom: 6px;
          }
        }
      }
    }
  }
</style>