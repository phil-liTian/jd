/*
 * @Author: phil
 * @Date: 2025-12-02 14:23:14
 */
import { Link } from "react-router-dom";
import { useState, useEffect } from "react";

const About = () => {
  const [isMobile, setIsMobile] = useState(false);

  useEffect(() => {
    const checkMobile = () => {
      setIsMobile(window.innerWidth <= 768);
    };

    checkMobile();
    window.addEventListener("resize", checkMobile);
    return () => window.removeEventListener("resize", checkMobile);
  }, []);

  const getFontSize = (desktop: number, mobile: number) => {
    return isMobile ? mobile : desktop;
  };

  const getSpacing = (desktop: number, mobile: number) => {
    return isMobile ? mobile : desktop;
  };

  return (
    <div
      style={{
        padding: isMobile ? "20px 15px" : "40px",
        maxWidth: "1000px",
        margin: "0 auto",
        backgroundColor: "white",
        borderRadius: "12px",
        boxShadow: "0 4px 12px rgba(0,0,0,0.1)",
        minHeight: isMobile ? "auto" : "80vh",
        marginTop: isMobile ? "10px" : "20px",
        marginBottom: isMobile ? "10px" : "20px",
      }}
    >
      {/* 头像区域 */}
      <div
        style={{
          textAlign: "center",
          marginBottom: getSpacing(30, 20),
        }}
      >
        <div
          style={{
            width: getSpacing(120, 80),
            height: getSpacing(120, 80),
            borderRadius: "50%",
            backgroundColor: "#1890ff",
            display: "inline-flex",
            alignItems: "center",
            justifyContent: "center",
            fontSize: getFontSize(48, 32),
            color: "white",
            marginBottom: getSpacing(20, 15),
            boxShadow: "0 4px 8px rgba(24,144,255,0.3)",
          }}
        >
          👨‍💻
        </div>
        <h1
          style={{
            color: "#333",
            marginBottom: "10px",
            fontSize: getFontSize(32, 24),
            fontWeight: "600",
          }}
        >
          黎田 (Phil Li)
        </h1>
        <p
          style={{
            color: "#666",
            fontSize: getFontSize(18, 16),
            marginBottom: getSpacing(30, 20),
          }}
        >
          高级前端工程师
        </p>
      </div>

      {/* 主要内容 */}
      <div
        style={{
          lineHeight: "1.6",
          color: "#555",
          fontSize: getFontSize(16, 14),
        }}
      >
        {/* 个人简介 */}
        <section style={{ marginBottom: getSpacing(30, 25) }}>
          <h2
            style={{
              color: "#333",
              marginBottom: "15px",
              fontSize: getFontSize(24, 20),
              borderBottom: "2px solid #1890ff",
              paddingBottom: "8px",
              display: "inline-block",
            }}
          >
            个人简介
          </h2>
          <p style={{ marginBottom: "15px" }}>
            高级前端工程师，专注 Vue 3 生态系统的同时深耕 React 技术栈，
            具备全栈开发能力。在企业级项目架构设计、性能优化和用户体验提升方面拥有丰富实战经验，
            擅长构建可扩展、易维护的高质量前端解决方案。
          </p>
          <p>
            技术布道者，热衷于探索前沿技术并将其应用于实际项目，通过开源贡献和技术分享推动团队成长。
            坚信优秀的代码不仅是功能的实现，更是艺术与工程的完美结合。
          </p>
        </section>

        {/* 技术栈 */}
        <section style={{ marginBottom: getSpacing(30, 25) }}>
          <h2
            style={{
              color: "#333",
              marginBottom: "15px",
              fontSize: getFontSize(24, 20),
              borderBottom: "2px solid #52c41a",
              paddingBottom: "8px",
              display: "inline-block",
            }}
          >
            技术栈
          </h2>
          <div
            style={{
              display: "grid",
              gridTemplateColumns: isMobile
                ? "1fr"
                : "repeat(auto-fit, minmax(250px, 1fr))",
              gap: "20px",
              marginTop: "20px",
            }}
          >
            <div>
              <h3 style={{ color: "#1890ff", marginBottom: "10px" }}>
                💻 前端技术
              </h3>
              <ul style={{ listStyle: "none", padding: 0 }}>
                <li>• Vue 3 / Vue Composition API / Pinia</li>
                <li>• React 19 / React Hooks / Context API</li>
                <li>• TypeScript / JavaScript ES6+</li>
                <li>• HTML5 / CSS3 / Sass / Less</li>
                <li>• Element Plus / Ant Design / Material-UI</li>
                <li>• Tailwind CSS / Styled-components</li>
              </ul>
            </div>
            <div>
              <h3 style={{ color: "#52c41a", marginBottom: "10px" }}>
                🛠️ 工程化
              </h3>
              <ul style={{ listStyle: "none", padding: 0 }}>
                <li>• Webpack / Vite / Rollup</li>
                <li>• Babel / ESLint / Prettier</li>
                <li>• Git / CI/CD / Docker</li>
                <li>• Jest / React Testing Library</li>
                <li>• Chrome DevTools / Performance</li>
              </ul>
            </div>
            <div>
              <h3 style={{ color: "#722ed1", marginBottom: "10px" }}>
                🌐 其他技能
              </h3>
              <ul style={{ listStyle: "none", padding: 0 }}>
                <li>• Node.js / Express / Koa</li>
                <li>• MongoDB / MySQL / Redis</li>
                <li>• RESTful API / GraphQL</li>
                <li>• Nginx / pm2</li>
                <li>• 微前端架构设计</li>
                <li>• 性能优化 / 用户体验</li>
              </ul>
            </div>
            <div>
              <h3 style={{ color: "#faad14", marginBottom: "10px" }}>
                🤖 AI 集成
              </h3>
              <ul style={{ listStyle: "none", padding: 0 }}>
                <li>• 智能聊天系统 (useChat Hook)</li>
                <li>• API 请求封装与错误处理</li>
                <li>• 实时消息状态管理</li>
                <li>• 响应式用户体验设计</li>
              </ul>
            </div>
          </div>
        </section>

        {/* 项目经验 */}
        <section style={{ marginBottom: getSpacing(30, 25) }}>
          <h2
            style={{
              color: "#333",
              marginBottom: "15px",
              fontSize: getFontSize(24, 20),
              borderBottom: "2px solid #fa8c16",
              paddingBottom: "8px",
              display: "inline-block",
            }}
          >
            项目经验
          </h2>
          <div style={{ marginTop: "20px" }}>
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                marginBottom: "15px",
                borderLeft: "4px solid #1890ff",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                🚀 Vue 企业级应用开发
              </h3>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>技术栈：</strong>Vue 3 + TypeScript + Vite + Element
                Plus
              </p>
              <p style={{ color: "#555" }}>
                主导开发多个企业级 Vue
                应用，包含完整的业务功能模块，支持权限管理、数据可视化、主题定制等。
              </p>
            </div>
            {/* <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                marginBottom: "15px",
                borderLeft: "4px solid #52c41a",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                📱 移动端 H5 应用
              </h3>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>技术栈：</strong>Vue 3 + TypeScript + Vite + PWA
              </p>
              <p style={{ color: "#555" }}>
                负责移动端电商项目开发，实现了 PWA
                离线缓存、图片懒加载、虚拟滚动等优化，页面加载速度提升 60%。
              </p>
            </div> */}
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                marginBottom: "15px",
                borderLeft: "4px solid #722ed1",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                🏗️ 微前端架构
              </h3>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>技术栈：</strong>qiankun + Vue 3 + React + Single-SPA
              </p>
              <p style={{ color: "#555" }}>
                设计并实现微前端架构，支持多技术栈子应用集成，解决了大型项目的模块化开发和部署问题。
              </p>
            </div>
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                borderLeft: "4px solid #fa8c16",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                🛠️ Admin 管理系统
              </h3>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>技术亮点：</strong>Monorepo + 优雅路由 + 自定义脚本 +
                模块化架构
              </p>
              <p style={{ color: "#555", marginBottom: "8px" }}>
                基于 Monorepo
                架构开发的企业级后台管理系统，采用优雅的路由设计、自定义脚本自动化处理，支持模块化开发和灵活的权限管理。
              </p>
              <p style={{ color: "#555" }}>
                <strong>核心特性：</strong>🚀 微前端架构支持 | 🎯 动态权限控制 |
                ⚡ 高性能优化 | 📦 组件化开发 | 🔧 工程化脚本
              </p>
            </div>
            
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                marginBottom: "15px",
                borderLeft: "4px solid #1890ff",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                🚀 自研前端项目
              </h3>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>时间：</strong>2024.02-2025.03
              </p>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>技术栈：</strong>Vue3 + TypeScript + 低代码拖拽
              </p>
              <p style={{ color: "#555" }}>
                基于Vue3+TS等技术栈，封装常用组件与功能，实现表单低代码拖拽生成、国际化无刷新切换等，优化网络请求处理与权限管控，提升开发效率。
              </p>
            </div>
            
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                marginBottom: "15px",
                borderLeft: "4px solid #52c41a",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                📱 博卡营销平台
              </h3>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>时间：</strong>2021.03-2025.03
              </p>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>技术栈：</strong>Vue + 大文件上传 + 虚拟列表 + 微信小程序
              </p>
              <p style={{ color: "#555" }}>
                美业门店一体化营销工具，实现大文件上传优化、无感刷新token、虚拟列表等功能，通过低代码与配置化开发提升组件复用性，优化首屏加载速度。
              </p>
            </div>
            
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                marginBottom: "15px",
                borderLeft: "4px solid #722ed1",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                🏪 博卡店小宝&博卡星美付
              </h3>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>时间：</strong>2021.07-2022.03
              </p>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>技术栈：</strong>TypeScript + 支付宝小程序
              </p>
              <p style={{ color: "#555" }}>
                联合支付宝开发的美业管理软件，含后台管理系统与支付宝小程序，实现实时语音播报、多模式预约等核心功能，采用TS类型约束保障开发质量。
              </p>
            </div>
            
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                marginBottom: "15px",
                borderLeft: "4px solid #faad14",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                🧘 瑜舍
              </h3>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>时间：</strong>2020.12-2021.07
              </p>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>技术栈：</strong>Vue全家桶 + 七牛云 + 路由懒加载
              </p>
              <p style={{ color: "#555" }}>
                从0搭建瑜伽品牌后台与3个微信小程序，运用Vue全家桶、七牛云上传、路由懒加载等技术，完成页面缓存与项目优化。
              </p>
            </div>
            
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                marginBottom: "15px",
                borderLeft: "4px solid #eb2f96",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                📊 交易运营平台-销控系统
              </h3>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>时间：</strong>2025.06-至今
              </p>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>技术栈：</strong>Vue + 订单管理 + 销控系统
              </p>
              <p style={{ color: "#555" }}>
                京东部门级销控平台核心成员，负责前端开发与跨部门协同，实现订单全流程管理与内部销控体系无缝对接。
              </p>
            </div>
            
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                borderLeft: "4px solid #13c2c2",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                🚗 湖北交投-本地化开发
              </h3>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>时间：</strong>2025.05-2025.09
              </p>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>技术栈：</strong>腾讯地图 + 智慧交通 + 数据可视化
              </p>
              <p style={{ color: "#555" }}>
                智慧交通小程序前端负责人，带领团队基于腾讯地图二次开发，实现本地化导航、路况、天气等模块，完成数据可视化与交互设计。
              </p>
            </div>
            
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                borderLeft: "4px solid #1890ff",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                📊 元数据CRM权限系统与组织架构开发
              </h3>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>时间：</strong>2025.09-至今
              </p>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>技术栈：</strong>Vue3 + Element Plus + RBAC权限模型
              </p>
              <p style={{ color: "#555" }}>
                深度参与企业级内容元数据CRM系统重构，主导权限系统与组织架构模块开发。基于RBAC模型设计精细化权限控制体系，实现多维度组织架构管理，解决复杂业务场景下的权限继承与冲突问题。通过深入理解业务运营流程，将技术架构与业务策略深度融合，提升系统在企业数字化转型中的核心价值。
              </p>
            </div>
          </div>
        </section>

        {/* 工作经历 */}
        <section style={{ marginBottom: getSpacing(30, 25) }}>
          <h2
            style={{
              color: "#333",
              marginBottom: "15px",
              fontSize: getFontSize(24, 20),
              borderBottom: "2px solid #13c2c2",
              paddingBottom: "8px",
              display: "inline-block",
            }}
          >
            工作经历
          </h2>
          <div style={{ marginTop: "20px" }}>
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                marginBottom: "15px",
                borderLeft: "4px solid #13c2c2",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                🏢 京东科技集团有限公司
              </h3>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>职位：</strong>高级前端工程师
              </p>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>时间：</strong>2025年4月 - 至今
              </p>
              <p style={{ color: "#555", marginBottom: "12px" }}>
                负责企业级前端项目开发，参与多个大型项目的技术选型和架构设计，积累了丰富的Vue和React生态系统以及TypeScript开发经验。
              </p>
              <div style={{ marginTop: "12px" }}>
                <p style={{ color: "#1890ff", fontWeight: "500", marginBottom: "8px" }}>💡 任职期间表现：</p>
                <ul style={{ color: "#555", margin: 0, paddingLeft: "20px", lineHeight: "1.8" }}>
                  <li>主导微前端架构改造项目，成功将多个独立应用整合为统一的微前端平台，提升了开发效率和系统可维护性</li>
                  <li>多次在部门内进行技术分享：
                    <ul style={{ marginTop: "4px", color: "#666" }}>
                      <li>第一次：微前端架构设计原理与实践经验分享</li>
                      <li>第二次：AI在前端开发中的实践应用与探索分享 - AI编程实践与效率提升经验分享
                      </li>
                    </ul>
                  </li>
                </ul>
              </div>
            </div>
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                borderLeft: "4px solid #faad14",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                🏢 上海博卡软件科技有限公司
              </h3>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>职位：</strong>前端工程师
              </p>
              <p style={{ color: "#666", marginBottom: "8px" }}>
                <strong>时间：</strong>2020年10月 - 2025年4月
              </p>
              <p style={{ color: "#555" }}>
                参与SaaS平台的前端开发工作，负责多个核心模块的设计与实现，深入理解了企业级应用的开发流程和最佳实践。
              </p>
            </div>
          </div>
        </section>

        {/* 技术创新 */}
        <section style={{ marginBottom: getSpacing(30, 25) }}>
          <h2
            style={{
              color: "#333",
              marginBottom: "15px",
              fontSize: getFontSize(24, 20),
              borderBottom: "2px solid #1890ff",
              paddingBottom: "8px",
              display: "inline-block",
            }}
          >
            技术创新
          </h2>
          <div style={{ marginTop: "20px" }}>
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                marginBottom: "15px",
                borderLeft: "4px solid #1890ff",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                🚀 MP 后台 Web Components 架构升级技术创新
              </h3>
              <p style={{ color: "#666", marginBottom: "12px" }}>
                <strong>技术突破：</strong>采用 Web Components 技术实现跨技术栈的组件封装
              </p>
              <ul style={{ color: "#555", margin: 0, paddingLeft: "20px", lineHeight: "1.8" }}>
                <li>完美适配 .NET、Vue2、Vue3 多技术栈应用，实现真正的前端技术无关性</li>
                <li>组件复用率提升 70%，新项目接入时间从平均 3 天缩短至 0.5 天</li>
                <li>统一视觉规范和交互体验，降低多技术栈维护成本</li>
                <li>建立组件版本管理机制，支持渐进式升级</li>
              </ul>
            </div>
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                marginBottom: "15px",
                borderLeft: "4px solid #52c41a",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                🔧 前端MCP 应用搭建创新实践
              </h3>
              <p style={{ color: "#666", marginBottom: "12px" }}>
                <strong>技术价值：</strong>建立支持 Module Federation 开发模式的前端工具链
              </p>
              <ul style={{ color: "#555", margin: 0, paddingLeft: "20px", lineHeight: "1.8" }}>
                <li>新项目快速接入组件，开发效率提升 30%~40%</li>
                <li>实现组件按需加载，首屏资源体积减少大大减少</li>
                <li>建立组件版本管理和热更新机制</li>
                <li>为团队提供统一的组件开发规范和脚手架</li>
              </ul>
            </div>
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                marginBottom: "15px",
                borderLeft: "4px solid #722ed1",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                ⚡ 前端 CLI 模板开发标准化建设
              </h3>
              <p style={{ color: "#666", marginBottom: "12px" }}>
                <strong>效率提升：</strong>实现一键创建符合团队规范的项目脚手架
              </p>
              <ul style={{ color: "#555", margin: 0, paddingLeft: "20px", lineHeight: "1.8" }}>
                <li>新项目搭建时间从 1 天缩短至 30 分钟</li>
                <li>统一开发标准和代码规范，代码审查通过率提升 80%</li>
                <li>减少重复配置工作，开发人员专注业务逻辑开发</li>
                <li>集成常用工具链(ESLint、Prettier、Git hooks 等)</li>
              </ul>
            </div>
            <div
              style={{
                backgroundColor: "#f6f8fa",
                padding: "20px",
                borderRadius: "8px",
                borderLeft: "4px solid #fa8c16",
              }}
            >
              <h3 style={{ color: "#333", marginBottom: "8px" }}>
                🏗️ 微前端架构落地现状
              </h3>
              <p style={{ color: "#666", marginBottom: "12px" }}>
                <strong>架构实践：</strong>成功在大型项目中应用微前端架构，解决了技术栈割裂、协作效率低等问题
              </p>
              <ul style={{ color: "#555", margin: 0, paddingLeft: "20px", lineHeight: "1.8" }}>
                <li>实现多技术栈子应用无缝集成，支持独立开发、测试和部署</li>
                <li>建立统一的路由管理和状态共享机制</li>
                <li>优化资源加载策略，提升整体应用性能</li>
                <li>为团队提供标准化的微前端开发规范和最佳实践</li>
              </ul>
            </div>
          </div>
        </section>

        {/* 联系方式 */}
        <section style={{ marginBottom: getSpacing(20, 15) }}>
          <h2
            style={{
              color: "#333",
              marginBottom: "15px",
              fontSize: getFontSize(24, 20),
              borderBottom: "2px solid #eb2f96",
              paddingBottom: "8px",
              display: "inline-block",
            }}
          >
            联系方式
          </h2>
          <div
            style={{
              display: "grid",
              gridTemplateColumns: isMobile
                ? "1fr"
                : "repeat(auto-fit, minmax(200px, 1fr))",
              gap: "15px",
              marginTop: "20px",
            }}
          >
            <div
              style={{
                display: "flex",
                alignItems: "center",
                padding: "12px",
                backgroundColor: "#f0f2f5",
                borderRadius: "8px",
              }}
            >
              <span style={{ fontSize: "20px", marginRight: "10px" }}>📧</span>
              <span>phil_litian@163.com</span>
            </div>
            <div
              style={{
                display: "flex",
                alignItems: "center",
                padding: "12px",
                backgroundColor: "#f0f2f5",
                borderRadius: "8px",
              }}
            >
              <span style={{ fontSize: "20px", marginRight: "10px" }}>💬</span>
              <span>微信: philli1123</span>
            </div>
            <div
              style={{
                display: "flex",
                alignItems: "center",
                padding: "12px",
                backgroundColor: "#f0f2f5",
                borderRadius: "8px",
              }}
            >
              <span style={{ fontSize: "20px", marginRight: "10px" }}>🔗</span>
              <span>GitHub: https://github.com/phil-liTian</span>
            </div>
          </div>
        </section>

        {/* Chat 入口 */}
        <section style={{ marginBottom: getSpacing(20, 15) }}>
          <h2
            style={{
              color: "#333",
              marginBottom: "15px",
              fontSize: getFontSize(24, 20),
              borderBottom: "2px solid #722ed1",
              paddingBottom: "8px",
              display: "inline-block",
            }}
          >
            Chat 功能体验
          </h2>
          <div style={{ marginTop: "20px" }}>
            <p style={{ marginBottom: "15px", color: "#555" }}>
              体验基于 React 和 AI 技术的智能聊天功能，探索现代前端技术与人工智能的结合应用。
            </p>
            <Link
              to="/chat"
              style={{
                display: "inline-flex",
                alignItems: "center",
                padding: isMobile ? "12px 24px" : "14px 28px",
                backgroundColor: "#722ed1",
                color: "white",
                textDecoration: "none",
                borderRadius: "6px",
                fontSize: getFontSize(16, 14),
                fontWeight: "500",
                transition: "all 0.3s ease",
                boxShadow: "0 2px 4px rgba(114,46,209,0.3)",
              }}
              onMouseEnter={(e) => {
                e.currentTarget.style.backgroundColor = "#9254de";
                e.currentTarget.style.transform = "translateY(-2px)";
              }}
              onMouseLeave={(e) => {
                e.currentTarget.style.backgroundColor = "#722ed1";
                e.currentTarget.style.transform = "translateY(0)";
              }}
            >
              💬 进入 Chat 页面
            </Link>
          </div>
        </section>
      </div>

      {/* 返回按钮 */}
      <div style={{ marginTop: getSpacing(30, 20), textAlign: "center" }}>
        <Link
          to="/"
          style={{
            display: "inline-flex",
            alignItems: "center",
            padding: isMobile ? "10px 20px" : "12px 24px",
            backgroundColor: "#1890ff",
            color: "white",
            textDecoration: "none",
            borderRadius: "6px",
            fontSize: getFontSize(16, 14),
            transition: "all 0.3s ease",
            boxShadow: "0 2px 4px rgba(24,144,255,0.3)",
          }}
          onMouseEnter={(e) => {
            e.currentTarget.style.backgroundColor = "#40a9ff";
            e.currentTarget.style.transform = "translateY(-2px)";
          }}
          onMouseLeave={(e) => {
            e.currentTarget.style.backgroundColor = "#1890ff";
            e.currentTarget.style.transform = "translateY(0)";
          }}
        >
          ← 返回首页
        </Link>
      </div>
    </div>
  );
};

export default About;
