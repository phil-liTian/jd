# 本地启动指南（无 Docker）

本文档适用于无法使用 Docker 的环境，直接在本机启动 ecommerce-backend 项目。

## 前提条件

| 依赖 | 版本要求 |
|---|---|
| Java | 17+ |
| Maven | 3.6+ |
| MySQL | 8.0 |
| Node.js | 20.19+ 或 22.12+ |
| npm | 随 Node.js 安装 |

## 1. 创建数据库

登录 MySQL，创建空数据库即可，应用启动时会自动建表和初始化数据：

```sql
CREATE DATABASE agent_demo CHARACTER SET utf8mb4;
```

## 2. 构建前端产物

商城和管理后台前端需要先构建，Spring Boot 才能托管静态页面：

```bash
cd ecommerce-backend/frontend
npm install
npm run build
cd ../..
```

构建完成后会生成 `ecommerce-backend/frontend/dist/` 目录。

## 3. 启动 ecommerce-backend

回到项目根目录，执行：

```bash
cd ecommerce-backend
mvn spring-boot:run \
  -Dspring-boot.run.profiles=course-debug \
  -Dspring-boot.run.jvmArguments="\
    -DSPRING_DATASOURCE_URL=jdbc:mysql://localhost:3306/agent_demo?useUnicode=true&characterEncoding=utf8&serverTimezone=Asia/Shanghai \
    -DSPRING_DATASOURCE_USERNAME=root \
    -DSPRING_DATASOURCE_PASSWORD=Phil@1123 \
    -DAGENT_SERVICE_BASE_URL=http://localhost:8000"
```

> 如果需要修改数据库密码或地址，替换上面对应的参数值即可。

## 4. 验证启动

```bash
curl --noproxy '*' http://localhost:8081/actuator/health
```

返回 `{"status":"UP"}` 表示启动成功。

## 5. 访问地址

| 服务 | 地址 | 账号 |
|---|---|---|
| 用户商城 | http://localhost:8081/ | zhangsan / 123456 |
| 管理后台 | http://localhost:8081/admin | admin / admin123456 |
| 接口文档 | http://localhost:8081/doc.html | — |

其他预设用户：lisi / 123456、wangwu / 123456

## 6. 启动 Agent 后端（可选）

Agent 后端独立运行，需要 Python 3.13+ 环境：

```bash
# 回到项目根目录
cd ..

# 首次运行：创建虚拟环境并安装依
python3.13 -m venv .venv
source .venv/bin/activate
pip install -r requirements.txt

# 配置模型 Key
cp agent-course-versions/course.env.example agent-course-versions/course.env
# 编辑 course.env，填入 AGENT_OPENAI_API_KEY

# 启动某一课 Agent 后端（以第 41 课为例）
cd agent-course-versions/lesson-41-final-rehearsal/backend
python main.py
```

验证：

```bash
curl --noproxy '*' http://localhost:8000/health
```

## 7. 启动调试后台（可选）

```bash
cd frontend
npm install
npm run dev
```

访问：http://localhost:5173

## 常见问题

### 端口被占用

默认端口：ecommerce-backend 8081，Agent 8000，调试后台 5173。

查看占用进程：

```bash
lsof -i:8081
```

### 模型调用失败

检查 `agent-course-versions/course.env` 中的 `AGENT_OPENAI_API_KEY` 是否完整、账号是否有余额。

### 前端页面 404

确认已执行 `ecommerce-backend/frontend` 下的 `npm run build`，并重启了 Spring Boot。