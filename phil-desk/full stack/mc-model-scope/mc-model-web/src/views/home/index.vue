<template>
  <main class="home-page">
    <div class="page-shell">
      <header class="page-header">
        <div>
          <h1>Model Scope 平台</h1>
        </div>

        <label class="search-box">
          <Icon icon="ri:search-line" aria-hidden="true" />
          <input v-model.trim="searchKeyword" type="search" placeholder="搜索应用或功能" />
          <button
            v-if="searchKeyword"
            type="button"
            aria-label="清空搜索"
            @click="searchKeyword = ''"
          >
            <Icon icon="ri:close-circle-fill" aria-hidden="true" />
          </button>
        </label>
      </header>

      <div class="navigation-panel">
        <aside class="category-nav" aria-label="应用分组">
          <p class="category-title">应用分组</p>
          <nav>
            <button
              v-for="module in filteredModules"
              :key="module.id"
              type="button"
              :class="['category-item', { 'is-active': activeModuleId === module.id }]"
              @click="scrollToModule(module.id)"
            >
              <Icon :icon="module.icon" aria-hidden="true" />
              <span>{{ module.name }}</span>
              <span class="category-count">{{ module.features.length }}</span>
            </button>
          </nav>
        </aside>

        <section class="application-catalog" aria-label="应用列表">
          <template v-if="filteredModules.length">
            <section
              v-for="module in filteredModules"
              :id="`module-${module.id}`"
              :key="module.id"
              class="module-section"
              :aria-labelledby="`module-title-${module.id}`"
            >
              <header class="module-header">
                <div>
                  <h2 :id="`module-title-${module.id}`">{{ module.name }}</h2>
                  <p>{{ module.description }}</p>
                </div>
              </header>

              <div class="feature-grid">
                <button
                  v-for="feature in module.features"
                  :key="feature.name"
                  type="button"
                  class="feature-item"
                  :aria-label="`打开${feature.name}`"
                  @click="navigateTo(feature.path)"
                >
                  <Icon class="feature-icon" :icon="feature.icon" aria-hidden="true" />
                  <span class="feature-content">
                    <strong>{{ feature.name }}</strong>
                    <span>{{ feature.desc }}</span>
                  </span>
                  <Icon class="feature-arrow" icon="ri:arrow-right-s-line" aria-hidden="true" />
                </button>
              </div>
            </section>
          </template>

          <div v-else class="empty-state">
            <Icon icon="ri:search-line" aria-hidden="true" />
            <strong>未找到相关功能</strong>
            <p>请尝试搜索其他关键词</p>
          </div>
        </section>
      </div>
    </div>
  </main>
</template>

<script setup lang="ts">
  import { Icon } from '@iconify/vue';
  import { useRouter } from 'vue-router';
  import { useUserStore } from '@s/modules/user';

  defineOptions({ name: 'HomePage' });
  definePage({
    name: 'Home',
    meta: { title: '工作台' },
  });

  interface Feature {
    name: string;
    path: string;
    desc: string;
    icon: string;
  }

  interface Module {
    id: string;
    name: string;
    icon: string;
    description: string;
    features: Feature[];
  }

  const router = useRouter();
  const userStore = useUserStore();
  const searchKeyword = ref('');
  const activeModuleId = ref('engine');

  const modules: Module[] = [
    {
      id: 'engine',
      name: '模型引擎',
      icon: 'ri:cpu-line',
      features: [
        {
          name: '字段管理',
          path: '/model/field',
          desc: '维护模型输出字段定义',
          icon: 'ri:input-field',
        },
        {
          name: '能力域管理',
          path: '/model/capability',
          desc: '管理能力域及其引用字段',
          icon: 'ri:layout-grid-line',
        },
        {
          name: '模型版本管理',
          path: '/model/version',
          desc: '维护模型版本与连接配置',
          icon: 'ri:git-branch-line',
        },
        {
          name: '路由模板管理',
          path: '/model/route',
          desc: '配置字段到模型版本的路由',
          icon: 'ri:route-line',
        },
        {
          name: '识别方案编排',
          path: '/model/plan',
          desc: '编排能力域与路由模板组合',
          icon: 'ri:flow-chart',
        },
        {
          name: '商场订阅管理',
          path: '/model/subscription',
          desc: '管理商场订阅方案与生效状态',
          icon: 'ri:building-line',
        },
      ],
    },
    {
      id: 'evaluation',
      name: '评估系统',
      icon: 'ri:bar-chart-box-line',
      features: [
        {
          name: '评测集管理',
          path: '/evaluation/sets',
          desc: '导入并维护评测样本与基线数据',
          icon: 'ri:database-2-line',
        },
        {
          name: '评估任务',
          path: '/evaluation/tasks',
          desc: '推进推理、差异计算、标注与报告',
          icon: 'ri:task-line',
        },
      ],
    },
    {
      id: 'annotation',
      name: '标注系统',
      icon: 'ri:edit-box-line',
      features: [
        {
          name: '标注任务',
          path: '/labeling-tasks',
          desc: '领取样本，完成标注与复核',
          icon: 'ri:edit-2-line',
        },
      ],
    },
  ];

  const systemModule: Module = {
    id: 'administration',
    name: '系统管理',
    icon: 'ri:shield-user-line',
    features: [
      {
        name: '权限管理',
        path: '/auth',
        desc: '配置用户的读、写与导出权限',
        icon: 'ri:admin-line',
      },
    ],
  };

  const visibleModules = computed(() => {
    const allowedModules = modules.filter(
      module => !['engine', 'evaluation'].includes(module.id) || userStore.canReadScope
    );
    return userStore.isSuperAdmin ? [...allowedModules, systemModule] : allowedModules;
  });

  const filteredModules = computed(() => {
    const keyword = searchKeyword.value.toLocaleLowerCase();
    if (!keyword) return visibleModules.value;

    return visibleModules.value
      .map(module => {
        const moduleMatched = `${module.name}${module.description}`
          .toLocaleLowerCase()
          .includes(keyword);
        const features = moduleMatched
          ? module.features
          : module.features.filter(feature =>
              `${feature.name}${feature.desc}`.toLocaleLowerCase().includes(keyword)
            );
        return { ...module, features };
      })
      .filter(module => module.features.length > 0);
  });

  watch(
    filteredModules,
    modules => {
      if (!modules.some(module => module.id === activeModuleId.value)) {
        activeModuleId.value = modules[0]?.id ?? '';
      }
    },
    { immediate: true }
  );

  const scrollToModule = (moduleId: string) => {
    activeModuleId.value = moduleId;
    document.getElementById(`module-${moduleId}`)?.scrollIntoView({
      behavior: 'smooth',
      block: 'start',
    });
  };

  const navigateTo = (path: string) => {
    router.push(path);
  };
