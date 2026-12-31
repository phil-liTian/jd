import { Module } from '@nestjs/common';
import { PrometheusController } from './prometheus.controller';
import { PrometheusService } from './prometheus.service';
import { PrometheusModule } from './prometheus.module';

@Module({
  imports: [PrometheusModule],
  controllers: [PrometheusController],
  providers: [PrometheusService],
})
export class prometheusAppModule { }
