import { Typography, Alert, Tag, Divider, Empty, Card } from 'antd'
import { BulbOutlined, CheckCircleOutlined } from '@ant-design/icons'

const { Title, Paragraph } = Typography

export default function ScenarioPlaceholder({ scenario }) {
  if (!scenario) {
    return <Empty description="请选择左侧场景" />
  }

  if (scenario.status === 'demo') {
    const Cmp = scenario.component
    return <Cmp />
  }

  const { idea } = scenario

  return (
    <div style={{ maxWidth: 900, margin: '0 auto', padding: 24 }}>
      <Card>
        <div style={{ display: 'flex', alignItems: 'center', gap: 8, marginBottom: 8 }}>
          <BulbOutlined style={{ color: '#faad14' }} />
          <Title level={3} style={{ margin: 0 }}>
            {scenario.title}
          </Title>
          <Tag color="orange">思路</Tag>
        </div>
        <Paragraph type="secondary">{scenario.summary}</Paragraph>

        <Divider />

        <Title level={5}>实现思路</Title>
        {idea?.思路 && (
          <ol style={{ paddingLeft: 20, lineHeight: 1.8 }}>
            {idea.思路.map((t, i) => (
              <li key={i}>{t}</li>
            ))}
          </ol>
        )}

        {idea?.关键API && (
          <>
            <Title level={5} style={{ marginTop: 16 }}>
              关键 API
            </Title>
            <div>
              {idea.关键API.map((t) => (
                <Tag key={t} color="blue" style={{ marginBottom: 4 }}>
                  {t}
                </Tag>
              ))}
            </div>
          </>
        )}

        {idea?.注意 && (
          <Alert
            type="warning"
            showProgress
            icon={<CheckCircleOutlined />}
            style={{ marginTop: 16 }}
            message="注意事项"
            description={idea.注意}
          />
        )}
      </Card>
    </div>
  )
}
