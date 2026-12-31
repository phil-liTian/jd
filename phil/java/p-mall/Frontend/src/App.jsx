import { useState } from 'react'
import { Layout, Menu, Typography, Tag } from 'antd'
import {
  UploadOutlined,
  ThunderboltOutlined,
  SafetyOutlined,
  SyncOutlined,
  DashboardOutlined,
  ApiOutlined,
  DesktopOutlined,
  BulbOutlined,
  CheckCircleOutlined,
  GithubOutlined,
} from '@ant-design/icons'
import { categories, scenarios } from './scenarios'
import ScenarioPlaceholder from './components/ScenarioPlaceholder'

const { Sider, Header, Content } = Layout
const { Text } = Typography

const iconMap = {
  upload: UploadOutlined,
  concurrent: ThunderboltOutlined,
  idempotent: SafetyOutlined,
  streaming: SyncOutlined,
  performance: DashboardOutlined,
  error: ApiOutlined,
  responsive: DesktopOutlined,
}

function buildMenuItems() {
  return categories.map((c) => {
    const items = scenarios
      .filter((s) => s.category === c.key)
      .map((s) => ({
        key: s.key,
        icon: s.status === 'demo' ? <CheckCircleOutlined style={{ color: '#52c41a' }} /> : <BulbOutlined style={{ color: '#faad14' }} />,
        label: (
          <span>
            {s.title}
            <Tag
              color={s.status === 'demo' ? 'green' : 'orange'}
              style={{ marginLeft: 8, fontSize: 11, lineHeight: '16px', padding: '0 4px' }}
            >
              {s.status === 'demo' ? '已实现' : '思路'}
            </Tag>
          </span>
        ),
      }))

    const Icon = iconMap[c.key] || UploadOutlined
    return {
      key: c.key,
      icon: <Icon />,
      label: c.title,
      children: items,
    }
  })
}

function App() {
  const [selectedKey, setSelectedKey] = useState('resumable-upload')
  const [collapsed, setCollapsed] = useState(false)
  const [openKeys, setOpenKeys] = useState(['upload'])

  const current = scenarios.find((s) => s.key === selectedKey)
  const currentCategory = categories.find((c) => c.key === current?.category)

  const handleOpenChange = (keys) => {
    setOpenKeys(keys)
  }

  const handleClick = ({ key }) => {
    setSelectedKey(key)
    const s = scenarios.find((it) => it.key === key)
    if (s && !openKeys.includes(s.category)) {
      setOpenKeys((prev) => [...prev, s.category])
    }
  }

  return (
    <Layout style={{ minHeight: '100vh' }}>
      <Sider
        collapsible
        collapsed={collapsed}
        onCollapse={setCollapsed}
        width={240}
        style={{ overflow: 'auto', height: '100vh', position: 'sticky', top: 0, left: 0 }}
      >
        <div
          style={{
            color: 'white',
            padding: '16px 24px',
            fontSize: 16,
            fontWeight: 600,
            borderBottom: '1px solid rgba(255,255,255,0.1)',
            whiteSpace: 'nowrap',
            overflow: 'hidden',
          }}
        >
          {collapsed ? 'FE' : '前端疑难场景'}
        </div>
        <Menu
          theme="dark"
          mode="inline"
          selectedKeys={[selectedKey]}
          openKeys={collapsed ? [] : openKeys}
          onOpenChange={handleOpenChange}
          items={buildMenuItems()}
          onClick={handleClick}
        />
      </Sider>
      <Layout>
        <Header
          style={{
            background: 'white',
            padding: '0 24px',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'space-between',
            borderBottom: '1px solid #f0f0f0',
          }}
        >
          <div>
            <Text type="secondary">{currentCategory?.title}</Text>
            <Text type="secondary" style={{ margin: '0 8px' }}>/</Text>
            <Text strong>{current?.title}</Text>
            {current?.status === 'demo' ? (
              <Tag color="green" style={{ marginLeft: 12 }}>
                可运行 Demo
              </Tag>
            ) : (
              <Tag color="orange" style={{ marginLeft: 12 }}>
                实现思路
              </Tag>
            )}
          </div>
          <a
            href="https://github.com/anthropics/claude-code"
            target="_blank"
            rel="noreferrer"
            style={{ color: '#666' }}
          >
            <GithubOutlined style={{ fontSize: 18 }} />
          </a>
        </Header>
        <Content style={{ background: '#f5f5f5' }}>
          <ScenarioPlaceholder scenario={current} />
        </Content>
      </Layout>
    </Layout>
  )
}

export default App