</script>

<style lang="scss" scoped>
  .home-page {
    height: 100%;
    overflow-y: auto;
    background: #f5f6f8;
    color: #1d2129;
  }

  .page-shell {
    width: min(1280px, 100%);
    margin: 0 auto;
    padding: 32px 32px 48px;
  }

  .page-header {
    display: flex;
    align-items: flex-end;
    justify-content: space-between;
    gap: 32px;
    margin-bottom: 24px;
  }

  .page-label {
    margin: 0 0 5px;
    color: #3370ff;
    font-size: 12px;
    font-weight: 600;
    letter-spacing: 0.03em;
    line-height: 1.5;
  }

  .page-header h1 {
    margin: 0;
    color: #1d2129;
    font-size: 28px;
    font-weight: 600;
    letter-spacing: -0.02em;
    line-height: 1.3;
  }

  .page-description {
    margin: 7px 0 0;
    color: #86909c;
    font-size: 14px;
    line-height: 1.5;
  }

  .search-box {
    display: flex;
    align-items: center;
    width: min(360px, 100%);
    height: 40px;
    padding: 0 12px;
    background: #fff;
    border: 1px solid #c9cdd4;
    border-radius: 6px;
    color: #86909c;
    transition:
      border-color 160ms ease,
      box-shadow 160ms ease;
  }

  .search-box:focus-within {
    border-color: #3370ff;
    box-shadow: 0 0 0 2px rgba(51, 112, 255, 0.12);
  }

  .search-box > svg {
    flex: 0 0 auto;
    font-size: 18px;
  }

  .search-box input {
    min-width: 0;
    flex: 1;
    height: 100%;
    padding: 0 10px;
    background: transparent;
    border: 0;
    outline: 0;
    color: #1d2129;
    font: inherit;
    font-size: 14px;
  }

  .search-box input::placeholder {
    color: #a9aeb8;
  }

  .search-box button {
    display: inline-flex;
    padding: 2px;
    background: transparent;
    border: 0;
    color: #a9aeb8;
    font-size: 16px;
    cursor: pointer;
  }

  .navigation-panel {
    display: grid;
    grid-template-columns: 208px minmax(0, 1fr);
    min-height: 560px;
    overflow: hidden;
    background: #fff;
    border: 1px solid #e5e6eb;
    border-radius: 8px;
  }

  .category-nav {
    padding: 22px 16px;
    background: #f7f8fa;
    border-right: 1px solid #e5e6eb;
  }

  .category-title {
    margin: 0 12px 12px;
    color: #86909c;
    font-size: 12px;
    font-weight: 500;
    line-height: 1.5;
  }

  .category-nav nav {
    display: flex;
    flex-direction: column;
    gap: 4px;
  }

  .category-item {
    position: relative;
    display: grid;
    grid-template-columns: auto minmax(0, 1fr) auto;
    align-items: center;
    gap: 10px;
    width: 100%;
    min-height: 42px;
    padding: 0 12px;
    background: transparent;
    border: 0;
    border-radius: 5px;
    color: #4e5969;
    font: inherit;
    font-size: 14px;
    text-align: left;
    cursor: pointer;
  }

  .category-item::before {
    position: absolute;
    top: 10px;
    bottom: 10px;
    left: 0;
    width: 3px;
    background: transparent;
    border-radius: 2px;
    content: '';
  }

  .category-item > svg {
    font-size: 17px;
  }

  .category-item:hover {
    background: #f0f1f3;
    color: #1d2129;
  }

  .category-item.is-active {
    background: #e8f1ff;
    color: #165dff;
    font-weight: 500;
  }

  .category-item.is-active::before {
    background: #165dff;
  }

  .category-count {
    color: #a9aeb8;
    font-size: 12px;
    font-weight: 400;
  }

  .category-item.is-active .category-count {
    color: #4080ff;
  }

  .application-catalog {
    min-width: 0;
    padding: 4px 32px 28px;
  }

  .module-section {
    padding: 28px 0 30px;
    scroll-margin-top: 20px;
  }

  .module-section + .module-section {
    border-top: 1px solid #e5e6eb;
  }

  .module-header {
    display: flex;
    align-items: flex-start;
    justify-content: space-between;
    gap: 24px;
    margin-bottom: 16px;
  }

  .module-header h2 {
    margin: 0;
    color: #1d2129;
    font-size: 17px;
    font-weight: 600;
    line-height: 1.45;
  }

  .module-header p {
    margin: 4px 0 0;
    color: #86909c;
    font-size: 12px;
    line-height: 1.5;
  }

  .module-header > span {
    flex: 0 0 auto;
    color: #86909c;
    font-size: 12px;
    line-height: 1.5;
  }

  .feature-grid {
    display: grid;
    grid-template-columns: repeat(3, minmax(0, 1fr));
    gap: 10px;
  }

  .feature-item {
    display: grid;
    grid-template-columns: auto minmax(0, 1fr) auto;
    align-items: center;
    gap: 12px;
    min-width: 0;
    min-height: 76px;
    padding: 14px 14px 14px 16px;
    background: #fff;
    border: 1px solid #e5e6eb;
    border-radius: 6px;
    color: inherit;
    font: inherit;
    text-align: left;
    cursor: pointer;
    appearance: none;
    transition:
      background-color 140ms ease,
      border-color 140ms ease;
  }

  .feature-item:hover {
    background: #f7f8fa;
    border-color: #c9cdd4;
  }

  .feature-item:focus-visible {
    outline: 2px solid #3370ff;
    outline-offset: 2px;
  }

  .feature-icon {
    color: #4e5969;
    font-size: 21px;
  }

  .feature-content {
    min-width: 0;
  }

  .feature-content strong,
  .feature-content span {
    display: block;
  }

  .feature-content strong {
    overflow: hidden;
    color: #1d2129;
    font-size: 14px;
    font-weight: 500;
    line-height: 1.45;
    text-overflow: ellipsis;
    white-space: nowrap;
  }

  .feature-content span {
    margin-top: 4px;
    overflow: hidden;
    color: #86909c;
    font-size: 12px;
    line-height: 1.45;
    text-overflow: ellipsis;
    white-space: nowrap;
  }

  .feature-arrow {
    color: #c9cdd4;
    font-size: 18px;
  }

  .feature-item:hover .feature-icon,
  .feature-item:hover .feature-arrow {
    color: #3370ff;
  }

  .empty-state {
    display: flex;
    align-items: center;
    justify-content: center;
    min-height: 440px;
    flex-direction: column;
    color: #86909c;
    text-align: center;
  }

  .empty-state > svg {
    margin-bottom: 16px;
    color: #c9cdd4;
    font-size: 36px;
  }

  .empty-state strong {
    color: #4e5969;
    font-size: 14px;
    font-weight: 500;
  }

  .empty-state p {
    margin: 6px 0 0;
    font-size: 12px;
  }

  @media (max-width: 1024px) {
    .navigation-panel {
      grid-template-columns: 184px minmax(0, 1fr);
    }

    .application-catalog {
      padding-right: 24px;
      padding-left: 24px;
    }

    .feature-grid {
      grid-template-columns: repeat(2, minmax(0, 1fr));
    }
  }

  @media (max-width: 720px) {
    .page-shell {
      padding: 24px 20px 36px;
    }

    .page-header {
      display: block;
    }

    .search-box {
      width: 100%;
      margin-top: 20px;
    }

    .navigation-panel {
      display: block;
    }

    .category-nav {
      padding: 12px;
      overflow-x: auto;
      border-right: 0;
      border-bottom: 1px solid #e5e6eb;
    }

    .category-title {
      display: none;
    }

    .category-nav nav {
      min-width: max-content;
      flex-direction: row;
    }

    .category-item {
      width: auto;
      min-width: 128px;
    }

    .category-item::before {
      top: auto;
      right: 12px;
      bottom: 0;
      left: 12px;
      width: auto;
      height: 2px;
    }

    .application-catalog {
      padding: 0 20px 20px;
    }
  }

  @media (max-width: 520px) {
    .page-shell {
      padding: 20px 14px 28px;
    }

    .page-header h1 {
      font-size: 24px;
    }

    .application-catalog {
      padding-right: 16px;
      padding-left: 16px;
    }

    .module-header {
      display: block;
    }

    .module-header > span {
      display: inline-block;
      margin-top: 8px;
    }

    .feature-grid {
      grid-template-columns: 1fr;
    }
  }

  @media (prefers-reduced-motion: reduce) {
    .search-box,
    .feature-item {
      transition: none;
    }
  }
</style>
