import { NestFactory } from '@nestjs/core';
import { AppModule } from './app.module';
import { prometheusAppModule } from './prometheus/app.module'

async function bootstrap() {
  const app = await NestFactory.create(AppModule);
  await app.listen(8080)

  const prometheusapp = await NestFactory.create(prometheusAppModule)
  prometheusapp.enableCors()
  await prometheusapp.listen(9595)
}
bootstrap();
