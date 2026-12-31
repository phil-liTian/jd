import { Module } from '@nestjs/common'
import { AppController } from './app.controller'
import { AppService } from './app.service'
import { PdfController } from './pdf.controller'
import { PdfService } from './pdf.service'

@Module({
  imports: [],
  controllers: [AppController, PdfController],
  providers: [AppService, PdfService],
})
export class AppModule {}
