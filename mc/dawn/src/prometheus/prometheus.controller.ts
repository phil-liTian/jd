import { Controller, Param, HttpCode, Body, Get, Post } from '@nestjs/common'

const client = require('prom-client')
const register = new client.Registry()
// 新增默认标签，默认添加到所有的 metrics
register.setDefaultLabels({
  app: 'dawn-api-cn',
})
// 默认开启 metrics 收集
client.collectDefaultMetrics({ register })

@Controller()
export class PrometheusController {
  @Get('actuator')
  actuator(): string {
    return 'ok'
  }

  @Get('actuator/prometheus')
  prometheus(): string {
    return register.metrics()
  }

  @Get('actuator/health/liveness')
  actuatorHealthLiveness(): string {
    return 'ok'
  }

  @Get('actuator/health/readiness')
  actuatorHealthReadiness(): string {
    return 'ok'
  }
}
